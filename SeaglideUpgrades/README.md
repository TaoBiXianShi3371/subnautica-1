# Seaglide Upgrades（水下推进器升级）

为《深海迷航》增加三款水下推进器升级型号 **MK1 / MK2 / MK3**：更快的游泳速度、独立的高光/发光贴图与可调颜色的头灯。在 **Ramune's Workbench** 的「Equipment → Seaglides」标签页制造。

> 来源：反编译自 Nexus 成品 `Seaglide Upgrades.zip` 中的 `SeaglideUpgrades.dll` **v5.0.2**（作者 Ramune，插件 GUID `com.ramune.SeaglideUpgrades`），按真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus`）重新编译。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）+ **Ramune's Workbench**（`com.ramune.RamunesWorkbench`，硬依赖）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

把压缩包里的 `SeaglideUpgrades/` 解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/SeaglideUpgrades/
├── SeaglideUpgrades.dll
├── Assets/
│   ├── SeaglideMK1.Illum.png      # 发光贴图
│   ├── SeaglideMK1.Sprite.png     # 物品图标
│   ├── SeaglideMK1.Texture.png    # 主贴图（17–20 MB）
│   ├── SeaglideMK2.Illum.png
│   ├── SeaglideMK2.Sprite.png
│   ├── SeaglideMK2.Texture.png
│   ├── SeaglideMK3.Illum.png
│   ├── SeaglideMK3.Sprite.png
│   └── SeaglideMK3.Texture.png
├── Recipes/
│   ├── SeaglideMK1.json
│   ├── SeaglideMK2.json
│   └── SeaglideMK3.json
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：BepInEx 5（x64）、Nautilus、**Ramune's Workbench**。缺少 `com.ramune.RamunesWorkbench` 时 BepInEx 不会加载本插件。

## 玩法与参数

### 解锁条件

- 三个蓝图（`SeaglideMK1`、`SeaglideMK2`、`SeaglideMK3`）都通过 Nautilus `SetUnlock(TechType.Seaglide, 1)` 挂到**原版水下推进器**的解锁条目上：**解锁原版水下推进器蓝图（扫描 Seaglide 碎片等）时三个蓝图同时解锁**。没有单独的碎片或扫描目标。
- **老存档补解锁**：游戏只在解锁原版 Seaglide 的瞬间查 `AnalysisTech` 表，先装原版推进器再装本模组的存档不会触发。本版在 `PDAScanner.Deserialize` 后缀里检查存档是否已完成 `SeaglideFragment` 扫描、或已知 `SeaglideBlueprint` / `Seaglide`，满足时静默补发三个蓝图（只记 Debug 日志）。

### 制作位置与配方

制造节点通过 Nautilus `ModMessageSystem.SendGlobal("RamunesWorkbench", ...)` 发给 **Ramune's Workbench**：
先加标签页（步骤 `Equipment`，图标为原版 Seaglide 图标，标签名随当前语言：英文 `Seaglides` / 中文 `水下推进器`），再把三个物品挂到该标签页下（步骤 `Equipment` → 标签页）。

配方 JSON 与上游一致（`craftAmount = 1`）：

| 产物 | 原料 |
|---|---|
| `SeaglideMK1` ×1 | `Seaglide` ×1、`TitaniumIngot` ×1、`WiringKit` ×1、`Silicone` ×2、`CrashPowder` ×2 |
| `SeaglideMK2` ×1 | `SeaglideMK1` ×1、`PlasteelIngot` ×1、`ComputerChip` ×1、`EnameledGlass` ×1、`Diamond` ×2 |
| `SeaglideMK3` ×1 | `SeaglideMK2` ×1、`PlasteelIngot` ×2、`AdvancedWiringKit` ×1、`Aerogel` ×2、`Diamond` ×2 |

### 物品

- 物品 ID / TechType：`SeaglideMK1`、`SeaglideMK2`、`SeaglideMK3`（Nautilus `CustomPrefab` 注册）。
- 装备类型：`EquipmentType.Hand`（手持工具，和原版 Seaglide 相同槽位）；背包占用 `2 × 3`。
- 外观：克隆原版 `TechType.Seaglide` prefab；`_MainTex` 与 `_Illum` 始终替换为对应 MK 的贴图；`specTexChoice = 1`（默认 `Modded`）时把 `_SpecTex` 也设为主贴图，`0`（`Vanilla`）保留原版高光贴图。
- 动画：`PlayerTool.animToolName` 后缀对三个 TechType 返回 `"seaglide"`，共享原版推进器动画与手持行为；`PlayerToolPatch` 同时把原版 Seaglide 与三个 MK 映射到速度应用回调。

### 速度数值

| 型号 | `seaglideForwardMaxSpeed` | `seaglideWaterAcceleration` | 默认配置倍率 | 实际默认前进速度 / 加速度 |
|---|---|---|---|---|
| 原版 Seaglide（仅有后续速度字段覆盖） | 25（`vanillaSpeed`） | 36.56（`vanillaAcceleration`） | 1.0（`vanillaMultiplier`） | 25 / 36.56 |
| `SeaglideMK1` | 42 | 42 | 1.0（`speedmk1`） | 42 / 42 |
| `SeaglideMK2` | 50 | 50 | 1.0（`speedmk2`） | 50 / 50 |
| `SeaglideMK3` | 58 | 58 | 1.0（`speedmk3`） | 58 / 58 |

- 实际写入 `PlayerController.seaglideForwardMaxSpeed = speed × 配置倍率 × 回调倍率`、`seaglideWaterAcceleration = accel × 配置倍率 × 回调倍率`。回调倍率默认为 1，其它模组可通过公开的 `SeaglidePatch.ModifySpeedMultiplier` 链式修改。
- 仅在 `Player.main != null`、`playerController != null`、`Player.main.IsUnderwaterForSwimming()` 为真时生效；随后强制刷新 `Player` 的电机模式，使新速度立刻写入当前控制器（上游用 publicized 直接调用私有的 `Player.SetMotorMode` / `UpdateMotorMode`，本版改为缓存的 `AccessTools.Method` 反射调用，失败时退回公开的 `PlayerController.SetMotorMode(Seaglide)`）。
- **不改**电量/耗电、电池容量、氧气、深度抗性；MK 与原版的耗电相同（均为原版 `Seaglide.UpdateEnergy` 行为）。

### 头灯

给每个 MK 克隆体加上 `SeaglideLightController`；`Start` 时收集 `toggleLights.lightsParent` 下全部 `Light`（含未激活）并启用，把控制器注册进 `SeaglideLightControllerManager`，再按 `techType` 套用对应 MK 的颜色/范围/强度/光锥配置：

- `Light.color = (R, G, B)` 配置颜色；
- `Light.range = 200f × range`（`defaultRange = 200`）；
- `Light.intensity = 0.9f × intensity`（`defaultIntensity = 0.9`）；
- `Light.spotAngle = 70f × conesize`（`defaultConeSize = 70`）。

三个 MK 的默认颜色：MK1 `(0.0, 0.6, 0.8)`（蓝青）、MK2 `(0.5, 0.8, 0.3)`（黄绿）、MK3 `(0.8, 0.4, 0.3)`（橙红）。颜色/范围/强度/光锥倍率即时作用于已实例化的该型号推进器。

## 选项（Mods 页：水下推进器升级）

配置由 Nautilus `ConfigFile` 属性自动生成，保存在 `BepInEx/config/SeaglideUpgrades/config.json`（字段名与上游完全一致，旧 JSON 可直接复用）。中文界面下选项页标题、标签、tooltip 与 `Vanilla/Modded` 选项文本均已汉化。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 范围 / 步进 | 说明 |
|---|---|---|---|---|
| `SeaglideUpgrades` / `水下推进器升级` | `[Menu]` 标题 | — | — | Mods 页中的菜单标题 |
| `Configuration:` / `配置：` | `DividerCfg` | `false` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • Specular Texture` / ` • 高光贴图` | `specTexChoice` | `1`（`Modded`） | `0`=Vanilla，`1`=Modded | 是否用 MK 主贴图覆盖 `_SpecTex`；在 prefab 构建时读取 |
| ` • MK1 Speed Multiplier` | `speedmk1` | `1.0` | `0.1` ~ `5.0`，步进 `0.1` | 格式 `{0:F1}x`；MK1 速度/加速度倍率，立即生效 |
| ` • MK2 Speed Multiplier` | `speedmk2` | `1.0` | `0.1` ~ `5.0`，步进 `0.1` | 格式 `{0:F1}x` |
| ` • MK3 Speed Multiplier` | `speedmk3` | `1.0` | `0.1` ~ `5.0`，步进 `0.1` | 格式 `{0:F1}x` |
| `Vanilla Seaglide:` / `原版水下推进器：` | `boolVanilla` | `true` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • Seaglide Speed` / ` • 水下推进器速度` | `vanillaSpeed` | `25` | `0.1` ~ `100`，步进 `0.01` | 格式 `{0:F2}`；仅影响原版 Seaglide |
| ` • Seaglide Acceleration` / ` • 水下推进器加速度` | `vanillaAcceleration` | `36.56` | `0.1` ~ `100`，步进 `0.01` | 格式 `{0:F2}`；仅影响原版 Seaglide |
| ` • Seaglide Speed Multiplier` / ` • 水下推进器速度倍率` | `vanillaMultiplier` | `1.0` | `0.1` ~ `5.0`，步进 `0.1` | 格式 `{0:F1}x`；仅影响原版 Seaglide |
| `Seaglide MK1:` / `水下推进器 MK1：` | `boolmk1` | `true` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • MK1 Light Red (R)` / ` • MK1 灯光红色 (R)` | `redmk1` | `0.0` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}`；灯光 RGB |
| ` • MK1 Light Green (G)` / ` • MK1 灯光绿色 (G)` | `greenmk1` | `0.6` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK1 Light Blue (B)` / ` • MK1 灯光蓝色 (B)` | `bluemk1` | `0.8` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK1 Light Range` / ` • MK1 灯光范围` | `rangemk1` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x`；乘 200 |
| ` • MK1 Light Intensity` / ` • MK1 灯光强度` | `intensitymk1` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x`；乘 0.9 |
| ` • MK1 Light Cone Size` / ` • MK1 灯光光锥大小` | `conesizemk1` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x`；乘 70° |
| `Seaglide MK2:` / `水下推进器 MK2：` | `boolmk2` | `true` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • MK2 Light Red (R)` | `redmk2` | `0.5` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK2 Light Green (G)` | `greenmk2` | `0.8` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK2 Light Blue (B)` | `bluemk2` | `0.3` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK2 Light Range` | `rangemk2` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| ` • MK2 Light Intensity` | `intensitymk2` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| ` • MK2 Light Cone Size` | `conesizemk2` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| `Seaglide MK3:` / `水下推进器 MK3：` | `boolmk3` | `true` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • MK3 Light Red (R)` | `redmk3` | `0.8` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK3 Light Green (G)` | `greenmk3` | `0.4` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK3 Light Blue (B)` | `bluemk3` | `0.3` | `0` ~ `1`，步进 `0.1` | 格式 `{0:F1}` |
| ` • MK3 Light Range` | `rangemk3` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| ` • MK3 Light Intensity` | `intensitymk3` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| ` • MK3 Light Cone Size` | `conesizemk3` | `1.0` | `0` ~ `5`，步进 `0.1` | 格式 `{0:F1}x` |
| `Miscellaneous:` / `杂项：` | `DividerMisc` | `false` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • Enable this mod` / ` • 启用本模组` | `EnableThisMod` | `true` | 开/关 | 关闭后下次启动不注册 prefab、不打 Harmony 补丁（需重启生效），不卸载插件 |

