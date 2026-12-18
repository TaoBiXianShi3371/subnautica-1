# 更大水族馆（More Aquariums / Bigger Aquariums）

在生存模式里增加 4 种新的房间水族馆（克隆原版水族馆），以及 1 个以**观景舱（Observatory）**为基础改造的可养鱼、可存物的观景舱水族馆基地部件；同时给原版水族馆加上气泡环境音效。

> 来源：反编译自上游 `BiggerAquariums_SN` v1.6.3 成品 DLL（作者 mroshaw / DaftAppleGames，命名空间 `DaftAppleGames.MoreAquariums`），按真实游戏程序集 + BepInEx 5.4.23 + Nautilus 1.0.0.56 重新编译。依赖 **Nautilus**（`com.snmodding.nautilus`，硬依赖，`[BepInDependency]` 加载顺序保护）。22 MB 的 `biggeraquariumsassetbundle` 原样保留，未改动。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/BiggerAquariums_SN/
├── BiggerAquariums_SN.dll
├── Assets/
│   ├── biggeraquariumsassetbundle
│   ├── biggeraquariumsassetbundle.manifest
│   └── BiggerAquariums_SN.manifest
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：**BepInEx 5.4.23** + **Nautilus 1.0.0.56**。插件 GUID：`com.mroshaw.biggeraquariumssn`。

## 内容与玩法

### 房间水族馆（4 种，制造器 / 栖息地建造器：室内模块）

都是克隆原版水族馆（`TechType.Aquarium` = 1503）的建造蓝图，放在**栖息地建造器 → 室内模块（InteriorModules / InteriorModule）**里。容量上限 16 条鱼（原版 8 条；`RoomAquariumConfigurator` 校验 `8~16` 轨道），外观/玻璃/岩石/珊瑚/气泡与碰撞体由资源包里的配置 prefab 决定，鱼群使用自定义 `FishManager` 巡游。

| 物品 ID（TechType） | 中文名 | 配方（建造） | 解锁 |
|---|---|---|---|
| `DeskAquarium` | 桌面鱼缸 | 钛 ×1 + 玻璃 ×1 | 解锁原版水族馆蓝图后自动解锁 |
| `DoubleAquarium` | 加长鱼缸 | 钛 ×2 + 铜线 ×1 + 玻璃 ×4 | 同上 |
| `CornerAquarium` | 转角鱼缸 | 钛 ×2 + 铜线 ×1 + 玻璃 ×5 | 同上 |
| `SphericalAquarium` | 球形鱼缸（可养 16 条鱼） | 钛 ×2 + 铜线 ×1 + 玻璃 ×5 | 同上 |

- 解锁方式：Nautilus `SetUnlock(TechType.Aquarium, 1)` —— 把 4 个 TechType 挂到**原版水族馆蓝图解锁**（`KnownTech.Analyze(TechType.Aquarium)`）上；也就是扫描**水族馆碎片 `AquariumFragment`** 解锁原版水族馆时一并解锁。
- 旧存档：已解锁过水族馆的存档不会重放解锁事件，本版在 `PDAScanner.Deserialize` 后缀里检测 `KnownTech.Contains(TechType.Aquarium)` 或 `PDAScanner.ContainsCompleteEntry(TechType.AquariumFragment)`，补齐这 4 个蓝图。
- 这些物品的 `unlockAtStart` 参数虽写成 true，但 Nautilus `ScanningGadget.Build` 在存在 `RequiredForUnlock` 时会把它从开局解锁表中移除，实际仍是「解锁水族馆后解锁」，与原版成品一致。

### 观景舱水族馆（1 个基地部件）

| 物品 ID（TechType） | 中文名 | 配方 | 解锁 |
|---|---|---|---|
| `ObservatoryAquarium` | 观景舱水族馆 | 钛 ×2 + 强化玻璃 ×2 | 开局解锁 |

