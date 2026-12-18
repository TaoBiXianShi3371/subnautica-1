# Persistent Commands（持久化命令）

《深海迷航》模组：把开发者控制台里的作弊开关（`nocost`、`fastgrow`、`fastbuild` 等）变成可持久保存的 Mods 选项，进入存档 / 重新读档时自动重新生效，不用每次开局重新输入。

- 中文名：持久化命令
- 英文名：Persistent Commands
- 版本：2.0.0.1（沿用上游版本号）
- 作者：MrPurple6411（Nexus 模组 1137）
- 程序集：`PersistentCommands.dll`
- 插件 GUID：`PersistentCommands`
- 依赖：**BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus`，要求 ≥ `1.0.0.47`，硬依赖）
- 不兼容：`com.ahk1221.smlhelper`（`[BepInIncompatibility("com.ahk1221.smlhelper")]`）
- 仅加载于 `Subnautica.exe`
- 来源：反编译自 Nexus 成品 `Persistent Commands-1137-2-0-0-1-1763046304.zip` 内的
  `plugins/PersistentCommands/PersistentCommands.dll`（版本 2.0.0.1，已是 BepInEx + Nautilus 版），
  按真实游戏程序集重新编译。

## 安装

把压缩包里的 `PersistentCommands/` 目录解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── PersistentCommands/
    ├── PersistentCommands.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

前置：**BepInEx 5.4.23+** 与 **Nautilus**。插件目录内没有任何配置文件；
配置由 Nautilus `ConfigFile` 保存在 `BepInEx/config/PersistentCommands/config.json`。

## 玩法与参数

模组把 11 个游戏内建作弊做成 `选项 → 模组 → 持久化命令` 里的开关（默认全部关闭），
并在每次进入游戏 / 读档 / 提交控制台命令后自动把已勾选的作弊重新激活。

### 持久化机制（何时生效）

| 时机 | 补丁目标 | 行为 |
|---|---|---|
| 在 Mods 选项页切换开关 | Nautilus `[OnChange("ToggleCheat")]` | 若在游戏中（`Player.main != null`）：游戏模式作弊立即 `ActivateCheat` / `DeactivateCheat`；快速作弊立即把 `NoCostConsoleCommand` 对应字段置 `true` / `false`。若在主菜单：只写入配置，进入游戏后生效。Nautilus 在值变化时自动保存 `config.json`。 |
| 进入 / 重新读取存档 | `Player.Awake` 后缀 | 对所有已勾选的游戏模式作弊调用 `GameModeUtils.ActivateCheat(...)`（重复调用无副作用）。 |
| `NoCostConsoleCommand` 初始化 | `NoCostConsoleCommand.Awake` 后缀 | 对所有已勾选的快速作弊把对应字段置 `true`（场景重建 / 读档后重新生效）。 |
| 每次提交控制台命令 | `DevConsole.Submit` 后缀 | 对已勾选且当前未激活的游戏模式作弊重新 `ActivateCheat`；对已勾选的快速作弊重新置 `true`。这样即便用控制台命令把对应作弊关掉，也会被立即恢复；想真正关掉请在 Mods 选项里取消勾选。 |
| 使用控制台 / 作弊时的成就限制 | `DevConsole.HasUsedConsole` 后缀固定返回 `false`；`GameModeUtils.AllowsAchievements` 后缀固定返回 `true` | 使用控制台或作弊不会关闭成就系统（原版使用控制台 / 作弊后 `AllowsAchievements()` 返回 `false`）。 |

要点：

- **配置持久化**：勾选状态保存在 `BepInEx/config/PersistentCommands/config.json`，重启游戏 / 读档后自动套用；
  这是模组唯一保存的内容（不是把控制台输入历史存档）。
- **开关含义**（全部为布尔，默认 `false`）：
  - 游戏模式作弊：对应 `GameModeOption` 标记位，经 `GameModeUtils.ActivateCheat` / `DeactivateCheat` 切换。
  - 快速作弊：对应 `NoCostConsoleCommand` 的 `fast*Cheat` 属性（真实程序集中 setter 为 private，本版用 `AccessTools.PropertySetter` 缓存委托写入）。
- **解锁条件**：不适用（不新增 TechType、配方、蓝图或物品）。
- **性能**：没有每帧钩子；只在选项变化、场景初始化、存档 `Player.Awake` 和控制台提交时执行几次布尔判断 / 静态调用。

### 重置成就按钮

- 选项页顶部有 `重置成就`（`Reset Achievements`）按钮，调用平台服务 `ResetAchievements()` 清空当前账号成就。
- 两步确认：第一次点击提示「再按一次以重置成就。」，第二次点击才真正重置并提示「成就已重置。」；
  重置后确认状态清除，下一次重置需要重新按两次（上游重置后会连打两条提示且保持确认状态，见下方修复）。

## 选项 / 配置项（Mods 选项页与 cfg 文件）

选项页标题：`持久化命令`（`[Menu("Persistent Commands")]`）。
配置文件 `BepInEx/config/PersistentCommands/config.json`（Nautilus `ConfigFile`，JSON 键 = 字段名）。

| Mods 选项标签（中文） | 英文原文 / JSON 键 | 选项 Id | 对应游戏作弊 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|---|---|
| 免费制作 | `Free Crafting` / `NoCost` | `NoCost` | `GameModeOption.NoCost` (4) | 开关 | `false` | 制作 / 建造不消耗材料 |
| 无需蓝图 | `Blueprints not required` / `NoBlueprints` | `NoBlueprints` | `GameModeOption.NoBlueprints` (8) | 开关 | `false` | 无需蓝图即可制作 |
| 不消耗能量 | `No Energy Cost` / `NoEnergy` | `NoEnergy` | `GameModeOption.NoEnergy` (16) | 开关 | `false` | 工具 / 载具不耗电 |
| 无水压伤害 | `No Crush Damage` / `NoPressure` | `NoPressure` | `GameModeOption.NoPressure` (32) | 开关 | `false` | 无压碎伤害（载具不受深度压碎） |
| 无需氧气 | `Oxygen Not Required` / `NoOxygen` | `NoOxygen` | `GameModeOption.NoOxygen` (64) | 开关 | `false` | 不消耗氧气 |
| 禁用生物攻击 | `Creature Aggression` / `NoAggression` | `NoAggression` | `GameModeOption.NoAggression` (128) | 开关 | `false` | 开启后生物不攻击玩家（`NoAggression` 作弊激活） |
| 无辐射 | `No Radiation` / `NoRadiation` | `NoRadiation` | `GameModeOption.NoRadiation` (512) | 开关 | `false` | 不受辐射伤害 |
| 快速建造 | `Fast Build` / `FastBuild` | `FastBuild` | `NoCostConsoleCommand.fastBuildCheat` | 开关 | `false` | 对应控制台 `fastbuild` |
| 快速生长 | `Fast Grow` / `FastGrow` | `FastGrow` | `NoCostConsoleCommand.fastGrowCheat` | 开关 | `false` | 对应控制台 `fastgrow`（植物快速生长） |
| 快速孵化 | `Fast Hatching` / `FastHatching` | `FastHatch` | `NoCostConsoleCommand.fastHatchCheat` | 开关 | `false` | 对应控制台 `fasthatch`（蛋快速孵化） |
| 快速扫描 | `Fast Scanning` / `FastScan` | `FastScan` | `NoCostConsoleCommand.fastScanCheat` | 开关 | `false` | 对应控制台 `fastscan` |

- 全部为 Nautilus `[Toggle(Id = ..., Label = ...)]` 布尔开关，没有滑块 / 数值范围；合法值仅 `true` / `false`。
- 另有按钮 `重置成就`（`Reset Achievements`，`Order = 0`），不是持久化配置项。
- 中文标签、按钮与提示由外置语言包 `language/Chinese (Simplified).json` 提供；`English.json` 只作键表，
  不会注册进 Nautilus 的 English 行，不影响英文与其他语言回退（非中文语言直接显示英文原文）。

## 修掉的 bug / 清理

| # | 问题 | 根因 | 修法 |
|---|---|---|---|
| 1 | 用真实游戏程序集无法编译：无法给 `NoCostConsoleCommand` 的 `fastBuildCheat` / `fastGrowCheat` / `fastHatchCheat` / `fastScanCheat` 赋值 | 上游用 publicized 的 `Assembly-CSharp` 编译，这 4 个属性在真实游戏里是 `public ... { get; private set; }`（setter 私有） | 新增辅助类 `FastCheatAccess`：启动后首次使用时用 `AccessTools.PropertySetter` 解析 4 个 setter 并缓存为 `Action<NoCostConsoleCommand, bool>` 委托；找不到只警告一次并跳过，不影响其它功能 |
| 2 | 「重置成就」按钮第二次点击后同时弹出两条提示，且之后下一次点击无需确认就直接重置 | 上游 `ResetAchievements` 在 `if (confirmed)` 分支重置完成后没有 `return`，继续执行 `confirmed = true; AddMessage("Press again...")`，所以确认状态被重新置回已确认 | 重置完成后 `confirmed = false` 并 `return`；同时给 `PlatformUtils.main` 与 `GetServices()` 补判空（上游直接链式调用，平台服务缺失时会 NRE） |
| 3 | 补丁注册没有异常保护；且 `CreateAndPatchAll(typeof(Patches))` 只处理 `Patches` 类，新增的选项汉化补丁类不会被应用 | 上游直接 `Harmony.CreateAndPatchAll(typeof(Patches), "PersistentCommands")` 未包 try/catch | 改为逐类型扫描带 `[HarmonyPatch]` 的类并各自 `CreateClassProcessor(type).Patch()` + try/catch，单个补丁类失败只记录错误、其它补丁照常生效（同时覆盖 `Patches` 与 `OptionsLocalization` 各补丁类） |
| 4 | 日志刷屏 | 上游在 `DevConsole.Submit` 后缀里每次提交命令都会为每个已启用的快速作弊打一条 `LogDebug`（`Fast build/grow/hatch/scan is now enabled.`），`NoCostConsoleCommand.Awake` 后缀里又各打一条，共 8 处；多次提交控制台会持续刷日志 | 删除全部 8 处 `LogDebug`；只保留 1 行启动日志 `Persistent Commands loaded.`、1 行语言包加载日志，以及异常时的 Warning / Error。**上游没有版本检测逻辑**，本版也未引入任何版本检测 |
| 5 | 没有简体中文，Mods 选项与提示全英文 | 上游 `[Menu]` / `[Toggle]` / `[Button]` 与 `ErrorMessage.AddMessage` 全部硬编码英文，无语言包 | 新增 `Localization` 懒加载字典（读 DLL 旁 `language/<当前语言>.json`，英文 / 缺失回退原文）+ `language/English.json` + `language/Chinese (Simplified).json`；用 `AddHeading` / `AddToggleOption` / `AssignLabel` 前缀翻译选项页文字，`ErrorMessage` 两条提示走 `Localization.Translate`；C# 源码不含中文字符串 |
| 6 | Unity 对象判空不完整 | 上游 `NoCostConsoleCommand.Awake` 后缀直接使用 `__instance` 未判空 | 补 `(Object)__instance == (Object)null` 早退；其它行为不变 |

## 与上游的差异

| 类别 | 上游 2.0.0.1（成品 DLL） | 本版 |
|---|---|---|
| 框架 / 插件信息 | BepInEx + Nautilus；GUID `PersistentCommands`、名 `Persistent Commands`、版本 `2.0.0.1`；`[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]`、`[BepInIncompatibility("com.ahk1221.smlhelper")]`、`[BepInProcess("Subnautica.exe")]` | 相同（程序集名 `PersistentCommands.dll`） |
| 配置类与文件 | Nautilus `ConfigFile` 子类 `PersistentCommands.Configuration.SMLConfig`，`[Menu("Persistent Commands")]`，11 个 `[Toggle]` 字段 + `ResetAchievements` 按钮 | 相同类名、菜单名、字段名、Id、英文 Label、默认值与 Nautilus 配置路径 |
| 补丁目标 | `DevConsole.Submit` 后缀、`DevConsole.HasUsedConsole` 后缀、`GameModeUtils.AllowsAchievements` 后缀、`NoCostConsoleCommand.Awake` 后缀、`Player.Awake` 后缀 | 相同目标、后缀与优先级（`HasUsedConsole` / `AllowsAchievements` 仍为 `HarmonyPriority(0)`，固定返回 `false` / `true`） |
| 作弊激活逻辑 | `SubmitPostfix` / `Player.Awake` 按配置 `ActivateCheat`，快速作弊直接写属性 | 逻辑相同；快速作弊写入改走缓存委托 `FastCheatAccess`（真实程序集 setter 私有） |
| 选项变化回调 | `ToggleCheat`：在游戏中时才应用，按 `Id` 解析 `GameModeOption` 或匹配 `Fast*` 字段 | 相同判断与映射（Id 解析、主菜单早退、快速作弊字段赋值） |
| 重置成就 | 第二次点击重置后继续执行确认逻辑（连打两条提示、确认状态残留） | 重置后 `return` 并清确认状态；补平台服务判空 |
| Harmony 注册与日志 | `Harmony.CreateAndPatchAll(typeof(Patches))` 无保护；8 处 `LogDebug` 刷屏 | 逐补丁类 try/catch 注册；删除 8 处 `LogDebug`，仅保留启动 / 语言包加载 / 异常日志 |
| 本地化 | 全英文硬编码 | `language/English.json` + `language/Chinese (Simplified).json` + `AddHeading` / `AddToggleOption` / `AssignLabel` 前缀翻译 + 提示消息翻译 |

**没动的**：插件 GUID / 名称 / 版本号 `2.0.0.1`；程序集名 `PersistentCommands`；Nautilus 依赖版本与 SMLHelper 不兼容声明；
`SMLConfig` 的命名空间、类名、菜单标题英文原文、11 个字段名 / Id / 英文 Label / 默认 `false`；
`ResetAchievements` 的两步确认流程与 `PlatformUtils` 重置调用；`SubmitPostfix` 对已勾选游戏模式作弊的「未激活才激活」判断；
`HasUsedConsole` 固定 `false` 与 `AllowsAchievements` 固定 `true` 的行为；`Player.Awake` 时重复 `ActivateCheat` 的幂等调用；
`ToggleCheat` 在 `Player.main == null` 时直接返回以及 `Fast*` 赋值分支；不新增配置项、不改变配置文件名与字段结构。

## 目录

```
PersistentCommands/
├── README.md
├── src/PersistentCommands/
│   ├── PersistentCommands.csproj
│   ├── Main.cs                             插件入口、逐类注册 Harmony 补丁
│   ├── MyPluginInfo.cs
│   ├── Localization.cs                     懒加载语言包
│   ├── FastCheatAccess.cs                  快速作弊私有 setter 的缓存委托
│   ├── Configuration/SMLConfig.cs          Nautilus ConfigFile（Mods 选项）
│   ├── Patches/Patches.cs                  持久化作弊补丁 + 成就补丁
│   ├── Patches/OptionsLocalization.cs      选项页文字汉化前缀
│   ├── Properties/AssemblyInfo.cs
│   └── language/
│       ├── English.json
│       └── Chinese (Simplified).json
└── work/
    ├── original/                           上游原始 zip 解压（不入库）
    ├── decompiled/                         上游 DLL 反编译（不入库）
    ├── gamecls/                            相关游戏类反编译（不入库）
    ├── package.py                          打包脚本
    └── out/                                打包中间目录
```
