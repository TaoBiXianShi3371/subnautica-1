# 力场舱门（Forcefield Hatches）

为《深海迷航》添加一种用**先驱者风格力场**代替传统舱门的基地部件「力场舱门」：可以直接游过 / 走过，无需点击开关门。
本版同时把上游的采样/导出调试工具与刷屏日志全部移除，并补上游戏内「模组」选项页与简体中文本地化。

> 来源：反编译自 Nexus 成品 `ForcefieldHatches 4421 1.2`（`ForcefieldHatches/ForcefieldHatches.dll` v1.2，BepInEx + Nautilus 版），
> 按真实游戏程序集（`Assembly-CSharp` / `Assembly-CSharp-firstpass` / `UnityEngine.*` / `BepInEx` / `0Harmony` / `Nautilus`）重新编译。
> 作者：**LeviathanKraken**（GUID `com.leviathankraken.forcefieldhatches`）；版本 **1.2**；程序集 `ForcefieldHatches.dll`。
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── ForcefieldHatches/
    ├── ForcefieldHatches.dll
    ├── CustomHatch/
    │   ├── FullHatch.obj        (0.50 MB，默认自定义舱门模型)
    │   ├── FullHatch.mtl
    │   ├── Basehatch2.obj       (0.50 MB，备选模型)
    │   └── Basehatch2.mtl
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

- `CustomHatch/*.obj` / `*.mtl` 是**运行时**由 `CustomHatchModel` 读取的模型数据（相对插件 DLL 所在目录），打包时从原包原样带入，未放入 `src/`。
- 插件目录内没有任何 `Configurations/*.json` 或旧 `config.json`；配置由 BepInEx 生成在 `BepInEx/config/com.leviathankraken.forcefieldhatches.cfg`（也可在游戏内 **选项 → 模组 → 力场舱门设置** 修改常用项）。
- 前置：**Nautilus**（`com.snmodding.nautilus`）。

## 玩法与参数

### 新增物品

| 项 | 值 |
|---|---|
| TechType / ClassID | `ForcefieldHatch` |
| 显示名 | 英文 `Forcefield Hatch` / 简体中文 `力场舱门` |
| 描述 | 由先驱者风格的力场代替舱门密封的舱口。可以直接游过或走过。适用于基地入口和外星生物围栏水箱。 |
| 预制体 | `CloneTemplate(TechType.BaseHatch)` 克隆原版基地舱门，`ConstructableBase.techType` 改为 `ForcefieldHatch` |
| 图标 | 由 `IconPatch` / `IconPatch2` 把 `ForcefieldHatch` 的 `SpriteManager.Get` 映射为原版 `BaseHatch` 图标 |
| 解锁条件 | **开局直接解锁**（Nautilus `PrefabInfo.WithTechType("ForcefieldHatch", …, "English", unlockAtStart: true)`），无前置 TechType / 无需扫描碎片 |
| 制作位置 | **建造器（Habitat Builder）→ 基地部件（`TechGroup.BasePieces` / `TechCategory.BasePiece`）**，排列在原版舱门 `BaseHatch` 之后（Nautilus `SetPdaGroupCategoryAfter`） |
| 配方 | 钛 `Titanium` × 2 + 接线套件 `WiringKit` × 1（用建造器现场建造，不是工作台配方） |
| 耗电 | **无**：本模组没有接入 `PowerRelay` / `EnergyMixin`，力场与开关门不消耗基地电力 |
| 破损 / 拆除 | 没有耐久或破损机制；按原版方式用建造器拆除。拆除由模组部件建造的舱门（或 `ApplyToAllHatches=true`）时，`DeconstructPatch` / `GhostDeconstructPatch` 会让拆除后的全息幽灵仍显示为「力场舱门」部件并返还 `ForcefieldHatch` 蓝图；`DeconstructionAllowedPatch` 在可拆除检测期间临时关闭模组新增的隧道/模型碰撞体，避免"有障碍物无法拆除" |

