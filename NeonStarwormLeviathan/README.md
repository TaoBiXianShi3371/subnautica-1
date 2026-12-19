# Neon Starworm Leviathan（霓虹星虫利维坦）

在深海加入一只巨型利维坦级掠食者 **Neon Starworm Leviathan（霓虹星虫利维坦）**：
拥有星形四颚、可抓取并甩飞海蛾号/海虾号、撕咬独眼巨人号并吸取载具电力；可自然生成于 6 个固定海域，
也可用控制台生成；扫描活体解锁 PDA 百科条目。提供 Nautilus Mods 选项页调整各生成点开关与载具能量吸取。

> 来源：反编译自上游 **1.0.4.25** 成品 DLL `plugins/NeonStarworLeviathan/NeonStarworLeviathan.dll`（39 KB），
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass）+ BepInEx 5.4.23 + Nautilus 1.0.0.56 + ECCLibrary 2.2.9 重新编译。
> 行为基线为上游 DLL；本版为最小必要修复 + 日志清理 + 简体中文本地化（含 Mods 选项页中文）。

| 项 | 值 |
|---|---|
| 中文名 | 霓虹星虫利维坦（模组 / 生物同名） |
| 英文名 | Neon Starworm Leviathan |
| 版本 | 1.0.4.25（保持上游版本号） |
| 作者 | norbertpl222 |
| 插件 GUID | `com.norbertpl222.neonstarworleviathan` |
| 程序集 / DLL | `NeonStarworLeviathan.dll`（36 KB，程序集名按上游为 `NeonStarworLeviathan`，少一个 m） |
| 依赖 | Nautilus `com.snmodding.nautilus`（硬依赖）、ECCLibrary `com.lee23.ecclibrary`（硬依赖）；运行环境 BepInEx 5.4.23 |

## 安装

