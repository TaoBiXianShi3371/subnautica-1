# Moon Harvest Leviathan（月华利维坦）

在沙丘区（Dunes）外海加入一只会发光的利维坦级掠食者 **Moon Harvest Leviathan（月华利维坦）**：
体长约 40–48 米，可被扫描解锁 PDA 百科条目，会主动追击玩家、有人驾驶的海蛾号/海虾号与独眼巨人号，
可自然生成或通过控制台生成；提供 Nautilus Mods 选项页调整生命、伤害、侦测距离与载具攻击行为。

> 来源：反编译自上游 **1.1**（`BepInPlugin` 版本 `1.1.0`）成品 DLL `MoonHarvestLeviathan/MoonHarvestLeviathan.dll`（1.5 MB，内嵌图标与 PDA 图片），
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass）+ BepInEx 5.4.23 + Nautilus 1.0.0.56 + ECCLibrary 2.2.9 重新编译。
> 本版为主线行为不变的最小修复 + 日志清理 + 简体中文本地化（含 Mods 选项页中文）。

| 项 | 值 |
|---|---|
| 中文名 | 月华利维坦（模组 / 生物同名） |
| 英文名 | Moon Harvest Leviathan |
| 版本 | 1.1.0（保持上游版本号 1.1） |
| 作者 | 上游 DLL 未署名（程序集 Company 为 `MoonHarvestLeviathan`；上游未使用的 `PluginInfo.Guid` 曾写 `com.janda.moonharvestleviathan`） |
| 插件 GUID | `com.moder.moonharvestleviathan`（以 `BepInPlugin` 特性为准） |
| 程序集 / DLL | `MoonHarvestLeviathan.dll`（1.43 MB，内嵌 `MoonHarvestLeviathanPda.png` 与 `MoonHarvestLeviathanIcon.png`） |
| 依赖 | Nautilus `com.snmodding.nautilus` ≥ 1.0.0.50、ECCLibrary `com.lee23.ecclibrary` ≥ 2.2.3（均为硬依赖）；运行环境 BepInEx 5.4.23 |

## 安装

