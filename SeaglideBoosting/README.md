# Seaglide Boosting（水下推进器加速）

按住加速键让**水下推进器（Seaglide）**提速，代价是额外耗电。不改原版 UI、不加新物品、无解锁条件——拿到原版水下推进器即可使用。

> 本目录是从上游 **1.0.1** 成品 DLL 反编译后，按真实游戏程序集重新编译的源码。依赖 **Nautilus**（硬依赖），
> 仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 使用方式

- 手持水下推进器、在水下、电量未耗尽、且未处于 `precursorOutOfWater` 状态时，**按住左 Shift**
  （手柄：按下右摇杆）加速；松开即恢复原速。
- 加速时推进器模型旋转速度、引擎音调/音量、前进/加速/后退/平移/垂直速度一并按倍率提升，
  耗电按独立倍率计算。
- 键位可在游戏 **选项 → 控制** 的 **Seaglide Boosting** 分类下改键（动作名 `Activate Boost (Hold)`，默认
  `<Keyboard>/leftShift`、`<Gamepad>/rightStickPress`；设了 `AvoidConflicts` 即强制占用默认键，与冲刺键重叠）。
- 加速是否生效只与「是否在水下 + 推进器是否在手 + 是否有电」有关，不需要额外蓝图/碎片/科技。

## 选项（Mods 页：水下推进器加速）

Nautilus 属性生成的选项页；配置保存在 `BepInEx/config/SeaglideBoosting/config.json`（Nautilus `ConfigFile`）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 范围 | 步进 | 说明 |
|---|---|---|---|---|---|
| `Boost Speed Multiplier (x)` / 加速速度倍率 (x) | `boostMultiplier` | `1.5` | `0.1` ~ `10.0` | `0.1` | 显示格式 `{0:F1}x`；同时乘到前进/加速度/后退/平移/垂直速度与动画速度。更改立即生效 |
| `Boost Energy Usage Multiplier (x)` / 加速耗能倍率 (x) | `energyMultiplier` | `3.5` | `0.1` ~ `10.0` | `0.1` | 显示格式 `{0:F1}x`；加速时每秒消耗 `0.3 × 倍率` 电量（原版推进器为每秒 `0.1`），默认约 `1.05/秒`。更改立即生效 |
| ` • Enable this mod` /  • 启用本模组 | `EnableThisMod` | `true` | 开/关 | — | 关闭后下次启动不打 Harmony 补丁（需重启游戏生效），不会卸载插件 |
| `Configuration:` 分隔行 | `DividerCfg` | `false` | 开/关 | — | 仅为视觉分隔（上游原样保留） |
| `Miscellaneous:` 分隔行 | `DividerMisc` | `false` | 开/关 | — | 仅为视觉分隔（上游原样保留） |

说明：

- 旧的配置 JSON 不会被新默认值覆盖（Nautilus 按字段名加载，字段名与上游完全一致）。
- 倍率 < 1 时引擎音调为 `0.87`，≥ 1 时为 `1.1`（上游原逻辑）；把速度倍率调到 1 以下会变成"减速"。
- 无制作配方、无自定义 TechType/物品 ID；使用的原版 `TechType.Seaglide`（枚举值 751）。