- 速度滑块 tooltip：`Changes are applied immediately.`（MK1/2/3 及原版倍率）/`Changes are applied immediately. This setting affects ONLY the vanilla Seaglide.`（原版速度、加速度）。
- 已存在的 `config.json` 不会覆盖为新的默认值；上游字段名未变，旧配置可直接复用。
- 这些分隔行/标题行（`DividerCfg`、`boolVanilla`、`boolmk1`、`boolmk2`、`boolmk3`、`DividerMisc`）在上游就是可点的 Toggle，状态会写进 JSON，但代码从不读取其值，本版原样保留。

## 与上游 5.0.2 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **反盗版检测（行为检测）** | 内嵌 `RamuneLib.Piracy`：启动时递归扫描安装目录 `steam_api64.dll` 并逐个 SHA-256 比对、检查 22 个盗版/破解文件名；命中后**直接禁用整个模组**并安装 14 个惩罚补丁（自动推 HUD 消息、强制伤害、刷 Crashfish、Rickroll 等） | 整个 `Piracy` 及其 12 个补丁类全部移除，不扫描目录、不读文件哈希、不执行任何反盗版行为 |
| **版本/更新检测** | 启动时 `ModMessageSystem.SendGlobal("FindMyUpdates", "https://raw.githubusercontent.com/RamuneNeptune/SubnauticaMods/refs/heads/main/SourceRevived/SeaglideUpgrades/Version.json")`，由外部订阅者做版本检查 | 移除该全局消息，不再发起版本检查 |
| **刷屏日志与无用协程** | `Initializer` 每次启动打 `Loading harmony patches ...` / `Loaded harmony patches ...`；Piracy 对每个可疑文件打 Warning 并推游戏内消息；`CompatUtils.Initialize()` 起协程通过反射等待 `Chainloader._loaded`，本模组从不注册其回调 | 移除 `Initializer`、`CompatUtils`、`LoggerUtils`、Piracy 的全部日志；仅保留成功加载 1 行 Info、配置禁用 1 行 Warning、补丁/资源错误时的 Error/Warning |
| **publicized 私有成员访问** | 上游用 publicized `Assembly-CSharp` 直接调用私有 `Player.SetMotorMode`、`Player.UpdateMotorMode` | 用缓存的 `AccessTools.Method` 反射调用（`Player.MotorMode.Dive` 后刷新模式），失败时退回公开的 `PlayerController.SetMotorMode(Seaglide)`，行为一致 |
| **静态 `Instance` / `logger`** | `Instance` 声明后从未赋值；`logger => ((BaseUnityPlugin)Instance).Logger` 在日志路径必 NRE | `Awake` 首行 `Instance = this`；`logger` 判空，所有日志走插件 `Logger` |
| **硬编码枚举数值** | `(EquipmentType)1`、`(TechType)751`、`(TextureFormat)25`、`(MotorMode)1`、`(int)ActiveSeaglideTechType == 751` | 改为 `EquipmentType.Hand`、`TechType.Seaglide`、`TextureFormat.BC7`、`Player.MotorMode.Dive`/`Seaglide`、`TechType.Seaglide`（数值相同） |
| **启动期大贴图解码（性能）** | `SeaglideMK1/2/3` 的静态初始化器在 `Awake` 时同步读取并解码 3 张 17–20 MB 主贴图 + 3 张 Illum 贴图（`Texture2D.LoadImage`），即使不制作也占内存、拖慢启动 | 改为 `ModifyPrefab` 内 `EnsureTextures()` 首次构建该 prefab 时才加载（懒加载，失败也只在首次构建时记一次）；小图标 Sprite 仍随 prefab 信息在注册时加载 |
| **OnDraw / Postfix 字典查找** | `ModdedSeaglideTechTypes.Keys.Contains(val)` + 索引器二次查找（LINQ） | `TryGetValue` / `ContainsKey` 一次字典查找，保持逻辑不变 |
| **老存档蓝图缺失** | 只挂 `AnalysisTech`，装有本模组前已解锁原版 Seaglide 的存档看不到 MK1–MK3 蓝图 | 新增 `PDAScanner.Deserialize` 后缀补发蓝图（条件：`SeaglideFragment` 已扫描完整，或已知 `SeaglideBlueprint` / `Seaglide`） |
| **空引用 / 注册顺序防护** | 配置回调直接 `ModdedSeaglideTechTypes[techType]`（注册失败会抛 `KeyNotFoundException`）；`SeaglideLightController.Start` 未判 `lightsParent` 为空；`Start` 中的 light 仅做裸判断；`SeaglideLightControllerManager.Apply` 对已销毁控制器仍会调用 | 配置回调改用 `TryGetValue`；`lightsParent`/`light`/`controller` 全部判空；`Apply` 跳过已销毁控制器；`Awake` 先注册语言与 prefab，再 `try/catch { harmony.PatchAll(); }`，单个补丁失败不会拖垮插件 |
| **本地化** | 仅 `Localization/English.json`（`ramune.su.*` 键），选项页全英文；`LanguageHandler.RegisterLocalizationFolder("Localization")` 会把 English.json 也注册进英文行 | 改为 `language/Chinese (Simplified).json` + `language/English.json`（仅作键表，**不注册进 Nautilus English 行**）；代码仅注册非英文语言文件；物品名/描述走 `SeaglideMK1`/`Tooltip_SeaglideMK1` 等键，选项标签/tooltip 通过 `AddHeading`/`AddToggleOption`/`AddSliderOption`/`AddChoiceOption` 前缀 + `AssignTooltip` 后缀汉化，菜单标题与 Workbench 标签页名也提供中文 |
| **内嵌 RamuneLib** | 打包了整份 RamuneLib（86 个类型含 Piracy、未使用的 Prefab/Scene/Vehicle/Renderer/Patching/Compat/Ping/Input/Logger 工具） | 只保留本模组实际使用的三项能力（`ImageUtils`、`JsonUtils`、`RamunesWorkbenchUtils` 精简实现）；其余未使用类型与 Piracy 全部移除 |
| **Nautilus 依赖声明** | 反编译丢失 `[BepInDependency]` 参数（实际元数据：`com.snmodding.nautilus` Hard + `com.ramune.RamunesWorkbench` Hard） | 恢复两个硬依赖声明 |

