# 暗影潜行利维坦（The Shadow Stalker Leviathan）

在 4546B 深海加入两只巨型利维坦：**暗影潜行利维坦**（120 米，9,000 HP，栖息于大堡礁 / 熔岩区 / 库什区）与死区的 **虚空泰坦**亚种（240 米，18,000 HP，蓝黑伪装、只露蓝色发光双眼、对视 5 秒触发攻击）；附带 18 号逃生舱、潜行者水晶 / 鳞片、生物制造机、水晶刀、鳞甲潜水服与完整 PDA 剧情（求救语音、首见警告、百科词条）。

> 来源：反编译自上游 **V3.1** 压缩包内成品 DLL `ShadowStalkerLeviathan.dll`（228 KB；DLL 元数据里的插件版本号写的是 `1.3.0`，`manifest.json` / `mod.json` 也为 `1.3.0`，而压缩包命名与任务约定为 **3.1**，本版统一为 3.1）。
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass / UnityEngine.* / Unity.Addressables / Unity.ResourceManager）+ BepInEx 5.4.23 + Nautilus 1.0.0.56 重新编译；不依赖 ECCLibrary。
> 行为基线为成品 DLL；本版为最小必要修复 + 性能优化 + 日志清理 + 简体中文本地化（含 PDA 文本与物品名称）。

| 项 | 值 |
|---|---|
| 中文名 | 暗影潜行利维坦 |
| 英文名 | The Shadow Stalker Leviathan |
| 版本 | 3.1（保持任务 / 压缩包版本号） |
| 作者 | boberitator 345 |
| 插件 GUID | `com.subnautica.shadowstalkerleviathan` |
| 程序集 / DLL | `ShadowStalkerLeviathan.dll`（220 KB） |
| 依赖 | **Nautilus** `com.snmodding.nautilus`（硬依赖，BepInDependency）；运行环境 BepInEx 5.4.23.x（含 0Harmony） |
| 生物 ClassID / TechType | `ShadowStalkerLeviathan`（`spawn ShadowStalkerLeviathan` / 控制台命令见下） |
| 配置 / 选项 | 无 BepInEx cfg、无 Nautilus Mods 选项页、无 `Configurations/*.json`；所有数值均为 `CreatureConfig` 常量或代码内字面量 |

## 安装

需要 BepInEx 5.4.23.x 与 **Nautilus**（1.0.0.56 实测，其他 1.0.x 理论上兼容）。把压缩包解压到 `BepInEx/plugins/`，得到：

```
BepInEx/plugins/ShadowStalkerLeviathan/
├── ShadowStalkerLeviathan.dll
├── assets/                 # 46 个上游资源（OBJ / PNG / WAV，约 30.4 MB），逐字节未改
├── language/
│   ├── English.json                 # 英文键表（26 条，不注册进 Nautilus English 行）
│   └── Chinese (Simplified).json    # 简体中文（26 条，键与 English.json 完全一致）
└── LICENSE.txt
```

- 没有 `manifest.json` / `mod.json` / `README_INSTALL.txt`（上游给模组管理器的元数据，运行时不需要，版本号也已过期）。
- 没有 `Config/`，也没有 `Configurations/*.json`；本模组不提供任何配置项或 Mods 选项页（见「玩法与参数」里的常量表）。
- 资源目录必须是**小写 `assets/`**（代码里写死 `Path.Combine(ModDirectory, "assets")`，包里保持上游的小写目录名）。

## 玩法与参数

### 1. 生物：暗影潜行利维坦（Shadow Stalker Leviathan）

| 项 | 值 |
|---|---|
| ClassID / TechType | `ShadowStalkerLeviathan` |
| 显示名 | 英文 `Shadow Stalker Leviathan`；中文 `暗影潜行利维坦` |
| 最大生命 | **9,000**（`CreatureConfig.MaxHealth`；`LiveMixinData`：不可焊接、可刀砍、死亡不销毁、不复活、`invincibleInCreative=false`） |
| 体长 / 质量 | 120 米 / 刚体质量 45,000 |
| 类型标记 | `EcoTargetType` 2045（Leviathan）、`VFXSurfaceTypes` 6、`WorldEntity` `CellLevel.Global`（100）、`cellLevel` 元数据 `100` |
| 解锁方式 | `PrefabInfo.WithTechType(..., unlockAtStart: true)`：**开局即解锁** TechType 蓝图（用于注册 / 扫描 / 控制台生成，无前置科技、无工作台配方）；`WorldEntityDatabaseHandler.AddCustomInfo` 注册世界数据库元数据 |
| PDA 百科 | 扫描 **8 秒**（`PDAHandler.AddCustomScannerEntry(TechType, 8f, true, "ShadowStalkerLeviathan")`）解锁词条 `ShadowStalkerLeviathan`，路径 `Lifeforms/Fauna/Leviathans` |
| 首次目击警告 | 0.2 s 周期检查：玩家在 200 m 内、4 个身体采样点有 1 个落在视野安全框（viewport 0.08–0.92）且在 30 m 内或视线无遮挡，累计 0.4 s 触发一次 PDA 语音日志 `ShadowStalker_FirstSighting_Warning` |
| 自然生成 | 见「自然生成」 |
| 控制台 | `shadowstalker` / `shadowstalkerleviathan` / `shadow_stalker` / `shadow_stalker_leviathan` / `spawn_shadowstalker` / `spawn_shadowstalker_leviathan`（Nautilus 命令，可选数量参数）；原始 DevConsole 也接受 `spawn shadowstalker leviathan` / `shadow stalker 2` 等写法（正则见下） |

**核心数值（`CreatureConfig` 常量）**

