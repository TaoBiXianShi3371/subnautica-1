# 泰索帕瑟里奥（Tessopatherio is Real）

给 4546B 加入一只名叫 **Tessopatherio（泰索帕瑟里奥）** 的敌对利维坦级生物：
体长约 60–70 米，会在火山口边缘附近 10 个生物群系自然生成并追猎玩家，也会在虚空（生态死区）
替换一部分幽灵利维坦生成（在虚空中反而温顺、不主动攻击）。带完整行为树、PDA 百科条目与扫描解锁。

> 来源：反编译自 Nexus 发布的 **1.0.1** 成品 DLL（内部 `BepInPlugin` 版本写的是 1.0.0，压缩包版本为 1.0.1），
> 按当前游戏程序集重新编译。硬依赖 **Nautilus** 与 **ECCLibrary**（`com.lee23.ecclibrary`）。
> 本版为主线行为不变的最小修复 + 简体中文本地化。

## 安装

需要 BepInEx 5.4.23.x、Nautilus、ECCLibrary。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/TessopatherioIsReal/
├── TessopatherioIsReal.dll
├── Assets/tessopatherio_assets      # 12.7 MB 资源包，原样未改动
├── language/                        # English.json + Chinese (Simplified).json
└── LICENSE.txt
```

## 玩法与参数

### 自然生成（`TessopatherioSpawnManager`）

- 由 `PrefabListSpawner.Awake` 后的 Harmony 后缀创建唯一一个 `TessopatherioSpawnManager`。
- 玩家处在下列生物群系时开始计时，**先等 15–45 秒宽限期**，然后做**一次**生成判定；
  无论判定成功还是失败，该群系此次访问期间不再重试（离开群系才重置）。
- 生成判定 = 先按群系概率掷骰，再在玩家位置附近尝试 10 个点找合法落点：
  朝最近的地图边界方向（±X / ±Z，边界 2000 m）偏移 **300 m**，水平抖动 ±50 m、垂直 ±25 m，
  要求 `-500 < y < 0` 且落点所在群系也在下表的可生成群系内。
- 同时最多存在 1 只自然生成个体；死亡/远离销毁后可重新计时。

| 群系 ID | 生成概率 | 中文名 |
|---|---|---|
| `crashZone` | 15% | 坠毁区 |
| `kooshZone` | 30% | 库什区（蘑菇森林） |
| `mountains` | 25% | 山脉区 |
| `underwaterIslands` | 30% | 水下浮岛 |
| `bloodKelpTwo` | 20% | 血藻区 |
| `dunes` | 25% | 沙丘 |
| `seaTreaderPath` | 40% | 踏浪者之路 |
| `grandReef` | 20% | 大堡礁 |
| `CragField` | 40% | 峭壁区 |
| `sparseReef` | 5% | 稀疏礁 |

### 自然生成个体的 AI（`TessopatherioRandomBehavior`）

| 参数 | 值 | 说明 |
|---|---|---|
| `behaviorUpdateInterval` | 2 s | 行为检查间隔 |
| `minLeaveTime` / `maxLeaveTime` | 200 / 300 s | 存活这么久后转为"离开"状态，此后持续朝地图边缘游走 |
| `maxDistanceToPlayer` | 150 m | 玩家进入可生成群系且距离 ≥ 150 m 时"跟随"（保持距离，不会贴脸） |
| `DespawnDistance` | 400 m | 离玩家超过 400 m 直接销毁 |
| 游泳速度 | 跟随 16 m/s，撤退 25 m/s | `SwimBehaviour.SwimTo` |
| 目标高度 | `y ≤ -30` | 跟随点高度上限 |
| `LargeWorldEntity.cellLevel` | Global (100) | 远距离也保持加载 |

- 玩家离开可生成群系时立即切到"撤退"；`AttackLastTarget`、`LastTarget`、`AvoidTerrain` 与所有
  `AggressiveWhenSeeTarget` 在跟随/非跟随时成组开关；`StayAtLeashPosition` 在生成时禁用。
- 撤退目标为离当前位置最近的 ±2000 m 地图边界点（`-Z` 侧为 `-3000 m`）。

### 虚空生成与温顺个体（`VoidGhostLeviathansSpawnerPatch` + `TessopatherioVoidBehavior`）

- Harmony 前缀替换 `VoidGhostLeviathansSpawner.UpdateSpawn`（原版每 2 秒调度一次，`maxSpawns = 3`）。
  每次原版要生成幽灵利维坦时，若当前没有虚空泰索帕瑟里奥且随机值 `≤ 0.3`（**30%**），
  改为生成泰索帕瑟里奥并挂上 `TessopatherioVoidBehavior`；否则照旧生成幽灵利维坦。
- 虚空个体与原版幽灵利维坦共用 `spawnedCreatures` 计数，被销毁时回调
  `OnGhostLeviathanDestroyed` 并重置"已生成"标记。
- 虚空个体被禁用全部攻击组件（`AggressiveWhenSeeTarget`、`AggressiveWhenSeePlayer`、
  `AggressiveToPilotingVehicle`、`MeleeAttack`、`AttackLastTarget`、`StayAtLeashPosition`），
  声呐/叫声间隔改为 35–60 秒（普通个体 22.5–40 秒），`cellLevel = Global`。
- 行为检查每 `1 s`：离玩家 > **275 m** 销毁；玩家在虚空且距离 ≥ **100 m** 时"跟随"
  （游到离玩家更远 100 m 的位置，速度 12 m/s，`y ≤ -30`）；玩家离开虚空则"撤退"
  （朝远离玩家 50 m 的位置，速度 23 m/s，`y ≤ -20`）。

### 生物模板与属性（`Tessopatherio.CreateTemplate`）

| 项 | 数值 |
|---|---|
| 生命值 | 5000 |
| 类型 | `BehaviourType.Leviathan` / `EcoTargetType.Leviathan (2045)` |
| 单元格级别 | `VeryFar (3)` |
| `SwimRandomData` | 优先级 0.1，速度 10，半径 (45, 15, 45)，间隔 3 s，前冲 1，球形游动 true |
| `StayAtLeashData` | 优先级 0.8，速度 13，拴绳距离 75，间隔 1，最短 3 s |
| `AvoidTerrainData` | 优先级 0.5，速度 12，避障 30，扫描 35，前向 0.5，迭代 10 |
| 可被感染 | 否 |
| 质量 / 视场 | 2500 kg / `EyeFOV = -0.75` |
| `AnimateByVelocityData` | 16，俯仰 45，倾斜 45，无横移，阻尼 0.5 |
| `LocomotionData` | 加速度 13，水平转速 0.6，垂直转速 3，漂移 0.5，不越水、不上水面 |
| 扫描室可扫描 | 是 |
| `AttackLastTargetData` | 优先级 0.8，攻击速度 18，攻击阈值 0.75，最长 5 s，间隔 8 s，最短 3 s，记忆 5 s，重置攻击性 true |
| `AggressiveWhenSeeTarget` | 对玩家（`Shark`）：1.5/s，范围 125，3 环，忽略同类；对中型鱼：0.3/s，范围 75，2 环，忽略同类 |
| `AggressiveToPilotingVehicle` | 范围 40，0.6/s，间隔 1 |
| `FleeOnDamageData` | 优先级 0.5，速度 14，受伤阈值 25，持续 3 s，最短逃跑距离 20，间隔 1 |
| `BehaviourLODData` | (60, 250, 500) |
| 体型曲线 | (0, 0.8) → (1, 1.0) |
| 材质 | 材质0：UBER(5, 2, 3, Opaque) + 细节贴图（强度 0.1/0.3/0.2/0）；材质1：UBER(6, 2, 1.25, Transparent) |
| 叫声 | `CreatureVoice`：间隔 22.5–40 s，近距离 `tessopatherio_roar`，远距离 `tessopatherio_roarfar`（阈值 100 m），开场播放，触发参数 `roar`，挂 `FMOD_CustomEmitter(followParent)` |
| 尾巴 | `Spine.001` 根，`Spine.002`…`Spine.009` 共 8 节，`TrailManagerBuilder(snap=5.5, maxOffset=-1)` |

### 近战与特效（`TessopatherioMeleeAttack`）

通过 `CreaturePrefabUtils.AddMeleeAttack<TessopatherioMeleeAttack>` 加入：嘴部节点 `Mouth`、自动 `OnTouch` 回调、
`biteDamage = 60`、`biteInterval = 8 s`、`canBiteVehicle = true`；可喂食、饥饿/快乐/攻击性衰减
0.05 / 0.1 / 0.02、攻击阈值 0.1。

- 虚空个体不会攻击（检测到 `TessopatherioVoidBehavior` 直接返回）。
- **玩家**：可被攻击且处于存活状态时，若玩家血量 ≤ 60 且距离上次处决 ≥ 4 s、双方都不在演出中，
  触发 `PlayerCinematicController`（动画 `seadragon_attack`，参数 `player_death`，音效
  `tessopatherio_playerdeath`），2.425 秒后调用 `KillPlayer`（切黑屏 `CutToBlack` 并击杀玩家）；
  否则造成 60 点普通伤害并播放 `tessopatherio_bite` + 咬合动画。追击/攻击后攻击性清零。
- **小型鱼（EcoTargetType.SmallFish=2010）**：直接把目标 `Destroy`，本次冷却改为约 2.5 秒后再咬，攻击性降到 0.15。
- **玩家/中型鱼（Shark=2030 / MediumFish=2020）**：需要攻击性 ≥ 0.2 且视线无遮挡，造成 60 点伤害，攻击性清零。
- **载具**（目标父级含 `Vehicle`）：造成 80 点伤害（不检查攻击性），攻击性清零。
- 视线检测用 `UWE.Utils.RaycastIntoSharedBuffer`（`QueryTriggerInteraction.Ignore`，忽略层 -5），
  被地形/其他生物挡住就不攻击。

### 彩蛋（`_evia_a_Test_ath`、`Plugin.tessoDeath`、`myMessage`）

- 每个 `TessopatherioMeleeAttack.Start` 后自动挂 `_evia_a_Test_ath`。
- 自然生成个体（带 `TessopatherioRandomBehavior`）首次死亡时：若收音机日志目标 `myMessage`
  尚未完成，触发故事目标 `tessoDeath`（`Story.GoalType.Story`，延迟 5 s），
  HUD 提示 `A special message awaits you at your local radio!`，并在日志里写一条警告
  `It's not what you think.`（仅一次）。