**没动的**：

- 速度/加速度数值（42/42、50/50、58/58、原版默认 25/36.56）、`SPEED: +15% / +25% / +40%` 的物品描述文案、耗电逻辑、设备槽位（Hand）、背包尺寸（2×3）。
- 所有配方、`craftAmount`、解锁条件与 Ramune's Workbench 的全局消息协议（`"RamunesWorkbench"` 7 参数载荷、`Tabs.Equipment = "Equipment"` 步骤路径）。
- 所有选项字段名、默认值、范围、步进、格式与 tooltip 原文；分隔行 Toggle 仍可点。
- 头灯默认参数（range 200 / intensity 0.9 / cone 70）与三个 MK 的默认颜色。
- 公开 API：`SeaglideUpgrades.Instance/harmony/config/logger/SetSeaglideSpeed`、`SeaglidePatch.ActiveSeaglideTechType/ModifySpeedMultiplier`、`PlayerToolPatch.ModdedSeaglideTechTypes`、`SeaglideLightControllerManager.seaglideLightControllers/ModifyLightsCallbacks`、`SeaglideMK1/2/3.Texture/Illum/ModifyPrefabCallbacks`（`Texture`/`Illum` 现在是首次构建时懒加载，外部仍可直接读写这两个公开静态字段）。