| 常量 | 值 | 说明 |
|---|---|---|
| `MaxHealth` / `VoidTitanMaxHealth` | 9000 / 18000 | 普通 / 虚空泰坦生命 |
| `SeamothDamage` / `PrawnSuitDamage` / `CyclopsDamage` / `PlayerDamage` | 70 / 70 / 200 / 85 | 普通个体对海蛾号 / 海虾号 / 独眼巨人号 / 潜水员伤害；虚空泰坦为 140 / 140 / 450 / 100（`ShadowStalkerMeleeAttack` 内按 `isVoidTitan` 取 2 倍或 100） |
| `AttackBiteRange` / `AttackCooldown` | 18 / 20 s | 咬击距离 / 普通个体咬击冷却 |
| `VoidTitanAttackCooldown` | 10 s | 虚空泰坦咬击冷却 |
| `NormalSwimSpeed` / `SprintChargeSpeed` / `StalkingSpeed` / `FlankOrbitSpeed` / `PostAttackRetreatSpeed` | 18 / 40 / 16 / 26 / 32 | 巡游 / 冲刺 / 潜行 / 侧翼 / 攻击后撤退速度 |
| `TurnSpeed` / `BankingFactor` / `MaxBankingAngle` | 2.2 / 0 / 0 | 转向与侧倾（侧倾已关闭） |
| `VisualFovAngle` / `VisualDetectRadius` / `FlashlightDetectRadius` | 220° / 200 / 200 | 视野角 / 视觉探测 / 目标开灯时探测（虚空泰坦视觉 420、开灯 500） |
| `PlayerDetectRadius` / `VehicleDetectRadius` / `CyclopsDetectRadius` | 200 / 200 / 200 | 玩家 / 载具 / 独眼巨人号基础探测；玩家奔跑（`movementSpeed>3`）时模块内为 140，潜行（`motorMode==2`）200 |
| `LoseTargetDistance` / `MaxTargetLostTime` / `TerritoryLeashRadius` | 220 / 12 s / 350 | 丢目标距离 / 丢失时间 / 领地拴绳半径 |
| `StalkDistance` / `AttackDistance` | 45 / 20 | 潜行绕后距离 / 近距攻击距离 |
| `PostAttackDisengageDistance` / `AttackCooldown` | 180 / 20 s | 攻击后脱离距离 / 咬击冷却 |
| `PushbackForceMultiplier` / `PredictiveSweepDistance` | 12 / 8.5 | 击退 / 预测扫描（部分为保留常量） |
| `ObstacleRaycastDistance` / `SideWhiskerDistance` / `MinSeafloorClearance` | 85 / 65 / 24 m | 触须避障射线 / 侧须 / 离海底最小净空 |
| `SurfaceCeilingDepth` / `MaxDivePitchAngle` / `MaxClimbPitchAngle` / `PitchLevelRate` | −55 / 38° / 58° / 1.2 | 上浮上限深度 / 下潜 / 上爬俯仰角 / 回平速率 |
| `AvoidanceTurnWeight` / `BreachingAirborne` 相关 | 2.2 / `WaterSurfaceLevel` 0、`AirborneGravity` 15、`AirborneAirDrag` 0.04、`WaterReentryDrag` 2.8、`BreachNoseDownTorque` 18 | 避障权重 / 跃出水面物理 |
| 摆尾动画 | `BaseWaveSpeed` 1.45、`WaveSpatialFrequency` 0.034、`MaxTailAmplitude` 4.8、`MaxTurnFlex` 6.2、`FinFlapAmplitude` 1.25、`VerticalSwellAmplitude` 0.72、`BreathingSwellAmplitude` 0.46、`JawSnapAngle` 26° | `SpineUndulationController` 程序动画 |
| 音频 | `DistantRoarDistance` / `RoarMaxAudibleDistance` 300、`RoarMuffleStartDistance` 250、`CloseRoarDistance` 85、`DistantRoarCooldown` 24、`CloseRoarCooldown` 10、`AttackDistance` 20 | 300 m 内可闻咆哮，250–300 m 开始水下闷音/低通；虚空泰坦最大可闻 480 m、闷音起点 380 m |
| 暗影/夜景 | `NightDepthThreshold` −220、`ShadowTransitionStartDist` 62、`ShadowFullSilhouetteDist` 92、`ShadowMaxVisibleDist` 245 | 潜行与夜行隐蔽表现（材质/眼睛发光在 `SpineUndulationController` 内按距离与深度插值） |

**行为状态机（`ShadowStalkerAI`）**

- 状态：`PatrolDeepWater`（巡游）、`InvestigateNoise`、`StalkingBlindSpot`（盲区尾随）、`RoarTelegraph`、`HuntingCharge`（冲刺 40 m/s）、`CloseBiteThrash`、`GrabbingPrey`（抓住载具/玩家）、`PostAttackRetreat`（撤退 180 m / 32 m/s）、`TacticalFlankArc`（侧翼/绕基地 26 m/s）、`BreachingAirborne`（跃出水面）、`LeviathanDuel`（利维坦决斗）、`VoidAbyssalStare`（虚空泰坦凝视）、`RammingPlayerBase`（冲撞基地）、`DeadSinking`（死亡翻肚下沉）。
- 每 0.14 s 扫描目标：玩家优先（+300 分权重）；载具/独眼巨人号来自静态缓存（4.5 s 刷新一次 `FindObjectsOfType<Vehicle/SubRoot>`）；可见性用最多 5 条 `RaycastNonAlloc` 视线检测（32 格静态缓冲）。
- 玩家藏在 18 号逃生舱内时不被锁定、不被咬、不被抓；`GameModeUtils.IsInvisible()` / 创造模式隐身选项开启时同样无视玩家。
- 领地：离 `territoryOrigin` 超过 350 m 放走目标回巡游；失去目标 12 s 或距离 >220 m 放弃。
- 咬击玩家：85 伤害（虚空泰坦 100），冷却 20 s / 10 s；首次接触/咬击附带镜头震动。
- **抓住玩家**（`ShadowStalkerVehicleGrabber`）：持续 **2.65 s**，在 0.45 s / 1.35 s / 2.25 s 三次结算共 35%+30%+35% = 100% 玩家伤害（85 / 105），结束后沿前方 13.5 m/s 甩出；玩家被咬后脱离 14 s 抓取冷却。
- **抓住载具**：持续随机 **5.5–7.2 s**，每秒一名 14 伤害（虚空泰坦 26），海虾号进入 `cinematicMode` 并播放 `reaper_attack` 动画；释放时沿前上方施加 9.5（虚空 18）冲量；抓取冷却 14 s；未停靠且存活才可抓（`docked` 不可抓）。
- **冲撞玩家基地**：玩家位于基地内且普通个体处于无目标状态时，若基地撞击点距利维坦躯干 ≤200 m（已围攻同一基地时 +100 m）则进入围攻：先绕基地盘旋，3 s 后发起冲撞；命中距离 ≤22 m（头部）/ 25 m（中心）。每次命中扣基地完整度 **−2**，每次递增 **+1**（`BaseHullDamage` 2、`BaseRamEscalationStep` 1），冲撞间隔 `max(4, BaseRamInterval − 2)` = 18 s；按 `BaseHullStrength` 的 `totalStrength` 反射扣减并显示 `BaseHullStrChanged` 消息；若完整度 <0 且游戏模式需要加固，则对最近的一个基地格 `LiveMixin` 造成 10 伤害；`BaseHullStrength.OnPostRebuildGeometry` 后重放累计惩罚（`BaseLeviathanRamTracker`）。
- **利维坦决斗**：普通个体在无目标且距玩家 >120 m 时，每 45–65 s 掷点 35% 在 160 m 内找敌对利维坦（原版 Reaper / Ghost / SeaDragon / 其它暗影潜行利维坦等），正常模式下的虚空泰坦同样周期、在 260 m 内寻找；当玩家被无视（隐身 / 创造模式选项）时，虚空泰坦改为每 14–24 s 掷点 65% 在 340 m（利维坦）/ 220 m（其它生物）内猎杀任意目标；自然虚空泰坦在死区且距玩家 >320 m 时暂不发起；决斗中每次撞击造成 2,000 伤害（虚空泰坦 3,500），间隔 2.4 s，普通个体 2 次撞击后结束、虚空泰坦最长 55 s；结束回撤退 / 凝视 / 巡游。
- **水晶脱落**：普通个体最多脱落 6 颗；每 28–46 s 在 175 m 内有玩家时 38% 概率掉一颗；被击中后每 12 s 有 28% 概率掉落（需伤害通知，本版已修复）；死亡时额外掉 2 颗；碎裂水晶为 `StalkerCrystal`（掉落后 `LargeWorldEntity.Register`，不存档持久化）。
- **受击反应**（需 `IOnTakeDamage`，本版已修复生效）：受击触发身体痉挛动画（`TriggerDamageFlinch`）+ 疼痛低吼（2.4 s 冷却）+ 28% 掉落水晶；血量归零走 `HandleLeviathanDeath`。
- **停滞枪**：`StasisSphere.Freeze/Unfreeze` 前缀让停滞球可冻结本生物（原版只冻结非 kinematic 刚体，而本生物是 kinematic 刚体）；冻结期间停止移动/攻击并强制松开猎物；支持多个停滞球叠加，全部失效才解冻；解冻后 2.5 s 内不触发卡死恢复。
- **扫描室**：`ShadowStalkerScannerTracker` 每 0.25 s 向 `ResourceTrackerDatabase` 注册/更新位置，死亡/销毁时注销（`Scanner Room` 可追踪）。
- **死亡**：翻肚、下沉 3.2 m/s 直到离地 8.5×缩放；死亡不销毁尸体（`destroyOnDeath=false`）。