- 通过控制台等非自然/非虚空方式生成的个体（无两种行为组件）：`_evia_a_Test_ath` 会把它的材质
  `_MainTex` 换成资源包里的隐藏贴图、`_Illum` 换成另一张隐藏贴图，且不会触发上述提示。
- `myMessage`：注册 2D 隐藏语音（资源名由特殊符号组成）、PDA 日志条目（字幕 key
  `Error: Subtitles not available.`，图标为隐藏贴图），并由 `StoryGoalHandler.RegisterCompoundGoal`
  注册为收音机目标（`Story.GoalType.Radio`，延迟 0，完成条件 = `tessoDeath`）——即击杀自然生成个体后，
  PDA 无线电/日志里会出现这条特殊讯息。

### 音频注册

| 音效 ID | 资源 | 声道/总线 | 距离 |
|---|---|---|---|
| `tessopatherio_playerdeath` | `TessopatherioPlayerDeath` | `bus:/master/SFX_for_pause/PDA_pause/all/SFX/reverbsend` 3D | 30–200 m |
| `tessopatherio_roar` | `TessopatherioRoar1..4` | 同上 3D，`FModMultiSounds` 随机 | 25–125 m |
| `tessopatherio_roarfar` | `TessopatherioRoar1_Far..4_Far` | 同上 3D，随机 | 25–300 m |
| `tessopatherio_bite` | `TessopatherioBite1..4` | 同上 3D，随机 | 10–100 m |
| `myMessage` | 隐藏语音资源 | `bus:/master/SFX_for_pause/PDA_pause/all/all voice/VOs` 2D | — |