### 默认行为（`ApplyToAllHatches = false`）

- 只有用「力场舱门」部件建造的舱门会变成力场；原版基地舱门保持原样。把 `ApplyToAllHatches` 设为 `true` 则所有基地舱门都变成力场舱门（旧行为）。
- 舱门放置完成后（读取存档时 `ForcefieldHatch` 等 `ForcefieldRegistry` 载入完成）执行 `Setup()`：
  1. 以 `insideSpawn` → `outsideExit` 为轴，射线检测找到门/玻璃表面。
  2. 若 `HideDoorMeshes = true`：从舱门蒙皮网格中按环形拟合找到圆环，切掉圆环内的门/玻璃（`Ring cut` 参数组），切出的网格按原网格缓存复用；失败则退回用固定 `ForcefieldRadius`。
  3. 在门的位置生成力场圆盘（98 顶点双层圆盘，单面朝外，不投影阴影）。
  4. `InnerForcefield = true` 时在内侧门面再加一层朝内的力场圆盘。
  5. `CustomModelEnabled = true` 且模型可读时，用 `CustomHatch/**` 的自定义模型替换舱门圆形部分（见下）。
  6. `PhysicalPassage = true` 时把门洞做成真实的物理通道：在舱门碰撞体上切出开口（`HoleRadius`），生成 4 块盒碰撞体组成的「隧道框」替代原实心阻挡（`TunnelHalfSize`），同时生成 `LayerID.Useable` 的建造器交互目标（`ForcefieldHatch_BuilderTarget_*`）。
  7. `DisableHatchClick = true` 时关闭原版 `UseableDiveHatch` 的点击进出与开门动画。
- **力场材质**：启动加载界面时预取原版先驱者门（`PrecursorDoorway`，按 3 个原版预制体 ClassID 依次尝试）的力场材质；
  读取 `Visual/ForcefieldColor` 十六进制颜色（默认 `#2E9BFF`，君不见《深海迷航 2》风格蓝；留空则保留原版先驱者绿），
  复制材质并对颜色属性与贴图逐像素做色相/饱和度偏移。找不到原版材质时退回半透明 Additive 粒子材质（按同一颜色着色）。
- **自定义模型**（`Custom model` 组）：
  - `File` 指向的 OBJ（默认 `CustomHatch\FullHatch.obj`，相对插件目录或绝对路径）与同名 `.mtl` 在运行时解析；OBJ 坐标按 X 取反转为右手系、米单位、Y 向上，MTL 的 `Kd`（漫反射）与 `Ke`（自发光）决定每个材质的颜色；`GlowStrength` 控制自发光材质的 `_GlowColor`/发光强度。
  - `ReplaceDome = true`：模型替换整个舱门，隐藏 `UseableDiveHatch` 的所有 `SkinnedMeshRenderer` 以及名称以 `HideParts` 列表开头的原版部件（默认隐藏蓝色半球罩 `BaseCorridorExteriorCapHatch_ext`、带舷窗的内壁 `BaseCorridorExteriorCapHatch_int`、深色开关面板 `cap_zn_narrower`）。
  - `FitField` / `FitInner` 依据模型顶点自动测算开口位置与半径（`FieldInset`、`InnerFieldOffset`、`FieldOverlap`、`GlowStrength` 等）。
  - `Solid = true`：给模型加 `MeshCollider`（共享同一个模型网格，启动时 `Physics.BakeMesh` 预热），只能从模型开口穿过。
  - `HullMatchesTube = true`：模型中材质名以 `Hull` 开头的外壳直接使用基地走廊原版材质 `Base_exterior_Corridor_01`，并把周边基地外壳的 `SkyApplier` 天空/光照属性（`specCubeIBL`、曝光、天空矩阵、SH 系数、昼夜/户外标记）复制到外壳渲染器（`MatchHullLighting` / `CopyHullSky`），使外壳与基地走廊的室内外光照一致。
  - 安装位置：水面上升入口（`BaseSurfaceModel`）→ 端面（`Mount.End`）；`BaseCorridorIShapeHatchSide` 侧门 → 侧面（`Mount.Side`，缩放 0.5）；其余 → 原始方向。
  - 放置预览：`GhostBaseRebuildPatch` / `GhostRebuildPatch` / `GhostPlacePatch` / `GhostDeconstructPatch` 在全息幽灵上套用同一套模型与隐藏规则；天文台舱门额外生成凸包交互碰撞体（`ObservatoryBuildTarget`）。
  - 陆地入口（`LandEntrance`）：水面上的舱门会用模型生成带踏板的 `LandHatchMesh`（把原模型纯色材质按 `Black`/`White`/`Yellow` 分成深色踏板、白色边框、黄色警示条，并加两级台阶 Quad），隐藏原版 `BaseCorridorExteriorCap_02` 与 `BaseCorridorBulkhead`，保留楼梯平台；`WalkOut` / `EnterDepth` / `ExitStandRadius` 控制水下进出与陆地行走触发。
