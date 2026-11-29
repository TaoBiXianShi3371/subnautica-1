# Customized Storage 2

**一个模组，两件事**：把背包、储物柜、载具储物、生物反应器、海水过滤机的**尺寸**改成你想要的，
再用**滚动界面**让超出的部分能翻着看。

> 本目录是 **Customized Storage 2 v1.0.3**（尺寸）与 **Advanced Inventory 2.0**（滚动）两个上游模组的
> **合并重构版**，按真实游戏程序集从反编译重新编译。两者都只依赖 **Nautilus** + BepInEx + Harmony。
> 上游作者：CustomizedStorage 原作 RandyKnapp，2.0 移植 btnomad；Advanced Inventory 2.0 为社区移植版。

## 安装

```
BepInEx/plugins/CustomizedStorage2/
├── CustomizedStorage2.dll
├── advancedinventory          # 滚动条 + 网格贴图的资源包
└── language/                  # 简体中文选项
```

**⚠️ 之前装过 AdvancedInventory 的玩家必须删掉 `plugins/AdvancedInventory/` 整个目录**，
否则滚动逻辑会被加载两遍。CustomizedStorage2 的旧 cfg **不用动**——合并版沿用了它的 GUID
和配置类，24 个尺寸设置原样读取；滚动相关的两个新设置用默认值补上。

## 选项

**选项 → Mods → 自定义储物 2**（中文界面下显示中文）。尺寸滑块 **1~22**（原上限 12）。
**列数默认不超过 7**（面板不会变宽），**行数默认 +2**（超出 9 行的部分靠滚动看）：

| 分组 | 项（默认值） |
|---|---|
| 背包 | 背包列数 **7**、行数 **12**（原 10） |
| 储物柜 | 小型储物柜 6×**10**、储物柜 **7**×**12**、逃生舱储物柜 6×**10**、独眼巨人号储物柜 4×**10**、防水储物柜 5×**7**、搬运袋 4×**6** |
| 载具 | 海蛾号储物 5×**7**；海虾号列数 7、基础行数 **7**、每个储物模块增加行数 2（0~16） |
| 设备 | 生物反应器 5×**7**；海水过滤机 4×**6**、最大储盐量 4、最大储水量 4 |
| **滚动界面**（原 Advanced Inventory） | **最多可见行数**（4~22，默认 **9**）、**启用滚动界面**（默认开） |

`每个储物模块增加行数` 和 过滤机的储盐/储水量不是容器行数，保持上游默认。
**行数超过 9 就出现滚动条**；滚动区域比上游顶部**下移 36px**（一行 71px 再上收 35px），滚动条不再压住容器标题（"物品栏" / "储物柜"），整体位置也不偏低。

尺寸改动在**打开容器时**生效；`最多可见行数` 对下一次打开的容器生效。
俄语玩家保留上游的俄语标签（合并版的汉化层只替换中文）。

## 合并是怎么做的（最小化改动）

两个模组职责天然分层——**AdvancedInventory 只碰 UI 显示层**（`uGUI_ItemsContainer.Init / OnResize / Uninit`、
`Inventory.ExecuteItemAction`），**CustomizedStorage2 只碰尺寸数据层**（`Inventory.Awake`、`StorageContainer.*`、
`SeamothStorageContainer.Init`、`Exosuit.UpdateStorageSize`、`BaseBioReactor`、`FiltrationMachine`）——
11 个补丁只有 `uGUI_ItemsContainer.OnResize` 一处重叠，且两边都是 Postfix，互不覆盖。

所以合并方式是**搬运**，不是重写：

| 内容 | 处理 |
|---|---|
| AdvancedInventory 的 `Main.cs` + 4 个补丁 | **原样搬入** `AdvancedInventory/` 子目录，命名空间不变 |
| 它对 `Plugin.Logger` / `Plugin.Settings.MaxRows` 的引用 | 加一行 `using Plugin = CustomizedStorage2.Plugin;` 别名，代码零改动 |
| 它的 `Plugin.cs`（第二个 `BaseUnityPlugin`） | 删除，初始化逻辑并入 `CustomizedStorage2.Plugin.Awake` |
| 它的 `Settings.cs`（第二个 `ConfigFile` + `[Menu]`） | 删除，`MaxRows` 作为字段并入 `CustomizedStorage2.Settings` |
| 它的 `PluginInfo.cs`、`YeetKnife*`（无引用的死代码） | 删除 |
| GUID / Harmony ID / 配置类 | **沿用 CustomizedStorage2 的**，旧 cfg 直接可用 |
| 新增 | `EnableScrolling` 开关（默认开）；`MaxRows` 滑块；汉化层 |
| `Awake` | 四步各包 `try/catch`，滚动资源加载失败不影响尺寸补丁 |