### 解锁条件 / 配方 / 实体 ID

- **TechType / ClassID**：`Tessopatherio`（预制体文件名 `TessopatherioPrefab`），`unlockAtStart = false`。
- **没有制作配方、没有可制作物品、不能在工作台制造**；只能自然生成、虚空生成或控制台/命令获得。
- **PDA 百科**：路径 `Lifeforms/Fauna/Leviathans`，标题 key `Tessopatherio_Title`，正文 key
  `Tessopatherio_EncyDesc`，扫描时间 **8 秒**，图片 `TessopatherioPDAEntry`，弹窗 `TessopatherioPopup`；
  用扫描仪扫描一只泰索帕瑟里奥后解锁（`PDAScanner` 条目注册在 TechType `Tessopatherio` 上，
  扫描室也标记为可扫描）。
- **控制台**：`spawn Tessopatherio`；本模组给 `biome` 命令新增传送点 `void`（坐标 `1750, -150, 1750`），
  即 `biome void` 可直达虚空测试。
- **Mods 选项 / cfg**：上游没有配置项，本版也不新增（所有数值是代码内常量）。不会生成 cfg 或
  `Configurations/*.json`。

## 中文语言包

`language/Chinese (Simplified).json` 与 `English.json` 键完全一致（6 条）：

| key | 中文 |
|---|---|
| `Tessopatherio` | 泰索帕瑟里奥 |
| `Tooltip_Tessopatherio` | 出没于火山口边缘与虚空交界处的敌对利维坦级掠食者。 |
| `Tessopatherio_Title` | 泰索帕瑟里奥 |
| `Tessopatherio_EncyDesc` | 完整百科描述（颚部 / 猎场 / 档案 / 评估 四段） |
| `A special message awaits you at your local radio!` | 你的无线电里有一条特别讯息在等着你！ |
| `Error: Subtitles not available.` | 错误：字幕不可用。 |

