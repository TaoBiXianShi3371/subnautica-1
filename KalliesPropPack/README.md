# Kallie's Prop Pack（卡莉道具包）

为《深海迷航》添加一整套可复用的场景道具预置体：实验室模块化构件（灯具、墙板、地板、玻璃窗、立柱、走道、楼梯、护栏、贴花）、珊瑚礁与植被、接线套件零件、海带根与染色草、单细胞地形、先驱者建筑残件、生物尸体、环境特效和 4 个自定义生态区，并附带对应环境音与触手攻击音效。

> 来源：反编译自上游 `KallieʼsPropPack.dll` v1.3.18 成品 DLL，按真实游戏程序集（Assembly-CSharp + BepInEx + Nautilus）重新编译。依赖 **BepInEx 5.4.23** + **Nautilus**（`com.snmodding.nautilus` ≥ 1.0.0.53）。

| 项 | 值 |
|---|---|
| 中文名 | 卡莉道具包 |
| 英文名 | Kallie's Prop Pack |
| 版本 | 1.3.18（保持上游版本号） |
| 作者 | lee23（命名空间与资源路径署名为 Kallie，据插件 GUID 与程序集命名） |
| 插件 GUID | `com.lee23.kalliesproppack` |
| 程序集名 | `KallieʼsPropPack.dll`（`ʼ` 为 U+02BC，沿用上游文件名） |
| 依赖 | Nautilus（`com.snmodding.nautilus`，`[BepInDependency(..., "1.0.0.53")]`）、BepInEx 5 + Harmony |

## 安装

解压到 `BepInEx/plugins/`，目录结构如下（根目录名 `Kallie'sPropPack` 沿用上游，DLL 文件名保持上游的 `KallieʼsPropPack.dll`）：

```
BepInEx/plugins/Kallie'sPropPack/
├── Assets/
│   └── kalliesproppack               # 177 MB 上游资源包，原样保留，未改动
├── language/
│   ├── Chinese (Simplified).json     # 简体中文（209 条）
│   └── English.json                  # 英文键表（209 条，不注册进 Nautilus 英文行）
├── KallieʼsPropPack.dll
└── LICENSE.txt
```

前置：**Nautilus**。无配置文件，无 Mods 选项页。

## 玩法与参数

### 物品 / 预置体

本模组**不添加可制作物品、不添加蓝图、不添加建造菜单条目**。所有预置体通过 Nautilus 注册为 TechType 和世界实体，供其它模组、建造/摆件类工具或开发者控制台引用（`PrefabInfo.WithTechType(..., unlockAtStart: false)`，没有调用 `CraftDataHandler.AddBuildable` / `CraftTreeHandler` / `KnownTech`）。

- **解锁条件**：无。没有前置 TechType，不通过扫描、蓝图或工作台解锁；本模组不往 `KnownTech` 写入任何条目。
- **制作位置与配方**：无。没有制造机 / 工作台 / 建造菜单配方。
- **可调项 / cfg 键**：无。不读写 BepInEx cfg，也没有 Mods 选项；以下数值均为代码/预置体固定值。
- **物品 ID（TechType / ClassID）**：完整显示名键表见 `language/English.json`（209 条，`KalliesLab_*`、`KalliesReef_*`、`WiringKit_*`）；其余程序直接注册的 ClassID 见下方分类。