**没动的**：滚动视图的创建与尺寸计算、批量转移（Shift / Ctrl + 点击）、全部尺寸计算、
`LiveResize`、俄语本地化、`OnResize` 的位置逻辑。

## 修掉的 bug：一个补丁目标丢失，拖垮全部补丁

2.0.0 装上后**完全没有效果**，日志只有一行：

```
[Error :Customized Storage 2] harmony failed: HarmonyException: Patching exception in method null
  ---> ArgumentException: Undefined target method for patch method
       static void CustomizedStorage2.Patches.BaseBioReactorGetContainerPatch::Postfix(BaseBioReactor)
```

`BaseBioReactorGetContainerPatch` 的目标是 `BaseBioReactor` 的**私有属性 getter**，用的是三参数特性
`[HarmonyPatch(typeof(BaseBioReactor), "container", MethodType.Getter)]`。ILSpy 8.2 解不出这个重载，
反编译成 `[HarmonyPatch(/*Could not decode attribute arguments.*/)]` —— 一个没有目标的补丁。
`Harmony.CreateAndPatchAll` 遇到它就抛异常，而它是**第一个**被处理的类，于是后面十个补丁一个都没打上。

两处修复：

1. 用 `dnfile` 读 `CustomAttribute` 的 blob 还原出 `("container", MethodType.Getter)`，补回特性。
2. 打补丁改成**逐个类 `CreateClassProcessor(type).Patch()` 并各自 try/catch**——以后再有一个目标失效，
   只丢它自己，其余照常。启动日志会打印 `applied N patch classes`。

## 已知限制（上游遗留，本版未改）

`uGUI_ItemsContainer.OnResize` 里 CustomizedStorage2 用一张**硬编码位置表**修 UI 布局：

```csharp
switch (height) { case 9: y = -39f; case 10: y = -75f; default: y = -4f; }
x = (width == 8) ? ±292f : ±284f;
```

只覆盖 9 / 10 行 × 8 / 其他列这几种组合，其他尺寸落到 `default`。对**背包**而言这段其实被滚动界面
接管了（滚动把容器挂到 ScrollRect 下并重设位置），所以一起用时不会出问题；**关掉滚动界面**后
用非常规尺寸，面板可能落在偏移的位置。要彻底修得把这张表换成按真实行列计算的逻辑——那是一次
布局重写，不在"最小化改动"的范围内。

## 与上游的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **数量** | 两个 DLL、两个文件夹、两个 Mods 菜单 | 一个 |
| **AdvancedInventory 的入口** | 独立 `BaseUnityPlugin` + 独立 cfg（`MaxRows`） | 并入 CustomizedStorage2，`MaxRows` 进同一个 cfg |
| **Awake 保护** | 两个都是裸调用 | 每步 `try/catch` + 日志 |
| **publicized 访问** | `Inventory._container`、`BaseBioReactor._container` 直接访问 | `Inventory.container`（公开属性）/ `StorageAccess` FieldRef |
| **中文** | 无（CustomizedStorage2 只有英/俄硬编码） | 28 条选项汉化（外置语言文件 + 前缀替换） |
| **死代码** | `YeetKnife` / `YeetKnifePrefab` 从未注册 | 删除 |
| **可选性** | 可以只装一个 | 用 `启用滚动界面` 开关替代"只装尺寸" |

## 目录

- `src/CustomizedStorage2/`：`CustomizedStorage2/`（尺寸）+ `AdvancedInventory/`（滚动）+ `OptionsLocalization.cs` + `StorageAccess.cs` + csproj
- `assets/advancedinventory`：滚动界面资源包（上游原样）
- `work/`：`package.py`；`original/` 是两个上游原包与备份（不入库）
