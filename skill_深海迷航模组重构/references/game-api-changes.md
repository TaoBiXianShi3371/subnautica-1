# 游戏当前版本的 API 变更

相对旧模组（2023～2025 年编译的）在**当前游戏版本 + BepInEx 5.4.23.5 + Nautilus 1.0.0-pre.56** 上跑时，
已经确认消失/改变的 API。遇到 `MissingMethodException`、`TypeLoadException`、CS0117 时先查这里。

## 整个类型被删（最严重：插件一条补丁都跑不到）

| 类型 | 发生了什么 | 解法 |
|---|---|---|
| `Nautilus.Options.ModKeybindOption` | pre.56 已删除（键位只剩 `[Menu]+[Keybind]` 特性，`BuildModKeybindOption()` 只打 warning）。旧 DLL 引用它会在 `Awake` **JIT 时抛 `TypeLoadException`** → 整个插件失效，表现为"装上完全没效果" | SlotExtender：砍掉 Nautilus 依赖，只留 BepInEx + Harmony |

## 方法被移走

| 旧 | 新 | 表现 |
|---|---|---|
| `uGUI.GetDisplayTextForBinding(string)` | `GameInput.GetDisplayText(string binding, string color = null)` | `MissingMethodException`，每次建造都抛（SnapBuilder 日志 30 条） |
| `uGUI.FormatButton(button, true, ", ", false)` | `GameInput.FormatButton(Button, bool allBindingSets = false)` | 同上 |
| `CraftData.GetItemSize` | 无公开替代 | 反射失败给 `Vector2int(0,0)` → `HasRoomFor` 恒 false |

## 枚举/常量

| 项 | 当前状态 |
|---|---|
| `GameInput.BindingSet` | 只有 `Primary` / `Secondary`，**没有 `Default`** |
| `GameInput.Button` | 是 `GameInput` 的嵌套枚举，需要 `using static GameInput;` 或全限定 |
| `GameInput.Axis` / `GameInput.State` | **不存在**；分别是 `RectTransform.Axis` 和 `PDA.State` |
| `Vector2int`（UWE 自定义类型） | **没有 `.one`**，只能 `new Vector2int(1, 1)` |

## 访问级别变化

| 成员 | 状态 |
|---|---|
| `SeaMoth.slotIDs` / `Exosuit.slotIDs` | **protected 实例属性**——用 `get_slotIDs` 前缀返回加长数组，`Vehicle.LazyInitialize` 会自动建好快捷栏数组/索引表/模块 Equipment |
| `SubRoot.SetCyclopsUpgrades` / `SetExtraDepth` | 仍硬编码 6 槽 |
| `SubRoot.hullReinforcement` | 已 private |
| `Inventory.quickSlots` | `{ get; private set; }` |
| `uGUI_CraftingMenu.Node` | 私有嵌套类 |
| `EscapePod.Awake` / `Builder.CreateGhost` / `PlaceTool.LateUpdate` 等 | private，`nameof()` 不可见 |

## Nautilus pre.56 用 C# 11 `required` 成员

`CustomPrefab.Info` 等成员带 `required` 修饰符。net472 项目继承它时编译器会要求
`CompilerFeatureRequiredAttribute`，否则报 `CS0656 缺少编译器要求的成员`；派生类构造函数还必须标
`[SetsRequiredMembers]`（否则 `CS9035 必须设置所需的成员`）。

放一个 `RequiredMembersPolyfill.cs`（见 `templates/RequiredMembersPolyfill.cs`）：
`CompilerFeatureRequiredAttribute`、`RequiredMemberAttribute`、`IsExternalInit`、
`System.Diagnostics.CodeAnalysis.SetsRequiredMembersAttribute` 各一个最小实现。

## 枚举值会变，别写死数字

`(TechGroup)13` / `(TechCategory)24` 这种数值只在**作者当时的枚举**里成立。当前版本：

| 枚举 | 值 |
|---|---|
| `TechGroup.InteriorModules` | **12**（13 已是 `Miscellaneous`） |
| `TechCategory.InteriorModule` | **26**（24 已是 `InteriorRoom`） |

ResourceMonitor 因此把蓝图放进了"杂项 → 室内房间"，玩家在"室内模块"里当然找不到。
**一律写枚举名**；反编译产物里的 `(TechGroup)13` 要按当前枚举表核对。

## Nautilus 行为差异