| 分类 | 数量 / 代表 ClassID |
|---|---|
| 实验室构件 | 129 条本地化显示名：`KalliesLab_LabLight_Wall01/02/03_*`、`KalliesLab_LabLight_Ceiling_*`、`KalliesLab_SmallCeilingLight_*`、`KalliesLab_FloorPlate*`、`KalliesLab_WallPanel_*`、`KalliesLab_WallCorner_*`、`KalliesLab_GlassPane*`、`KalliesLab_Pillar_*`、`KalliesLab_Walkway_*`、`KalliesLab_FlotationDevice` 等 |
| 珊瑚礁 / 植被 | 71 条本地化显示名：`KalliesReef_LilliesGrace_*`、`KalliesReef_AngelinaCoral_1`、`KalliesReef_RubianSponge_*`、`KalliesReef_Glowthorn_*`、`KalliesReef_SyleneDisk_*`、`KalliesReef_LuminantEarthenTubes_*`、`KalliesReef_CoralRock*`、`KalliesReef_Seaweed*` 及各 `_Group*` / `_Cluster*` 组合变体 |
| 接线套件零件 | 9 条：`WiringKit_Multimeter`、`WiringKit_O_Ring`、`WiringKit_Pliers`、`WiringKit_RingTerminal`、`WiringKit_SignalProcessor500`、`WiringKit_Wire_DataCable`、`WiringKit_Wire_OpticCable`、`WiringKit_WirelessConnector`、`WiringKit_WireTerminal` |
| 海带根 / 海带灯 | 13 个海带根变体 `Kallies_KelpRoot_Small_01..05`、`Kallies_KelpRoot_Large_01..04`（含 `_Light` 发光变体）；10 个灯预置体 `KelpLight_Small/Medium/Far/VeryFar_Dim/Normal`、`LushBrineLight_Far/VeryFar_Dim`；`HangingCreepvineSeedCluster`、`HangingSeaweedFixed` |
| 沙堆 / 染色草 | `Kallies_Sandpile`；49 种 `Kallie_Grass_*`（`CoralGrass_*`、`Kelp_01/02_*`、`Anemone_*`、`Bush1_*`、`Bush2_*`） |
| 单细胞地形 | `Kallies_SingleCellGround`、`Kallies_SingleCellGround_LoadFar`、`Kallies_SingleCellGround_Rock`、`Kallies_SingleCellGround_Rock_LoadFar`、`Kallies_SingleCellRib_01..04`、`Kallies_SingleCell_Blob_Round/Flat/Oblong/Tetrahedron`、`Kallies_SingleCell_Tentacle_1/2` |
| 紫松树 | `Kallies_PurplePineTree` |
| 先驱者建筑残件 | 15 个 `Kallies_Precursor*`（`PrecursorGirder`、`PrecursorCeilingMolding1/2`、`PrecursorCeilingTile1/2/3`、`PrecursorLongCeilingTile1`、`PrecursorWallMod1`、`PrecursorWallMod1_Far`、`PrecursorWallMod2`、`PrecursorFloorTile1`、`PrecursorWarperFactoryBase/Top/Support`、`TeleporterDecoration`）；8 个无碰撞块 `nocollision_precursor_block_deco_glow/square1/2/3/plain/maze1/maze2/weird`；`Obelisk_AnimatedLight` |
| 生物尸体 | 14 个 `Kallies_Corpse_*`：`Reaper`、`GhostLeviathan`、`SeaDragon`、`Crabsquid`、`Reefback`、`Stalker`、`Gasopod`、`Boneshark`、`Sandshark`、`AlienRobot`、`Warper`、`RiverProwler`、`Ampeel`、`SeaTreader` |
| 自定义点光源 | 1 个：`EarthenCoralPointLight`（颜色 `(1, 0.655, 0.655)`、强度 `4`、范围 `0.2`、资源路径 `KallieʼsPropPack/Lights`，在 6 张注册表加载后注册） |
| 特效 / 挂件 / 可碎冰 | `BaseLeakSprayVFX`、`BaseLeakUnderwaterSprayVFX`、`BaseLeakRunOnWallVFX`、`FireExtinguisherHolderDeco`、`Kallies_ShatterableGlacialRock`、`LushCaveBrine` |
| 资源包 JSON 表格加载 | `Assets/kalliesproppack` 内 6 张注册表：`LabPrefabs`、`CoralPrefabs`、`IcePrefabs`、`ShatteredArchitectPrefabs`、`CavePrefabs`、`WiringKitPrefabs`，由 6 个工厂类（`StaticLabProp`、`CoralFactory`、`IceFactory`、`ShatteredArchitectFactory`、`CaveRockFactory`、`WiringKitFactory`）按变体参数生成 |