### 2. 虚空泰坦（Void Titan，死区亚种）

| 项 | 值 |
|---|---|
| 生命 / 体型 / 质量 | **18,000 HP** / 240 米（`SetScale(2f)`） / 120,000 |
| 外观 | 深蓝黑甲壳、偏蓝背棘、青色鳃光、紫色/蓝色发光眼（`void_titan_diffuse.png`、`void_titan_illum.png`、`void_titan_eyes_purple_illum.png`），材质/着色参数由 `ApplyVoidTitanProperties` + `SpineUndulationController.ApplyVoidTitanVisualProfile` 覆盖 |
| 生成 | 自然生成于死区（Grand Reef 外的虚空 / Crater Edge）：玩家进入死区 4 s 后每 5 s 检查，距玩家 **135–185 m** 生成；或控制台 `voidtitan` / `voidstalker` / `spawnvoidstalker`（距离 140 m）/ 原始 `voidtitan` / `void titan` 等 |
| 凝视模式（`VoidAbyssalStare`） | 生成 / 脱战后悬浮并朝玩家「只露蓝眼」伪装：目标点 = 玩家视线前方 **60 m**（`VoidTitanStareDistance`，夹到 y≤−3.5、离地 7.5 m）；模型主体隐藏，只显示 4 个蓝色发光眼球（`NightGreenEye_0..3`）；玩家移开视线时它会侧移/绕回视野 |
| 对视触发 | 玩家视线与眼睛方向夹角 ≤ **26°**（`VoidTitanStareAngleThreshold`）、距离 ≤ 95 m、有视线（≤22 m 免检），持续 **5 s**（`VoidTitanStareTriggerSeconds`）→ 咆哮 + 现身 + 全面攻击（冷却 10 s）；「移开视线宽限」0.22 s |
| 攻击后的猎杀 | 每次咬击/抓取结束后掷点 **60%**（`VoidTitanPostAttackDuelChance`）在 **500 m** 内（`VoidTitanPostAttackDuelSearchRadius`）找任意活体利维坦 / 生物（含其它模组利维坦与大型生物）开启 55 s 决斗；否则进入 10 s 冷却后重新凝视 |
| 自然个体生命周期 | 玩家离开死区 → 松开猎物、撤退，离开玩家 >**350 m** 销毁；玩家在死区时距玩家 >**600 m**（决斗猎杀中 850 m）销毁；同一区域 480 m 内只保留 1 只自然虚空泰坦；与其它虚空泰坦相距 300 m 内的新自然个体在 `Start()` 自毁去重 |
| 其它 | 侦查/攻击范围随体型放大（视觉 420/开灯 500、玩家/载具探测至少 260/500）；音效半径 480 m |

> 虚空泰坦是同一 `ShadowStalkerLeviathan` TechType 的运行时变体（`ApplyVoidTitanProperties()`），不是独立生物；它没有独立百科词条（写在暗影潜行利维坦百科第 5 节）。

### 3. 自然生成（`WorldLeviathanSpawner`，随 `VoidGhostLeviathansSpawner.Start` 每世界武装）