- 按仓库约定，`English.json` **不注册**进 Nautilus 的 English 行，只作为英文回退表由
  `Localization.Translate` 使用；英文名称仍由 `PrefabInfo.WithTechType` 写入 English 行。
- 中文文件由 `Localization.Register` 以 `Chinese (Simplified)` 语言名注册进 Nautilus。
- 扫描/改名后，PDA 标题、百科正文、HUD 提示与日志字幕都会按当前语言解析；其它语言回退英文。

## 修掉的 bug 与清理

> 模组未安装在当前游戏目录，无历史日志可查；以下均为代码审查确认的问题，改动保持最小。

1. **异步预制体未就绪时生成会空引用**（`TessopatherioSpawnManager`）
   - 现象/根因：`Start` 里异步加载 `tessoPrefab`，但 `AttemptSpawn/SpawnTesso` 直接
     `Object.Instantiate(tessoPrefab, ...)` 后 `Radical.EnsureComponent`；若宽限期结束前加载未完成，
     `tessoPrefab == null` 会报错甚至抛异常。
   - 修复：`AttemptSpawn` 在 `tessoPrefab` 为空时直接返回、不消耗本次尝试；`SpawnTesso` 判空后再
     设置标记并生成，`Instantiate` 返回空时回滚标记。
2. **`Player.main` 在 `Start` 时为空导致永远不生成**（`TessopatherioSpawnManager`）
   - 根因：`player = Player.main` 只在 `Start` 赋值一次；场景初始化顺序变化时可能拿到 null，
     `Update` 每帧直接 `return`。
   - 修复：`Update` 中当 `player == null` 时重取 `Player.main`（虚空行为同理）。
3. **销毁后继续执行本帧逻辑**（`TessopatherioRandomBehavior` / `TessopatherioVoidBehavior`）
   - 根因：`DespawnDistance` 超距后 `Object.Destroy(gameObject)` 没有 `return`，同一帧还会继续
     `SwimTo` 或读取玩家群系。
   - 修复：销毁后直接 `return`。
4. **`Player.main` / 行为组件 / EcoTarget 判空缺失导致 NRE**
   - `TessopatherioMeleeAttack.OnTouch`：目标没有 `LiveMixin` 或没有 `EcoTarget` 时原先直接
     `component.health` / `component2.type` 空引用；补判空，并补齐 `target == null` 保护。
   - `_evia_a_Test_ath.Update`：`creatureTest` 或 `creatureTest.liveMixin` 为空时原先每帧 NRE；
     补判空；`TriggerMessage` 对 `StoryGoalManager.main` 判空。
   - `TessopatherioRandomBehavior`：`spawn`、`ALT/LT/AT`、`aggressives` 补判空；
     `UpdateVoidBehavior` 的 `main` 为空时重取 `Player.main`。
5. **Harmony 反射失效时虚空生成器静默瘫痪**（`VoidGhostLeviathansSpawnerPatch`）
   - 根因：前缀直接调用缓存的 `MethodInfo/FieldInfo`，任一为 null 会抛异常；而前缀返回 `false`
     会跳过原版 `UpdateSpawn`，导致幽灵利维坦也不生成。
   - 修复：反射成员任一为空时返回 `true` 交回原版处理；生成结果为空时回滚 `hasSpawnedTesso`，
     避免永久卡住；`spawnedCreatures` 判空。