### 自定义生态区（`BiomeUtils.CreateBiomeSettings` 参数）

| 生态区 / 体积预置体 | 形状 / 优先级 / CellLevel | 吸收 (RGB) / 散射 | 散射色 / 浑浊度 | 发射色 / 强度 | 起始距离 / 阳光 / 环境光 / 温度 | 天空 / 环境音 |
|---|---|---|---|---|---|---|
| `lushcave` / `LushCaveVolume` | 球体（0）/ 优先级 25 / 2 | (17, 14, 8) / 0.4 | 白 / 1.3 | (0.3, 0.4, 0.3) / 0.3 | 25 / 0 / 1 / 27 ℃ | `SkyMushroomForestCave` / `LushCaveAmbience`（仅室外） |
| `lushcave_brine` / `LushCaveBrine` | 克隆原版 `d931cce0-b6b3-4f70-aa08-e1ed5ef12b29`，CellLevel 3 | (17, 14, 8) / 2 | 白 / 3 | (0.3, 0.6, 0.6) / 1 | 2 / 0 / 2 / 24 ℃ | `SkyMushroomForestCave` / 无 |
| `singlecell` / `SCLVolume` | 立方体（1）/ 优先级 10 / 2 | (2.4, 2.1, 1.2) / 1 | (0.5, 1, 1) / 1.5 | (0.9, 0.9, 0.9) / 0.015 | 30 / 2 / 2 / 16 ℃ | `SkyMountains` / `SCL_Ambience`（Always） |
| `frozensinglecell` / `FrozenSCLVolume` | 立方体（1）/ 优先级 10 / 2 | (2.4, 2.1, 1) / 0.9 | (0.4, 0.7, 1) / 1 | (0.9, 0.9, 0.9) / 0.005 | 30 / 2 / 2 / -15 ℃ | `SkyMountains` / `FrozenSCL_Ambience`（Always） |

### 组件内置数值（不可配置）

- `LabLightFlicker`：闪烁间隔 `minFlickerSpeed = 0.04`、`maxFlickerSpeed = 0.2`；亮度 `0.1–1`；关闭游戏闪烁（`MiscSettings.flashes == false`）时改为 `0.5–0.8` 秒；`forceLightOff` 为 true 时保持熄灭。
- `SclTentacleBehaviour`：`attackRadius = 20`，`attackInterval = 10`，`emergeDurationMin/Max = 30/60`，`minBuryDuration = 7`，`lightDetectionRange = 100`，`minLightIntensity = 0.1`；触手命中对基地造成 37 伤害 / 推力 8，对载具造成 20 伤害 / 推力 17（三者均为 `DealDamage` 2 秒延迟后结算）。
- `ShatterableIceBehaviour`：半径平方判定；`ShatterInRadius` 对范围内未碎冰块切换为碎裂模型并播放 `shatterSound`。
- 音频：3 条环境音淡出 2 秒，走背景总线 `bus:/master/SFX_for_pause/PDA_pause/all/SFX/backgrounds`；`SclTentacleHit` 为 2 个随机 3D 音效，最小/最大距离 5/40。

## 修掉的 bug 与兼容性修复

上游未装过、无 `LogOutput.log` 运行证据，以下问题均来自对反编译源码与游戏真实程序集的静态核对。

### 1. 触手命中音效被重复加载并注册 3 次（`PropPackAudio`）