| 项 | 值 |
|---|---|
| 栖息地分类 | `GrandReef`（大堡礁 / 深层大堡礁）、`LavaZone`（不活跃 / 活跃熔岩区）、`KooshZone`（库什区 / 球根区 / Bulb Zone）、`Void`（死区 / Crater Edge） |
| 分类条件 | 生物群系名包含 `grandreef`/`grand_reef` → GrandReef；包含 `koosh`/`bulb` → KooshZone；包含 `lava`/`ilz`/`alz` 或（深度 y < −980 且不在 Lost River / 死区）→ LavaZone；包含 `prison`/`precursor`/`crashedship`/`generatorroom`/`observatory` 的室内区域排除；死区按 `IsPositionInDeadZone`（|x|≥2040 或 |z|≥2040、群系名 void/crateredge/deadzone、`VoidGhostLeviathansSpawner.IsPlayerInVoid()` 或 `ObservatoryAmbientSound` 排除前哨站） |
| 玩家深度要求 | LavaZone：玩家 y ≤ **−700**；GrandReef / KooshZone：玩家 y ≤ **−15** |
| 数量上限 | 普通自然个体全局最多 **3** 只（`MaxGlobalSpecimens` / `MaxStandardSpecimens` = 3）；**同一栖息地仅 1 只**；任何存活个体 200 m 内不刷；自然虚空泰坦 480 m 内仅 1 只 |
| 刷新位置 | 普通：离玩家 75–130 m（熔岩区 55–110 m），重试时 55–90 / 42–70 m，要求体素为开放水域、6 方向 6–8 m 探针为开放水域、`OverlapSphere` 无地形、且该点生态分类一致（非熔岩区：y≤−24、下方净空 22 m、上方净空 14 m；熔岩区：y≤−680）；虚空泰坦：135–185 m，在水下且 y 夹到 −45 ~ −7500 |
| 检查节奏 | 世界稳定 2 s 后开始；群系轮询 0.25 s；进入新栖息地后延迟 3.5 s；之后每 4 s 尝试一次；死区首次延迟 4 s、之后每 5 s；生成时若玩家在下载 prefab 期间离开群系 / 死区则放弃 |
| 生成后 | `isNaturalSpawn = true`、`assignedBiomeCategory = 群系`、注册 `LargeWorldEntity`，播放一次远处咆哮（虚空泰坦进入凝视模式）；`Start()` 里还会做附近 160 m 去重 |

### 4. 物品、配方与解锁（全部 `unlockAtStart: true`，无前置科技）

| 物品 / 建筑 | ClassID / TechType | PDA 分类 | 解锁与获取 | 配方 / 制作 | 说明 |
|---|---|---|---|---|---|
| 潜行者水晶 | `StalkerCrystal` | 无（无配方） | 开局解锁；暗影潜行利维坦身上脱落（自然脱落 / 受击 / 死亡 2 颗）；控制台 `dropcrystal [数量]` | — | 1×1 格；`stalker_crystal.obj` 模型、扩散/自发光贴图、点光源、可拾取物理；`CellLevel.Near(0)` |
| 潜行者鳞片 | `StalkerScale` | 无（无配方） | 开局解锁；在 18 号逃生舱内拾取（每存档一次，`ShadowStalker_Lifepod18_ScaleCollected` 剧情目标记录） | — | 1×1 格；克隆 `Diamond(36)` 模板重贴材质 |
| 生物制造机 | `BioCrafter` | 室内模块 / 室内模块（`TechGroup.InteriorModules(12)`、`TechCategory.InteriorModule(23)`） | 开局解锁蓝图；**Habitat Builder（建造枪）→ 室内模块** 建造 | **钛 ×2 + 金 ×1 + 珠宝盘碎片（JeweledDiskPiece, TechType 3501）×1** | 可放在基地/潜艇内墙壁及可建造物表面（`ConstructableFlags` = Wall(2)+Base(8)+Submarine(16)+AllowedOnConstructable(64) = 90）；外观为原版 Fabricator 模型重着色黑黄（`bio_crafter_diffuse/illum/glass_illum`），灯光改黄；内置两个标签页：`Tools`（工具）/ `Suits`（潜水服） |
| 水晶刀 | `CrystalKnife` | 个人 / 工具（`TechGroup.Personal(2)`、`TechCategory.Tools(7)`） | 开局解锁蓝图；**生物制造机 → 工具（Tools）** | **生存刀（Knife, 505）×1 + 潜行者水晶 ×1**，制作时间 **3 s** | 装备槽 `Hand`，快捷栏类型 `Selectable(3)`（与原版刀一致）；克隆 `Knife(505)`；斩击伤害 **50**、攻击距离 **2.15**；命中活体生物附加 **熔金灼伤**：5 秒内每秒 20 伤害（共 **100**），每个目标 30 秒冷却（`nextPassiveBurnReadyTime = Time.time + 30`），带灼伤贴花/灯光/余烬粒子；动画名沿用 `knife` |
| 鳞甲潜水服 | `ScaledDiveSuit` | 个人 / 装备（`TechGroup.Personal(2)`、`TechCategory.Equipment(6)`） | 开局解锁蓝图；**生物制造机 → 潜水服（Suits）** | **强化潜水服（ReinforcedDiveSuit, 522）×1 + 潜行者鳞片 ×1 + 纤维网（FiberMesh, 3）×2**，制作时间 **5 s** | 装备槽 `Body`；克隆 `ReinforcedDiveSuit(522)` 并替换为 `scaled_dive_suit.obj` 与三套贴图（身体/手臂 漫反射+法线+自发光）；视为强化潜水服（`HasReinforcedSuit` 返回 true）；耐热下限 **70°C**（`UpdateReinforcedSuit` 后处理；装备栏内有强化手套 `ReinforcedGloves(529)` 时 **78°C**）；**+3 HP / 5 s**：水温 ≥34°C、`TemperatureDamage` 温度 ≥34°C、群系名含 lava/ilz/alz，或 18 m 内有 `Geyser` 或 `EcoTargetType==4` 的地热喷口（离开热源 1.2 s 宽限后清空计时）；**20 点荆棘反伤**：被掠食者（生物 / `MeleeAttack` / `Bleeder` / `LavaLarva` / `Warper` 等）咬击时对攻击者造成 20 伤害，同一攻击者 0.2 s 防抖 |

**配方原材料 TechType 对照**：Titanium=16、Gold=21、JeweledDiskPiece=3501、FiberMesh=3、Knife=505、ReinforcedDiveSuit=522、ReinforcedGloves=529、Diamond=36、Kyanite=68、Radio=1533、Fabricator=1502。

> 注意：生物制造机配方第三个材料在上游 IL 里就是字面量 `3501`（`JeweledDiskPiece`，海行者掉落的珠宝盘碎片），本版原样保留，未擅自改为其他材料。

### 5. 18 号逃生舱（Lifepod 18，`Lifepod18Manager`）