需要 BepInEx 5.4.23.x、**Nautilus**、**ECCLibrary**。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/MoonHarvestLeviathan/
├── MoonHarvestLeviathan.dll
├── Assets/
│   └── moonharvestleviathan              # 上游 5.02 MB 资源包，原样未改动
├── Localization/
│   ├── English.json                      # 英文键表（11 条，不注册进 Nautilus English 行）
│   └── Chinese (Simplified).json         # 简体中文（11 条）
└── LICENSE.txt
```

没有 `Configurations/*.json`。模组选项保存在 Nautilus 配置文件中：
`BepInEx/config/MoonHarvestLeviathan/MoonHarvestLeviathan/config.json`（`config` 文件名 + 子目录 `MoonHarvestLeviathan`，上游路径未改）。
配置文件在游戏内 **Mods → Moon Harvest Leviathan（月华利维坦）** 页面修改并即时写盘；但数值在插件 `Awake` 时读取一次，
**改完需重启游戏生效**。

## 玩法与参数

### 生物：Moon Harvest Leviathan

| 项 | 值 |
|---|---|
| ClassID / TechType / 控制台名 | `MoonHarvestLeviathan` |
| 扫描解锁 | 扫描 **12 秒** → 解锁 PDA 百科条目 `MoonHarvestLeviathan`（路径 `Lifeforms/Fauna/Leviathans`，配图用内嵌 1400×900 PDA 图片，弹窗图标 512×512）；开局不自动解锁，无制作配方/蓝图 |
| 行为类型 / 生态目标类型 | `BehaviourType.Leviathan` / `EcoTargetType.Leviathan` |
| 基础生命 | **7000** × 生命值倍率（默认 7000；上限 21000，下限 1750） |
| 咬击伤害 / 间隔 | **85** × 咬击伤害倍率（默认 85；上限 255，下限 21.25），`biteInterval = 1.2 s` |
| 咬击方式 | `MeleeAttack`（ECC `AddMeleeAttack`，`Mouth` 触发器为咬击点，自动挂 `OnTouch` 回调）；`canBiteVehicle = 攻击有人驾驶载具`，`canBiteCyclops = 攻击独眼巨人号` |
| 质量 / 生物反应堆发电 / 视野 FOV | 4000 / 4000 / −0.75 |
| 是否可感染 / 扫描室可扫描 | `CanBeInfected = false` / `ScannerRoomScannable = true` |
| 刷新单元 / 重生 | `LargeWorldEntity.CellLevel.Far` / `RespawnData(respawn=false, respawnOnlyIfKilledByCreature=false, respawnInterval=300)` |
| 游弋（SwimRandom） | 优先级 0.2，速度 9 m/s，范围 (90, 30, 90)，间隔 4 s，前游权重 1，球面运动 `true` |
| 拴绳（StayAtLeash） | 优先级 0.6，速度 9 m/s，距离 160 m，间隔 1 s，最短持续 4 s |
| 避障（AvoidTerrain） | 优先级 0.9，速度 9 m/s，避让距离 32，扫描距离 45，前向系数 0.65，迭代 12 |
| 移动（Locomotion） | 最大加速度 16，前向转向速度 0.28，上向转向速度 2.5，漂移系数 0.55，冻结水平旋转 `false`，可出水 `false`，可行走水面 `false` |
| 攻击最后目标（AttackLastTarget） | 优先级 0.85，速度 14 m/s，侵略阈值 0.55，最长攻击 12 s，暂停间隔 12 s，最短攻击 3 s，记忆目标 8 s，`resetAggressionOnTime = true` |
| 行为 LOD（远/中/近） | 80 / 300 / 900 |
| 体型分布 | 0.96 – 1.00 |
| 追击玩家（AggressiveWhenSeeTarget） | 目标 `EcoTargetType.Shark`（玩家），每秒 +1.8 侵略，最大距离 = 玩家侦测范围（默认 120 m，可调 40–180 m），搜索环 3，忽略同类 `true`，不要求感染，饥饿阈值 0，最小速度 0 |
| 攻击载具（AggressiveToPilotingVehicle） | 仅 `AttackVehicles = true` 时启用：范围 `min(玩家侦测范围, 120)`（默认 120 m），每秒 +1.5 侵略，检测间隔 1 s（海蛾号、海虾号及任意 `Vehicle`） |
| 攻击独眼巨人号（AttackCyclops） | 仅 `AttackCyclops = true` 时启用：优先级 0.95，速度 14 m/s，离拴绳点最远 180 m，每秒 +0.45 侵略，攻击间隔 4 s，侵略衰减 0.01/s，攻击阈值 0.75 |

**模型与碰撞体（运行时由资源包组装，未改动）**

- 资源包 `assets/scenes/prefabs/animmove_forward_clip_01.fbx` 含 5 个 `SkinnedMeshRenderer` 与 9 个必需骨骼
  （`head`、`jaw_top`、`neck`、`chest`、`hips`、`tail2`、`tail4`、`tail6`、`tail7`）；整体缩放 500，
  朝 +Z（头到尾的方向），长度校验 40–48 m，并以 `chest`/`hips` 中点作为玩法枢轴。
- 贴图：albedo / emission / metallic-smoothness / normal 共 4 张（同尺寸校验）。运行时把
  metallic-smoothness 的 R 作为金属度、A 作为光滑度，与 albedo 合成为 `MoonHarvestLeviathanSpecularSmoothness`，
  先用 `Standard` 着色器建 `MoonHarvestLeviathanMaterial`，随后 `ApplyMaterials` 转成 MarmosetUBER
  （`_SpecTex`、`_SpecColor` 白、`_SpecInt 1`、`_Shininess 4`、`_Fresnel 0.24`、关键字 `MARMO_SPECMAP`、`_ZWRITE_ON`）。
- 碰撞体：1 个沿 Z 轴的 `CapsuleCollider`（半径 3.9，高 `max(|chest.z − hips.z| + 7.8, 11)`，非触发器）；
  骨骼球体碰撞器：`head` 3.2 m、`neck` 3.5 m、`tail2` 3.0 m、`tail4` 2.2 m、`tail6` 1.3 m（均非触发器）；
  `jaw_top` 下偏移 (−0.56, −0.07, −1) 处挂 `Mouth` 触发器（半径 2.1 m，`isTrigger = true`）。
- 动画：根节点是禁用的 ECC 兼容 `Animator`（`CullCompletely`、无控制器）；实际模型根 `AnimatedModel`
  带独立 `Animator`（`AlwaysAnimate`，控制器 `assets/scenes/prefabs/animmove_forward_clip_01.controller`）
  与 `AnimatorSwimAnimation`：强制播放 `Base Layer.move_forward_clip_01`（`move_forward_clip_01` 片段），
  按刚体速度/14 把动画速度在 0.45–1.35 间插值；若片段不循环则手动按 normalizedTime 重播。
  ECC 的 `CreatureFlinch`、`DeadAnimationOnEnable` 禁用，渲染器 `updateWhenOffscreen = false`。

### 自然生成

- `EnableNaturalSpawn = true`（默认）时，通过 Nautilus `SetSpawns` 注册 **1 个固定协调生成点**：
  - 位置：`(-1450, -300, 650)`（沙丘区外侧深水），欧拉角 `(0, 210, 0)`，缩放默认 `(1, 1, 1)`；
  - 没有 LootDistribution / 群系随机刷新表；每次满足协调生成条件时在该点生成。
- `EnableNaturalSpawn = false` 时不注册生成点，生物仍可用控制台 `spawn MoonHarvestLeviathan` 生成。

### Mods 选项（cfg 键 / 范围 / 默认 / 中文名）

Nautilus Mods 页标题：`Moon Harvest Leviathan`（中文环境显示 **月华利维坦**）。

| cfg 键（= 英文标签） | 类型 / 范围 | 步长 / 格式 | 默认 | 中文标签 | 作用 |
|---|---|---|---|---|---|
| `Enable the natural Dunes spawn` | 开关 | — | `true` | 启用沙丘区自然生成 | 是否注册沙丘区 (-1450, -300, 650) 自然生成点 |
| `Health multiplier` | 滑条 0.25–3.00 | 0.25 / `{0:F2}x` | `1.00` | 生命值倍率 | 最大生命 = 7000 × 倍率 |
| `Bite damage multiplier` | 滑条 0.25–3.00 | 0.25 / `{0:F2}x` | `1.00` | 咬击伤害倍率 | 咬击伤害 = 85 × 倍率 |
| `Player detection range` | 滑条 40–180 | 10 / `{0:F0} m` | `120` | 玩家侦测范围 | 追玩家的最大距离（米）；载具追击范围取 `min(值, 120)` |
| `Attack piloted vehicles` | 开关 | — | `true` | 攻击有人驾驶的载具 | 是否追击/撕咬玩家驾驶的海蛾号/海虾号等载具 |
| `Attack the Cyclops` | 开关 | — | `true` | 攻击独眼巨人号 | 是否启用 `AttackCyclops` 并向独眼巨人号发起攻击 |

- 越界/NaN/Infinity 值在读取时被钳制（NaN/Infinity 回退到 1.00 / 1.00 / 120），并记录一条
  `One or more configuration values were outside their supported range and were clamped.` 警告。
- 选项在插件 `Awake` 时读取，修改后需重启游戏生效。

## 本次修复 / 清理（与上游的差异）

> 说明：本环境未安装该模组（`BepInEx/plugins` 无 `MoonHarvestLeviathan`，`LogOutput.log` 无相关记录），
> 无法按运行日志定位 bug。以下差异均为代码审查确认的问题/清理项；未实机运行验证。

| 类别 | 上游 | 本版 | 原因 |
|---|---|---|---|
| 版本检测 / 依赖版本日志 | `Plugin.GetDependencyVersion` 通过 `Chainloader.PluginInfos` 读取 Nautilus / ECCLibrary 版本并拼进启动 `LogInfo` | 删除 `GetDependencyVersion` 及 `BepInEx.Bootstrap` 引用；不再检测/打印依赖版本 | 版本信息只用于日志，无行为作用；移除版本检测与噪音 |
| 日志清理 | 启动 2 条 `LogInfo`、配置摘要 1 条 `LogInfo`、自然生成状态 2 条 `LogInfo`、语言注册 1 条 `LogInfo`、资源加载/校验/供模 3 条 `LogInfo`、`ModifyPrefab`/`ApplyMaterials` 2 条 `LogDebug` | 只保留启动 1 条 `LogInfo`（`Moon Harvest Leviathan loaded.`）与必要的 `LogWarning`/`LogError`/`LogFatal`（配置钳制、资源重载、模型创建失败、动画器错误、注册失败） | 去掉刷屏日志 |
| 英文语言行 | `LocalizationRegistrar` 把 `Localization/` 下所有 `*.json`（含 `English.json`）都注册到 Nautilus，含 English 行 | `English.json` 仅作为英文回退/校验表，不再注册进 Nautilus English 行；英文显示名、工具提示、百科标题与正文改由 `PrefabInfo.WithTechType(..., "English", ...)` 与 `ECC CreatureDataUtils.AddCreaturePDAEncyclopediaEntry(..., title, desc, ...)` 显式写入（文本与 `English.json` 完全一致） | 遵守仓库约定，避免 English 行覆盖翻译；中英文玩家显示与上游一致 |
| 简体中文本地化 | 仅 `Localization/English.json`（4 条） | 新增 `Localization/Chinese (Simplified).json`（11 条：4 条生物/百科 + 7 条选项/标题键）；两项语言文件键一致 | 中文显示 |
| Mods 选项汉化 | 选项标题与 label 直接显示英文属性文本 | 新增 `OptionsLocalization.cs` 3 个 Harmony 前缀（`uGUI_TabbedControlsPanel.AddHeading` / `AddToggleOption` / `AddSliderOption` 11 参重载），用 `Language.main.Get(label)` 翻译；未收录的字符串回退英文；`PatchAll` 包 `try/catch`，失败仅警告不影响生物注册 | 中文选项页，且不影响其他模组选项 |
| 无效/矛盾 GUID | `PluginInfo.Guid = "com.janda.moonharvestleviathan"` 未使用，与实际 `BepInPlugin("com.moder.moonharvestleviathan")` 不一致 | `PluginInfo` 统一为实际 GUID `com.moder.moonharvestleviathan`，并真正用于 `[BepInPlugin]`、配置/类 ID/资源名 | 消除误导性死常量 |
| 反编译归一化 | — | 去掉 ILSpy 的 `((T)(ref x))`、`op_Implicit`、`_002Ector`、`//IL_xxxx` 等；枚举改用具名值（`BehaviourType.Leviathan`、`EcoTargetType.Leviathan`、`EcoTargetType.Shark`、`LargeWorldEntity.CellLevel.Far`、`AnimatorCullingMode.*`、`MaterialUtils.MaterialType.Opaque`、`MaterialGlobalIlluminationFlags.RealtimeEmissive`、`TextureFormat.RGBA32` 等） | 可按真实程序集编译，0 错误 0 警告 |

**没动的**：所有玩法数值（生命 7000、咬伤 85、速度/侵略/转向/碰撞体/尺寸校验 40–48 m 等）、生成点坐标与旋转、
配置键名/范围/默认值/配置文件路径、资源包 `Assets/moonharvestleviathan`（逐字节未改）、DLL 内嵌两张 PNG（逐字节未改）、
模型装配/材质转换/游泳动画逻辑、`English.json` 原文（仅追加 7 条选项/标题键，原有 4 条文本未改）、扫描时长 12 秒与百科路径。
原因：没有运行日志证明这些路径有故障，且要求最小必要改动。

## 目录

```
MoonHarvestLeviathan/
├── README.md
├── src/MoonHarvestLeviathan/
│   ├── MoonHarvestLeviathan.csproj
│   ├── Plugin.cs / PluginInfo.cs
│   ├── Assets/            AssetBundleProvider, EmbeddedTextureLoader, RuntimeCreaturePrefabFactory, TransformSearch
│   ├── Behaviours/        AnimatorSwimAnimation
│   ├── Configuration/     CreatureSettings, ModConfig
│   ├── Creatures/         MoonHarvestLeviathanAsset
│   ├── Registration/      CreatureRegistrar
│   ├── Localization/      LocalizationRegistrar, OptionsLocalization, English.json, Chinese (Simplified).json
│   └── MoonHarvestLeviathan.Resources.MoonHarvestLeviathan{Pda,Icon}.png（EmbeddedResource）
└── work/
    ├── package.py         打包 DLL + Assets（取自 work/original） + Localization + LICENSE
    ├── original/          上游原包解压（含 5.02 MB 资源包，不入库）
    ├── decompiled/        上游 DLL 反编译产物（不入库）
    ├── t1.txt / t2.txt    旧/新类型清单
    └── out/               临时打包目录（不入库）
```

类型对比（`ilspycmd -l c`）：业务类型一一对应；旧版独有的只有编译器 nullable 特性
（`NullableAttribute` / `NullableContextAttribute`）与协程状态机编号 `<ModifyPrefab>d__9`（新版为 `<ModifyPrefab>d__8`）；
新版独有的是 3 个选项汉化补丁类与编译器 `RefSafetyRulesAttribute`。
