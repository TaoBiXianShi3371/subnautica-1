# Voidmaw Leviathan（虚空巨口利维坦）

在深海峡谷、断崖与火山口边缘加入一只巨大披甲龙形利维坦 **Voidmaw Leviathan（虚空巨口利维坦）**：
体长 65–78 米，可被扫描解锁 PDA 百科条目，会主动追击玩家、海蛾号 / 海虾号（含整船抓取与撕扯）以及独眼巨人号，
可自然生成或通过控制台生成；提供 Nautilus Mods 选项页控制 5 个生成点与独眼巨人号忽略条件。

> 来源：反编译自上游 **1.0.3** 成品 DLL `BepInEx/plugins/VoidmawLeviathan/VoidmawLeviathan.dll`（50 KB，.NET Standard 2.0），
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass / UnityEngine.*）+ BepInEx 5.4.23 + Nautilus 1.0.0.56 + ECCLibrary 2.2.9 重新编译。
> 行为基线为成品 DLL；本版为最小必要修复 + 性能优化 + 日志清理 + 简体中文本地化（含 Mods 选项页中文）。

| 项 | 值 |
|---|---|
| 中文名 | 虚空巨口利维坦 |
| 英文名 | Voidmaw Leviathan |
| 版本 | 1.0.3（保持上游版本号） |
| 作者 | norbertpl222 |
| 插件 GUID | `com.norbertpl222.voidmawleviathan` |
| 程序集 / DLL | `VoidmawLeviathan.dll`（65 KB） |
| 生物 ClassID / TechType / 控制台名 | `VoidmawLeviathan` |
| 依赖 | Nautilus `com.snmodding.nautilus`、ECCLibrary `com.lee23.ecclibrary`（均为硬依赖）；运行环境 BepInEx 5.4.23.5 |

## 安装