| 项 | 值 |
|---|---|
| 位置 | 大堡礁约 `(-515, -300, -1120)`（`DefaultGrandReefPos`）；在场时会用 9 个采样点从 y=−120 向下做 460 m 射线寻找 −440 ~ −180 m 的可用海床（要求法线 y≥0.55，排除生物 / 载具 / 玩家） |
| 出现条件 | 玩家与该点水平距离（XZ，欧氏）≤ **245 m** 且世界就绪、不在等待画面 → 异步加载原版残骸 `WorldEntities/Environment/Wrecks/life_pod_exploded_17.prefab`，重命名 `Lifepod_18_GrandReef`，贴 `lifepod_18_decals.png` 贴花，加红色闪烁应急灯；世界未就绪 / 切换时销毁并在下次靠近时重建 |
| 舱内物品 | ① 可交互的沉船 PDA（原版 `EscapePod_12_PDA.prefab`）：点击后解锁并播放语音日志 `ShadowStalker_Lifepod18_Distress`、解锁百科 `Lifepod18Voicelog`（路径 `DownloadedData/AuroraSurvivors`），完成剧情目标同名；② 可拾取的潜行者鳞片（固定在舱内，`ShadowStalker_Lifepod18_ScaleCollected` 剧情目标记录，已拾取则不再生成）；③ 冒火花的破损无线电（原版 `Radio(1533)` 改灰、去交互/建造组件）：可点击，仅显示「受损的无线电 / 收发器已损毁——无法修复」，持续随机电弧火花 + 灯光衰减；④ 舱门/墙壁等其它原版残骸内容 |
| 本地求救信号 | 玩家距 18 号逃生舱 ≤ **300 m** 时首次触发 PDA 语音日志 `ShadowStalker_Lifepod18_LocalSignal`（`PDALog` 记录，只触发一次），并在逃生舱上方生成信标（`PingType` 7，标签「18 号逃生舱 — 本地求救信号」，可访问距离 12 m） |
| 存档状态 | 是否已拿过 PDA / 鳞片 / 是否触发信号只记在 `PDALog` 与 `StoryGoalManager`（原版存档字段）；逃生舱本体每次进入世界后按距离重建（非持久化世界物体） |
| 相关命令 | `gotopod18` / `lifepod18`（传送到 18 号逃生舱并确保生成）；`resetpod18`（清除 PDA/信号记录并强制重生舱与物品）；`testpda_pod18`（直接播放/解锁遇难录音）；`testpda_signal18`（重播本地信号） |

### 6. PDA 日志 / 百科 / 警告

| 键 | 触发方式 | 语音文件 |
|---|---|---|
| `ShadowStalker_FirstSighting_Warning` | 首次目击暗影潜行利维坦（见上） | `pda_first_sighting_warning.wav`（1.06 MB） |
| `ShadowStalker_Lifepod18_LocalSignal` | 距 18 号逃生舱 300 m | `pda_lifepod18_signal.wav`（0.54 MB） |
| `ShadowStalker_Lifepod18_Distress` | 拾取舱内 PDA | `pda_lifepod18_distress.wav`（2.70 MB） |
| `ShadowStalker_TestPDA_Ketchup` | 测试日志：命令 `testpda` / `test_pda` / `pda_test`，或直接 `PDAHandler` 注册（开局即可在 PDA 用该键触发） | `pda_test_ketchup.wav`（0.94 MB） |
| `Lifepod18Voicelog`（百科 `Lifepod18Voicelog`，路径 `DownloadedData/AuroraSurvivors`） | 拾取舱内 PDA | — |
| `ShadowStalkerLeviathan`（百科，路径 `Lifeforms/Fauna/Leviathans`） | 扫描生物 8 秒 | — |

语音文件缺失时回退为 `PDAHandler.UnlockBasic` 并在日志中给出 `LogWarning`（仅此一种启动警告）。

### 7. 控制台命令

**Nautilus `[ConsoleCommand]` 注册**

| 命令 | 参数 | 行为 |
|---|---|---|
| `shadowstalker` / `shadowstalkerleviathan` / `shadow_stalker` / `shadow_stalker_leviathan` / `spawn_shadowstalker` / `spawn_shadowstalker_leviathan` | `count`（默认 1） | 在玩家面前 28 m 处生成 N 只普通暗影潜行利维坦（每多一只再前移 18 m，并左右交替偏移 15×i m；y 夹到 ≤−2，最低 −6）；普通个体不在 `isVoidTitan` 状态 |
| `voidtitan` / `voidstalker` / `spawnvoidstalker` | `count`（默认 1） | 在玩家面前 140 m 处生成 N 只虚空泰坦（每多一只前移 36 m、左右偏移 30×i m；y 夹到 ≤−12，最低 −14；移除 `LargeWorldEntity`，`isNaturalSpawn=false`，`assignedBiomeCategory="Void"`，应用 2× 体型/18,000 HP/虚空外观并进入凝视模式） |
| `stalkerstatus` | — | 输出诊断字符串（玩家坐标、群系分类、是否死区、存活利维坦数量与各自距离/状态），同时 `LogInfo` |
| `dropcrystal` | `count`（默认 1） | 在玩家面前 3.2 m 处生成 N 颗潜行者水晶 |
| `testpda` / `test_pda` / `pda_test` | — | 播放/解锁测试日志 `ShadowStalker_TestPDA_Ketchup` |
| `testpda_sighting` / `resetpda_sighting` | — | 强制重播 / 重置首次目击 PDA 警告标记 |
| `testpda_pod18` / `testpda_signal18` / `resetpod18` | — | 18 号逃生舱相关测试命令 |
| `gotopod18` / `lifepod18` | — | 传送到大堡礁 18 号逃生舱附近并自动确保生成 |

**原始 DevConsole 前缀拦截（`DevConsole_Submit_Patch`）**：在 Nautilus 解析前拦截以下写法并阻止原版继续处理

- 普通：`(spawn )?(shadow stalker leviathan | shadowstalker leviathan | shadow stalker | shadowstalker | shadowstalkerleviathan)[ 数量]`（忽略大小写，分隔符可为空格/`-`/`_`）
- 虚空：`(spawn )?(void stalker leviathan | voidstalker leviathan | void stalker | voidstalker | void titan | voidtitan)[ 数量]`
- `AneksisCommandPattern` 正则保留在源码中但**没有**被使用（见「没动的 / 死代码」）。

### 8. 配置项

**没有任何可调配置。** 上游没有 BepInEx `ConfigFile`、没有 Nautilus `ModOptions`/`[Menu]`、没有 `Configurations/*.json`，因此本版：

- 不创建 `BepInEx/config/...` 文件；
- 不注册 Mods 选项页；
- 所有数值均为 `CreatureConfig` 的 `static` 常量或代码内字面量（见上表），修改需改源码重编译。

## 本地化（简体中文）