- **外星生物围栏（Alien Containment）舱门**：`SetupContainment` → `ContainmentHatch` 将自定义模型按 `(0.38, 0.68, 0.68)` 缩放装到围栏舱门上，隐藏原版 `AlienContainmentPortal`，并用 `SkyApplier` 设为 `Skies.BaseInterior` / 房间 `interiorSky`（`emissiveFromPower = true`）以匹配室内光照；固定外/内力场（外 0.748 m、内 0.7956 m）并禁用原版点击。穿越使用 `FittedPassage` 胶囊体适配与平滑过渡（`BeginCrossing` / `AdvanceCrossing`），找不到有效站立点时保持在外侧并给一次警告。
- **存档**：`ForcefieldRegistry` 使用 Nautilus `SaveDataCache`（`ForcefieldHatchSaveData.Faces`：`基地UniqueIdentifier|格坐标|方向`），记录哪些舱门面是力场舱门；拆掉后同步移除。老存档没有该数据时，只有 `ApplyToAllHatches = true` 会生效，或新建的「力场舱门」部件会记录进去。

## 配置项（BepInEx cfg + Mods 选项页）

cfg 文件：`BepInEx/config/com.leviathankraken.forcefieldhatches.cfg`。上游没有 `AcceptableValueRange`，cfg 里可填任意值；下表「选项页」列为「是」的 19 项同时出现在游戏内 **选项 → 模组 → 力场舱门设置**（滑块带下表所列范围与步进，仅界面限制范围；cfg 中仍可手改任意值）。
舱门几何/模型/材质类参数在**舱门装载或建造时读取一次**，修改后需要重新读档或重启游戏生效；`Enabled`、冷却等运行时读取项随下次触发生效。