需要 BepInEx 5.4.23.x、**Nautilus**（1.0.0.56 实测）、**ECCLibrary**（2.2.9 实测）。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/VoidmawLeviathan/
├── VoidmawLeviathan.dll
├── Assets/
│   ├── voidmaw_bundle        # 42.01 MB 上游资源包（Prefab、骨骼、材质），原样未改动
│   ├── voidmaw.pda.png       # 7.65 MB，2912×1440 RGBA，PDA 百科配图与弹窗图标
│   └── roar.wav              # 0.52 MB，自定义咆哮音效
├── language/
│   ├── English.json          # 英文键表（17 条，不注册进 Nautilus English 行）
│   └── Chinese (Simplified).json  # 简体中文（17 条）
└── LICENSE.txt
```

没有 `Configurations/*.json`、没有 `Config/`。模组选项保存在 Nautilus 配置文件：
`BepInEx/config/VoidmawLeviathan/config.json`（JSON 键 = `ModConfig` 字段名，见下表）。

## 玩法与参数

### 生物：Voidmaw Leviathan

| 项 | 值 |
|---|---|
| ClassID / TechType | `VoidmawLeviathan`（控制台：`spawn VoidmawLeviathan`，上游日志提示为 `spawn voidmawleviathan`） |
| 显示名 | 英文 `Voidmaw Leviathan`；波兰语 `Lewiatan Voidmaw`；简体中文 `虚空巨口利维坦` |
| 显示 tooltip | 英文 `A colossal armored dragon leviathan from the abyssal midnight zones.`；中文「栖息于深渊午夜带的巨型披甲龙形利维坦。」 |
| 最大生命 | **8500**（`CreatureTemplate` 构造参数虽传 15000，但紧接着被 `LiveMixinData = CreateLiveMixinData(8500f, weldable=false, knifeable=true, destroyOnDeath=false)` 覆盖；实际生效 8500，上游行为原样保留） |
| 行为类型 / 生态目标类型 | `BehaviourType.Leviathan`（6）/ `EcoTargetType.Leviathan`（2045） |
| 质量 / 视野 FOV | 15000 / −0.85 |
| 刷新单元（CellLevel） | `LargeWorldEntity.CellLevel.VeryFar`（3，原 `(CellLevel)3`） |
| 体型分布 | `AnimationCurve`：t=0 → 1.0，t=1 → 1.2 |
| 行为 LOD（近 / 中 / 远） | 90 / 280 / 550 |
| 扫描室可扫描 | `true` |
| 感染 | ECC `CreatureTemplate.CanBeInfected` 默认 `true`，上游未显式关闭，原样保留 |
| 解锁方式 | 无前置 TechType、无蓝图/配方/制作位置；`PrefabInfo.WithTechType(..., unlockAtStart: true)` 开局即解锁 TechType（仅用于注册，不影响 `spawn`）。PDA 百科：扫描 **5 秒** 解锁词条 `VoidmawLeviathan`，路径 `Lifeforms/Fauna/Leviathans`，配图 `voidmaw.pda.png`（同图作弹窗图标） |
| 重生 | ECC 默认（未设置 `RespawnData`） |

**ECC 行为数据（`CreateTemplate`）**

| 数据类 | 参数 |
|---|---|
| `LocomotionData` | 最大加速度 18，前向转向 0.65，上向转向 2.2，漂移 0.5，冻结水平旋转 false，可出水 false，可行走水面 false |
| `SwimBehaviourData` | 转向速度 1.2 |
| `SwimRandomData` | 优先级 0.1，速度 14，球面半径 (50, 12, 50)，间隔 5 s，前游权重 1，球面运动 true |
| `StayAtLeashData` | 优先级 0.2，速度 15，拴绳距离 120，间隔 1 s，最短持续 3 s |
| `AvoidTerrainData` | 优先级 0.72，速度 15，避让距离 30，扫描距离 36，前向系数 0.5，迭代 10 |
| `AttackLastTargetData` | 优先级 0.88，速度 17.5，侵略阈值 0.4，最长攻击 12 s，暂停 6 s，最短攻击 4 s，记忆目标 16 s，`resetAggressionOnTime=true` |
| `AggressiveToPilotingVehicleData` | 范围 95，每秒侵略 +2，更新间隔 1 s（攻击有人驾驶载具） |
| `AttackCyclopsData` | 优先级 0.95，速度 20，最远离拴绳点 140 m，每秒侵略 +0.5，攻击间隔 4 s，侵略衰减 0.01/s，攻击阈值 0.5 |
| `AggressiveWhenSeeTargetData` ×3 | 玩家（`EcoTargetType.Shark`）：+2.5/s，范围系数 90，搜索环 2，忽略同类 true，不要求感染，饥饿阈值 0，最小速度 0；中型鱼 `MediumFish`：+1.5/s，40，环 1，饥饿阈值 0.35；小型鱼 `SmallFish`：+1.2/s，30，环 1，饥饿阈值 0.5 |
| `AnimateByVelocityData` | 最大速度 20，最大俯仰 25，最大横滚 30，不用横移动画，阻尼 0.5 |
| `ScannerRoomScannable` / `Mass` / `CellLevel` | true / 15000 / `VeryFar`（3） |

**模型、碰撞体与材质（`ModifyPrefab` / `ApplyMaterials`，原样复刻）**

- 从资源包加载 `Voidmaw_Prefab`；找到 `Model`、`Head`、`Snout`，若 `Model` 与 `Head` 存在且 `Head` 在 prefab 本地的 `|z| > 2`，
  把 `Model.localPosition` 减去 `(0, 0, z)`（头部对齐枢轴）。
- `CapsuleCollider`（缺失则添加）：轴向 Z（`direction=2`），半径 3，高 10，中心 `(0, 0, -1)`。
- 关闭 `Jaw_Base.L`、`Jaw_Base.R`、`Jaw_1.L`、`Jaw_1.R` 上非触发器 Collider。
- `MouthTrigger` 节点上 `SphereCollider` 半径 = `4.2 / max(0.01, lossyScale.x)`；挂 `VoidmawMouthTrigger`（触发 `VoidmawAttackBehavior.OnTouchTarget`）。
- 额外添加 `VoidmawStaticObstacleAvoidance`（空继承 `AvoidTerrain`，使用游戏默认字段：避让距离 50、扫描距离 30、持续时间 2、扫描间隔 1、速度 15、前向系数 0.5、迭代 10），`evaluatePriority = 0.68`。
- `Spine1` 存在时：`TrailManagerBuilder(components, Spine1, segmentSnapSpeed=7, maxSegmentOffset=2.8)`，`Trails` = `Spine2..Spine24` 中找到的节点，`AllowDisableOnScreen = false`。
- 挂 `VoidmawSpineDynamics` 并 `InitializeBones(prefab.transform)`；挂 `VoidmawAttackBehavior` 并注入 `mouthTransform=Snout ?? Head ?? root`、`headTransform=Head ?? Snout`、`spineDynamics`。
- 材质：收集第一个含 `_SpecGlossMap` / `_BumpMap` / `_EmissionMap` 的贴图，然后
  `MaterialUtils.ApplySNShaders(prefab, shininess=6.8, specInt=1.15, glowStrength=0.88, DoubleSidedModifier(Opaque), GlowStrengthNightModifier(1.05, 0.8))`；
  再把收集到的贴图分别写入 `_SpecTex`（+`MARMO_SPECMAP`）、`_BumpMap`（+`MARMO_NORMALMAP`）、`_Illum`（+`MARMO_EMISSION`），
  并设 `_Fresnel=0.34`、`_SpecInt=1.15`、`_Shininess=6.8`。
- 音效：`roar.wav` 存在时向 Nautilus 注册自定义声音 id `voidmaw_roar`（总线 `AudioUtils.BusPaths.UnderwaterCreatures`，模式 `AudioUtils.StandardSoundModes_3D`）；
  找不到时回退原版事件 `event:/creature/reaper/idle`（半径 25）。近身咬击音效 `event:/creature/reaper/attack_player_bite`，载具攻击 `event:/creature/reaper/attack_seamoth`。

**自定义战斗逻辑（`VoidmawAttackBehavior`，原样复刻）**

| 项 | 数值 / 行为 |
|---|---|
| 速度与边界 | 线速度上限 22 m/s（角速度上限 2.5）；`y > -4` 时上升速度归零；`y > -0.5` 强制压回 `y = -0.5`；`centerOfMass = (0,0,0)`；非 kinematic 时 `CollisionDetectionMode.ContinuousDynamic` |
| 咆哮 | 首次 3–8 s 后随机触发，之后每 10–22 s；动画 3.1 s；自定义 `voidmaw_roar` 3D 距离 30–260、音量 1；无自定义音频时播 reaper idle（半径 25） |
| 狩猎扫描 | 每 0.65 s 在嘴部周围 85 m 球形检测（`QueryTriggerInteraction.Collide`，全层）；玩家驾驶的载具优先（≤75 m）；否则最近的可攻击 `Vehicle`（≤60 m）；独眼巨人号取球内最近碰撞点的 `SubRoot` |
| 追击与扑击 | 载具：距离 ≤55 m 时侵略 ≥0.75 并 `SwimTo(..., 17.5)`；嘴部 ≤15 m 或前方 2.5 m 探针 ≤13.5 m 进入扑击姿态，≤12.5 / 10.5 m 触发抓取。独眼巨人：距命中点 ≤80 m 时侵略 ≥0.9 并 `SwimTo(..., 18.5)`；≤18 / 16.5 m 进入扑击姿态，≤14.5 / 13 m 触发咬击。玩家：侵略 ≥0.35、在 12 m 内且未驾驶载具时进入扑击姿态 |
| 触碰触发器 | 嘴部球体范围内（`OnTriggerEnter/Stay`）：载具 ≤13.5 m 触发抓取；玩家 ≤8.5 m 触发咬击；独眼巨人号或 `SubControl` 触发咬击；鱼类目标在冷却外触发捕食 |
| 咬击玩家 | **33 伤害**，间隔 **8.5 s**；动画 1.5 s；镜头震动强度 3.5 / 1.2 s；随后向后上方 45 m 撤退（速度 16） |
| 整船抓取 | 持续 **3.2 s**；每 0.5 s 造成 `最大生命 × 0.35 / 6.4` 伤害（实际 6 跳 ≈ 32.8% 最大生命，期间可被打断/击毁）；抓取期间把载具吸附到嘴前、清空其刚体速度、每跳镜头震动 4 / 0.4 s；结束后额外 11 s 攻击间隔 |
| 释放载具 | 若未停靠且不在 `SubRoot` 内：摆正水平朝向、清空速度、沿 `(forward − up×0.15)` 施加 18 的 `(ForceMode)2` 推力；**1.8 s 后**恢复与利维坦的碰撞（海虾号前 0.5 s 每帧强制保持直立）；利维坦自身向后上方 45 m 撤退（速度 16） |
| 咬击独眼巨人 | 每次间隔 **5 s**；最多累计 **13 口**：第 n 口至少扣 `maxHealth/13` 并把生命压到 `maxHealth × (1 − n/13)`；第 13 口把生命设为 1 并造成 50000 伤害击杀；同一独眼巨人生命恢复到 `maxHealth − 5` 以上时计数清零；镜头震动 5 / 1.5 s |
| 捕食鱼类 | 非“利维坦类”目标 16 m 内：直接 **10000 伤害** + `Kill`，声音半径 20，咬击动画 1.2 s，清空侵略/饥饿并 `Happy +0.5`；若目标 `maxHealth ≤ 120` 或为 `SmallFish`/`MediumFish` 则 0.15 s 后销毁；捕食冷却 **30 s** |
| “利维坦类”判定 | 自身/其它带 `VoidmawAttackBehavior` 的生物、`LiveMixin.maxHealth ≥ 900`、或 `ReaperLeviathan` / `GhostLeviathan` / `SeaDragon` / `SeaTreader` / `Reefback`，或 `EcoTargetType == Leviathan` |
| 不可攻击载具 | 未激活/死亡/已停靠/刚脱坞/`precursorOutOfWater`、位于 `SubRoot` 或 `VehicleDockingBay` 父级下、玩家驾驶中处于过场/可行走/身处基地内；并在载具周围 14 m 物理检测停靠舱（`GetDockedVehicle()` 或反射字段 `interpolatingVehicle` 指向该载具） |
| 独眼巨人号可攻击条件 | 激活、`isCyclops`、非基地、未摧毁、存活；默认开启 `IgnoreCyclopsWhenEngineOff` 时：反应堆未供电或 `CyclopsMotorMode.engineOn == false` 则不打 |
| 隐身模式 | `GameModeUtils.IsInvisible()` 时不清算/不攻击/不抓取 |
| 身体防卡地形 | `VoidmawAttackBehavior.Start` 为 `Spine1` 下所有非触发器 Collider 挂 `VoidmawIgnoreStaticCollision`：与 `isStatic` 或无 `Rigidbody` 的碰撞体发生碰撞后 `Physics.IgnoreCollision(..., true)`（永久忽略该对） |

**脊柱 / 触须 / 颌骨动画（`VoidmawSpineDynamics`，原样复刻）**

- 骨骼链：`Was_1.1..12.L/R`、`Was_2.1..8.L/R`、`Fin_Front_1..4.L/R`、`Fin_Mid_1..6.L/R`、`Tail_Top_1..2`、`Tail_Mid_1..2`、`Fin_Lower_Tail_1..2`、`Fin_Bot_Small_1..2`；
  每条链先按静止姿态重置 `localRotation`，再叠加正弦摆动（幅度 8.5°/10.5° × 0.35→1 权重），最后用方向约束把骨骼拉回链上位置（刚度 5.5→1.8，单节最大偏角 16°→34°，根位移 >30 m 时重置）。
- `Neck`、`Head`、`Jaw_Base.L/R`、`Jaw_1.L/R` 每帧先复位，再按状态驱动张开量：
  抓取（抖动 + 开合循环）、玩家咬击（1.4–1.6 s 开合）、扑击（0.95 ± 0.08）、咆哮（1.0 ± 0.08，0.25 渐开 / 0.25 渐合）、
  最终角度 = 张开量 × (32°, 24°, 14°) 按 0.55（下颚）/ 0.45（前颚）分配到左右颌骨。

### 自然生成（协调生成点，默认全部开启）

通过 Nautilus `CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(new SpawnInfo(TechType, 坐标))` 在 5 个固定坐标注册：

| 配置项（JSON 键） | 位置 | 区域 |
|---|---|---|
| `SpawnNorthernBloodKelp` | `(-580, -380, 1380)` | 北部血藻峡谷（Northern Blood Kelp Canyon） |
| `SpawnDeepGrandReef` | `(-780, -300, -1380)` | 深层大堡礁（Deep Grand Reef） |
| `SpawnBulbZone` | `(1320, -160, 580)` | 球根区 / 库什断崖（Bulb Zone / Koosh Drop-off） |
| `SpawnCrashZoneTrench` | `(1280, -210, -950)` | 东部深层坠毁区海沟（Deep East Crash Zone Trench） |
| `SpawnCraterEdgeVoid` | `(150, -320, -1850)` | 南部火山口边缘 / 虚空（Southern Crater Edge / Void） |

另外可用控制台 `spawn VoidmawLeviathan` 直接生成。

### Mods 选项（cfg 键 / 类型 / 默认 / 中文标签）

Nautilus Mods 页标题：`Voidmaw Leviathan`（中文环境显示 **虚空巨口利维坦**）。
配置文件：`BepInEx/config/VoidmawLeviathan/config.json`（`MenuAttribute` 默认 `SaveOn = ChangeValue`、`LoadOn = MenuRegistered`，改动即写盘）。
全部为开关（`bool`，无范围/步长），默认均为 `true`：

| JSON 键（`ModConfig` 字段） | 选项英文标签（= `LabelLanguageId`） | 中文标签 | 默认 | 作用 |
|---|---|---|---|---|
| `SpawnNorthernBloodKelp` | `Spawn: Northern Blood Kelp` | 生成：北部血藻峡谷 | `true` | 是否注册 (-580, -380, 1380) 生成点（改后需重启） |
| `SpawnDeepGrandReef` | `Spawn: Deep Grand Reef` | 生成：深层大堡礁 | `true` | 是否注册 (-780, -300, -1380) 生成点（改后需重启） |
| `SpawnBulbZone` | `Spawn: Bulb Zone (Koosh)` | 生成：球根区（库什） | `true` | 是否注册 (1320, -160, 580) 生成点（改后需重启） |
| `SpawnCrashZoneTrench` | `Spawn: Crash Zone Trench` | 生成：坠毁区海沟 | `true` | 是否注册 (1280, -210, -950) 生成点（改后需重启） |
| `SpawnCraterEdgeVoid` | `Spawn: Crater Edge (Void)` | 生成：火山口边缘（虚空） | `true` | 是否注册 (150, -320, -1850) 生成点（改后需重启） |
| `IgnoreCyclopsWhenEngineOff` | `Ignore Cyclops When Engine OFF` | 独眼巨人号引擎关闭时无视 | `true` | 开启时，独眼巨人号引擎关闭或未供电时不攻击（每帧实时读取，改后即时生效） |

- 生成点开关只在插件 `Awake` 注册一次，修改后需**重启游戏**；`IgnoreCyclopsWhenEngineOff` 在每次判定时读取，可即时生效。
- 选项 tooltip 的中英文译文均已写入语言文件（`TooltipLanguageId`）；但 Nautilus 1.0.0.56 的 `OptionsMenuBuilder.BuildModToggleOption`
  本身不把 `Tooltip` 传给 `ModToggleOption.Create`，所以 Mods 页的开关 tooltip 上游本来就不显示（本版未改 Nautilus）。

## 本地化

- `language/Chinese (Simplified).json`（17 条）与 `language/English.json`（17 条，键完全一致）。
- `English.json` 只作英文键表/回退参考，**不注册**进 Nautilus English 行；英文显示名、tooltip、百科标题/正文仍由
  `PrefabInfo.WithTechType(..., "English", ...)` 与 `LanguageHandler.SetTechTypeName/Tooltip/SetLanguageLine` 显式登记（与上游一致）。
- 启动时 `LocalizationRegistrar` 读取 `language/` 下非 `English.json` 的语言文件，调用
  `LanguageHandler.RegisterLocalization("Chinese (Simplified)", dict)`；中文条目与英文自定义行合并后由 Nautilus 按当前语言覆盖。
- 生物/百科中文名：Voidmaw Leviathan → **虚空巨口利维坦**（百科全文 6 节已翻译，保留 `\n\n` 段落与编号结构）。
- 选项 label 通过 `[Toggle(..., LabelLanguageId = "...")]` 走 Nautilus 原生语言查找（中文命中原句键，英文回退 `Label`）；
  选项页标题 `Voidmaw Leviathan` 由 `AddHeadingLocalizePatch`（Harmony 前缀，`uGUI_TabbedControlsPanel.AddHeading`）翻译，未命中原样英文。
- 上游自带的波兰语（`Polish`）显示名/tooltip/百科文本保留不变。

## 本次修复 / 清理（与上游的差异）

> 说明：本环境未安装该模组（`BepInEx/plugins` 无 `VoidmawLeviathan`，`LogOutput.log` 无相关记录），
> 无法按运行日志定位问题。以下差异均为代码审查确认的问题/清理项；未实机运行验证。

| 类别 | 上游（1.0.3 成品 DLL） | 本版 | 原因 |
|---|---|---|---|
| 版本检测 / 刷屏日志 | 上游没有独立的游戏/模组版本检测逻辑；`Plugin.Awake` 有 4 条 `LogInfo`（作者/版本行、`Registering ...`、注册成功 + 控制台提示串） | 只保留 2 条启动 `LogInfo`（`Voidmaw Leviathan loaded.` + 每种非英文语言 1 条 `Loaded <language> language lines (N entries).`）与异常路径的 `LogError` / `LogWarning` | 去掉启动刷屏信息，保留排障所需错误日志与语言加载确认 |
| 依赖声明还原 | ILSpy 反编译为两处无法解码的 `[BepInDependency(/*Could not decode*/)]` | 从二进制还原为 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInDependency("com.lee23.ecclibrary")]` | 保留硬依赖校验，避免缺前置时静默失败 |
| Bug：高血量生物被当作鱼秒杀 | `Update` 鱼类目标检查调用 `IsLeviathanCreature(targetCreature, null)`，把 `LiveMixin` 传成 `null`，跳过 `maxHealth >= 900` 判定；导致其它模组高血量生物（或未在硬编码名单里的原版高血量生物）在 16 m 内被 `KillPreyCreature` 直接 10000 伤害 + `Kill` | 把目标的 `LiveMixin`（`targetCreature.liveMixin ?? GetComponent<LiveMixin>()`）传给 `IsLeviathanCreature`，与 `OnTouchTarget` 路径一致 | 恢复方法原本的“利维坦类不捕食”判定 |
| 性能：物理检测每次分配 `Collider[]` | `IsVehicleAttackable` 每帧多次（抓取/追踪/LastTarget 校验）调用 `Physics.OverlapSphere(pos, 14f, -1, Collide)`；0.65 s 一次的 85 m 狩猎扫描同样每次分配大数组 | 改用实例复用缓冲 + `Physics.OverlapSphereNonAlloc`（14 m 用 64 格、85 m 用 256 格）；缓冲满载时回退到原 `OverlapSphere` 保证不丢目标。层遮罩（-1）与 `QueryTriggerInteraction.Collide` 不变 | 消除热路径与周期扫描的 GC 垃圾 |
| 性能：`Update` 热路径重复 `GetComponent` | 每帧最多 4 次 `GetComponent<LastTarget>()`，扫描/攻击/撤退路径反复 `GetComponent<SwimBehaviour>()`；`Start` 里还赋了一个从未使用的 `_locomotion` | `Start` 缓存 `_lastTarget`、`_swimBehaviour` 字段并复用；删除未使用的 `_locomotion` 字段与 `GetComponent<Locomotion>()` | 减少每帧组件查找与死代码 |
| 健壮性小修 | `VoidmawIgnoreStaticCollision` 直接使用 `targetCollider` / `collision.collider`；`AttackPlayer` 多次直接访问 `mouthTransform.position` | 加入空值保护；`AttackPlayer` 无 `mouthTransform` 时回退 `transform.position`（与其它路径一致）；`CheckDockingBays` 提取为静态方法 | 防御性修复，不改变正常路径行为 |
| 简体中文本地化 | 只有硬编码英文 + 波兰语语言行，无语言文件 | 新增 `language/Chinese (Simplified).json` + `English.json`（17 条键一致）、`LocalizationRegistrar.cs`；中文覆盖生物名/tooltip/百科全文（6 节）与全部选项/标题 | 中文显示 |
| Mods 选项中文 | `[Menu]` / `[Toggle]` 直接显示英文 | 6 个开关加 `LabelLanguageId` / `TooltipLanguageId`，标题用 `AddHeadingLocalizePatch` 前缀翻译；`Harmony` 补丁应用包 `try/catch`，失败仅警告不影响生物注册 | 中文选项页且不影响其它模组选项 |
| 反编译归一化 | ILSpy 产物含 `((T)(ref x))`、`(Object)(object)`、`_002Ector`、`//IL_xxxx`、编译器状态机嵌套类等 | 手工还原为等价 C#：`VoidmawAsset.<ModifyPrefab>d__4` → `ModifyPrefab` 迭代器、`VoidmawAttackBehavior.<RestoreCollisionsDelayed>d__46` → 协程；枚举改具名值（已逐一核对当前游戏程序集数值）；`(ForceMode)2` **保留原数值**（本游戏 `UnityEngine.ForceMode` 定义为 `Force=0, Impulse=1, VelocityChange=2, Acceleration=5`，与常规 Unity 不同，不能换成 `Acceleration`） | 按真实程序集重编译 0 错误 0 警告，行为与原值一致 |