- 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（各 26 条，键完全一致，脚本比对一致）。
- `English.json` 只作英文键表，**不注册**进 Nautilus English 行；英文名称 / 描述 / 百科由 `PrefabInfo.WithTechType(..., "English", true, null)`、`PDAHandler`、`LanguageHandler.SetLanguageLine(..., "English")` 显式登记（与原版上游一致）。
- `LocalizationRegistrar` 在 `Plugin.Awake` 最开始扫描 DLL 同目录 `language/*.json`，跳过 `English.json`，对其余语言（`Chinese (Simplified)`）调用 `LanguageHandler.RegisterLocalization(language, dict)`。
- 翻译覆盖：6 个 TechType 的显示名与 tooltip（`ShadowStalkerLeviathan` / `StalkerCrystal` / `StalkerScale` / `BioCrafter` / `CrystalKnife` / `ScaledDiveSuit` + `Tooltip_*`）、2 个百科标题与正文（`Ency_*` / `EncyDesc_*`，保留 `\n\n` 分段与编号）、4 条 PDA 语音日志、破损无线电标题/副标题、18 号逃生舱信标标签、无线电损毁提示、生物制造机两个标签页（`BioCrafterMenu_Tools` = 工具、`BioCrafterMenu_Suits` = 潜水服）。
- 代码里两处运行时字符串（信标标签 `PingInstance.SetLabel`、点击无线电的 `ErrorMessage.AddMessage`）改为经 `LocalizationRegistrar.Translate(key)`（`Language.main.Get(key)`，查不到原样返回英文 key），C# 源码内无中文字符串。
- 上游自带的 `"Russian"` 语言行（内容其实是重复英文）原样保留，未翻译俄语。
- 未翻译的：控制台回显 / `ErrorMessage.AddDebug` 调试文本（含颜色标签的 `Summoning ...`、`[VOID TITAN LEVIATHAN]` 等）保留英文。

## 本次修复 / 清理（与上游的差异）

> 说明：本环境游戏目录 `BepInEx/plugins` **没有**安装该模组，`LogOutput.log` 无相关记录，无法按运行日志定位问题。以下差异均来自代码审查 / IL 对照 / 实际程序集验证；未实机运行验证。

| 类别 | 上游（V3.1 成品 DLL） | 本版 | 原因 |
|---|---|---|---|
| **Bug（严重）：基类调用变递归** | `ShadowStalkerAI` 的 `OnEnable` / `OnDisable` / `Start` / `OnKill` 调用 `((Creature)this).X()`。原 IL 是 `call Creature::X`（非虚基类调用），但反编译成 C# 后重编译为 `callvirt`，会虚派发回 `ShadowStalkerAI.X()` 自身 → 无限递归 → `StackOverflow`（Unity 硬崩无日志） | 全部改为 `base.OnEnable()` / `base.OnDisable()` / `base.Start()` / `base.OnKill()` / `base.SetScale(2f)`；`((Creature)this).friendlyToPlayer = false` 改为 `friendlyToPlayer = false` | 已用 `ilspycmd --ilcode` 对照上游 IL：4 处均为 `call`，非虚调用 |
| **Bug：`OnTakeDamage` 永远不会被调用** | `ShadowStalkerAI` 与 `ShadowStalkerVehicleGrabber` 都定义了 `public void OnTakeDamage(DamageInfo)`，但都没有实现游戏接口 `IOnTakeDamage`。游戏 `LiveMixin.NotifyAllAttachedDamageReceivers` 通过 `GetComponents<IOnTakeDamage>()` 派发伤害通知，所以：受击痉挛/疼痛低吼/受击掉水晶、被抓的玩家在利维坦受击 >5 时挣脱、被咬/被抓住的载具/玩家在被攻击 ≥25 或电击时挣脱等整套设计逻辑从未生效 | 两个类都加上 `: ..., IOnTakeDamage` 接口实现（方法签名本来已匹配 `IOnTakeDamage.OnTakeDamage(DamageInfo)`，无需改逻辑） | 上游 DLL 的类型声明与源码都没有该接口；`IOnTakeDamage` 是游戏真实接口（`Player`、`ReaperLeviathan`、`CreatureFlinch` 等都实现它） |
| 版本号 | 压缩包 V3.1，但 DLL `[BepInPlugin]` / `CreatureConfig.ModVersion` / `manifest.json` 写 `1.3.0` | `[BepInPlugin(..., "3.1")]`、`CreatureConfig.ModVersion = "3.1"`、csproj `<Version>3.1</Version>`、`package.py` `VERSION = "3.1"` 四处统一为 3.1；GUID 保持 `com.subnautica.shadowstalkerleviathan` 不变 | 保持上游（压缩包）版本号；GUID 不变保证 cfg / 存档 / 依赖兼容 |
| 特性丢参数还原 | ILSpy 输出 `[BepInDependency(/*Could not decode*/)]` 与 `[HarmonyPatch(/*Could not decode*/)]` | 从元数据 blob 还原：`[BepInDependency("com.snmodding.nautilus")]`（HardDependency，flag=1）；`[HarmonyPatch(typeof(PlayerTool), "animToolName", MethodType.Getter)]`（blob 中 MethodType=1 = Getter，`animToolName` 是虚属性） | 不还原会编译失败或运行时 `Undefined target method` 拖垮整个插件 |
| 刷屏日志 / 调试输出清理 | 共 100+ 条 `LogInfo` / `LogDebug` / `Debug.Log`：`Awake` 4 条版本/路径/注册信息；每次注册物品/已注册日志；每次掉落水晶/命中/咬击/抓取/释放/咆哮/决斗/冲撞基地/生成/跳过生成/进入离开群系/18 号逃生舱各步骤；`OnTakeDamage` 每次受击拼接字符串 `Debug.Log`；`ScaledDiveSuitController` 每次回血 `LogDebug`；`ScaledDiveSuit` / `ScaledDiveSuitPrefab` / `StalkerCrystalPrefab` / `StalkerScalePrefab` / `BioCrafterPrefab` / `CrystalKnifePrefab` / `CrystalBurnWoundTracker` / `MeleeAttack` / `VehicleGrabber` / `AudioController` / `SpineUndulationController` / `OBJLoader` / `Lifepod18Manager` / `WorldLeviathanSpawner` 的进度日志 | 全部删除（包括 `WorldLeviathanSpawner.LogThrottledSkip` 与 `nextSkipLogTime` 节流日志）；只保留：① 启动成功 1 条 `The Shadow Stalker Leviathan loaded.`；② 每种非英语语言加载 1 条 `Loaded Chinese (Simplified) language lines (26 entries).`；③ `LogError` / `LogWarning` 失败路径（初始化异常、Harmony 应用失败、缺少 OBJ/贴图/音频/预制品、找不到 `BaseHullStrength`、无法读取语言文件）；④ 控制台命令触发的 `[StalkerStatus]` / `[ConsoleCommand] Handled ...` 少量用户主动命令日志 | 去掉每次事件/每次受击/每次生成尝试的日志噪音与字符串拼接 GC；保留排障必需的错误与语言加载确认 |
| 健壮性：`PatchAll` 无保护 | `Awake` 里 `new Harmony(GUID).PatchAll(...)` 直接抛异常会被外层 catch 捕获，导致后面 `WorldLeviathanSpawner` / `Lifepod18Manager` 挂载与“成功注册”全部跳过 | `PatchAll` 单独 `try/catch`，失败只 `LogError("Failed to apply Harmony patches: ...")`，后续挂载照常执行 | 单个补丁异常不能拖垮整个插件 |
| 性能：每帧基地冲撞检测 | 玩家在基地内且利维坦无目标时，`UpdateStateMachine` 每帧调用 `TryStartPeriodicBaseRam()` → `FindClosestBaseImpactPoint` → `FindBaseHullStrength`（每帧 `GetComponent` + `GetComponentInChildren(true)`）再反射 `victims` 列表遍历；3 只利维坦同场时每秒上百次组件查找/反射 | ① `TryStartPeriodicBaseRam` 节流到每 **0.25 s** 一次（`nextBaseRamCheckTime`，对 3 s 绕行/18 s 冲撞间隔无感知）；② `BaseLeviathanRamTracker.FindBaseHullStrength` 增加按 `SubRoot` 实例 ID 的静态缓存（上限 64，Unity 假 null 自动失效重查），避免重复 `GetComponentInChildren` | 消除每帧组件查找与反射，冲撞行为与数值不变 |
| 性能：护甲热源检测与荆棘反伤每次分配 `Collider[]` | `ScaledDiveSuitController.IsPlayerNearHotThermalSource` 每 1 s 调 `Physics.OverlapSphere` 分配数组，且每 0.25 s 用 `biomeString.ToLowerInvariant()` 生成新字符串；`LiveMixin_TakeDamage` 的荆棘反伤在无 `dealer` 时 `Physics.OverlapSphere` 分配数组 | 两者改用静态复用的 `OverlapSphereNonAlloc`（64 格缓冲，满载时回退原 `OverlapSphere` 保证不丢目标）；群系名判断改为 `IndexOf(..., StringComparison.OrdinalIgnoreCase)` 不再分配小写副本；提取 `IsGeyserOrVent` / `ConsiderPredatorCollider` 辅助方法 | 消除周期性 GC 垃圾，触发条件与判定顺序不变 |
| 简体中文本地化 | 只有硬编码英文 + 重复英文的 `"Russian"` 语言行；无语言文件 | 新增 `language/English.json` + `language/Chinese (Simplified).json`（26 条键一致）+ `LocalizationRegistrar.cs`；物品名/描述/百科/语音日志/标签页/信标/提示全中文 | 中文显示 |
| 反编译归一化 | ILSpy 产物含 139 处 `((Vector3)(ref v))`、`_002Ector`、`MinMaxCurve.op_Implicit`、848 处 `(Object)(object)`、`//IL_xxxx` 注释；`Type` / `Model` / `MainModule` / `EquipmentModel` / `ShakeMode` / `TextType` / `Button` / `IconType` / `CellLevel` / `HandleFunction` 等嵌套类型丢失外层限定；`out` 被反成 `ref`；`Object`/`Random`/`Debug` 歧义；`Utils.TraceFPSTargetPosition` 被全局 `Utils` 遮蔽 | 批量正则还原值类型与 `_002Ector`/`op_Implicit`；为嵌套类型加 `using` 别名（`Type = EntitySlot.Type`、`Model = FabricatorTemplate.Model`、`EquipmentModel/EquipmentType = Player.*`、`ShakeMode = MainCameraControl.ShakeMode`、`TextType/IconType = HandReticle.*`、`Button = GameInput.Button`、`CellLevel = LargeWorldEntity.CellLevel`、`ParticleSystem.*Module` 等）；PhysX 命中参数改 `out`；`UWE.Utils.TraceFPSTargetPosition`；`((BaseUnityPlugin)this).Logger` → `Logger`；补 `Unity.Addressables` / `Unity.ResourceManager` 引用；`Nautilus.Crafting.CraftTree.Type` 确认实为游戏 `CraftTree.Type`；`BioCrafterPrefab` 的 `Type` 别名、`ScaledDiveSuitPrefab` 的 `Player.EquipmentType` 别名避免与全局 `EquipmentType` 枚举冲突 | 按真实程序集重编译 0 错误 0 警告，行为与原值一致 |