- **现象**：`RegisterAmbience` 被调用 3 次（3 条环境音），但该方法内部每次都顺便加载 `TentacleHit1/2` 并注册 `"SclTentacleHit"`，导致 2 个 AudioClip / FMOD Sound 被加载 3 遍、同一 ID 被覆盖注册 3 次，前两次注册的 `FModMultiSounds` 及其 FMOD Sound 句柄被泄漏。
- **根因**：音效注册逻辑错误地放在 `RegisterAmbience` 内。
- **改法**：拆出 `RegisterTentacleHitSound()`，`RegisterAudio()` 末尾只调用一次；3 条环境音注册保持原顺序与原参数。

### 2. 紫松树找不到原版实体时仍继续 `Instantiate(null)`

- **现象**：`PurplePineTree.BuildGameObject` 在 `PrefabDatabase.GetPrefabAsync` 返回空预置体时只打一条 warning，随后仍执行 `Object.Instantiate(_entityPrefab, ...)`；若某个实体缺失，`Instantiate` 会抛异常并中断整棵紫松树的构建协程。
- **根因**：判空分支缺少跳过逻辑。
- **改法**：警告日志带上缺失的 ClassID，并直接跳到枚举器下一项（`goto IL_0210`）；其余实体继续构建。

### 3. `BaseLeakVFX` 原版 `BaseRoom.prefab` 加载失败后空引用

- **现象**：`CreateSprayPrefabAsync` / `CreateRunOnWallPrefabAsync` 在 `TryGetPrefab` 失败后只记 error，仍读取 `roomPrefab.transform...`，会触发 `NullReferenceException` 并打断预置体工厂协程。
- **根因**：失败分支没有提前结束协程。
- **改法**：失败时记录 error，调用 `result?.Set(null)` 并 `return false` 结束协程；成功路径不变。

### 4. `EpicPrefabLoader` 资源包缺资源时继续 `Instantiate(null)`

- **现象**：`LoadAssetAsync<GameObject>` 结果为空时仅 `LogError`，然后对 null 调用 `Object.Instantiate`，异常会中断该预置体的异步工厂。
- **根因**：缺少失败后的返回。
- **改法**：记录 error 后 `gameObject.Set(null)` 并 `return false`；正常资源路径不变。

### 5. `LabLightFlicker` 的 `forceLightOff` 失效与重复注册

- **现象**：`OnEnable` 无条件调用 `BehaviourUpdateUtils.Register`，`Start` 又在 `!forceLightOff` 时再注册一次；`ManagedUpdate` 也不检查 `forceLightOff`。因此即使 `forceLightOff == true`，灯仍会被调度更新并开始闪烁；非关闭灯则重复注册。
- **根因**：注册入口重复，更新条件缺少 `forceLightOff` 判断。
- **改法**：只在 `OnEnable` 且 `!forceLightOff` 时注册；删掉 `Start` 里的重复注册；`ManagedUpdate` 增加 `forceLightOff` 早退保护。当前 `StaticLabProp` 未给 `forceLightOff` 赋值，默认行为不变。

### 6. 真实程序集兼容性归一化（行为不变）

- `SubRoot.live` 在当前真实 `Assembly-CSharp` 中是私有字段（上游用 publicized 编译直接访问）：`SclTentacleBehaviour.DealDamage` 改为 `GetComponent<LiveMixin>()`，与 Awake 中缓存的是同一个组件。
- `Utils.OverlapSphereIntoSharedBuffer` / `Utils.sharedColliderBuffer` / `Utils.InstantiateDeactivated` 明确限定为 `UWE.Utils.*`（位于 `Assembly-CSharp-firstpass`）。
- 嵌套枚举/类型补全：`LargeWorldEntity.CellLevel`、`MaterialUtils.MaterialType`、`ParticleSystem.MainModule`、`WaterscapeVolume.Settings`、`BiomeHandler.SkyReference`、`AtmosphereVolumeTemplate.VolumeShape`、`FMODGameParams.InteriorState`、`WaitScreenHandler.WaitScreenTask`、`EntitySlot.Type`、`AudioUtils.BusPaths`。
- `Harmony.CreateAndPatchAll` 包 `try/catch`（本模组实际没有任何 Harmony 补丁，失败只记日志不影响注册）；`net472` 47 处 `ref` 强转和 2 处 `_002Ector` 归一化；`WavingEffectModifier` 的 init 属性改为对象初始化器；`WorldEntityDatabaseHandler.AddCustomInfo` 的槽位类型改为 `EntitySlot.Type`；添加 `IsExternalInit` / `required` 成员 polyfill 与 `Unity.Addressables` 引用。

