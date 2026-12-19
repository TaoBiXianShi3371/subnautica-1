# 零度之下生物（Below Zero Creatures）

把《深海迷航：零度之下》的 30 种生物（含利维坦、鱼群变体、水母、海猴、企鹅、三卵虫、花园水母等）、9 种可烹饪鱼类的熟食 / 腌制品、96 个 BZ 原版音效、24 份随机生成分布与 12 份固定生成点结构移植到初代《深海迷航》。资源在运行时通过 **BZtoSNLoader** 从本机安装的 Below Zero 读取，本模组不自带模型 / 贴图 / 音频文件。

> 来源：反编译自上游 `Below Zero Creatures` v1.1.3 成品包（`plugins/BelowZeroCreatures/BelowZeroCreatures.dll` 1.29 MB + 同包 `ComponentPortFramework.dll` 0.06 MB），按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass）+ BepInEx 5.4.23.5 + Nautilus 1.0.0-pre.56 重新编译。依赖 **BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus` ≥ 1.0.0.57，硬依赖）、**BZtoSNLoader**（`com.snmodding.BZtoSNLoader` ≥ 1.2.0，硬依赖，且运行前必须已安装正版 **Subnautica: Below Zero** 并保持默认 Steam 目录结构 / 在 BZtoSNLoader 配置中填好 `PathToBZFolder`）。

| 项 | 值 |
|---|---|
| 中文名 | 零度之下生物 |
| 英文名 | Below Zero Creatures |
| 版本 | 1.1.3（保持上游版本号） |
| 作者 | DLL 未署名（程序集无 Company）；插件 GUID 为 `com.kallie23.BelowZeroCreatures`，上游作者账号 kallie23 |
| 插件 GUID | `com.kallie23.BelowZeroCreatures` |
| 程序集 / DLL | `BelowZeroCreatures.dll`（主插件）+ `ComponentPortFramework.dll`（模组自带组件移植库，v1.0.0，无 BepInPlugin 特性、不是独立插件，由主 DLL 直接引用） |
| 依赖 | `com.snmodding.nautilus` ≥ 1.0.0.57、`com.snmodding.BZtoSNLoader` ≥ 1.2.0（均为硬依赖）；运行时需已安装 Subnautica: Below Zero |

## 安装

解压到 `BepInEx/plugins/`（形成 `BepInEx/plugins/BelowZeroCreatures/`）：

```
BepInEx/plugins/BelowZeroCreatures/
├── BelowZeroCreatures.dll
├── ComponentPortFramework.dll
├── language/
│   ├── Chinese (Simplified).json   # 简体中文（158 条，来自 BZ 官方语言文件并校对修改条目）
│   └── English.json                # 英文键表（158 条，仅供翻译对照，不注册进 Nautilus English 行）
├── SpawnDistributions/             # 21 份随机生成分布（原样未改动）
├── Structures/                     # 12 份固定生成点结构（原样未改动，共 220 个实体）
└── LICENSE.txt
```

前置：**Nautilus**、**BZtoSNLoader**，以及本机安装的 **Subnautica: Below Zero**（BZtoSNLoader 读取其 `SubnauticaZero_Data/StreamingAssets/aa/StandaloneWindows64` 资源 / FMOD bank 与 `SNUnmanagedData/LanguageFiles` 语言文件）。本模组没有 BepInEx 配置文件、没有 Nautilus Mods 选项页、没有 `Configurations/*.json`；所有数值均为源码常量 / 随包数据文件。

## 玩法与参数

### 生物一览

`BelowZeroCreatures.ComponentDataExport.json` 含 37 条 BZ 预制体记录，跳过 `SnowStalker` / `SnowStalkerBaby` 后注册 35 个预制体，对应 33 个 TechType（其中 30 个进入扫描 / 图鉴 / 图标列表；3 个鱼群为独立 TechType；`JellyFish_small` 与 `SquidShark_LilyPads` 分别复用 `Jellyfish` / `SquidShark` 的 TechType）。生命值为 `ModData.CreatureData` 设置值（上限 `float.MaxValue` 的不可击杀对象保留原值）。

| 中文名 | 英文名（TechType） | ClassID | 生命 | BehaviourType / CellLevel | 获取方式 |
|---|---|---|---|---:|---|
| 白化大眼仔 | Leucistic peeper (`ArcticPeeper`) | ArcticPeeper | 30 | SmallFish / Near | 随机（4 群系）；可手持、可烹饪 |
| 闪光鳐 | Shimmer ray (`ArcticRay`) | ArcticRay | 100 | MediumFish / Medium | 随机（10 群系） |
| 箭鳐 | Arrow Ray (`ArrowRay`) | ArrowRay | 30 | SmallFish / Near | 随机（4 群系）；可手持、可烹饪 |
| 箭鳐鱼群 | `ArrowRay_School` | ArrowRay_School | 100 | MediumFish / Medium | 随机（4 群系）；独立 TechType，不进扫描 / 图鉴列表 |
| 水翼鱼 | Brinewing | Brinewing | 100 | MediumFish / Near | 随机（4 群系） |
| 虎鲨 | Brute Shark | BruteShark | 200 | Shark / Medium | 结构 16 + 随机（1 群系） |
| 雪棘利维坦 | Chelicerate | Chelicerate | 5000 | Leviathan / VeryFar | 结构 4 |
| 隐鳄 | Cryptosuchus | Cryptosuchus | 200 | Shark / Medium | 随机（4 群系） |
| 盘丽鱼 | Discus fish | DiscusFish | 20 | SmallFish / Near | 随机（8 群系）；可手持、可烹饪 |
| 羽化鱼 | Feather Fish | FeatherFish | 30 | SmallFish / Near | 随机（9 群系）；可手持、可烹饪 |
| 红色羽化鱼 | Red Feather Fish | FeatherFishRed | 30 | SmallFish / Near | 随机（3 群系）；可手持、可烹饪 |
| 红色羽化鱼群 | `FeatherFishRed_School` | FeatherFishRed_School | 100 | MediumFish / Medium | 随机（3 群系）；独立 TechType，不进扫描 / 图鉴列表 |
| 羽化鱼群 | `FeatherFish_School` | FeatherFish_School | 100 | MediumFish / Medium | 随机（7 群系）；独立 TechType，不进扫描 / 图鉴列表 |
| 辉光鲸 | Glow Whale | GlowWhale | 10000 | Whale / Far | 结构 17 |
| 幻电水母 | Eye Jelly (`Jellyfish`) | JellyFish / JellyFish_small | 200 | Whale / Medium | 共享 `Jellyfish` TechType；随机（4 群系） |
| 百合海马 | Lily Paddler | LilyPaddler | 100 | MediumFish / Medium | 结构 15 |
| 唢呐鱼 | Noot Fish | NootFish | 100 | MediumFish / Near | 随机（8 群系）；可手持、可烹饪 |
| 企鹅（Pengwing） | Pengwing (`Penguin`) | Penguin | 50 | MediumFish / Medium | 结构 13；水族箱成年体 |
| 小企鹅（Pengling） | Pengling (`PenguinBaby`) | PenguinBaby | 50 | MediumFish / Medium | 结构 9；可手持；水族箱幼体 |
| 多鳍奇虾 | Pinnacarid | Pinnacarid | 100 | MediumFish / Near（强制） | 结构 24 + 随机（4 群系） |
| 碎岩拳虾 | Rock Puncher（原版 `TechType.RockPuncher` #2533） | RockPuncher | 200 | Crab / Near（强制） | 随机（6 群系） |
| 海猴 | Sea Monkey | SeaMonkey | 300 | MediumFish / Medium | 随机（2 群系）；水族箱成年体 |
| 小海猴 | Sea Monkey Baby | SeaMonkeyBaby | 100 | SmallFish / Near | 随机（2 群系）；可手持；水族箱幼体 |
| 暗影利维坦 | Shadow Leviathan | ShadowLeviathan | 5000 | Leviathan / VeryFar | 结构 2（Jellyshroom 1 + LavaZone 1） |
| 旋冰鱼 | Spinner Fish | SpinnerFish | 30 | SmallFish / Near | 随机（7 群系）；可手持、可烹饪（熟 / 腌 ID 为 `CookedSpinnerfish` / `CuredSpinnerfish`） |
| 鱿鲨 | Squidshark (`SquidShark`) | SquidShark / SquidShark_LilyPads | 1000 | Shark / Medium | 共享 `SquidShark` TechType；结构 5（3 + 2） |
| 共生鱼 | Symbiote | Symbiote | 30 | SmallFish / Near | 结构 54（TitanHolefish.structure）；可手持、可烹饪 |
| 泰坦洞鱼 | Titan holefish | TitanHolefish | 2000 | Whale / Medium | 结构 48 + 随机（2 群系）；可补充氧气 |
| 三眼鱼 | Triops | Triops | 30 | SmallFish / Near | 随机（4 群系）；可手持、可烹饪 |
| 蓝色蛋仔 | Trivalve Blue | TrivalveBlue | 500 | MediumFish / Medium | 结构 3；百科键 `TrivalveB` |
| 金色蛋仔 | Trivalve Gold | TrivalveYellow | 500 | MediumFish / Medium | 结构 2；百科键 `TrivalveA` |
| 花园水母幼年体 | Juvenile Vent Garden | SmallVentGarden | `float.MaxValue` | Leviathan / VeryFar | 结构 8 |
| 花园水母 | Vent Garden | LargeVentGarden | `float.MaxValue` | Leviathan / VeryFar | 无生成点（百科键 `VentGarden`） |

- **跳过**：`SnowStalker`、`SnowStalkerBaby`（`ShouldSkipClassId` 含 `snowstalker`）。
- **可手持 / 装备类型 `EquipmentType.Hand`**（11 种）：ArcticPeeper、ArrowRay、DiscusFish、FeatherFish、FeatherFishRed、NootFish、SpinnerFish、Triops、PenguinBaby、SeaMonkeyBaby、Symbiote。可手持生物同时加入 `GravSphereHandler`（引力球可吸附）并注册拾取音 `event:/loot/pickup_fish`。
- **背包尺寸**：不可手持生物统一 `2×2`（`WithSizeInInventory`）。
- **生物反应堆**：所有生物 `BaseBioReactor.charge[techType] = 300`。
- **水族箱（WaterPark）**：全部生物注册 `WaterParkCreatureData`；`daysToGrow = 2`、`outsideSize = 1`、不可繁殖（`canBreed = false`）且默认 `initialSize = 0.35`；`SeaMonkeyBaby → SeaMonkey`（initialSize 1）、`PenguinBaby → Penguin`（initialSize 0.5）为幼体；`SeaMonkey` 产 `SeaMonkeyBaby`、`Penguin` 产 `PenguinBaby`；可手持生物 `isPickupableOutside = true`。
- **图标**：从 BZ 的 `Assets/AddressableResources/Atlases/Items.spriteatlas` 按 `TechType.ToString().ToLower()` 取精灵注册（仅存在时）。
- **扫描与图鉴**：对 30 个非鱼群 TechType 调用 `PDAHandler.AddCustomScannerEntry(techType, 3f, false, databankKey)`（扫描 3 秒、非碎片、扫描后不销毁）→ 解锁该 TechType 与百科；百科路径 `Lifeforms/Fauna/BelowZero`，英文路径名设为 `Sector Zero`；`TrivalveBlue/Yellow` 用百科键 `TrivalveB/TrivalveA`，`LargeVentGarden` 用 `VentGarden`，其余同名。
- **行为修饰器（`CreatureModifiers`）**：
  - 近战：`BruteShark`（`bruteshark_bites`，3s 间隔）、`Chelicerate`（`chelicerate_bites`，3s）、`Cryptosuchus`（`cryptosuchus_bites`，3s）、`ShadowLeviathan`（`shadow_leviathan_bites`，3s）、`Squidshark`（`squidshark_bites`，3s）、`Symbiote`（`symbiote_bites`，1s）——在对应组件 / 骨骼上挂 `FMOD_StudioEventEmitter` 写入 `MeleeAttack.attackSound`。
  - `Chelicerate` / `ShadowLeviathan`：`AttackCyclops`（`aggressPerSecond 0.4`、`attackAggressionThreshold 0.75`、`attackPause 3`、`maxDistToLeash 160`、`swimVelocity 25`、`swimInterval 0.8`、`aggressiveToNoise (0, 0.01)`、`evaluatePriority 0.91`、`priorityMultiplier` 曲线 `(0,1)-(1,1)`；Chelicerate 语音 / 攻击音挂在头骨 `head_skele`，ShadowLeviathan 挂在 `MouthTrigger`）。
  - `Chelicerate` 额外 `LoopingAttackSound`：0.5s 检查、`chelicerate_attacking` 事件 + `sfx_creature_chelicerate_chase_loop_01` 循环音；`Squidshark`：`AttackLastTarget`（`evaluatePriority 0.6`、`swimVelocity 8`、`aggressionThreshold 0.75`、`minAttackDuration 3`、`maxAttackDuration 7`、`pauseInterval 7`、`rememberTargetTime 7`、`minActionCheckInterval 3`、`resetAggressionOnTime = true`），并删除除 `mouth` 以外物体上的 `OnTouchFixer`。
  - 语音：`ArcticRay` 20–33s（4 句 + 随机 `twist` 动画 14–20s）、`BruteShark` `roar` 16–22s、`Chelicerate` `roar` 13–18s、`Cryptosuchus` `call` 15–21s（声音索引对应动画变体）、`GlowWhale` `call` 13–22s、`PenguinBaby` 16–19s（5 句）、`Pinnacarid` `call` 12–18s（43m 外冻结刚体）、`SeaMonkey` 17–27s（3 句）、`ShadowLeviathan` `call` 20–24s、`Squidshark` `call` 13–18s。
  - 受击音（`SoundOnDamage`）：ArcticRay、Cryptosuchus、FeatherFish、FeatherFishRed、Penguin、PenguinBaby、Pinnacarid、SeaMonkey、SeaMonkeyBaby、Squidshark。
  - 动画 / 手感：`ArrowRay`/`DiscusFish`/`FeatherFish`/`FeatherFishRed`/`NootFish`/`PenguinBaby`/`SeaMonkeyBaby`/`SpinnerFish`/`Symbiote`/`Triops` 调整手持模型 `model_FP` 位置 / 角度 / 缩放与材质（如 FeatherFish `_SpecInt 2 / _Shininess 7 / _Fresnel 0.3`；Triops 缩放 0.6、颜色 0.6 灰）；各自设置手持动画参数（`boomerang`、`bladderfish`、`peeper`、`beacon`、`spadefish`、`eyeye`）。`Penguin` 强制 `on_surface=false, in_water=true`、`AnimateByVelocity` 最大速度 2.5、碰撞体 0 关 1 开、随机动画 `seal_check/swim_idle/barrell_roll` 3–9s；`RockPuncher` 挂 `AnimateByVelocity`（最大速度 1.5）并按 `OnSurfaceTracker` 设置 `on_surface`；`Pinnacarid` 按离水面 ≤1m 切 `on_surface / in_water`。
  - `Jellyfish`：挂常驻循环音 `sfx_creature_jellyfish_presence_01`（0.1–4.5m）；`LargeVentGarden`：Start/OnEnable 设 `inhale=true`；`SmallVentGarden`：游动参数 `swimRadius (20,3,20)`、`swimForward 0.5`、`swimVelocity 2`、`swimInterval 2s`。
  - `TitanHolefish`：`Collisions/AirSack` 挂氧气交互手（`capacity = 15` 氧气、`useDelay = 20s`、音效 `event:/env/bubble_pop_player`，提示 `TitanHolefishOxygenUse` = 补充氧气）；`AvoidObstacles` 仅避地形、`avoidanceDistance = 12`、`scanDistance = 12`。
- **音效**：`BzCreaturesAudio` 在 Awake 向 BZtoSNLoader 请求 **96 个** BZ 原版音效事件（名称以 `sfx_creature_*` 为主，前缀 `bz_creatures_mod_`，注册到 FMOD 总线 `bus:/master/SFX_for_pause/PDA_pause/all/SFX/creatures`，单音效 3D 距离由特性里的 min/max 决定；多音效事件用 `FModMultiSounds`）。

### 可烹饪鱼类（18 个新物品）

| 生鲜 TechType（中文） | 食物 / 水 | Cooked（烹制） | Cured（腌制） |
|---|---|---|---|
| `ArcticPeeper` 白化大眼仔 | 32 / 5 | `CookedArcticPeeper`（食物 32 / 水 +5） | `CuredArcticPeeper`（食物 32 / 水 −2） |
| `ArrowRay` 箭鳐 | 13 / 5 | `CookedArrowRay`（13 / +5） | `CuredArrowRay`（13 / −2） |
| `DiscusFish` 盘丽鱼 | 18 / 10 | `CookedDiscusFish`（18 / +10） | `CuredDiscusFish`（18 / −2） |
| `Triops` 三眼鱼 | 13 / 5 | `CookedTriops`（13 / +5） | `CuredTriops`（13 / −2） |
| `FeatherFish` 羽化鱼 | 23 / 3 | `CookedFeatherFish`（23 / +3） | `CuredFeatherFish`（23 / −2） |
| `FeatherFishRed` 红色羽化鱼 | 23 / 3 | `CookedFeatherFishRed`（23 / +3） | `CuredFeatherFishRed`（23 / −2） |
| `NootFish` 唢呐鱼 | 23 / 3 | `CookedNootFish`（23 / +3） | `CuredNootFish`（23 / −2） |
| `SpinnerFish` 旋冰鱼 | 23 / 3 | `CookedSpinnerfish`（23 / +3） | `CuredSpinnerfish`（23 / −2） |
| `Symbiote` 共生鱼 | 23 / 3 | `CookedSymbiote`（23 / +3） | `CuredSymbiote`（23 / −2） |

- **配方**：`CookedX = 1× X`（Fabricator → Cooked Food 页，`CraftTree.Type.Fabricator` + `Paths.FabricatorCookedFood`）；`CuredX = 1× X + 1× Salt`（Fabricator → Cured Food 页）。`Eatable`：`kDecayRate = 0.015`、`despawnDelay = 300s`；熟食 `decomposes/despawns = true`，腌制品 `decomposes/despawns = false`。每个生鲜通过 `CraftDataHandler.SetCookedVariant` 绑定熟食。
- **解锁条件**：`SetUnlock(生鲜 TechType, 1)` —— 首次获得 / 分析对应生鲜生物后解锁熟食与腌制品蓝图；PDA 分组 `TechGroup.Survival`，分类熟食 `TechCategory.CookedFood` / 腌制 `TechCategory.CuredFood`；鱼群 TechType 不在解锁 / 百科范围。

### 生成数据（原样未改动）

**随机生成分布 `SpawnDistributions/`**（每项为 `biomeId(档位数量, 概率)`）：

| 文件 | biome(prob) |
|---|---|
| ArcticPeeper | 1503(0.6), 1507(0.5), 1516(0.15), 1509(2.0) |
| ArcticRay | 1518(0.1), 1519(0.04), 1508(0.1), 1501(0.2), 1502(0.3), 1516(0.1), 1216(0.03), 1620(0.01), 1319(0.05), 1403(0.07) |
| ArrowRay | 1702(1.0), 1700(0.5), 2802(1.0), 423(0.5) |
| ArrowRay_School | 1702(0.2), 1700(0.2), 2802(0.2), 423(0.1) |
| Brinewing | 2206(0.01), 2406(0.02), 2407(0.05), 2906(0.005) |
| BruteShark | 1403(0.04) |
| Cryptosuchus | 2504(0.03), 2503(0.03), 1009(0.1), 1011(0.1) |
| DiscusFish | 1702(1.0), 2802(1.0), 423(0.4), 217(0.3), 206(0.8), 205(0.2), 104(0.4), 1013(0.75) |
| FeatherFish | 115(0.1), 105(0.7), 1203(0.8), 520(0.5), 519(0.5), 1304(0.2), 1300(0.5), 1400(0.3/0.2) |
| FeatherFishRed | 825(0.3), 824(0.3), 836(0.5) |
| FeatherFishRed_School | 825(0.1), 824(0.1), 836(0.1) |
| FeatherFish_School | 115(0.1), 1203(0.4), 520(0.15), 519(0.1), 1304(0.1), 1300(0.4), 1400(0.3) |
| Jellyfish | 1908(0.2), 2109(0.01), 520(0.01), 1319(0.02) |
| NootFish | 2206(0.007), 2406(0.01), 2407(0.04), 2906(0.002), 401(0.4), 404(0.4), 422(0.4), 423(0.5) |
| Pinnacarid | 205(0.05), 102(0.11), 424(0.3), 423(0.1) |
| RockPuncher | 1700(0.06), 1300(0.08), 1020(0.06), 1011(0.05), 1009(0.2), 1600(0.12) |
| SeaMonkey | 302(0.1), 217(0.2) |
| SeaMonkeyBaby | 302(0.1), 217(0.1) |
| Spinnerfish | 1702(1.0), 2802(1.0), 205(0.2), 302(0.2), 304(0.5), 211(1.5) |
| TitanHolefish | 325(0.025), 1319(0.01) |
| Triops | 603(1.0), 117(0.6), 605(1.0), 508(0.6) |

**固定生成点 `Structures/`**（`CoordinatedSpawnsHandler` 坐标 + 旋转 + 缩放，生成后写 `UniqueIdentifier.Id`；共 220 个实体）：

| 文件 | 实体（数量） |
|---|---|
| BruteSharkSpawns | BruteShark ×16 |
| ChelicerateSpawns | Chelicerate ×4 |
| GlowWhaleSpawns | GlowWhale ×17 |
| LilyPaddlerSpawns | LilyPaddler ×15 |
| PengwingSpawns | Penguin ×13、PenguinBaby ×9 |
| PinnicardSpawns | Pinnacarid ×24 |
| ShadowLeviathanSpawns-Jellyshroom | ShadowLeviathan ×1 |
| ShadowLeviathanSpawns-LavaZone | ShadowLeviathan ×1 |
| SquidSharkSpawns | SquidShark ×3、SquidShark_LilyPads ×2 |
| TitanHolefish | TitanHolefish ×48、Symbiote ×54 |
| TrivalveSpawns | TrivalveBlue ×3、TrivalveYellow ×2 |
| VentGardenSpawns | SmallVentGarden ×8 |

`WorldEntityInfo`：`slotType = EntitySlot.Type.Creature`、`localScale = 1`、`prefabZUp = false`，`cellLevel` 取 `ModData.CreatureData[techType].CellLevel`。

## 配置项 / 可调参数

- BepInEx `.cfg`：**无**（本模组不创建 `ConfigFile`）。
- Nautilus Mods 选项页：**无**。
- 可调数值均在源码常量 / 数据文件中：扫描时间 `3s`、生物反应堆充能 `300`、不可手持背包尺寸 `2×2`、烹饪腐烂速率 `0.015` / 摆放延迟 `300s`、TitanHolefish 供氧 `15` / 冷却 `20s`、水族箱成长 `2` 天、`FreezeRigidbodyWhenFar.freezeDist = 43`、各修饰器数值见上，生成分布见 `SpawnDistributions/*.json` 与 `Structures/*.structure`。

## 本次修复 / 清理

| 类别 | 上游情况 | 本版处理 |
|---|---|---|
| publicized 私有字段 | 上游用 publicized `Assembly-CSharp` 编译，直接读写游戏 private 字段：`Creature.traitsAnimator`、`AggressiveWhenSeeTarget.creature`、`WaterParkCreature.data`、`CreatureDeath.respawnerPrefab`、`LiveMixin.defaultHealth`、`BaseBioReactor.charge`、`CreatureData.behaviourTypeList`、`CreatureAction.priorityMultiplier`、`CreatureAction.minActionCheckInterval` | 真实程序集编译不过；`ComponentPortFramework.CreatureFixUtils` 与新增 `BelowZeroCreatures.GameAccess` 改为静态缓存的 `FieldInfo` 反射（仅加载期构造预制体时调用，非热路径），字段缺失时安全跳过 |
| 已删除 API | `UWE.Utils.InstantiateDeactivated` 在当前游戏已移除 | 新增 `InstantiateUtils.InstantiateDeactivated`（`Instantiate` + `SetActive(false)`），用于 `BzCreaturePrefab` / `CookedCreature` |
| 刷屏日志 | `BzCreaturesAudio` 每注册一个音效事件打一条 `LogInfo`（96 条）；`PrefabComponentSerializer` 对每个对象引用 / 字段打 `Debug` 日志（37 个预制体共 1369 个组件、1650 个引用，约 1650+ 条 `[Component Serializer] Set field ...`）以及每次序列化空字段的 Debug 日志 | 音效改为 1 条汇总 `Queued N Below Zero sound event(s)...`；删除所有 `LogLevel.Debug` 级别的逐字段 / 逐引用日志和空字段跳过日志；仅保留真正失败时的 Error / Warning（找不到组件类型、找不到引用 ID 等） |
| 硬编码枚举数值 | 反编译产物里 `(TechType)2504`、`(TechType)9`、`(EquipmentType)1`、`(TechGroup)1`、`(TechCategory)(5/4)`、`(CraftTree.Type)1`、`(Type)4`、`(BehaviourType)2..8`、`(CellLevel)0..3` | 全部改为具名枚举（`TechType.Peeper`、`TechType.Salt`、`EquipmentType.Hand`、`TechGroup.Survival`、`TechCategory.CookedFood/CuredFood`、`CraftTree.Type.Fabricator`、`EntitySlot.Type.Creature`、`BehaviourType.*`、`CellLevel.*`），当前版本数值与上游一致 |
| 共享 TechType 变体生命值 | `BzCreaturePrefab` 只按 `Info.ClassID` 查 `ModData.CreatureData`；`JellyFish_small` 命中不到 `Jellyfish` 条目 → 回落 100 血并打 `Couldn't find max health for creature: JellyFish_small` 警告，且不挂 `InfectedMixin` | 新增 `ModData.TryGetCreatureData`：先按 ClassID，再按 `Info.TechType.ToString()` 查；`JellyFish_small` 现与 `JellyFish` 同为 200 血并参与感染判定 |
| 简体中文 | 上游无语言文件，运行时仅从 BZ 语言文件动态读取 | 新增 `language/Chinese (Simplified).json` + `language/English.json`（各 158 条）；`Localization.Register()` 在 Awake 仅注册非 English 语言（`LanguageHandler.RegisterLocalization`），**English.json 不注册进 Nautilus**（英文仍由 BZtoSNLoader 运行时填充）。译文取自 BZ 官方简体中文语言文件，并修正：`ArcticRay`→闪光鳐、`ArcticPeeper`→白化大眼仔（含熟 / 腌与图鉴，对应上游英文改名 `Shimmer ray` / `Leucistic peeper`）；3 篇被上游改写设定的百科（ArcticRay、ArcticPeeper、Brinewing）按改写后英文重译；BZ 缺失的 4 条 `Tooltip_Chelicerate/ShadowLeviathan/SmallVentGarden/LargeVentGarden` 补写中英文；修掉官方错字 `泰坦洞洞鱼`→`泰坦洞鱼`、`铁饼鱼`→`盘丽鱼` |

**移除的版本 / 信息检测**：本模组两枚 DLL 内**没有**游戏 / 模组版本号比较、安装完整性探测或条件屏蔽逻辑（仅保留 `[BepInPlugin]` / `[BepInDependency]` 元数据与 `PluginInfo` 常量）；`ComponentPortFramework.Sn1TypeDatabase` 初始化时会按 1156 个 SN1 类型名做一次存在性映射，已实测当前游戏 1156/1156 全部命中，正常不产生日志。

## 与上游的差异

| 项 | 上游 v1.1.3 | 本版 | 原因 |
|---|---|---|---|
| 二进制 | `BelowZeroCreatures.dll` 1.29 MB / `ComponentPortFramework.dll` 0.06 MB | 重新编译为 1.28 MB / 0.04 MB | 真实程序集 + .NET Framework 4.7.2 Release 重新编译 |
| 私有字段访问 | 直接访问（publicized） | 反射（缓存 `FieldInfo`） | 真实 `Assembly-CSharp` 中为 private |
| `InstantiateDeactivated` | `UWE.Utils.InstantiateDeactivated` | `InstantiateUtils.InstantiateDeactivated` | 游戏已删除该 API |
| 日志量 | 96 条音效 Info + ~1650 条 Debug + 序列化 Debug | 仅 1 条音效汇总 + 结构 2 条 + 启动 1 条 + 语言 1 条 + 异常警告 / 错误 | 去刷屏，只留必要日志 |
| `JellyFish_small` 生命值 | 100（查找失败回落，伴随警告） | 200（回退按 TechType 查找 `Jellyfish` 数据） | 明显的数据查找不一致 bug |
| 语言文件 | 无 | `language/Chinese (Simplified).json` + `English.json`（158 条） | 简体中文本地化 |
| 枚举写法 | 数字强转 | 具名枚举 | 防游戏版本枚举值变动 |
| 数据文件 | `SpawnDistributions/` 21 份、`Structures/` 12 份 | 原样保留、未改动 | 行为基线 |
| 程序集版本号 | 1.1.3.0 / 1.0.0.0 | 0.0.0.0（沿用仓库其它系列 `GenerateAssemblyInfo=false` 约定） | 不影响 BepInEx（版本来自 `[BepInPlugin]`） |

**没动的及原因**：

- `SnowStalker` / `SnowStalkerBaby` 被上游显式跳过、`JellyFish` 与 `JellyFish_small` 共享 `Jellyfish` TechType、`SquidShark` 与 `SquidShark_LilyPads` 共享 `SquidShark` TechType、3 个鱼群使用独立 TechType 且不进扫描 / 图鉴列表——均为上游设计，原样保留。
- 上游 `PdaEntryModifications` / `EnglishNameReplacements` 在运行时对 BZ 英文文案的字符串替换逻辑未改（游戏内英文仍走 BZtoSNLoader 动态加载）；`English.json` 只是把最终结果抄了一份作对照。
- BZ 官方中文里其它不够通顺但不算错字的译文（如水翼鱼、多鳍奇虾等）原样采用，避免玩家看惯的 BZ 官方译名突变。
- `BZtoSNLoader`（外部前置）不打包、不修改；其自身的版本 / 安装检测属于另一个系列。
- 未在游戏目录部署或运行实机测试（按任务硬规则不安装到游戏）。

## 目录

```
BelowZeroCreatures/
├── README.md
├── src/
│   ├── BelowZeroCreatures/          # 主插件源码（BelowZeroCreatures.csproj）+ language/
│   ├── ComponentPortFramework/      # 组件移植库源码（ComponentPortFramework.csproj）+ Resources/ComponentPortFramework.SN1Classes
│   └── Shared/Polyfills.cs          # net472 的 IsExternalInit shim
└── work/
    ├── original/                    # 上游 zip 解压（DLL、SpawnDistributions、Structures）
    ├── decompiled/                  # ILSpy 反编译产物；内嵌 JSON 资源另存 `work/original/BelowZeroCreatures.ComponentDataExport.json`
    ├── ref/                         # 编译用外部引用（BZtoSNLoader.dll 1.2.0、System.Memory.dll 4.0.5.0）
    ├── package.py                   # 组包到 release/零度之下生物_Nautilus_v1.1.3.zip
    ├── types_orig_*.txt / types_new_*.txt
    └── out/
```

构建（两个项目一起编译，组件库以 `ProjectReference` 引用）：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build BelowZeroCreatures/src/BelowZeroCreatures/BelowZeroCreatures.csproj -c Release
python BelowZeroCreatures/work/package.py
```

- 编译结果：**0 错误 0 警告**（两项目）。
- 类型对比（`ilspycmd -l c`）：旧 / 新业务类型一一对应。`orig-only` 只剩编译器 polyfill（`System.Diagnostics.CodeAnalysis.*` / `System.Runtime.CompilerServices.*` / `System.Index` 等）与旧命名的协程状态机；`new-only` 为等价重命名的协程状态机（`_003C..._003Ed__N`）及新增 `GameAccess`、`InstantiateUtils`、`Localization`。
- 内嵌资源校验：`BelowZeroCreatures.ComponentDataExport.json`（1.19 MB，从上游 DLL 抽出后放在 `work/original/`，不进 `src/`）与 `ComponentPortFramework.SN1Classes`（21 KB/1156 行）均按原名嵌入；`C#` 源码 0 中文字符串；`English.json` 不注册进 Nautilus。`BelowZeroCreatures` 仅额外引用 `System.Memory 4.0.5.0`（BZtoSNLoader 自带并在运行时加载该程序集）。