- 分类：**栖息地建造器 → 基地部件（BasePieces / BasePiece）**，排在原版观景舱（`BaseObservatory` = 5518）之后。
- 克隆原版观景舱（`BaseObservatory`），放置完成后自动改装为水族馆基地部件：
  - 20 条鱼的轨道容量（`ValidateTrackConfiguration(20, 20)`），使用 `FishManager` + `AquariumFishExt` 自定义游动。
  - 自带储物容器（`StorageContainer`，尺寸由资源包配置 prefab 决定），`preventDeconstructionIfNotEmpty = true`；非空时拆除被拦截并提示原版语言键 `DeconstructNonEmptyStorageContainerError`。
  - 储物内容按位置持久化：Nautilus 存档缓存 `MoreAquariumsBasePieces`（`BaseAquariumSaveData`），保存/加载观景舱水族馆的坐标与内部物品的 `ClassId`，读档后通过 `PrefabDatabase.GetPrefabAsync` 还原物品；位置匹配容差 0.5 m（平方距离 0.25）。
  - 装饰（珊瑚/岩石/气泡）从原版水族馆 prefab 复制；材质与 SkyApplier（Auto / BaseGlass / BaseInterior）按原版观景舱重新分配；保留原版观景舱的洪水水体视觉（可关）。
  - 交互：`BaseAquariumHandTarget` 把储物容器挂到准星；`BaseAquariumInventory` 负责存取持久化。

### 气泡音效

- 自定义音效 `AquariumBubblesLoop2_Quiet`（3D 距离 0.1~8，循环）注册到 `bus:/master/SFX_for_pause/PDA_pause/all/SFX`。
- 原版水族馆在 `Aquarium.Start` 后也会挂上该循环气泡音（通过后缀）；本模组的自定义水族馆走 `CustomAquarium` 标记，不重复挂。

### 鱼群参数（资源包内 `FishSettings.asset`，非 cfg 可调）

`FishManager` / `AquariumFishExt` 读取 `FishSettings`：`baseSpeed 0.3`、`randomSpeedModifier 0.1`、`turnSpeed 3`、`arrivalDistance 0.2`、`limitPitch true`（`pitchScaling 60`，`-45°~45°`）、`randomDarting true`（`dartSpeedMultiplier 1.4`，`dartDuration 0.5s`，间隔 `20~60s`）、`avoidOtherFish false`（半径 0.1、强度 2）、`applyNoise true`（影响 0.5、速度 0.2）、`clampToBounds true`、`steerFromBounds true`（边界余量 0.05、转回强度 0.5）、`culling true`（距离玩家 20 m 外隐藏，检测间隔 10 帧）。

## 选项

**选项 → Mods → 更多水族馆**（中文界面显示中文；英文界面回退英文）。配置由 Nautilus `ConfigFile` 保存到 `BepInEx/config/BiggerAquariums_SN/config.json`：

| 选项 | cfg 键 | 默认值 | 说明 |
|---|---|---|---|
| 观景舱水族馆使用浑浊水体（需重启） | `UseObservatoryFloodWater` | `true` | 关闭后观景舱水族馆不再强制显示 `Flood_BaseObservatory` 的满水水体视觉 |
| 气泡音效（需重启） | `BubbleAudioEnabled` | `true` | 关闭后原版/自定义水族馆都不再挂循环气泡音效 |

> 上游第 3 个选项 `DetailedLogging`（详细调试日志）随全部调试日志一并移除；旧配置里残留的 `DetailedLogging` 字段会被 Newtonsoft 忽略，不影响读取。