### 日志与版本检测清理

全量扫描反编译源码与重建源码后确认：**上游没有版本检测（不读取游戏/模组版本做分支），也没有心跳、周期、每次调用或调试打印类刷屏日志**，因此没有可删除的版本检测或刷屏日志。保留的日志仅有：

- `Awake` 的 1 条加载日志 `Plugin com.lee23.kalliesproppack is loaded!`；
- 资源/实体缺失或注册失败时的 `LogError` / `LogWarning`（`EpicPrefabLoader`、`StaticLabProp`、`BaseLeakVFX`、`ChildPrefabUtils`、`PurplePineTree`、`ChildPrefabUtils`），以及 `Localization` 注册失败时的错误日志。

## 1.3.18 合并改动（相对 1.3.17）

上游 1.3.18 相对 1.3.17 的全部改动（经旧/新成品 DLL 反编译逐文件 diff 与类型清单对比确认）：

1. **版本号**：`BepInPlugin` 特性版本、`PluginInfo.PLUGIN_VERSION`、程序集版本 `1.3.17` → `1.3.18`。
2. **新增 1 个自定义点光源预置体**：`Plugin.InitializePrefabs` 末尾（`WiringKitPrefabs` 注册表加载之后）新增
   `new LightPrefab("EarthenCoralPointLight", "KallieʼsPropPack/Lights", new Color(1f, 0.655f, 0.655f), 4f, 0.2f).Register();`，并补 `using KallieʼsPropPack.Prefabs;`。
3. **`KelpRoot.cs`**：反编译结果仅有 `IL_` 注释偏移与 `(name == "model" || name == "models") ? true : false` 化简差异，语义完全相同，本版源码无需改动。
4. **本地化**：上游 `Localization/English.json` 与 1.3.17 逐字节内容一致（209 条），没有新增/修改/删除键，因此无需新增中文翻译。
5. **资源包**：`Assets/kalliesproppack` 与 1.3.17 逐字节一致（177,047,041 字节，MD5 `62ffc55c22cb9dae76ebdbe90b795bec`），原样复用。
6. 无新增/删除/改名任何类或方法（`ilspycmd -l c` 类型清单旧/新完全一致，123 个类型）；无新增版本检测、配置项或日志。

## 与上游 1.3.18 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 程序集 / GUID / 版本 | `KallieʼsPropPack.dll`，GUID `com.lee23.kalliesproppack`，v1.3.18 | 同名、同 GUID、同版本 1.3.18，按真实游戏程序集重编译 |
| 资源包 | `Assets/kalliesproppack`（177 MB） | 原样复用，未改动一个字节（打包时直接从 `work/original/` 取） |
| 本地化 | 仅 `Localization/English.json`，`LanguageHandler.RegisterLocalizationFolder("Localization")` | 改为 `language/English.json` + `language/Chinese (Simplified).json`；新增 `Localization.cs` 逐个注册除 `English.json` 外的语言文件；`English.json` 只作键表不注册 |
| 中文名 | 无中文 | 209 条显示名全部翻译（实验室构件、珊瑚礁/植被、接线套件零件），如 `LabLight_Wall03_Default` → `实验室壁灯 03（默认）`、`Multimeter (wiring kit)` → `万用表（接线套件）` |
| 触手音效 | 3 次环境音注册各重复加载/注册一次触手命中音 | 拆分后只加载/注册一次，消除重复句柄 |
| 缺失资源容错 | 紫松树 / BaseLeakVFX / EpicPrefabLoader 判空后继续解引用 | 记录日志后跳过或返回空结果，不打断协程 |
| 闪烁灯调度 | `OnEnable` + `Start` 重复注册，`forceLightOff` 仍更新 | 单次注册，`forceLightOff` 时不注册且不更新 |
| publicized 访问 | 直接访问 `SubRoot.live` 等 | 改用公开 `GetComponent<LiveMixin>()`；补全嵌套类型限定 |
| Harmony 调用 | `Harmony.CreateAndPatchAll` 裸调（0 个补丁） | `try/catch` 包裹，失败只记日志 |
| 日志 | 无版本检测、无刷屏日志 | 保持，仅保留启动 1 条与失败诊断日志 |