| 分组 | cfg 键 | 默认值 | 选项页 | 说明 |
|---|---|---|---|---|
| General | `Enabled` | `true` | 开关 | 总开关：允许游/走过基地舱门代替点击 |
| General | `HideDoorMeshes` | `true` | 开关 | 隐藏舱门门板/玻璃网格，让力场显示在原位（会触发布局切割） |
| General | `InnerForcefield` | `true` | 开关 | 同时把舱门内侧也换成力场 |
| General | `ApplyToAllHatches` | `false` | 开关 | `true` = 所有基地舱门都变成力场舱门（旧行为）；`false` = 仅「力场舱门」部件 |
| Trigger | `TriggerRadius` | `1` | 滑块 0.50–2.00 步进 0.05 | 旧版传送模式下玩家距舱门中心线多近仍可穿过（米）；水平全尺寸力场舱门不使用 |
| Trigger | `EnterReach` | `0.9` | 否 | 从外侧距外层次力场多近可被拉入（米）；旧模式 |
| Trigger | `ExitReach` | `0.9` | 否 | 从内侧距内层力场多近可被推出（米）；旧模式 |
| Trigger | `Cooldown` | `0.75` | 滑块 0.00–3.00 步进 0.05 | 传送/穿越冷却（秒）；水平全尺寸舱门用独立的进出深度 |
| Physical passage | `Enabled` | `true` | 开关 | 开启水下可游过隧道 + 陆地可步行入口；关闭则用旧版水下传送与原版陆地门 |
| Physical passage | `DisableHatchClick` | `true` | 开关 | 移除原版舱门「进入/离开基地」点击及开关门动画 |
| Physical passage | `HoleRadius` | `0.5` | 滑块 0.30–0.80 步进 0.01 | 舱门开口半宽（米）；游泳玩家半径 0.3 米 |
| Physical passage | `TunnelHalfSize` | `1.2` | 滑块 0.70–2.50 步进 0.05 | 替换舱门实心碰撞的隧道框半宽（米） |
| Physical passage | `EnterDepth` | `0.25` | 滑块 0.05–1.00 步进 0.05 | 进入房间的最小深度（米）；水平全尺寸舱门同时保证身体与走出触发空间 |
| Physical passage | `ExitStartDepth` | `0.35` | 否 | 旧版步行出门时，在隧道内多深（米）抬升并开始游泳 |
| Physical passage | `ExitStandRadius` | `1.4` | 滑块 0.50–3.00 步进 0.05 | 距舷窗中心多远（米）内站立（如站在下方地板）仍可走出 |
| Physical passage | `WalkOut` | `true` | 开关 | 走进开口即可游出；水平全尺寸舱门会引导偏离中心的路线避开边缘；关闭恢复旧版低头抬升 |
| Physical passage | `WalkOutTrigger` | `0.4` | 否 | `WalkOut` 开启时，距内侧力场多近（米，面向外走）开始游泳；范围会在 0–0.8 内截断 |
| Physical passage | `InstantStand` | `true` | 开关 | 全尺寸自定义模型进入时立即站起，跳过游戏渐进的游泳→行走尺寸变化（看起来像下蹲） |
| Custom model | `Enabled` | `true` | 开关 | 在力场舱门上用自定义模型（OBJ）替换舱门圆形部分 |
| Custom model | `File` | `CustomHatch\FullHatch.obj` | 仅 cfg | 要用的 OBJ（相对插件目录或绝对路径）；同名 `.mtl` 提供颜色 |
| Custom model | `Solid` | `true` | 开关 | 给模型加精确形状碰撞体，只能从开口游过 |
| Custom model | `ReplaceDome` | `true` | 开关 | `true` = 模型替换整个舱门，蓝色半球罩也隐藏，只留模型连接的深色环 |
| Custom model | `HideParts` | `BaseCorridorExteriorCapHatch_ext,BaseCorridorExteriorCapHatch_int,cap_zn_narrower` | 仅 cfg | `ReplaceDome` 开启时要隐藏的原版部件名前缀（逗号分隔） |
| Custom model | `InnerFieldOffset` | `0.03` | 仅 cfg | `ReplaceDome` 开启时内侧力场位于模型背面之前多少米（同时是内外切换点） |
| Custom model | `FieldInset` | `0.2` | 仅 cfg | 外侧力场位于模型正面之后多少米 |
| Custom model | `FieldOverlap` | `0.04` | 仅 cfg | 力场比模型开口放大的余量（米），让边缘嵌进墙里 |
| Custom model | `GlowStrength` | `1.5` | 仅 cfg | 带自发光颜色材质（`Ke > 0`，如 `Glow`）的亮度 |
| Custom model | `HullMatchesTube` | `true` | 开关 | `true` = 模型 `Hull` 外壳使用基地管道自身的材质/贴图并复制周边光照；`false` = 纯白 |
| Visual | `ForcefieldColor` | `#2E9BFF` | 仅 cfg | 力场颜色（十六进制，默认深海迷航 2 风格蓝）；留空 = 原版先驱者绿 |
| Visual | `ForcefieldRadius` | `0.72` | 滑块 0.40–1.20 步进 0.01 | 内侧力场半径（米），以及无法测量门形状时的外侧力场半径 |
| Visual | `ForcefieldOffset` | `0.03` | 仅 cfg | 力场相对原门位置前移多少米 |
| Ring cut | `FieldRadiusScale` | `1` | 仅 cfg | 外侧力场相对切掉圆环后留下的洞的大小比例（1 = 填满洞） |
| Ring cut | `FieldInset` | `0.3` | 仅 cfg | 外侧力场位于原圆环正面之后多少米（越大越深入舱门） |
| Ring cut | `CutDepth` | `0.45` | 仅 cfg | 从舱门正面起，圆环半径内多深（米）的几何体被切掉（覆盖圆环与玻璃） |
| Ring cut | `CutMargin` | `0.03` | 仅 cfg | 切割时在圆环半径外额外加的半径（米） |
| Ring cut | `RemoveRing` | `false` | 仅 cfg | `false` = 保留白色圆环只切玻璃/门；`true` = 尝试连圆环一起切（实验性，边缘会呈锯齿） |
| Ring cut | `PieceFraction` | `0.3` | 仅 cfg | 仅 `RemoveRing = true` 时使用：连通网格块至少有这一比例落在开口内就整块移除 |
| Ring cut | `EdgeTolerance` | `0.08` | 仅 cfg | 寻找圆环外缘时，最远点偏离常见半径超过此值（米）的方向视作锁扣/铰链忽略 |
| Ring cut | `FrontSlice` | `0.12` | 仅 cfg | 用于寻找圆环中心与半径的最前切片厚度（米） |
| Inner field | `Inset` | `0.12` | 仅 cfg | 内侧力场位于内侧门面之后（伸入舷窗）多少米；越大越深，边缘更多地藏在墙后 |
| Inner field | `Radius` | `0.55` | 仅 cfg | 内侧力场半径（米）；超出舷窗的部分被墙遮住 |

