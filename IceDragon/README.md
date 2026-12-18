# Ice Dragon（冰龙）

在 4546B 新增冰龙利维坦（成体 / 幼体 / 卵）、冰果树与冰果、冷冻卤水碎片，以及带独立水体参数、天空、音乐与剧情语音的 **Icebergs（冰山）生态区**。

> 来源：反编译自上游 `Ice Dragon Mod` v1.2.0 成品 DLL（`plugins/IceDragon/IceDragon.dll`），按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass）+ BepInEx 5.4.23 + Nautilus 1.0.0.56 + ECCLibrary 重新编译。依赖 **BepInEx 5.4.23** + **Nautilus**（`com.snmodding.nautilus` ≥ 1.0.0.56）+ **Kallies Prop Pack**（`com.lee23.kalliesproppack` ≥ 1.3.6）+ **ECCLibrary**（`com.lee23.ecclibrary` ≥ 2.2.5）。

| 项 | 值 |
|---|---|
| 中文名 | 冰龙（模组）／冰龙利维坦（生物） |
| 英文名 | Ice Dragon Mod |
| 版本 | 1.2.0（保持上游版本号） |
| 作者 | 上游 DLL 未署名；插件 GUID 为 `com.trp.icedragon`，依赖 lee23 的 Kallies Prop Pack / ECCLibrary |
| 插件 GUID | `com.trp.icedragon` |
| 程序集 / DLL | `IceDragon.dll` |
| 依赖 | Nautilus `com.snmodding.nautilus` ≥ 1.0.0.56、Kallies Prop Pack `com.lee23.kalliesproppack` ≥ 1.3.6、ECCLibrary `com.lee23.ecclibrary` ≥ 2.2.5（均为硬依赖） |

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/IceDragon/
├── IceDragon.dll
├── Assets/
│   ├── icedragonassets              # 上游资源包，原样未改动（43.9 MB）
│   ├── icedragonassets.manifest
│   ├── StandaloneWindows64
│   └── StandaloneWindows64.manifest
├── Localization/
│   ├── Chinese (Simplified).json    # 简体中文（17 条）
│   └── English.json                 # 上游英文键表（17 条）
├── Structures/
│   └── IcebergBiome.structure       # 冰山生态区 384 个固定生成点（原样未改动）
└── LICENSE.txt
```

前置：**Nautilus**、**Kallies Prop Pack**、**ECCLibrary**。本模组没有 BepInEx 配置文件、没有 Nautilus Mods 选项页、没有 `Configurations/*.json`；所有参数均为源码内常量/字段（见下）。

## 玩法与参数

所有内容都由 `Structures/IcebergBiome.structure` 的 **384 个固定实体点位**（52 种 classId；坐标范围 x −463～−271、y −111.6～19.9、z 967～1117）与 Nautilus 生成/剧情接口注册，**没有随机生态区生成器（LootDistribution）**，也没有任何手持制作配方或工作台蓝图。生态区名称为 `Icebergs`（水体参数按温度 1°C 的极寒环境配置）。

### 生物：冰龙利维坦

| 项 | 成体 `IceDragon` | 幼体 `IceDragonBaby` |
|---|---|---|
| 扫描解锁 | 扫描 **8 秒** → 解锁百科条目 `IceDragon`（路径 `Lifeforms/Fauna/Leviathans`，配图 `IceDragonEncyFramed` / `IceDragonPopup`） | 不可扫描 |
| 模型 / 图标 | `IceDragonPrefab` | `IceDragonBaby` / `IceDragonBabyIcon` |
| 背包尺寸 | 默认 | 5×4 |
| BehaviourType / EcoTargetType / 基础生命 | Leviathan / Leviathan / 8000 | 同左 |
| 质量 / BioReactorCharge | 1500 / 1000 | 550 / 1000 |
| 游速 / 追击速度 / 最大速度 | 16 / 22 / 18 | 4 / 6 / 1.4 |
| CellLevel / 视线 FOV | Far / −0.9 | Medium / −0.9 |
| 游动参数 | SwimRandom `(0.3, 16, (33,2,33), 3.5, 1, true)`；SwimBehaviour 0.3；Locomotion `(12, 0.15, 1, 0, true, false, false)`；AvoidTerrain `(0.7, 16, 30, 30, 0.5, 10)`；AvoidObstacles `(0.69, 16, true, 10, 10, 2, 1, 0, 10)`；AnimateByVelocity `(18, 30, 3, false, 3)`；StayAtLeash `(0.74, 16, 90, 1, 3)`；FleeOnDamage `(0.35, 16, 400, 2, 5, 1)` | SwimRandom `(0.3, 4, ...)`；AvoidTerrain 无；AvoidObstacles `(0.69, 4, false, 3, 3, 2, 1, 0, 10)`；AnimateByVelocity `(1.4, ...)`；StayAtLeash `(0.74, 4, 25, 1, 3)`；FleeOnDamage `(0.35, 4, 400, 2, 5, 1)` |
| 攻击/载具数据 | AggressiveToPilotingVehicle `(40, 0.3, 1)`；AttackCyclops `(0.83, 22, 140, 0.4, 4, 0.01, 0.6)` | 无 |
| 行为 LOD / 重生 | `(1000, 2000, 5000)` / Respawn `(false, false, 300)` | 同左 |
| 寒冷免疫 | `DamageModifier`：`DamageType.Cold` × 0 | 同左 |
| 感染 | `CanBeInfected = false`；若安装 `com.lee23.theredplague` 额外挂 `InfectedMixin` | 同左 |
| 水族箱（ACU） | — | `WaterParkCreatureData`：初始 0.1、最大 0.3、外部 0.8、成长 4 天、不可外部拾取、可繁殖、卵 ClassID `IceDragonEgg` |

**攻击行为**

- **追猎（`IceDragonAttack`）**：优先级 0.75、游速 22、攻击阈值 0.6、持续 10–17 秒、暂停 13 秒、记忆目标 15 秒、`resetAggressionOnTime = true`、`minActionCheckInterval = 2`。成体每次进入攻击表演且距上次语音 ≥ 6 秒时播放 `Snarl` 并封锁空闲语音 10 秒。
- **近战（`IceDragonMeleeAttack`，成体）**：咬击阈值 0.2、间隔 3 秒、普通咬 0.5 秒 / 下咬 1.5 秒、对生物/玩家伤害 100、对潜艇（`SubControl`）伤害 240、每次咬击减 0.4 侵略值；触发需存活、侵略 ≥ 0.5、距上次咬击 ≥ 3 秒，且从龙到目标的射线不能被地形/其它生物阻挡。命中玩家会检查是否能直接击杀（伤害 ≥ 当前生命时触发 `reaper_attack` 过场，0.8 秒后造成 `biteDamage × 2 = 200` 伤害）；非致命则走正常 100 伤害（下咬命中玩家延迟 0.84 秒结算）。可咬小型/中型鱼和鲨鱼（`CanEat` 保留但未调用）。上颚触发区 `AttackTrigger`，下颚 `LowerAttackTrigger`。
- **抓取载具（`IceDragonGrab`，成体）**：可抓海蛾号、海虾号及任意 `Vehicle`（下颚不触发载具抓取）。抓取期间每秒对载具造成 **17** 点普通伤害，对正在驾驶该载具的玩家每 **0.4 秒**造成 1 点寒冷伤害，持续 **9.33 秒**后自动松开；松手后 **10 秒**内不能再次抓取（`GetCanGrabVehicle`）。海虾号被抓时播放 `reaper_attack` 动画并进入过场状态；抓取时播放 `IceDragonVehicleAttack` 并开启 `SeaGlide` 尾迹改成的冷气粒子（最多 60 粒）。载具受到 `Poison` 或 `Electrical` 伤害时立即松口。
- **远程冰弹（`IceDragonRangedAttack`）**：优先级 0.9、游速 16（幼体 4）、侵略阈值 0.5、攻击 4–7 秒、暂停 14 秒、记忆 8 秒、`minActionCheckInterval = 3`；最小距离 12（幼体 5）、最大施法距离 100（幼体 50）；`castDelay = 1`、`chargeTime = 1`、`castProjectileInterval = 15`、单次最多 1 发、散布 0；弹速 **120**、出手延迟 **1.25 秒**；抓取载具时 `Evaluate` 返回 0（不发射）。弹体 `IceDragonProjectile` 伤害 **40**、最长存活 10 秒；命中活体或碰撞冲量 > 4 时碎裂：半径 7（幼体 1）冻结周围刚体/生物，生成由 `Fracture` 子物体刚体转换来的 `FrozenBrineFragment` 可拾取物（爆炸力 400、半径 15、向上系数 0），40 米内播放 `IceDragonProjectileShoot`/`IceProjectileShatter` 音效，特效 20 秒后销毁。
- **冻结（`FreezeEntity` / `IceCubeFreezeAnimator`）**：用 `Kallies_GlacialRock_2_Transparent` 生成冰块（移除 MeshCollider / PrefabIdentifier / LargeWorldEntity / ConstructionObstacle），动画总长 **11.75 秒**（0.75 秒膨胀 → 保持到 6.75 秒 → 5 秒融化；3.5 秒起淡出，0.001→0.999）。被冻结的刚体设为 kinematic、生物 Animator 速度归零并发送 `OnFreezeByStasisSphere`，解冻时恢复并发送 `OnUnfreezeByStasisSphere`。冻结玩家时冰块生成在镜头前方 0.15 米、缩放 1、动画速度 2.5，玩家进入过场状态，每 0.4 秒受 1 点寒冷伤害，4.7 秒后销毁组件恢复；普通物体按碰撞体包围盒最大边缩放对应冰块。幼体、玩家（步行状态）、带 `VFXSchoolFish` 的鱼群、带 `IceDragonAttack` 的成体不会被冻结。
- **幼体**：`BabyIceDragonAggression`：免疫玩家与玩家载具目标；`BabyIceDragonDontRoarInAcu` 在水族箱内关闭语音；`BabyIceDragonTailUpdater` 按缩放 0.1–1 把尾速在 10–80 间插值；`MeleeAttack` 仅可咬生物（`biteInterval = 2`、`biteDamage = 100`，不可咬玩家/载具/潜艇），咬击音 `IceDragonBabyBite`。成体/幼体语音间隔分别为 20–30 秒 / 45–65 秒、`farThreshold = 50`、`animatorTriggerParam = "roar"`；幼体受伤音 `IceDragonFlinch`。
- **冰龙卵 `IceDragonEgg`**：4×4 背包、图标 `IceDragonEggIcon`、`EggTemplate`：孵化出 `IceDragonBaby`、孵化时间 **2.8**、质量 100、最大生命 3500、CellLevel `Medium`、在大型水族箱/普通水族箱均占 **2 层**（`EggGadget(prefab, 2)`）；同时注册未发现态 TechType（`SetUndiscoveredTechType`）并设置拾取音 `event:/loot/pickup_egg`；材料颜色 `(1.5,1.5,1.5)`、`_Shininess 6`、`_SpecInt 2.5`、`_Fresnel 0`、`_EmissionLM(_Night) 0.01`、`_GlowStrength 3`、`_GlowStrengthNight 2`、`_IBLreductionAtNight 0.9`。

### 植物与物品

- **冰果树 `IceFruitTree`**（CloneTemplate `HangingFruitTree`，背包 2×2，图标 `SpriteManager.Get(TechType.HangingFruitTree)`）：
  - 扫描 **4 秒** → 百科条目 `IceFruitTree`（`Lifeforms/Flora/Exploitable`，配图 `IceFruitTreeEncyFramed` / `IceFruitTreePopup`）。
  - 把灯笼树模型/果实替换为资源包中的 `iceTreeMainTexture`、`iceTreeFruitLeafMain`、`iceTreeFruitLeafMainSpec`、`iceTreeFruitLeafMainIllum` 贴图，果实的 `PickPrefab.pickTech = IceFruit`。
  - **温度要求**：`FruitPlantTemperatureRequirement` 每 **10 秒**检查 `WaterTemperatureSimulation`：水温 **< 10°C** 才启用结果（`fruitSpawnEnabled = true`），≥ 10°C 关闭结果并把下一次结果时间推后一个 `fruitSpawnInterval`；温度过高时准星提示 `IceFruitTreeTooHot`（`%temp%` 替换为当前温度，图标 HandDeny）。
  - **生长补丁**（`GrowingPlantPatches` 前缀挂 `GrowingPlant.GetProgress` / `OnHandHover`）：冰果树在水温 **> 10°C** 时生长进度锁定为 **0.4**（40%），准星显示 `IceFruitTreeTooHot` 并隐藏原版悬浮提示。
- **冰果 `IceFruit`**（CloneTemplate `HangingFruit`，背包 2×2，图标 `IceFruitIcon`，背景 `BackgroundType.PlantAir`）：`Eatable` 水 **+15**、食物 **+3**、`kDecayRate = 0.001`；`Plantable.plantTechType = IceFruitTree`，`Plantable.model` 使用冰果树的成长模型；`Survival.Eat` 后置补丁：吃到带 `Plantable` 且 `plantTechType == IceFruitTree` 的物品（即冰果）时玩家受到 **1 点寒冷伤害**（实现"低温体验"警告）。
- **冷冻卤水碎片 `FrozenBrineFragment`**：背包默认、图标 `FrozenBrineFragmentIcon`、`Eatable` 食物 **+6**、水 **−4**、不腐坏（`decomposes = false`）；`Pickupable`、`Rigidbody.isKinematic = true`、`WorldForces(10, 1, 1, false)`；吃下时 `Survival.Eat` 后置补丁回复 `FrozenBrineItem.health = 10` 点生命。实现 `IPropulsionCannonAmmo`：可被推进炮握持/发射（`GetAllowedToGrab/Shoot = true`）；命中（`OnImpact`）销毁自身，5 米范围内冻结目标，40 米内播放 `IceDragonProjectileShoot` 爆炸音。结构里固定放置 4 个，也是冰弹碎裂产物的拾取物。
- **北极海带变体**：`Arctic_kelp_dense_01`（Kallies 模板 `ee1baf03-0560-4f4d-ad29-13a337bef0d7`）、`Arctic_kelp_dense_02`（`9bfe02bd-60a3-401b-b7a0-627c3bdc4451`）、`Arctic_kelp_young_01`（`1fd4d86f-3b06-4369-945c-ca65f50b4800`），将材质 `_Color` 设为 `(6, 2, 0)`、`_SpecColor` 设为 `(15, 0, 0)`；没有语言条目，仅作为冰山生态的植物装饰/生成点实体。

### Icebergs 生态区与剧情

- **水体**：`BiomeUtils.CreateBiomeSettings(absorption (10,5,4), scattering 1.5, scatteringColor (0,0.571,0.745,1), murkiness 0.5, emissive (0.099,0.287,0.396,1), emissiveScale 0.2, startDistance 50, sunlightScale 0.8, ambientScale 1, temperature 1)`。
- **天空 / 音乐 / 体积**：天空 `SkyMountains`；音乐 `IceSpikes`（`IceSpikesMusic`，`InteriorState.Always`）；大气体积 `AtmosphereVolumeTemplate(info, VolumeShape.Sphere, "Icebergs", priority 10, CellLevel.VeryFar)`，TechType `IcebergsBiomeSphereVolume`。
- **控制台传送点**：`ConsoleCommandsHandler.AddBiomeTeleportPosition("icebergs", (-339, 0, 1046))`（Nautilus 生态区传送命令的 `icebergs` 位置）。
- **剧情目标**：`StoryGoalHandler.RegisterBiomeGoal("IcebergsDiscovery", Story.GoalType.PDA, "icebergs", 2f, 0.5f)`（在 `icebergs` 停留 2 秒，延迟 0.5 秒触发）；触发时通过 PDA 语音日志 `IcebergsDiscovery` 播放 `IceSpikesDiscoveryPDA`（图标 `LogIcon-PDA`，语音总线 `bus:/master/SFX_for_pause/all_no_pda_pause/all_voice_no_pda_pause/aI_voice`），文本含 `<delay>/<duration>` 时间轴标记。
- **结构内容（`Structures/IcebergBiome.structure`）**：384 个实体；其中 `IceDragon` ×1、`IceDragonEgg` ×1、`IceFruitTree` ×5、`IceFruit` ×2、`FrozenBrineFragment` ×4、`IcebergsBiomeSphereVolume` ×1、`Arctic_kelp_dense_01` ×4、`Arctic_kelp_dense_02` ×1、`Arctic_kelp_young_01` ×3；其余 187 个 `Kallies*` 道具与 175 个 GUID ClassID 预制体来自依赖 **Kallies Prop Pack**（冰川岩石/尖塔、珊瑚礁、植被等）。每个生成点都把它在 JSON 中的 `id` 写回实体 `UniqueIdentifier.Id`，并带原位置/旋转/缩放。

### 音频

`ModAudio` 从资源包注册全部 FMOD 声音（未改动）：

| FMODAsset id | 音频文件（资源包内） | 3D 最小–最大距离 | 总线 |
|---|---|---|---|
| `IceDragonRoar` | `icedragon_new_roar_1..5`（随机多音） | 10–400 | 默认混响总线 |
| `IceDragonBabyRoar` | `icedragon_new_roar_1..5` | 5–80 | 默认混响总线 |
| `IceDragonSnarl` | `icedragon_snarl1..4` | 10–120 | 默认混响总线 |
| `IceDragonFlinch` | `ice_dragon_baby_flinch_01..03` | 3–20 | 默认混响总线 |
| `IceDragonBite` | `icedragon_bite` | 10–40 | 默认混响总线 |
| `IceDragonBabyBite` | `icedragon_bite` | 4–20 | 默认混响总线 |
| `IceDragonShootIce` | `IceDragonProjectileShoot` | 8–100 | `AudioUtils.BusPaths.UnderwaterCreatures` |
| `IceDragonProjectileShoot` | `IceProjectileShatter` | 5–40 | `AudioUtils.BusPaths.SFX` |
| `IceDragonVehicleAttack` | `IceDragonVehicleAttack` | 8–70 | `AudioUtils.BusPaths.SFX` |
| `IceSpikesMusic` | `IceSpikes` | 2D 音乐，淡出 3 秒 | `AudioUtils.BusPaths.Music` |

### 解锁条件与制作

- **无工作台/制造机配方、无蓝图、无 `CraftTreeHandler` / `KnownTech` 解锁条目、无建造菜单物品**。全部 TechType 以 `unlockAtStart: false` 注册。
- 唯一可扫描条目：`IceDragon`（8 秒，成体）与 `IceFruitTree`（4 秒），都只解锁对应 PDA 百科，不解锁配方。
- 获取方式：直接前往 Icebergs 生态区结构点位——成体冰龙 1 只、冰龙卵 1 个（可在 2 层水族箱孵化出幼体）、冰果树 5 棵（定期结出冰果，可采摘或作为种子重新种植）、冰果 2 个、冷冻卤水碎片 4 个（冰龙冰弹碎裂也会掉落）。

### 可调参数与配置项

**配置项：无。** 没有 BepInEx `ConfigFile`（cfg 键）、没有 Nautilus Mods 选项项、没有上游 JSON 配置；下表列出全部硬编码在源码字段/常量里的可调数值（修改需重新编译）：

| 位置 | 参数 | 数值 |
|---|---|---|
| `IceDragonPrefab` | 成体/幼体质量、游速、追击速度、最大速度 | 1500 / 550；16 / 4；22 / 6；18 / 1.4 |
| `IceDragonPrefab` | 基础生命、BioReactorCharge、EyeFOV、CellLevel | 8000、1000、−0.9、Far / Medium |
| `IceDragonPrefab` | 侵略：`aggressionPerSecond` / `maxRangeScalar` / `maxSearchRings` | 1.6 / 150 / 3（曲线 `MaxRangeMultiplierCurve`、`DistanceAggressionMultiplierCurve`；`AggressiveWhenSeePlayer.playerAttackInterval = 10`） |
| `IceDragonPrefab` | 语音间隔、`farThreshold` | 20–30 秒 / 45–65 秒、50 |
| `IceDragonPrefab` | 仇恨减伤（DamageModifier 寒冷倍率） | 0 |
| `IceDragonPrefab` | `IceDragonAttack` 时长/间隔/阈值 | 0.75 优先级、阈值 0.6、10–17 秒、暂停 13、记忆 15、检查间隔 2 |
| `IceDragonGrab` | `damagePerSecond` / `duration` / 抓取冷却 / 玩家伤害间隔 | 17 / 9.33 秒 / 10 秒 / 1 点每 0.4 秒 |
| `IceDragonMeleeAttack` | 咬击阈值/间隔/时长/伤害/减仇恨 | 0.2 / 3 秒 / 0.5 秒 / 1.5 秒、100、240、0.4 |
| `IceDragonRangedAttack` | `launchVelocity` / `shootDelay` | 120 / 1.25 秒 |
| `IceDragonRangedAttack`（Prefab 设定） | 优先级、攻击时长、暂停、记忆、距离、攻击类型 | 0.9、4–7、14、8、最小 12/5、最大 100/50、间隔 15、单发 1 |
| `IceProjectile` | `damage` / `maxLifeTime` / `fractureDespawnDelay` / 冻结半径 | 40 / 10 秒 / 20 秒 / 7（幼体 1） |
| `IceProjectile` | 碎片爆炸力 / 半径 / 向上系数 | 400 / 15 / 0 |
| `FreezeEntity` / `IceCubeFreezeAnimator` | 动画总长 / 膨胀 / 保持 / 融化 / 淡出起始 / 玩家动画倍率 | 11.75 / 0.75 / 6 / 5 / 3.5 秒 / 2.5 |
| `FreezeEntity` | 玩家冻结时长 / 伤害间隔 / 单次伤害 | 4.7 秒（总长 × 0.4）/ 0.4 秒 / 1 寒冷 |
| `IceDragonEgg` | 孵化时间 / 质量 / 最大生命 / 水族箱层数 / 背包 | 2.8 / 100 / 3500 / 2 / 4×4 |
| `IceFruit` | 水 / 食物 / 腐坏率 / 食用伤害 | +15 / +3 / 0.001 / 1 寒冷 |
| `FrozenBrineFragment` | 食物 / 水 / 治疗效果 / 冻结半径 | +6 / −4 / +10 生命 / 5 米 |
| `IceFruitTree` / `FruitPlantTemperatureRequirement` / `GrowingPlantPatches` | 生长温度阈值 / 失败进度 / 检查间隔 | 10°C / 0.4（40%）/ 10 秒（`FailedGrowthPlantPercent = 0.4`，`maxGrowthTemperature = 10`） |
| `IcebergBiome` | 水体散射/浑浊/发光/起始距离/阳光/环境光/温度 | 1.5 / 0.5 / 0.2 / 50 / 0.8 / 1 / 1（`temperature = 1`） |
| `StoryRegistration` | 生态区任务停留时间 / 延迟 | 2 秒 / 0.5 秒 |

## 修掉的 bug 与加固

> 说明：本环境未安装也不含该模组的上游运行日志（`LogOutput.log` 中没有 `icedragon` 记录），以下按代码审查与真实程序集编译结果列出；没有发现需要改写玩法数值的上游逻辑 bug。

### 1. 依赖版本门槛高于当前 Nautilus（会导致插件整体不加载）

上游 `[BepInDependency("com.snmodding.nautilus", "1.0.0.57")]` 要求 Nautilus **≥ 1.0.0.57**，而当前环境安装的是 **1.0.0.56**；BepInEx 会因硬依赖版本不足直接跳过整个插件。本版改为 `"1.0.0.56"` 并用 1.0.0.56 真实程序集编译通过（源码未使用 1.0.0.57 新增 API）。

### 2. Harmony 补丁注册与温度查询缺少保护

- `Plugin.Awake` 的 `Harmony.CreateAndPatchAll` 原先没有异常保护：任一补丁类失败会中断 `Awake`，后续等待屏加载任务不会注册，整个模组无内容。本版包 `try/catch`，失败只记一条 `LogError`。
- `GrowingPlantPatches`（两个前缀）与 `FruitPlantTemperatureRequirement.WaterTemperatureCheck` 直接访问 `WaterTemperatureSimulation.main`；在主世界模拟尚未就绪/已销毁时可能抛空引用。本版增加 `main == null` 保护：前缀返回 `true` 交回原版、温度检查直接返回，不改变正常运行结果。

### 3. 编译期移植修复（非玩法改动）

- 上游用 publicized 程序集编译，直接读写 `FruitPlant.initialized` / `Initialize()`、`GrowingPlant.plantTechType` / `grownModelPrefab`、`AggressiveWhenSeeTarget.creature`、`CreatureAction.creature` / `minActionCheckInterval` 等私有成员；本版统一改为 `GameAccess` 中的 `AccessTools.FieldRefAccess` / 缓存 `MethodInfo`（首次初始化一次，运行时无反射开销）。
- `ECCLibrary` 实际程序集中 `AggressiveWhenSeeTarget.GetAggressionTarget` 与 `RangedAttackLastTarget.Cast` 为 `protected`，本版重写改为 `protected override`（IL 虚槽一致）。
- 反编译产物中的 `(Type)(ref x)`、未限定嵌套类型（`WaitScreenHandler.WaitScreenTask`、`PDAScanner.EntryData`、`MaterialUtils.MaterialType`、`EcoRegion.TargetFilter`、`LargeWorldEntity.CellLevel`、`CraftData.BackgroundType`、`WaterscapeVolume.Settings`、`BiomeHandler.SkyReference`、`FMODGameParams.InteriorState`、`AtmosphereVolumeTemplate.VolumeShape` 等）已全部还原为真实嵌套类型；编译器的迭代器状态机嵌套类已改为等价的 C# `yield` 迭代器。

## 与上游 1.2.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **程序集 / 版本 / GUID** | `IceDragon.dll` v1.2.0，`com.trp.icedragon`，`Ice Dragon Mod` | 相同（不改版本号、不改 DLL 名、不改 GUID） |
| **Nautilus 依赖版本** | `com.snmodding.nautilus` ≥ `1.0.0.57` | ≥ `1.0.0.56`（适配当前安装版本，见上） |
| **编译方式** | 上游源码编译（publicized 引用） | 反编译后按真实程序集重新编译；业务类一一对应，仅新增内部 `GameAccess` 辅助类 |
| **迭代器实现** | 编译器状态机嵌套类 | 等价 `yield return` 迭代器（逻辑与返回时序保持一致） |
| **枚举字面量** | 数值强转如 `(DamageType)10`、`(Button)44`、`(CellLevel)1` | 还原为核对过数值的枚举名（`DamageType.Cold`、`GameInput.Button.None`、`LargeWorldEntity.CellLevel.Medium` 等） |
| **Harmony 补丁保护** | `PatchAll` 无保护；温度查询无判空 | `PatchAll` 包 `try/catch`；`WaterTemperatureSimulation.main` 判空（正常路径行为不变） |
| **日志** | 启动 1 条 `LogInfo` + 结构注册 2 条 `LogInfo` + 失败时 Error/Warning | 保留启动 1 条 `LogInfo`、结构注册汇总 1 条 `LogInfo`，以及必要 Error/Warning；删除 `"Registering structures from '<路径>'"` 路径日志 |
| **版本检测 / 网络** | DLL 内没有游戏版本、模组版本或联网检查，也没有刷屏日志 | 未引入任何版本检测/联网请求；保留原有的可选 Red Plague 安装检测（仅决定是否给冰龙挂 `InfectedMixin`，不读版本号、不打印日志） |
| **本地化** | 仅 `Localization/English.json`（17 条） | 原样保留 `English.json`，新增 `Localization/Chinese (Simplified).json`（17 条，key 完全一致，简体中文） |
| **资源与数据文件** | `Assets/icedragonassets`（43.9 MB）+ manifest/辅助文件、`Structures/IcebergBiome.structure`（384 实体） | 原样保留、未改动、未写入 `src/`；打包时从 `work/original/` 直接复制 |
| **玩法数值 / 配方 / 解锁** | 成体/幼体/卵、冰果树/冰果、冷冻卤水、Icebergs 生态区、剧情与音频 | 全部按上游基线保留，未改数值、未加配方/蓝图/配置项 |
| **死代码** | 未引用的生命周期方法/常量（如 `IceDragonMeleeAttack.TryEat`、`FrozenBrineFragment` 静态字段等） | 按类型清单与最小改动原则保留，不删业务成员 |

**没动的**：所有 prefab/资源包/结构文件与音频（只读复制）；所有伤害、速度、血量、生成概率、温度阈值、工具提示与百科文本（英文原文件未改）；`RedPlague` 兼容分支；Nautilus 自定义 `PrefabInfo`/`EggTemplate`/`EggGadget` 等注册顺序；`ModAudio` 声音混合总线与 FMOD 参数。原因：没有运行日志证明这些路径有故障，且用户要求最小必要改动。

## 目录

- `src/IceDragon/`：C# 源码、`IceDragon.csproj`、`Localization/`（English + Chinese (Simplified)）
- `work/package.py`：打包脚本（DLL + `work/original` 中的 Assets/Structures + 语言文件 + LICENSE → `release/冰龙_Nautilus_v1.2.0.zip`，不打包源码）
- `work/original/`：上游原包解压（不入库，含 43.9 MB 资源包）
- `work/decompiled/`：反编译参考（不入库）