## 类型对比（旧 DLL vs 新 DLL）

- 业务类型一一对应：`Ramune.SeaglideUpgrades.SeaglideUpgrades`、`Config`、`Monos.SeaglideLightController`、`Monos.SeaglideLightControllerManager`（含嵌套 `SeaglideLightSettings`）、`Patches.SeaglidePatch`、`Patches.PlayerToolPatch`、`Prefabs.Deployables.SeaglideMK1/2/3` 均在。
- 新增：`Localization`、5 个选项本地化补丁类（`AddHeading_Localize` 等）、`PDAScannerDeserialize_LegacyUnlock`，以及 net472 的 `required` 成员 polyfill 特性（`RequiredMemberAttribute` 等 3 个）。
- 减少：`RamuneLib.Piracy.*`（12 个补丁 + `Piracy` 及闭包/协程状态机）、`RamuneLib.Initializer`、`RamuneLib.Utils.CompatUtils`/`CompatUtils`、`LoggerUtils`、`PatchingUtils`、`PrefabUtils`、`PingUtils`、`SceneUtils`、`VehicleUtils`、`ModMessageUtils`、`InputUtils`、`RamuneLib.Variables`、未使用的 `Extensions.*`，以及编译器生成的 `SeaglideMK{1,2,3}<>c__DisplayClass4_0`（闭包改为静态工厂方法后的正常差异）。`RamuneLib.Utils.ImageUtils`/`JsonUtils`/`RamunesWorkbenchUtils` 保留同名类型但只含实际用到的成员。

