# Harmony 补丁陷阱

## 1. 目标方法有重载 → 必须指定参数类型

```csharp
// 错：AddChoiceOption 有泛型 + 非泛式两个重载
[HarmonyPatch(nameof(uGUI_TabbedControlsPanel.AddChoiceOption))]
// → AmbiguousMatchException 逃出 PatchAll → Awake 当场中断 → 后面的内容注册全没跑

// 对
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
    new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
```

遇到过的重载：`AddChoiceOption`、`AddSliderOption`（12 参完整版 + 5 参简化版）、`Builder.CheckSpace`
（要补丁的是**void 六参**那个，填 obstacles 列表的）。

## 2. `PatchAll` 必须 try/catch

```csharp
try { new Harmony(GUID).PatchAll(Assembly.GetExecutingAssembly()); }
catch (Exception ex) { Logger.LogError("Harmony patches failed: " + ex); }
```

**只 try/catch 还不够**：`PatchAll` 在第一个坏目标处就抛，**后面的补丁一个都不会应用**。
CustomizedStorage2 2.0.0 就是这样——一个 `[HarmonyPatch]` 参数丢失，11 个补丁全灭，玩家看到"模组没生效"。
所以正式版一律**按类逐个 apply**：

```csharp
foreach (var type in Assembly.GetExecutingAssembly().GetTypes().Where(t => t.GetCustomAttributes<HarmonyPatch>().Any()))
{
    try { new Harmony(GUID).CreateClassProcessor(type).Patch(); }
    catch (Exception ex) { Logger.LogWarning($"patch {type.Name} failed: {ex.Message}"); }
}
```

配置/选项的注册放在打补丁**之前**——补丁全挂了设置页还能用。

## 3. 前缀失败就让原版接手

```csharp
[HarmonyPrefix]
private static bool Prefix(...)
{
    if (!Main.ReflectionReady) return true;   // 反射没准备好 → 跳过补丁跑原版
    try { /* 补丁逻辑 */ return false; }
    catch { return true; }
}
```

EasyCraft 上游三个 Prefix 无条件 `return false`，内部一抛异常原版合成/建造就永远卡死。
**前缀抛异常 = 原方法被跳过**——这是最危险的默认行为。

## 4. `Prepare()` 做布局保护

补丁依赖的私有成员可能随游戏版本消失：

```csharp
[HarmonyPrepare]
public static bool Prepare() => NodeAccess.Ready;   // 返回 false 整个补丁类不加载，原版照常
```

EasyCraft 的 `uGUI_CraftingMenu` 补丁、RadialTabs 的 `Node` 访问都靠这个。

## 5. `ref` 参数写回在这个 Mono 上不可靠

`uGUI_TabbedControlsPanel.AddToggleOption` 的第 5 个参数（tooltip）：前缀 IL 正确、Nautilus 传参也正确，
**就是没写回**。但同一方法的 `ref label`（第 2 个参数）能写回。规律不明，所以：

- 改 **label**：前缀 `ref string label` 可用（ECC / MoreChipSlots / RadialTabs 验证有效）。
- 改 **tooltip**：用 `uGUI_Controls.AssignTooltip` 的 **Postfix** 直接改 `MenuTooltip.key`。
- 改其他 `ref` 参数：**Postfix 直接改组件字段**，别指望写回。

## 6. `[HarmonyWrapSafe]` 会吞异常

SnapBuilder 的 `BuilderPatch` 全带 `HarmonyWrapSafe`，于是 `MissingMethodException` 每次建造都抛、
每次都被吞——**建造能用但提示一条不显示**，玩家只觉得"提示没了"。
用了 `WrapSafe` 的补丁，日志里的 `Error while running ...` 照样要修，不能因为"功能没坏"就放过。

## 7. 不要在后缀里碰初始化链条末尾才就绪的静态状态

`GameInputSystem.Initialize` 的后缀里调 `GameInput.GetBinding` → 走静态 `GameInput.input`，
它在 `GameInput.Initialize` **末尾**才赋值 → NRE 逃出 `PlatformUtils.PlatformInitAsync` 协程 →
**平台初始化中断 → 卡在光敏警告页，BGM 照放**。后面 `uGUI_SceneIntro.UpdateBindings` 等
一串 `FormatButton` NRE 都是连锁反应。

规则：
- `GameInput.*` / `PlatformUtils.*` 的静态 API 只能在 `GameInput.IsInitialized` 之后用（如每帧 `Update` 里），且 try/catch。
- 每帧检查的缓存要**懒刷新**（`Refreshed` 标记），不要在补丁后缀里主动触发。

## 8. 前缀里解引用可能为 null 的对象

`Survival.Eat` 前缀解引用 `Player.main.playerAdrenaline`——它只在虚弱时创建 → 药丸无法消耗。
**所有 `Survival` / `Player` 前缀都要判空 + 懒创建。**

## 9. 库模组在 Awake 里同步注册，外部补丁来不及

ECC 在 Awake 里同步调 `PatchExampleCreatures()`，排在它后面加载的 Harmony 补丁来不及拦截 →
**必须改源码**（加 `LoadExampleContent` 总开关）。

## 10. 补丁目标有 `ref` 参数时参数怎么接

`GetIconMetrics(ref Node node)` 的前缀：参数写 `object node`（引用类型，拿到同一实例），
在方法体里反射写 `node.icon = null` 效果等价——**不要**写 `ref object`。

## 11. 静态构造里不要做全场景扫描

`ModInfo` 静态构造里 `GameObject.Find("Chip9")` 结果没人用——删。静态构造里的异常会让整个类型
**永久不可用**（.NET 缓存静态构造失败），比普通方法里抛异常严重得多。

## 快速检查表

| 现象 | 先查 |
|---|---|
| `AmbiguousMatchException` | §1 |
| 插件"装上完全没效果"、日志只有 `Loading` | §1 / §2 / `game-api-changes.md`（TypeLoadException） |
| 功能正常但某个提示/效果没了 | §6（WrapSafe 吞了异常） |
| 卡在光敏警告页 | §7 |
| tooltip 汉化不生效 | §5 |
| 某操作后模组永久失效、重启才好 | §11（静态构造失败被缓存） |