## 与上游 1.6.3 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 基线 | 成品 DLL v1.6.3，无语言文件、无 `BepInDependency` | 同名程序集 `BiggerAquariums_SN.dll`、同 GUID `com.mroshaw.biggeraquariumssn`、同版本 `1.6.3`；补 `[BepInDependency("com.snmodding.nautilus", HardDependency)]` |
| 真实程序集访问 | 用 publicized 程序集直接访问 `Aquarium.FishTrack` / `GetTrackByItem` / `Subscribe`、`BaseDeconstructable.recipe`、`BaseGhost.targetBase/targetOffset`、`Builder` 私有字段 | `AquariumAccess` / `BaseDeconstructableAccess` 缓存反射；`BaseGhost.TargetBase/TargetOffset` 公开属性；`BuilderHelper` 缓存 `FieldInfo`；当前 API 修正：`Int3.Bounds`、`DeconstructionAllowed` 的 `out` 参数、`TryGetComponent/TryGetPrefab` 的 `out`、枚举按名引用（`TechType.Aquarium/BaseObservatory/Titanium/Glass/CopperWire/EnameledGlass`、`TechGroup.InteriorModules`、`TechCategory.InteriorModule`、`Skies.Auto/BaseGlass/BaseInterior`、`ParticleSystemCurveMode.TwoConstants`） |
| 旧存档解锁 | 只挂 `AnalysisTech`，已解锁水族馆的老存档看不到 4 个新蓝图 | 新增 `PDAScanner.Deserialize` 后缀补齐 4 个蓝图（见上） |
| 资源包加载 | `AssetBundle.LoadFromFile` 后直接 `LoadAllAssets` / `LoadAsset`，bundle 缺失即 NRE | `ModAssetBundleUtils` 判空并记错误，后续加载安全返回 null |
| 启动与补丁 | 初始化顺序裸调；`Harmony.PatchAll()` 无保护 | 每个初始化步骤单独 `try/catch`；`PatchAll` 独立 `try/catch`；音效资源为空时不挂空 emitter |
| 性能 | `AquariumFishExt` 每次计算球体缩放都 `Mathf.Max(new float[3]{...})`（鱼群每帧转向时调用，产生 GC 分配） | 改成嵌套 `Mathf.Max(a, Mathf.Max(b, c))`，无分配 |
| 音频工具 | `MODE` 位运算 `val | 2`；循环点用混用的 `TIMEUNIT`（PCM / PCMFRACTION）；含调试方法 `SetEmitterVolume` / `DumpEmitterFields` | `(int)mode | 2`；循环点统一 `TIMEUNIT.PCM`；删除未使用的两个调试方法 |
| 版本检测/日志 | 启动打印 `PluginName / VersionString is loaded`；`DetailedLogging` 开关 + 大量 `LogDebug`/`LogInfo`（含每次配置、鱼群、存档、放置、读取的逐条日志） | 删除 `DetailedLogging` 选项与全部 `LogDebug`/`LogInfo` 调用，只保留 1 行加载日志与必要的错误/警告日志；删除仅用于日志的 `BaseGhostPatches.GetBaseName` |
| 汉化 | 无语言文件，物品名/描述、Mods 菜单与选项为英文 | `language/Chinese (Simplified).json` + `English.json`（只作键表，不注册进 English 行）；5 个 TechType 名称与 `Tooltip_*` 走 Nautilus 语言注册；Mods 标题用 `AddHeading` 前缀翻译，选项 label/tooltip 用 `LabelLanguageId` / `TooltipLanguageId`；中文包与英文键表 15/15 对齐 |

**没动的**：5 个物品 ID、配方（钛/玻璃/铜线/强化玻璃数量）、解锁前置 `TechType.Aquarium` 与 `BaseObservatory` 排序、观景舱开局解锁、水族馆容量校验（房间 8~16、观景舱 20）、`StorageContainer` 尺寸/标题/`preventDeconstructionIfNotEmpty`、存档缓存名 `MoreAquariumsBasePieces` 与位置容差 0.25、资源包与 prefab、鱼群移动/避障/边界/剔除算法与 `FishSettings` 数值、SkyApplier 分配逻辑、材质与珊瑚岩石克隆逻辑、气泡粒子配置、气泡音效总线/距离/循环、`ApplyAquariumMaterial` 材质缓存逻辑、`PermanentBaseWaterVisual` 每帧维持满水视觉的逻辑。

**已知遗留（未改）**：`BuilderHelper.Refresh/RefreshBlockers` 与 `CalcConstructableBounds.SetConstructableBounds` 是上游遗留的调试用组件，未在任何运行时路径被调用（保留类型与序列化字段以兼容资源包）；`CalcConstructableBounds` 仍传入零四元数（死代码，无运行影响）。

## 目录

- `src/BiggerAquariums_SN/`：源码、`BiggerAquariums_SN.csproj`、`language/`（`Chinese (Simplified).json`、`English.json`）
- `work/`：`package.py`；`original/` 为上游原包解压（DLL + 22 MB bundle，不入库）；`decompiled/` 为反编译产物（不入库）
- `release/更大水族馆_Nautilus_v1.6.3.zip`：打包成品