**没动的**：

- `Assets/kalliesproppack` 资源包内容、6 张注册表与 6 个工厂类的生成逻辑；
- 1.3.18 新增的 `EarthenCoralPointLight` 注册位置、类 ID、资源路径与颜色/强度/范围参数（原样保留）；
- 所有预置体的注册顺序、ClassID、TechType 名称、克隆来源 UUID、生物尸体对应的原版 TechType 数值（2512–2562 等）、单细胞/实验室/珊瑚变体参数；
- 4 个生态区的吸收/散射/浑浊度/发射/温度等全部数值与天空引用；
- `DestroyIfIdMatches` 的判定字段（当前比较 `UniqueIdentifier.Id`，仓库内无运行日志可证明其预期目标，按最小改动保留）；
- `SclTentacleBehaviour._alwaysActive = true`（上游行为为常驻激活、不埋地；保留，不改触手逻辑）；
- 无新增可调项、无 cfg、无 Mods 选项（上游即无）。

**已知差异说明**：按仓库硬约定 `English.json` 不注册进 Nautilus 英文行；本模组没有在代码里为这批道具写入英文显示名，因此英文客户端在没有英文语言行时会回退显示 ClassID，中文客户端显示 `Chinese (Simplified).json` 的译文。上游 `English.json` 的 209 条键值与本版 `language/English.json` 完全一致。

## 构建与交接

- 构建：`DOTNET_ROOT=D:/TOOL/.NET D:/TOOL/.NET/dotnet.exe build src/KalliesPropPack/KalliesPropPack.csproj -c Release`，结果 **0 错误 0 警告**。
- 类型对比：`ilspycmd -l c` 上游 1.3.18 / 本版各 123 / 93 个类型；业务类型一一对应（1.3.18 类型清单与 1.3.17 完全相同，123 个），无缺失业务类。上游独有均为编译器 polyfill（`System.*`、`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`RequiresPreviewFeaturesAttribute`）与协程状态机/显示类的旧命名；本版独有 `Localization` 辅助类及同名协程状态机的编译器命名形式。
- 产物：`release/卡莉道具包_Nautilus_v1.3.18.zip`（159.0 MB，5 个文件）。
- 未部署到游戏目录（按任务规则只打包、不安装），未实机运行；上线前需在游戏内验证加载日志与中文显示。

## 目录

- `src/KalliesPropPack/`：源码、`KalliesPropPack.csproj`（`AssemblyName=KallieʼsPropPack`）、`Polyfills.cs`、`language/English.json`、`language/Chinese (Simplified).json`（**不含大资源包**）
- `work/`：`package.py`；`original/` 上游 1.3.18 原包解压（含 177 MB bundle，不入库）；`original_1.3.17/` 旧版 DLL 与 English.json 备份（不入库）；`decompiled/` 反编译产物（不入库）；`t1.txt` / `t2.txt` 类型清单；构建日志
- 大资源只在 `work/original/` 与打包临时目录 `work/out/`（均被 `.gitignore` 忽略），不进入 `src/` 或 release 之外的跟踪路径。