**没动的**（原因：行为基线为上游 DLL，最小必要改动；以下要么是设计如此，要么未验证到故障，或修复风险大于收益）：

- 所有玩法数值、`CreatureConfig` 全部常量、阈值、距离、时间、伤害、生成点 / 群系分类规则、冲撞基地/决斗/凝视/抓取数值、PDA 文本原文（仅做中文翻译）、音效映射与 3D/低通参数。
- 模型、贴图、材质参数、动画程序（`SpineUndulationController` 约 2,000 行骨骼/鳍/颌/触须数学、眼球球体坐标/缩放）、`OBJLoader` 的 OBJ 解析与法线缝合算法。
- 18 号逃生舱的建造/重建策略（不持久化、按距离/世界就绪状态重建并清理）、舱内物品与剧情目标键。
- `AneksisShipManager` / `AneksisShipBehaviour`（`CreatureConfig.EnableAneksisShip = false`，没有任何调用点，且资源包里本来就没有 `aneksis_*.obj/png` / `sol_logo.png`）：属上游未启用的死功能，**保留源码不删**（类型清单与上游 1:1 对应，README 在此列明）；`DevConsole_Submit_Patch.AneksisCommandPattern` 与 `ShadowStalkerConsoleCommands.Command* Aneksis*` 空方法同样保留。
- `CreatureConfig` 里未被引用的常量（`EnableVoidTitanSpawning`、`MaxGlobalSpecimens`、`BaseRamCooldownMin/Max`、`AttackDistance`、`PredictiveSweepDistance`、`PushbackForceMultiplier`、`BreachNoseDownTorque` 等）：保留原样。
- `ShadowStalkerVehicleGrabber.OnShocked`：游戏程序集里不存在 `"OnShocked"` 字符串（没有任何 `SendMessage("OnShocked")`），属上游死代码，保留未删，也未额外接入。
- `ShadowStalkerAI.Freeze` / 停滞球补丁的行为（允许冻结 kinematic 刚体、解冻后保持 kinematic）按上游保留；未改动 `StasisSphere` 其他逻辑。
- `DevConsole` 原始命令前缀拦截与 Nautilus `[ConsoleCommand]` 并存（Harmony 与 Nautilus 的补丁顺序由运行时决定）——上游设计如此，保留。
- `shadow_stalker.mtl`（资源包内 249 字节，`OBJLoader` 不读取 mtllib）原样随包分发，未删。
- 英文 `"Russian"` 语言行、`ShadowStalkerConsoleCommands` 的 `ErrorMessage.AddDebug` 调试文本、控制台命令返回值保留英文。
- `WorldLeviathanSpawner.IsPositionInDeadZone` 里上游一处无效的 `string.Equals(biome, "<unknown>", ...)` 表达式（无副作用，返回值语义与后文一致）保留未改。
- `ShadowStalkerAI` / `WorldLeviathanSpawner` 里低频（4.5 s / 45–65 s 一次）的 `FindObjectsOfType` 与一次性资源加载保留（不属于每帧热路径）。