> 已有 cfg 不会被新默认值覆盖。上游的 `General/DebugDumpKey`（默认 F8）、`Export/ExportKey`（默认 F9）、`Export/ExportFolder`、`General/AutoDumpFirstHatch` 已在本版移除，旧 cfg 里残留的这几项不起作用，可手动删除。

## 与上游的差异（改了什么 / 没动什么 / 为什么）

| 类别 | 上游 1.2 | 本版 |
|---|---|---|
| 调试导出（F9） | `HatchExporter` 按 F9 把最近舱门的网格写 OBJ 到硬编码的作者本机路径 `D:\Projects\repos\ForcefieldHatches\Reference`，含导出版权模型文件的提示 | **整体移除**（`HatchExporter.cs`、`OriginalOf` 字典及 `Export/*` 三个 cfg 键）。属于作者建模参考工具，对玩家无玩法作用，且会写死作者路径、导出游戏模型 |
| 调试层级打印（F8） | `General/DebugDumpKey`（默认 F8）→ `ForcefieldHatch.DumpNearest` / `DumpTo` 把最近舱门的渲染器与碰撞体整棵层级写进 BepInEx 日志 | **移除**（`DumpNearest` / `DumpTo` / `AxisCoords` / `CrossSize`、`outerHitName` / `innerHitName` / `doorInfo`） |
| 自动打印（默认开） | `General/AutoDumpFirstHatch`（默认 `true`）→ 第一个力场舱门就在日志里输出整棵层级（几十行） | **移除**该配置与调用 |
| 刷屏日志 | 启动时逐个 renderer 打印源预制体材质、逐 shader 属性列出着色器/贴图重新着色清单、逐材质/逐舱门打印切割网格每条 piece/submesh 统计、`HatchFinishPatch` 打印六面格信息、`Land/Hatch built/OpenTunnel` 等大量 `LogInfo` | **全部删除或压缩**：只保留启动 1 条 `Forcefield Hatches 1.2 loaded.`、存档载入 1 条已载入面数、自定义模型载入 1 条提示，以及失败/降级路径的 `LogWarning` / `LogError` |
| 调试死代码 | `CustomHatchModel.DumpMaterialOnce` / `SavePng` / `LogShaderProperties` 仅服务于 F9 导出和启动日志 | **删除** |
| 启动保护 | `new Harmony(...).PatchAll(...)` 无 try/catch，任一补丁异常会让插件加载失败 | 包 `try/catch`，失败只记 `LogError`，不影响其余功能初始化 |
| Harmony 反射 | `HatchFinishPatch` 用 `AccessTools.FieldRefAccess<BaseGhost, Base>("targetBase")` 读私有字段 | 改用当前程序集公开属性 `BaseGhost.TargetBase`，无反射初始化风险 |
| 反编译协程 | 反编译产物把 `Start` / `Load` / `PrepareMaterial` / `Recolor` 变成手写状态机类（`_003CStart_003Ed__50` 等） | 还原为正常 `yield` 迭代器，行为逐步对齐（含 `Recolor` 的 `Task.Run` 像素着色与失败销毁临时贴图） |
| 本地化 / 选项 | 无语言文件、无 Mods 选项页、无中文物品名 | 新增 `language/English.json` + `language/Chinese (Simplified).json`（`English.json` 不注册进 English 行），注册 `ForcefieldHatch` / `Tooltip_ForcefieldHatch` 中文；新增 `ForcefieldHatchesOptions` 模组选项页（19 个常用开关/滑块，中文标题/标签/提示，值直接写回原 BepInEx cfg） |
| 玩法逻辑 | — | **未动**：预制体克隆/配方/分组、门面射线、环形切割算法、力场圆盘网格与材质重着色、物理隧道、陆入口/围栏舱门、自身碰撞与穿越逻辑、存档 `Faces` 结构、所有默认值均与上游一致 |