| 项 | 说明 |
|---|---|
| `LanguageHandler.RegisterFolder` 第二次调用 | 会把中文 TechType 名**覆盖回 ClassID**——**`English.json` 绝不能注册进 English 行** |
| `CrafterLogic.IsCraftRecipeUnlocked()` | 对 Nautilus 自定义 TechType **恒 false**；商店条目要用 `GetRegisteredKits().ContainsKey(TechType)` 兜底，否则只显示 3 个 `ForcedUnlock` 商品 |
| `EnumBuilder` 注册的 Button | 值 ≥ 1000，`GameInput.GetButtonDown` 走 `Dictionary<Button, InputAction>`，不越界；但要在 `GameInputSystem.Initialize` 时把缺失的加进 `AllActions`（QuickSlotsPlus 的 transpiler 做这个） |
| `AvoidConflicts(...)` | 实际是"**强制绑定、忽略冲突**"，不是让步 |
| `CrafterLogic` / `KnownTech` 等自定义 TechType | `IsCraftRecipeUnlocked`、`DefaultUnlockData` 在 `KnownTechHandler` |

## BepInEx 5.4.23

| 项 | 说明 |
|---|---|
| `ConfigFile.Bind` | **没有** `(section, key, default, AcceptableValue, desc)` 重载，要用 `new ConfigDescription(desc, new AcceptableValueRange<T>(a, b))` |
| `BaseUnityPlugin.Config` | 属性，与自定义 `Config` 类**同名冲突** → 配置类命名 `Settings` |
| 随插件分发的运行库 | 游戏 Mono 运行时缺 DLR，用 `dynamic` 要带 `Microsoft.CSharp.dll` + `System.Dynamic.dll`（取自 `C:\Windows\Microsoft.NET\Framework64\v4.0.30319`）；公开发布前确认再分发条款 |

## Nautilus 配置/选项 API（当前可用）

| 用途 | API |
|---|---|
| 注册 Mods 菜单 | `OptionsPanelHandler.RegisterModOptions(new MyOptions())`，`MyOptions : ModOptions`，构造函数 `base("菜单名")` |
| 开关 | `configEntry.ToModToggleOption()`（自动绑定 `ConfigEntry<bool>`，label = Key，tooltip = Description） |
| 滑块 | `configEntry.ToModSliderOption(min?, max?, step, floatFormat)`，min/max 自动从 `AcceptableValueRange` 读 |
| 手动建 | `ModToggleOption.Create(id, label, value, tooltip)` / `ModSliderOption.Create(id, label, min, max, value, defaultValue, valueFormat, step, tooltip)`——**参数顺序别记错** |
| 绑定事件 | `option.OnChanged += (_, args) => entry.Value = args.Value;` |

## 游戏机制（当前版本行为）

| 机制 | 说明 |
|---|---|
| `LargeWorldEntity.Register` | 在 `LargeWorldStreamer.IsWorldSettled()` 之前调用会 NRE 并**中断调用方协程**（工作站 Start 被打断 → 存档字段全空） |
| `Constructable.constructed` | 只有建造动画播完才 `true`；port 未翻转时设备呈"半成品" |
| `Spawnable.HiddenFromBuildMenu` | 隐藏 Buildable 的正确做法：`Patch()` 跳过 `WithPdaGroupCategory` / `SetBuildable(true)` / 注册蓝图；真正入菜单的是 `CraftDataHandler.AddBuildable` |
| `uGUI_Equipment.Awake` | 用 `GetComponentsInChildren<uGUI_EquipmentSlot>(true)` 收集槽位并 `SetActive(false)`，克隆必须在 **Awake 前缀**里完成 |
| `uGUI_QuickSlots.HandleInput` | 键盘只遍历 `private static readonly Button[5] quickSlotButtons`；滚轮走 `SlotNext()` 按 `binding.Length` |
| `uGUI_UserInput` | 用 **CanvasGroup** 隐藏（GO 恒 active），判断输入框要读 `interactable`，`activeInHierarchy` 恒 true |
| `LargeWorld.GetBiome()` | `state != "mounted"` 或 `TryGetBiomeProperties` 失败时返回 **null** |
| `ItemsContainer.isAllowedToAdd` | **每帧轮询**，内部绝不能无条件推玩家可见消息（会刷屏 `(x5245)`） |
| `PingInstance.origin == null` | 让 `uGUI_Pings.UpdatePings` 每帧 NRE；`PingInstance.get_Id` 未注册会抛，`PingManager.NotifyVisible` 要 try/catch |
| `QuickLogger.Debug/Info(msg, showOnScreen:true)` | 推 HUD 且**不进日志文件** |