## 与上游 1.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **内嵌 RamuneLib 框架** | DLL 里打包了整份 RamuneLib（60 个类型：Piracy 反盗版补丁、版本更新检查 `ModMessageSystem.SendGlobal("FindMyUpdates", "https://raw.githubusercontent.com/.../Version.json")`、未使用的 Prefab/Scene/Vehicle/Workbench 工具类） | 移除整个内嵌框架，只保留本模组实际用到的功能；不再发送更新检查消息、不再扫描游戏目录探测"盗版"、不再注册 Piracy 对玩家/场景/资源的 14 处全局补丁 |
| **日志噪音** | `Initializer` 启动时打 `Loading harmony patches` / `Loaded harmony patches`；Piracy 发现可疑文件会刷 Warning 并在游戏内推 HUD 消息 | 仅在加载成功时打一行 `SeaglideBoosting 1.0.1 loaded`；配置禁用时打一行 Warning；补丁失败打 Error |
| **启动开销** | `Awake` 先跑 `Piracy.Exists()`（递归扫描安装目录、SHA-256 所有 `steam_api64.dll`、检查 22 个文件名）、`CompatUtils` 再起一个等 Chainloader 的协程 | 全部移除，启动只做配置读取 + `harmony.PatchAll()` |
| **加速状态卡死（真 bug）** | `Seaglide.Update` 后缀只有在「在水下 + 手持推进器 + 有电」时才检测按键；在这些条件中途失效时（松开加速键时浮出水面、电量耗尽、进入载具/卸下推进器、进入 `precursorOutOfWater` 区域）`isBoosting` / `wasBoosting` 与推进器速度、动画速度、引擎音量保持加速值，`UpdateEnergy` 前缀继续按加速耗电，直到重新满足条件并再按一次键才恢复 | 条件不满足且此前处于加速状态时立即复位 `isBoosting`/`wasBoosting` 并调用 `ApplyBoostChanges(false)` 恢复默认速度、动画和音量；`OnDraw` 时若残留加速状态也会复位（应对"加速中收起推进器"导致 `Update` 停跑的情况） |
| **数据访问方式** | 上游用 publicized 程序集直接读写 `Seaglide.activeState`、`Seaglide.timeSinceUse`、`PlayerTool.energyMixin` | 改用 Harmony `AccessTools.FieldRefAccess` 缓存委托（每帧零反射），字段缺失也不会把异常抛到游戏循环里 |
| **硬编码枚举值** | `(int)currentTechType == 751` | 改为 `TechType.Seaglide` 枚举名（值相同） |
| **空引用防护** | `OnDraw` 直接访问 `pickupable` / `Player.main` / `playerController`；`ApplyBoostChanges` 直接访问 `animator`、`engineRpmSFX`、`seaglideDefaults[0..2]` | 全部判空；`seaglideDefaults` 未采集（<3 项）时不改速度；`OnDraw` 不再无条件写 `underWaterController` 速度（避免在未进入推进器模式时改到游泳速度） |
| **补丁异常隔离** | `harmony.PatchAll()` 无 try/catch，任一补丁失败整个 `Awake` 抛异常 | 包进 `try/catch` 并记录 Error，失败时原版逻辑正常接管 |
| **`Instance`/`logger`** | `Instance` 声明后从未赋值，`logger` 属性访问必崩 | `Awake` 中赋值 `Instance = this`，`logger` 判空 |
| **`BepInDependency`** | 反编译丢失参数 | 恢复 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` |
| **汉化** | 选项菜单、标签、tooltip 全英文 | 新增 `language/Chinese (Simplified).json` 与 `English.json`；`Localization` 懒加载当前语言文件，Harmony 前缀在 `AddHeading`/`AddToggleOption`/`AddSliderOption` 替换标签，`AssignTooltip` 后缀改 `MenuTooltip.key`；`English.json` 不注册到 Nautilus 的 English 行 |

**没动的**：

- 加速的数值机制与手感：`boostMultiplier` 同时乘默认前进速度、加速度、后退速度（上游把平移/垂直速度也乘上 `seaglideDefaults[2]` 即后退速度默认值，本版保留此行为）、动画速度与引擎音效。
- 能量消耗公式：加速时每秒 `0.3 × energyMultiplier`，且加速时跳过原版 `UpdateEnergy`（与上游一致）；未加速时走原版 `0.1/秒`。
- 原版 `UpdateEnergy` 里的 PowerGlide 逻辑：只在 `currentTechType == TechType.Seaglide` 时跳过，PowerGlide（TechType 809）不受影响（上游即如此）。
- 选项的 5 个配置字段名、默认值、范围、步进、`[Menu]`/`[Toggle]`/`[Slider]` 标签文案（仅通过语言文件翻译显示），旧 JSON 配置可直接复用。
- 键位注册（`ramune.sb.boostseaglide`、默认左 Shift / 右摇杆按下、分类 "Seaglide Boosting"）。
- 分隔行仍是可点击的 Toggle（上游原样，属纯视觉元素，未改）。

## 未保留的上游内嵌库类型

反编译的新旧 DLL 类型对比：业务类型 `Ramune.SeaglideBoosting.SeaglideBoosting`、`Ramune.SeaglideBoosting.Config`、
`Ramune.SeaglideBoosting.Patches.SeaglidePatch` 一一对应；新增的只有本地化辅助类
（`Localization` 与 4 个 `*_Localize` 补丁类）。移除的是上游打包却未被本模组功能使用的 RamuneLib 框架类型
（`RamuneLib.*` 共 60 个，含 `RamuneLib.Piracy.*` 反盗版补丁、`RamuneLib.Initializer` 版本检查/日志、
各 `Extensions` 与 `Utils` 工具类）；若硬编码保留它们只会把版本检查、反盗版扫描和无引用工具代码继续带进成品。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于配置/选项、输入按钮注册与语言 API）
- 游戏内运行库：`Unity.InputSystem`、`FMODUnity`、`Newtonsoft.Json`（均由游戏/BepInEx 提供，不随包分发）

## 目录

- `src/SeaglideBoosting/`：源码、csproj、`language/`
  - `SeaglideBoosting.cs`：插件入口（注册输入按钮与配置，打补丁）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义
  - `Patches/SeaglidePatch.cs`：加速、耗电与速度/音效修改
  - `Patches/OptionsLocalization.cs` + `Localization.cs`：选项标签/tooltip 汉化
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（反编译参考，不入库）

## 打包产物

`release/水下推进器加速_Nautilus_v1.0.1.zip`，解压后为 `SeaglideBoosting/`（DLL + `language/` + `LICENSE.txt`）。