## 依赖

- BepInEx 5.4.23.x（x64）+ Harmony
- **Nautilus**（`com.snmodding.nautilus`，硬依赖；配置/选项、ModMessageSystem、LanguageHandler、Prefab 系统）
- **Ramune's Workbench**（`com.ramune.RamunesWorkbench`，硬依赖；提供接收 `RamunesWorkbench` 消息的制造台与标签页）
- 游戏内运行库：`Newtonsoft.Json`、`Unity.Addressables`、`UnityEngine.*`（均由游戏提供，不随包分发）

## 目录

- `src/SeaglideUpgrades/`：源码、csproj、`language/`、`Recipes/`
  - `SeaglideUpgrades.cs`：插件入口（注册语言、Workbench 标签页、三个 prefab、打补丁；速度应用与私有方法反射桥）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义与 `[OnChange]` 回调
  - `Localization.cs` + `Patches/OptionsLocalization.cs`：语言文件注册与选项页汉化
  - `Patches/SeaglidePatch.cs`、`PlayerToolPatch.cs`、`LegacyUnlockPatch.cs`
  - `Monos/SeaglideLightController.cs`、`SeaglideLightControllerManager.cs`
  - `Prefabs/Deployables/SeaglideMK1/2/3.cs`
  - `RamuneLib/Utils/`：精简的贴图加载、配方 JSON 加载与 Workbench 消息工具
  - `language/`：`Chinese (Simplified).json`、`English.json`（键表）
  - `Recipes/`：三个配方 JSON
- `work/`：`package.py`；`original/`（上游原始包，含 17–20 MB 大贴图，不入库）、`decompiled/`（反编译参考，不入库）
- 大贴图（`SeaglideMK*.Texture.png` 等 9 张 PNG）**不放进 `src/`**，由 `work/package.py` 从 `work/original/` 取用并打进发布包。

## 打包产物

`release/水下推进器升级_Nautilus_v5.0.2.zip`（约 51.7 MB），解压为 `SeaglideUpgrades/`：DLL + `Assets/`（9 张 PNG）+ `Recipes/`（3 个 JSON）+ `language/`（2 个 JSON）+ `LICENSE.txt`。

构建：`dotnet build -c Release` 0 错误 0 警告（net472，真实游戏程序集）。