需要 BepInEx 5.4.23.x、**Nautilus**、**ECCLibrary**。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/NeonStarworLeviathan/
├── NeonStarworLeviathan.dll
├── Assets/
│   ├── neonstarwor_bundle         # 上游 4.28 MB 资源包（模型 / 动画 / 材质），原样未改动
│   ├── neonstarworm.png           # 上游 2.78 MB PDA 百科配图（1678×937），原样未改动
│   ├── roar.mp3                   # 上游咆哮音效（73 KB），原样未改动
│   └── bite.wav                   # 上游咬击音效（51 KB），原样未改动
├── language/
│   ├── English.json               # 英文键表（20 条，不注册进 Nautilus English 行）
│   ├── Chinese (Simplified).json  # 简体中文（20 条）
│   └── Polish.json                # 上游波兰语（4 条，保留）
└── LICENSE.txt
```

没有 `Configurations/*.json`。模组选项保存在 Nautilus 配置文件中：
`BepInEx/config/NeonStarworLeviathan/config.json`（Nautilus `ConfigFile` 默认路径，上游一致）。
选项在游戏内 **Mods → Neon Starworm Leviathan（霓虹星虫利维坦）** 页面修改并写盘；
其中 6 个生成点开关在插件 `Awake` 注册协调生成点时读取，**修改后需重启游戏**（同时也会影响生物 `Start` 时的区域校验）；
`Drain Vehicle Energy` 与 `Energy Drain` 在攻击时实时读取，可即时生效。

## 玩法与参数

### 生物：Neon Starworm Leviathan

| 项 | 值 |
|---|---|
| ClassID / TechType / 控制台名 | `NeonStarwormLeviathan`（`spawn neonstarwormleviathan`） |
| 解锁条件 | 无前置科技 / 无制作配方：`PrefabInfo.WithTechType(..., "English", unlockAtStart: true, ...)` 把该 TechType 加入 `KnownTechPatcher.UnlockedAtStart`（开局即解锁 TechType）；靠近活体扫描 **5 秒** 解锁 PDA 百科条目（路径 `Lifeforms/Fauna/Leviathans`，配图 `neonstarworm.png`，无配方、无蓝图、无制作站） |
| 行为类型 / 生态目标类型 | `BehaviourType.Leviathan` / `EcoTargetType.Leviathan` |
| 最大生命 | **7500**（`CreatureDataUtils.CreateLiveMixinData(7500, weldable=false, knifeable=true, destroyOnDeath=false)`；构造参数传入的 12000 会被该 `LiveMixinData` 覆盖） |
| 质量 / 视野 FOV | 12000 / −0.85 |
| 体型分布 | 1.00 – 1.15（`SizeDistribution`） |
| 刷新单元 / 扫描室可扫描 | `LargeWorldEntity.CellLevel.VeryFar` / `ScannerRoomScannable = true` |
| 行为 LOD（近/中/远） | 80 / 250 / 500 |
| 游弋（SwimRandom） | 优先级 0.1，速度 13 m/s，范围 (80, 25, 80)，间隔 12 s，前游权重 1，球面运动 `true` |
| 游泳转向（SwimBehaviour） | `turnSpeed = 1.2` |
| 拴绳（StayAtLeash） | 优先级 0.2，速度 15 m/s，距离 110 m，间隔 1 s，最短持续 3 s |
| 避障（AvoidTerrain） | 优先级 0.7，速度 15 m/s，避让距离 35，扫描距离 40，前向系数 0.5，迭代 10 |
| 移动（Locomotion） | 最大加速度 16，前向转向速度 0.6，上向转向速度 2.5，漂移系数 0.5，冻结水平旋转 `false`，可出水 `false`，可行走水面 `false` |
| 速度动画（AnimateByVelocity） | 最大速度 18，最大俯仰 25，最大倾斜 30，无横移动画，阻尼 0.5 |
| 攻击最后目标（AttackLastTarget） | 优先级 0.9，速度 18 m/s，侵略阈值 0.4，最长攻击 18 s，暂停间隔 5 s，最短攻击 5 s，记忆目标 20 s，`resetAggressionOnTime = true` |
| 攻击有人载具（AggressiveToPilotingVehicle） | 范围 100，每秒侵略 +2，检测间隔 1 s |
| 攻击独眼巨人号（AttackCyclops） | 优先级 0.95，速度 18 m/s，离拴绳点最远 130，每秒侵略 +0.45，攻击间隔 4 s，侵略衰减 0.01/s，攻击阈值 0.5 |
| 见目标侵略（AggressiveWhenSeeTarget） | ① `Shark`（玩家）2.2/s，100 m，搜索环 3，忽略同类 `true`，不需要感染，饥饿阈值 0.2，最小速度 0；② `MediumFish` 1.8/s，50 m，搜索环 2，饥饿阈值 0.25；③ `SmallFish` 1.5/s，45 m，搜索环 2，饥饿阈值 0.3 |

**碰撞体与骨骼（`ModifyPrefab` 运行时处理，资源包未改动）**

- 资源包资源 `NeonStarwor_Prefab`；`Model` 子节点在 `Head` 本地 Z 偏移 > 2 时会整体反向平移，并同步修正根部 `CapsuleCollider.center`。
- 碰撞体按节点名开关：
  - `Mouth`：启用、`isTrigger = true`，挂 `NeonMouthTrigger`（`OnTriggerEnter/Stay` → `OnMouthTouch`）；
  - `Head` / `Spine2`：仅 `CapsuleCollider` 启用且非触发器，其它碰撞体禁用；
  - `Spine1`：所有碰撞体启用且非触发器；
  - 其它 `Spine*`：仅 `CapsuleCollider` 启用并设为触发器，所在 GameObject 切到 `Useable` 层（取 `LayerMask.NameToLayer("Useable")`，失败回退 `LayerID.Useable`）；
  - 其余碰撞体全部禁用。
- 若存在 `Spine2`，用 ECC `TrailManagerBuilder(components, Spine2, 3.5f, -1f)` 给 `Spine3`…`Spine16` 挂 `TrailManager`，`AllowDisableOnScreen = false`。
- 颌骨：`JawTR` / `JawTL` / `JawBL` / `JawBR`（`NeonStarworSpineDynamics` 在 `LateUpdate` 里基于初始本地旋转做咬合 / 咆哮 / 冲刺 / 抓取动画：抓取 3 s 动画、玩家撕咬 1.4 s、咆哮 2.1 s、冲刺 −0.26 rad + 正弦抖动）。

**攻击行为（`NeonStarworAttackBehavior`）**

| 行为 | 数值 / 逻辑 |
|---|---|
| 区域禁用自毁 | `Start` 时若所在位置属于已关闭的生成点 350 m 范围内则销毁自身 |
| 咆哮 | 空闲时每 13–22 s（首次 3–8 s 后）触发一次：优先播自定义 `neonstarwor_roar`（`roar.wav/.ogg/.mp3` 或 `scream.*`，3D 距离 25–250，音量 1）；没有则按与镜头距离 65 m 内外播 `event:/creature/ghostleviathan/idle` 或 `event:/creature/reaper/idle` |
| 玩家撕咬 | 距离口 / 头 ≤ 11.5 m、玩家不在载具 / 基地、可被攻击且存活、非隐身、侵略 ≥ 0.2：造成 **34** 点伤害（若护甲减免使实际伤害不足，则补扣差额，保证满 34 伤害），4.5 s 冷却，镜头震动 2.5 / 1.1 s |
| 攻击非基地 `SubRoot`（如独眼巨人号） | 口部半径 13 m 内检测：伤害 `max(25, 最大生命 × 0.084)`，`DrainVehicleEnergy` 开启时额外吸取 `PowerRelay` 最大电量的 `EnergyDrainAmount%`（最大电量为 0 时改扣 `EnergyDrainAmount × 2`），5 s 冷却，镜头震动 3.5 / 1.4 s |
| 抓取载具（海蛾号 / 海虾号等 `Vehicle`） | 口部半径 13 m 内且载具存活：抓取持续 **3 s**，每 0.45 s 后开始每 **0.48 s** 造成 `最大生命 × 0.34 / 6` 伤害（满载约 7 跳 ≈ 39.7% 最大生命）；抓取瞬间吸取电量：`EnergyInterface` 总容量 × `EnergyDrainAmount%`（容量为 0 时扣 `EnergyDrainAmount × 2`）；载具被固定在口前 3.2 m 并抖动、面向头部；结束时（存活）沿口→头方向施加 `16 × VelocityChange + 4 × up` 的抛射力，0.8 s 后恢复碰撞，5.5 s 冷却；抓取前/后双方碰撞体 `IgnoreCollision` |
| 隐身（`GameModeUtils.IsInvisible()`） | 不发起新攻击；已抓取时立刻放开 |
| 捕食小型生物 | 嘴部触发器碰到、或 `LastTarget` 目标进入口 15 m / 头 13 m、或口部 14 m 内（含触发器）存在非“利维坦级”生物时：造成 **10000** 伤害并 `Kill`，播放咬击音（自定义 `neonstarwor_bite` 优先，鱼咬 0.58 音量 / 1.22 倍频，距离 20–170；否则 `event:/creature/boneshark/bite` + `fishsplat`，玩家咬用 `event:/creature/reaper/attack_player_bite`），进入 **45 s** 进食冷却并清空侵略 / 饥饿、`Happy +0.5`；若目标最大生命 ≤ 120 或生态目标为 `SmallFish` / `MediumFish` 且带 `Creature`，0.15 s 后销毁尸体 |
| “利维坦级”判定 | 带 `NeonStarworAttackBehavior`、或最大生命 ≥ 900、或 `ReaperLeviathan` / `GhostLeviathan` / `SeaDragon` / `SeaTreader` / `Reefback`、或 `EcoTarget` 为 `Leviathan` 的生物不会被捕食；`LastTarget` 锁到这类目标时清空目标并归零侵略 |

### 自然生成（6 个固定协调生成点）

通过 `CoordinatedSpawnsHandler.RegisterCoordinatedSpawn` 注册（无 LootDistribution / 群系随机表），每个点受对应开关控制，默认全部开启：

| 区域 | 坐标 (X, Y, Z) | cfg 键 |
|---|---|---|
| 沙丘区（Dunes） | (−1400, −250, 500) | `Spawn: Dunes` |
| 山脉区（Mountains） | (1050, −270, 1100) | `Spawn: Mountains` |
| 血藻区（Blood Kelp） | (−964, −292, −565) | `Spawn: Blood Kelp` |
| 火山口边缘 / 虚空（Crater Edge / Void） | (−1600, −250, 100) | `Spawn: Crater Edge (Void)` |
| 失落之河（Lost River） | (−317, −685, 255) | `Spawn: Lost River` |
| 水下群岛（Underwater Islands） | (−126, −77, 1092) | `Spawn: Underwater Islands` |

### Mods 选项（cfg 键 / 范围 / 默认 / 中文名）

Nautilus Mods 页标题：`Neon Starworm Leviathan`（中文环境显示 **霓虹星虫利维坦**）。

| cfg 键（= 英文标签） | 类型 / 范围 | 步长 / 格式 | 默认 | 中文标签 | 作用 |
|---|---|---|---|---|---|
| `Spawn: Dunes` | 开关 | — | `true` | 生成：沙丘区 | 注册 / 允许沙丘区 (−1400, −250, 500) 生成点 |
| `Spawn: Mountains` | 开关 | — | `true` | 生成：山脉区 | 注册 / 允许山脉区 (1050, −270, 1100) 生成点 |
| `Spawn: Blood Kelp` | 开关 | — | `true` | 生成：血藻区 | 注册 / 允许血藻区 (−964, −292, −565) 生成点 |
| `Spawn: Crater Edge (Void)` | 开关 | — | `true` | 生成：火山口边缘（虚空） | 注册 / 允许火山口边缘 (−1600, −250, 100) 生成点 |
| `Spawn: Lost River` | 开关 | — | `true` | 生成：失落之河 | 注册 / 允许失落之河 (−317, −685, 255) 生成点 |
| `Spawn: Underwater Islands` | 开关 | — | `true` | 生成：水下群岛 | 注册 / 允许水下群岛 (−126, −77, 1092) 生成点 |
| `Drain Vehicle Energy` | 开关 | — | `true` | 吸取载具能量 | 利维坦攻击 / 抓取载具时是否吸取电量 |
| `Energy Drain (% per attack)` | 滑条 5–50 | 5 / `{0:F0}%` | `20` | 能量吸取（每次攻击 %） | 每次攻击吸走载具总电量的百分比（`PowerRelay.GetMaxPower()` 或 `EnergyInterface` 容量） |

- 每个生成点开关同时控制：① 启动时是否注册该生成点；② 生物在 `Start` 时若位于已关闭生成点 350 m 内则自我销毁。
- `Drain Vehicle Energy` 与 `Energy Drain (% per attack)` 在攻击时实时读取（关闭后不再吸电，滑条范围 5–50%，默认 20%）。

## 本次修复 / 清理（与上游的差异）

> 说明：本环境未安装该模组（`BepInEx/plugins` 无 `NeonStarworLeviathan`，`LogOutput.log` 无相关记录），
> 无法按运行日志定位 bug。以下差异均为代码审查确认的问题 / 清理项；未实机运行验证。

| 类别 | 上游 | 本版 | 原因 |
|---|---|---|---|
| 版本检测与日志噪音 | 启动 3 条 `LogInfo`：带版本号与作者签名的横幅（`[Neon Starworm Leviathan v1.0.4.25] Created by norbertpl222 (ORIGINAL_NEXUSMODS_CREATOR::...)`）、`Registering ...`、`successfully registered! Spawn in-game with 'spawn neonstarwormleviathan'`；另有 `DrainVehiclePower` 异常 `LogError` | 删除版本 / 作者签名横幅与两条注册刷屏日志，只保留 1 条 `Neon Starworm Leviathan loaded.`；保留必要的错误日志（bundle 缺失 / 加载失败、能量吸取异常）与新增的 Harmony / 语言文件失败警告。**说明：上游 DLL 中不存在真正的运行时版本检测逻辑，版本号只出现在启动横幅日志里；“移除版本检测”即移除带版本号的横幅** | 去掉版本信息打印与刷屏日志 |
| 反编译归一化（DrainVehiclePower） | 反编译产物把 `EnergyInterface` 查找与回退揉成一条无法编译的 `isinst` 表达式；`GetValues(ref, ref)` / `ModifyPower(ref)` 被反成 `ref` | 还原为等价逻辑：`GetComponent<EnergyInterface>() ?? GetComponentInChildren<EnergyInterface>() ?? energyInterface 反射字段 as EnergyInterface`；`GetValues(out, out)`、`ModifyPower(..., out _)`、`TryPlayCustomSound(..., out Channel)`、`Channel.getFrequency(out float)` 全部改为 `out` | 按真实程序集可编译，语义与上游一致 |
| 语言文件位置与注册 | `Localization/` 文件夹（`English.json` 4 条、`Polish.json` 4 条）；`LanguageHandler.RegisterLocalizationFolder("Localization")` 会把 `English.json` 一起注册进 Nautilus English 行，随后又用代码里硬编码的英文 / 波兰语长文本覆盖 | 改为 `language/`；新增 `Localization.cs` 自行读取，**`English.json` 只作键表、不注册**；英文 / 波兰语百科文本从 C# 移出到语言文件；`English.json` 收录上游代码实际生效的英文长描述，`Polish.json` 的百科描述同步为上游代码实际生效的波兰语文本（上游代码里的 `SetLanguageLine` 会覆盖文件夹内容）。英文行改由 `PrefabInfo.WithTechType` + `LanguageHandler.SetLanguageLine(..., "English")` 从 `English.json` 写入 | 遵守仓库约定，避免 English 行覆盖翻译，消除 C# 内长文本 |
| 简体中文本地化 | 无中文 | 新增 `language/Chinese (Simplified).json`（20 条：4 条生物 / 百科 + Mods 页标题、8 个选项标签与 7 条 tooltip，键与 `English.json` 完全一致） | 中文显示 |
| Mods 选项汉化 | 选项标题 / 标签 / 提示直接显示英文属性文本 | 新增 `OptionsLocalization.cs` 4 个 Harmony 补丁（`AddHeading`（`Priority.High`，先于 Nautilus 折叠标题前缀）、`AddToggleOption`、`AddSliderOption` 11 参重载用 `ref label` 翻译；`uGUI_Controls.AssignTooltip` 后缀改写 `MenuTooltip.key` 翻译 tooltip）；未收录字符串回退原文；`CreateAndPatchAll` 包 `try/catch`，失败只警告 | 中文选项页，且不影响其他模组选项 |
| 性能：每帧 `GetComponent` | `Update()` 每帧与 `OnMouthTouch` 每次触发都 `GetComponent<LastTarget>()` | `Start` 时缓存 `_lastTarget`（ECC 在 `AddComponents` 时无条件添加 `LastTarget`） | 热路径反射 / 组件查找改为缓存字段 |
| 性能：每 0.1 s `Physics.OverlapSphere` 分配 | `Update()` 每 0.1 s 检查周期内最多两次 `Physics.OverlapSphere`（侵略时 13 m 载具 / 潜艇；非进食冷却时 14 m 猎物，含触发器），每次分配新 `Collider[]` | 改为 `Physics.OverlapSphereNonAlloc` + 实例复用缓冲（载具 128、猎物 256），层掩码与触发器模式不变；`DrainVehiclePower` 反射字段保持静态缓存 | 消除每只利维坦最高约 20 次/秒的数组分配（半径内碰撞体超过缓冲上限的极端情况会截断，属可接受边界） |
| 死代码 | `StartVehicleGrab` 中 `if (mouthTransform != null) _ = mouthTransform.position; else _ = transform.position;`（无副作用） | 删除 | 无行为影响 |
| 其它归一化 | `(Object)(object)x` 比较、`(ForceMode)2`、枚举数字等 | 改用 `ForceMode.VelocityChange`、`BehaviourType.Leviathan`、`EcoTargetType.Leviathan/Shark/MediumFish/SmallFish`、`LargeWorldEntity.CellLevel.VeryFar`、`MainCameraControl.ShakeMode.Linear`、`AudioUtils.StandardSoundModes_3D`、`DamageType.Normal`、`AudioUtils.BusPaths.UnderwaterCreatures`；`GrabDuration` 常量替代散落的 `3f` | 可读性与正确性（`(ForceMode)2` 实际是 `VelocityChange`） |
| `BepInDependency` 特性 | 反编译显示 `Could not decode attribute arguments` | 从元数据还原为 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInDependency("com.lee23.ecclibrary")]`（均为 HardDependency） | 恢复硬依赖声明 |

**没动的：**

- 模型 / 动画 / 材质（`MaterialUtils.ApplySNShaders(8, 1.5, 3)` + `DoubleSidedModifier(MaterialType.Opaque)` + `GlowStrengthNightModifier(4, 2)`）、资源包与图片 / 音效文件：原样保留。
- 所有生物数值、攻击半径 / 伤害 / 冷却 / 抓取与抛射力度、`KillPreyCreature` 的 45 s 进食冷却与尸体销毁规则、颌骨与尾部动画曲线：与上游一致。
- `EnsureBiteWavFile`：`bite.wav` 缺失时现场合成 25578 采样 44.1 kHz 单声道 WAV 的兜底逻辑保留（正常安装已有 `bite.wav`，不会执行）。
- `DrainVehiclePower` 的异常捕获与 `LogError` 保留（必要的错误日志）。
- 波兰语支持保留（`language/Polish.json`）。
- `PrefabInfo.WithTechType(..., unlockAtStart: true)` 与扫描 5 秒解锁 PDA 百科、协调生成点位置：与上游一致。

## 目录

```
NeonStarwormLeviathan/
├── README.md
├── src/NeonStarworLeviathan/        源码 + csproj + language/（大资源不入库）
└── work/
    ├── original/                    上游压缩包解压备份（gitignore，大资源只留在这里）
    ├── decompiled/                  上游 DLL 反编译产物（gitignore）
    ├── package.py                   打包脚本：DLL + work/original 的 Assets + language + LICENSE → release/
    └── out/                         打包中间目录（gitignore）
```