**没动的**（原因：没有运行日志证明这些路径有故障，最小必要改动）：

- 所有玩法数值：生命 8500、所有 ECC 模板参数、扫描 5 s、咬玩家 33 / 8.5 s、抓取 3.2 s 与伤害公式、独眼巨人 13 口击杀、捕食 10000 伤害与 30 s 冷却、
  速度上限 22、所有距离阈值与侵略阈值、5 个生成点坐标、咆哮间隔。
- `CreatureTemplate` 构造器的 `15000f` 参数（紧接着被 `LiveMixinData` 的 8500 覆盖）按上游原样保留。
- 模型对齐逻辑、CapsuleCollider / 嘴部触发器 / 颚部碰撞体参数、材质贴图与着色参数、TrailManager 参数、所有骨骼链与动画系数。
- 资源文件：`Assets/voidmaw_bundle`（42.01 MB）、`Assets/voidmaw.pda.png`（7.65 MB）、`Assets/roar.wav`（0.52 MB）逐字节未改，只从
  `work/original/` 复制进 release 包。
- 英文百科原文与波兰语显示/百科原文，`PrefabInfo.WithTechType(..., unlockAtStart: true)` 的开局解锁语义。
- `CyclopsHitCounts` 静态字典（仅记录被咬过但未死的独眼巨人号实例 ID，最多一个实例一条）保留上游实现。
- Nautilus 的 1.0.0.56 对 toggle tooltip 不显示的问题属于 Nautilus 自身限制，未打补丁绕过。