6. **`Harmony.CreateAndPatchAll` 未保护**（`Plugin.Awake`）
   - 修复：按仓库约定包 `try/catch`，单个补丁失败时记错误但不让模组其余部分（注册生物/音效）失败。
7. **英文标题/百科在"不注册 English.json"约定下的回退**（`Localization`）
   - 根因：上游靠 `RegisterLocalizationFolder("Localization")` 把 `English.json` 一起注册到 English 行；
     本仓库禁止注册 `English.json`。若直接跳过，英文下 `Language.main.Get("Tessopatherio_Title")`
     会返回 key 本身。
   - 修复：`Localization.Translate` 先查当前语言（中文走 Nautilus 语言行），查不到再回退读取
     `language/English.json`；`English.json` 本身不注册。
8. **版本检测 / 刷屏日志**：上游代码中**没有**版本检测逻辑，也没有 `LogDebug` 或循环刷屏日志；
   仅保留 1 条启动 info（`Tessopatherio is Real!`）与彩蛋触发时的 1 条警告
   （`It's not what you think.`，属原版彩蛋行为）。

## 与上游的差异

| 类别 | 上游 1.0.1 | 本版 |
|---|---|---|
| 依赖声明 | DLL 元数据为 `com.snmodding.nautilus`、`com.lee23.ecclibrary` 硬依赖（反编译丢参数） | 源码恢复两条 `[BepInDependency]` |
| 插件版本 | `BepInPlugin` 写 `1.0.0`，压缩包/发布版本 `1.0.1` | 统一为 `1.0.1`（csproj / `[BepInPlugin]` / `package.py`） |
| 语言文件位置/加载 | `Localization/` + `RegisterLocalizationFolder("Localization")`（连 `English.json` 一起注册） | `language/` + `Localization.cs`，跳过 `English.json` 注册，只作英文回退表 |
| 简体中文 | 无 | 新增 `language/Chinese (Simplified).json`，并补 `Tessopatherio` / `Tooltip_Tessopatherio` 键 |
| 玩家可见英文硬编码 | HUD 提示与 PDA 日志字幕直接写英文 | 改为语言 key，经语言文件解析（英文不变） |
| 生成/行为健壮性 | 无判空、无异步等待、销毁后继续执行 | 见上节 1–5 的最小修复，数值/Al算法不变 |
| 彩蛋方法名 | `Plugin.__________()` | 保持同名（内部实现未改名） |
| 配置项 / Mods 选项 | 无 | 无（不新增 cfg，不放 `Configurations/*.json`） |
| 资源包 | `Assets/tessopatherio_assets`（12.7 MB） | 原样未改动，直接取自 `work/original` 打包 |

**没动的**：
- 所有生成概率、距离、时间、血量、伤害、AI 数值、素材与行为树参数（保持成品 DLL 基线）。
- `TessopatherioRandomBehavior.Retreat` 的 `-Z` 侧目标为 `-3000 m`（与其它三侧 `±2000 m` 不对称）——
  属于上游原始行为，未确认是 bug，保持不动。
- 隐藏资源名的特殊符号字符串（`■▙▜▛▟` 等）与彩蛋触发条件——原样保留。
- `_evia_a_Test_ath`、`________________` 等混淆类名——保留以避免破坏类型清单/外部引用。
- 没有动任何其他系列目录、根 README 或别人的 release zip；未部署到游戏目录。

## 目录

```
Tessopatherio/
├── README.md
├── src/TessopatherioIsReal/
│   ├── TessopatherioIsReal.csproj
│   ├── Plugin.cs / Localization.cs / EssentialPatch.cs
│   ├── Tessopatherio.cs / TessopatherioSpawnManager.cs
│   ├── TessopatherioRandomBehavior.cs / TessopatherioVoidBehavior.cs
│   ├── TessopatherioMeleeAttack.cs / VoidGhostLeviathansSpawnerPatch.cs
│   ├── ________________.cs / _evia_a_Test_ath.cs
│   └── language/{English.json, Chinese (Simplified).json}
└── work/
    ├── package.py          # 从 work/original 取大资源，打 release zip
    ├── original/           # 上游解包（不入库）
    ├── decompiled/         # 反编译参考（不入库）
    ├── gamecls/            # 反编译的游戏类参考（不入库）
    └── t1.txt / t2.txt     # 旧/新类型清单对比
```
