# Show Locked Items（显示未解锁物品）

在合成、建造与 PDA 蓝图菜单里**显示尚未解锁物品的解锁条件**：把游戏标记为“隐藏”的节点变成“未知”显示出来，
提示需要通过扫描/分析什么物品解锁、或是复合科技的前置依赖，以及碎片扫描进度；未解锁的合成节点会调暗以便区分。

> 来源：反编译自 Nexus 成品 DLL **v2.0.1**（`ShowUnlockRequirements.dll`），按真实游戏程序集重新编译。
> 作者 **Ramune**（插件 GUID `com.ramune.ShowUnlockRequirements`，命名空间 `Ramune.ShowUnlockRequirements`）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于 Mods 配置页与语言 API）。
> 仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `ShowUnlockRequirements`（与上游一致，不要改 DLL 名）：

```
BepInEx/plugins/ShowUnlockRequirements/
├── ShowUnlockRequirements.dll
├── Localization/                 # 游戏内提示文本（ramune.sur.*）
│   ├── Chinese (Simplified).json
│   └── English.json
├── language/                     # Mods 选项标签 / tooltip 翻译
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：BepInEx 5.4.23.x（x64）、Nautilus 1.0.0.x。无 Assets、无额外运行库、无 `Configurations/*.json`。

## 玩法与参数

- 打开合成菜单（制造机、工作台、载具建造机等）、建造菜单（栖息地建造器）或 PDA 蓝图标签页时，
  原本因 `TechUnlockState.Hidden` 而被隐藏的配方会以“未知（Locked）”状态出现，可以预览配方与提示。
- 锁定提示会列出解锁条件：
  - 分析/拾取解锁：`解锁条件：<物品>`（上游文本 `Unlocks with: <物品>`）
  - 复合科技：列出全部前置科技，例如 `解锁条件：<A>, <B>`
  - 扫描碎片：`解锁条件：<物品>（已扫描/总数）`
- 未解锁的合成节点会叠加灰色（默认 40%），已解锁节点保持白色，菜单刷新时按当前解锁状态重新着色。
- 可在选项里跳过 23 个剧情/开发者/未发行物品（`Centrifuge`、`Starship*`、各类纪念船体板、`Terraformer`、
  `PowerGlide`、`LithiumIonBattery`、`Transfuser`），它们不会被强制显示为未知。

### 选项（Mods 页：显示未解锁物品）

配置由 Nautilus 属性生成，保存在 `BepInEx/config/ShowUnlockRequirements/config.json`
（字段名与上游完全一致，旧配置可直接复用）。选项标签 / tooltip 已提供简体中文（`language/Chinese (Simplified).json`）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 范围 / 说明 |
|---|---|---|---|
| `ShowUnlockRequirements` / `显示未解锁物品` | `[Menu]` 标题 | — | Mods 列表里的菜单标题 |
| `<color=#ffc600>Configuration:</color> …` / `配置：…` | `DividerConfiguration` | `false` | 纯视觉分隔用的 Toggle（上游原样保留） |
| ` • Mark <color=#ffc600>hidden</color> nodes as <color=#ffc600>unknown</color>` / ` • 将隐藏节点标记为未知` | `ShowAllUnknownNodes` | `true` | 核心开关：把隐藏节点显示为未知；需重启游戏生效。tooltip：`While this is enabled, every item in the game that is marked 'hidden' becomes 'unknown'. …` |
| ` • Darken <color=#ffc600>unknown</color> craft nodes (%)` / ` • 调暗未知合成节点 (%)` | `DarkenNodePercent` | `40` | 滑块 `0`–`100`，步长 `5`，格式 `{0:F0}%`；`100` 全黑、`0` 不着色 |
| `<color=#ffc600>Vanilla tooltip:</color> …` / `原版提示：…` | `DividerVanilla` | `false` | 纯视觉分隔 Toggle |
| ` • Hide "<color=#ffc600>Ingredients unknown</color>" text` / ` • 隐藏“配料未知”文本` | `RemoveIngredientsUnknown` | `false` | 替换锁定提示时不再拼接原版 `LockedRecipeHint`，只显示解锁条件 |
| `<color=#ffc600>Modded tooltip:</color> …` / `模组提示：…` | `DividerAffects` | `false` | 纯视觉分隔 Toggle |
| ` • Show in <color=#ffc600>crafting</color> menus` / ` • 在合成菜单中显示` | `AffectCraftingUI` | `true` | 作用于制造机、工作台、载具建造机等（`TooltipFactory.CraftRecipe`） |
| ` • Show in <color=#ffc600>building</color> menus` / ` • 在建造菜单中显示` | `AffectBuildingUI` | `true` | 作用于栖息地建造器（`TooltipFactory.BuilderItem`） |
| ` • Show in <color=#ffc600>PDA</color> menus` / ` • 在 PDA 菜单中显示` | `AffectPDAUI` | `true` | 作用于 PDA 蓝图标签页（`TooltipFactory.Blueprint`） |
| `<color=#ffc600>Miscellaneous:</color> …` / `杂项：…` | `DividerMisc` | `false` | 纯视觉分隔 Toggle |
| ` • Enable this mod` / ` • 启用本模组` | `EnableThisMod` | `true` | 关闭后下次启动不加载任何补丁（不卸载插件）；改完需重启游戏生效 |

配置文件示例：

```json
{
  "DividerConfiguration": false,
  "ShowAllUnknownNodes": true,
  "DarkenNodePercent": 40,
  "DividerVanilla": false,
  "RemoveIngredientsUnknown": false,
  "DividerAffects": false,
  "AffectCraftingUI": true,
  "AffectBuildingUI": true,
  "AffectPDAUI": true,
  "DividerMisc": false,
  "EnableThisMod": true
}
```

## 与上游 2.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **内嵌 RamuneLib 框架** | DLL 里打包了整份 RamuneLib（约 60 个类型）：反盗版检查 `Piracy`（递归扫描安装目录、SHA-256 校验 `steam_api64.dll`、检查 22 个可疑文件名，并注册 14 个 `Piracy.Patches` 全局补丁，命中后刷 HUD 警告并整蛊玩家）、`Initializer` 更新检查/Loader、`CompatUtils` 协程以及大量本模组未使用的扩展/工具类 | 整个移除；只保留本模组实际用到的逻辑（解锁状态补丁 + tooltip 补丁 + 节点着色补丁 + 配置 + 选项汉化）。不再扫描磁盘/哈希校验、不再注册任何反盗版全局补丁、不再启动 Chainloader 轮询协程 |
| **版本检测** | `Initializer.Initialize()` 启动时 `ModMessageSystem.SendGlobal("FindMyUpdates", "https://raw.githubusercontent.com/RamuneNeptune/SubnauticaMods/.../ShowUnlockRequirements/Version.json")` 请求在线版本 | 移除，不读版本 JSON、不发跨模组消息、不产生网络/IO；`Initialize` 中 `version`/`name`/`abbreviation` 拼接等同时删除 |
| **刷屏/框架日志** | 每次启动 `Loading harmony patches for '...'` + `Loaded harmony patches for '...'`；Piracy 命中时大量 Warning 与 HUD 消息；RamuneLib 各工具内部日志 | 全部移除。仅保留必要日志：加载成功一行 `ShowUnlockRequirements loaded`；配置停用一行 Warning；单个补丁类应用失败一行 Warning；读取选项语言文件一行 Info（失败一行 Warning） |
| **补丁异常隔离** | `harmony.PatchAll()` 无保护，首个失败会让后续补丁全部不应用 | 注册配置在前，随后按类逐个 `harmony.CreateClassProcessor(type).Patch()` 并各自 try/catch，单个补丁失败不影响其余补丁 |
| **静态初始化时机（真 bug）** | `TooltipFactoryPatch.UnlockTechTypes` / `CompoundTechTypes` 在静态字段初始化时直接读 `KnownTech.analysisTech` / `compoundTech`；`KnownTechPatch.ScannerUnlockEntries` 直接调用 `PDAScanner.GetAllEntriesData()`。这些游戏数据（`PDAScanner.mapping`、`KnownTech.analysisTech`）在 `Player.Awake → PDAData.Initialize` 才创建；若在之前触发会 NRE，且 .NET 永久缓存 `TypeInitializationException`，整类补丁失效 | 三个字典都改为**延迟构建**：底层数据为 null 时返回空表且不缓存失败结果，下次查询重试；`ScannerUnlockEntries` 捕获 `NullReferenceException` 后重试。正常时序下内容与上游完全一致 |
| **publicized 访问** | 上游用 publicized 程序集直接访问 private/protected 成员：`KnownTech.analysisTech`/`compoundTech`、`TooltipFactory.WriteTitle`/`WriteDescription`、`uGUI_CraftingMenu.Node`（private 嵌套类）、`uGUI_ItemIcon.foreground`/`background`（protected） | 真实程序集编译：统一走缓存的 `AccessTools.Field` / `AccessTools.Method` 与 `GetNestedType("Node", NonPublic)`；`TooltipFactoryPatch` 与 `uGUI_CraftingMenuPatch` 加 `[HarmonyPrepare]`，目标成员缺失时跳过该补丁类而不是抛异常 |
| **Prefix 异常安全** | 三个 tooltip Prefix 做逻辑后直接 return，内部异常会跳过原版 tooltip | 逻辑包 try/catch，异常时返回 `true` 让原版 tooltip 接手（不输出提示也不卡菜单） |
| **性能** | `KnownTechPatch.IgnoredTechTypes` 是 `List<TechType>`，每次 `GetTechUnlockState` 查询做最多 23 次线性 `Contains`；`uGUI_CraftingMenuPatch` 每次通知刷新对每个节点无条件写 `Graphic.color`（触发 UI 网格重建） | `IgnoredTechTypes` 改 `HashSet<TechType>`（O(1)），元素按当前 `TechType` 枚举名恢复（原为 `(TechType)1550` 等魔数，数值一一对应）；节点着色仅在颜色变化时赋值 |
| **`logger` 空引用** | `public static ManualLogSource logger => ((BaseUnityPlugin)Instance).Logger;`，`Instance` 从未赋值，访问即 NRE | `Awake` 里赋值 `Instance = this`，`logger` 判空（虽然新代码已不依赖它） |
| **反编译归一化** | `BepInDependency` 参数丢失、`PDAScanner.GetPartialEntryByKey(ref)` 旧 out 写法、`TechTypeExtensions.Get((ILanguage)Language.main, tt)` 转型、`SystemExtensions.GetOrAddNew`、函数指针 `delegate*`（unsafe 产物） | 恢复为 `[BepInDependency("com.snmodding.nautilus", HardDependency)]`、`out var entry`、`Language.main.Get(tt)`、常规 `Dictionary.TryGetValue` 与 LINQ lambda；类型清单对比业务类型一一对应 |
| **中文本地化** | 上游只有 `Localization/English.json`（3 条 `ramune.sur.*` 提示）；选项菜单/标签/tooltip 全英文 | ① `Localization/Chinese (Simplified).json` 补齐同 key 中文（`解锁条件：…`），原有 `English.json` 原样保留；② 新增 `language/English.json`（仅键表，**不注册**进 Nautilus English 行）与 `language/Chinese (Simplified).json`（18 条，菜单标题 + 11 个标签 + 6 个 tooltip）；`Localization` 懒加载当前语言文件，通过 `AddHeading`/`AddToggleOption`/`AddSliderOption` 前缀替换标签、`uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`；只替换语言文件里有的字符串，不影响其他模组 |

**没动的**（与上游一致）：

- `KnownTechPatch.GetTechUnlockState` 判定逻辑：`ShowAllUnknownNodes` 关闭、命中 `IgnoredTechTypes`、或 `Available && CrafterLogic.IsCraftRecipeUnlocked` 时不动；否则强制 `Locked` 并在 `total < 1` 时用 `TryGetScannerProgress` 回填扫描进度。
- 颜色公式 `1f - DarkenNodePercent / 100f`、只处理 `TreeAction.Craft` 节点、前景/背景颜色同时着色。
- tooltip 文本拼接顺序：`RemoveIngredientsUnknown` 关闭时 `LockedRecipeHint + "\n" + unlockText`，开启时仅 `unlockText`；颜色常量 `<color=#07fafa>`、`</color>, <color=#07fafa>`。
- 配置字段名、类型、默认值、范围/步长、标签与 tooltip 英文原文、`[Menu("ShowUnlockRequirements")]`、`Config` 类名（旧 cfg 兼容）。
- 插件 GUID `com.ramune.ShowUnlockRequirements`、版本 `2.0.1`、`BepInProcess("Subnautica.exe")`、程序集名 `ShowUnlockRequirements`。
- 分隔行仍是可点击的 Toggle（上游原样，纯视觉元素）；无 Assets / bundle。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于配置/Mods 选项页与语言 API）
- 游戏内运行库：`Newtonsoft.Json`（由游戏/BepInEx 提供，不随包分发）

## 未保留的上游内嵌库类型

新旧 DLL 类型对比（`ilspycmd -l c`）：业务类型
`Ramune.ShowUnlockRequirements.ShowUnlockRequirements`、`Config`、`Ramune.ShowUnlockRequirements.Patches.KnownTechPatch`、
`TooltipFactoryPatch`、`uGUI_CraftingMenuPatch` 一一对应；
新增的只有原生本地化辅助类（`Localization` 与 4 个 `*_Localize` 选项汉化补丁类）及编译器生成的 LINQ 闭包类
`TooltipFactoryPatch.<>c`。移除的是上游打包但本模组未使用的 `RamuneLib.*` 类型（约 60 个，含
`RamuneLib.Piracy.*` 反盗版补丁、`RamuneLib.Initializer`、`RamuneLib.Utils.CompatUtils`、各 `Extensions`/`Utils` 工具类）。

## 目录

- `src/ShowUnlockRequirements/`：源码、csproj、`Localization/`（游戏内 3 条提示）、`language/`（Mods 选项翻译）
  - `ShowUnlockRequirements.cs`：插件入口（配置开关、逐类应用 Harmony 补丁、注册语言文件夹）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义
  - `Patches/KnownTechPatch.cs`：`KnownTech.GetTechUnlockState` 后缀，隐藏→未知 + 忽略列表
  - `Patches/TooltipFactoryPatch.cs`：`CraftRecipe` / `BuilderItem` / `Blueprint` 前缀，写入解锁条件提示
  - `Patches/uGUI_CraftingMenuPatch.cs`：`UpdateNotification` 后缀，按解锁状态调暗节点
  - `Localization.cs` + `Patches/OptionsLocalization.cs`：Mods 选项标签与 tooltip 汉化
  - `Localization/English.json`、`Localization/Chinese (Simplified).json`：游戏内解锁提示文本
  - `language/English.json`、`language/Chinese (Simplified).json`：选项界面翻译
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（反编译参考，不入库）、`gamecls/`（游戏类参考，不入库）

## 打包产物

`release/显示未解锁物品_Nautilus_v2.0.1.zip`（12.6 KB），解压后为 `ShowUnlockRequirements/`
（DLL + `Localization/` + `language/` + `LICENSE.txt`，共 6 个文件）。