## 构建与类型对比

```
ilspycmd -l c work/original/ShadowStalkerLeviathan/ShadowStalkerLeviathan.dll | sort > work/t1.txt   # 64 个类型
ilspycmd -l c src/ShadowStalkerLeviathan/bin/Build/ShadowStalkerLeviathan.dll | sort > work/t2.txt    # 64 个类型
comm -23 work/t1.txt work/t2.txt   # 仅协程状态机编译器生成的命名差异（<X>d__N → _003CX_003Ed__N）
comm -13 work/t1.txt work/t2.txt   # 同上 + 新增辅助类 LocalizationRegistrar
```

- 业务类型一一对应（33 个手写类型 + 嵌套类全部保留）；上游无 `System.*` polyfill 目录。
- `dotnet build -c Release`：**0 个错误，0 个警告**（net472，`LangVersion=latest`，`GenerateAssemblyInfo=false`，`AllowUnsafeBlocks=true`）。
- 依赖程序集：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`Nautilus`、`BepInEx`、`0Harmony`、`UnityEngine.*`（Core/Physics/ParticleSystem/Audio/Animation/ImageConversion/UnityWebRequest/UnityWebRequestAudio/IMGUI/InputLegacy）、`Unity.Addressables`、`Unity.ResourceManager`、`FMODUnity`、`System.Core`、`Newtonsoft.Json`。

## 目录

```
ShadowStalkerLeviathan/
├── README.md
├── src/ShadowStalkerLeviathan/
│   ├── ShadowStalkerLeviathan.csproj      # net472，Version 3.1，链接 language/*.json 到输出
│   ├── Plugin.cs                          # 入口：加载语言、音频、注册 6 个 prefab/PDA/命令/补丁、挂载管理器
│   ├── CreatureConfig.cs                  # 全部可调常量（生命、伤害、速度、探测、音频等）
│   ├── LocalizationRegistrar.cs           # 读取 language/，只注册非 English 语言；Translate 辅助
│   ├── ShadowStalkerPrefab.cs             # 生物 prefab：SkinnedMeshRenderer、碰撞体、组件装配
│   ├── ShadowStalkerAI.cs                 # 状态机、目标扫描、领地、虚空泰坦凝视、基地冲撞、决斗
│   ├── ShadowStalkerMeleeAttack.cs        # 咬击/抓取入口、载具/玩家/独眼伤害分支
│   ├── ShadowStalkerVehicleGrabber.cs     # 抓取玩家/载具、伤害结算、甩出
│   ├── ShadowStalkerAudioController.cs    # 9 个音频加载、衰减/闷音/低通、咆哮播放
│   ├── ShadowStalkerScannerTracker.cs     # 扫描室 ResourceTrackerDatabase 同步
│   ├── ShadowStalkerJawsTriggerRelay.cs   # 颌部触发器转发
│   ├── SpineUndulationController.cs       # 28 骨骼绑定、程序摆尾/鳍/颌、虚空泰坦外观与夜眼
│   ├── WorldLeviathanSpawner.cs           # 自然生成（大堡礁/熔岩/库什/死区）、数量与位置规则
│   ├── Lifepod18Manager.cs                # 18 号逃生舱、PDA/鳞片/破损无线电、求救信号与信标
│   ├── BioCrafterPrefab.cs                # 生物制造机（预制、配方、两个标签页、黑黄材质）
│   ├── CrystalKnifePrefab.cs              # 水晶刀预制与配方
│   ├── ScaledDiveSuitPrefab.cs            # 鳞甲潜水服预制、配方、玩家穿戴模型注入
│   ├── ScaledDiveSuitController.cs        # 热源检测与 +3HP/5s 恢复
│   ├── CrystalBurnWoundTracker.cs         # 熔金灼伤计时/贴花/粒子/持续伤害
│   ├── StalkerCrystalPrefab.cs            # 潜行者水晶物品与脱落协程
│   ├── StalkerScalePrefab.cs              # 潜行者鳞片物品
│   ├── BaseLeviathanRamTracker.cs         # 基地完整度扣减、重建后重放惩罚
│   ├── ShadowStalkerConsoleCommands.cs    # Nautilus 控制台命令与生成/传送协程
│   ├── DevConsole_Submit_Patch.cs         # 原始 DevConsole 前缀拦截
│   ├── Knife_CrystalKnife_OnToolUseAnim_Patch.cs / PlayerTool_CrystalKnife_AnimToolName_Patch.cs
│   ├── LiveMixin_TakeDamage_ScaledSuitThorns_Patch.cs
│   ├── Player_*_ScaledPatch.cs / Player_ScaledDiveSuit_Start_Patch.cs / Player_HasReinforcedSuit_ScaledPatch.cs
│   ├── StasisSphere_ShadowStalker_Patch.cs
│   ├── VoidGhostLeviathansSpawner_Start_Patch.cs
│   ├── BaseHullStrength_OnPostRebuildGeometry_RamPatch.cs
│   ├── AneksisShipManager.cs / AneksisShipBehaviour.cs   # 未启用死功能（保留）
│   ├── OBJLoader.cs                       # OBJ/贴图加载
│   └── language/
│       ├── English.json
│       └── Chinese (Simplified).json
└── work/
    ├── original/                          # 上游 V3.1 解压（含 30 MB 资源与原始 DLL，git-ignored）
    ├── decompiled/                        # ILSpy 反编译参考（git-ignored）
    ├── t1.txt / t2.txt                    # 新旧类型清单
    └── package.py                         # 组装 release/暗影潜行利维坦_Nautilus_v3.1.zip
```