## 目录

```
VoidmawLeviathan/
├── README.md
├── src/VoidmawLeviathan/
│   ├── VoidmawLeviathan.csproj
│   ├── Plugin.cs                       # 入口：加载语言、选项、资源包并注册生物
│   ├── ModConfig.cs                    # Nautilus ConfigFile + Mods 选项（6 个开关）
│   ├── VoidmawAsset.cs                 # ECC CreatureAsset：模板、Prefab、材质、PDA、音效、生成点
│   ├── VoidmawAttackBehavior.cs        # 载具抓取/玩家咬击/独眼巨人号/捕食与扫描
│   ├── VoidmawSpineDynamics.cs         # 脊柱、触须、鳍与颌骨程序动画
│   ├── VoidmawMouthTrigger.cs          # 嘴部触发器
│   ├── VoidmawIgnoreStaticCollision.cs # 与地形/静态碰撞体忽略碰撞
│   ├── VoidmawStaticObstacleAvoidance.cs
│   ├── Localization/
│   │   ├── LocalizationRegistrar.cs    # 读取 language/，只注册非英文语言
│   │   └── OptionsLocalization.cs      # AddHeading 标题翻译前缀
│   └── language/
│       ├── English.json
│       └── Chinese (Simplified).json
└── work/
    ├── original/                       # 上游压缩包解压（含大资源，不入库）
    ├── decompiled/                     # 反编译参考（不入库）
    └── package.py                      # 组装 release/虚空巨口利维坦_Nautilus_v1.0.3.zip
```