未动且说明的事项：

- `CustomHatchModel.MakeBuildMaterial` 在上游成品 DLL 中就没有调用者，本版原样保留（未删除，避免无谓改动）。
- 力场舱门没有电力消耗/耐久破损逻辑（上游本来就没有）。
- `Ring cut` 相关切割算法按原样保留（`RemoveRing=true` 的锯齿边缘是上游已知实验性行为）。
- 游戏原版预制体、材质、贴图一概不改；`CustomHatch/*.obj|mtl` 原样分发。

## 目录

```
ForcefieldHatches/
├── README.md
├── src/ForcefieldHatches/          可编译源码（csproj + *.cs + language/）
└── work/
    ├── original/                   解压后的上游包（含 DLL 与 CustomHatch，未入库）
    ├── decompiled/                 反编译参考产物（未入库）
    ├── package.py                  打包脚本（DLL + CustomHatch + language + LICENSE）
    └── t1.txt / t2.txt             新旧 DLL 类型清单对比
```

## 构建与验证

- 构建：`dotnet build ForcefieldHatches.csproj -c Release` → **0 错误 0 警告**（`NoWarn` 清空后复测仍为 0/0）。
- 类型对比（`ilspycmd -l c` 旧/新）：旧版独有的只有被移除的调试导出类 `HatchExporter`、`<PrivateImplementationDetails>` 与编译器生成的协程/闭包类（名称随方法序号变化）；新版独有的只有新增的 `ForcefieldHatchesOptions`、`Localization` 及对应的编译器闭包/协程类；所有业务类型一一对应。
- 产物：`release/力场舱门_Nautilus_v1.2.zip`（8 个文件，含 `CustomHatch` 4 个模型文件与语言包）。
- 本次未部署到游戏目录，未做游戏内实测。
