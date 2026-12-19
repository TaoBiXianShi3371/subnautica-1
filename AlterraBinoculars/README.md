# 阿尔特拉望远镜（Alterra Binoculars）

手持式多功能光学望远镜：2x / 8x / 16x 三档变倍、激光测距、目标识别与扫描/威胁状态提示、深度与罗盘航向、夜视模式与弱光对比度滤镜。

> 来源：反编译上游 **1.2.1** 成品 DLL（Nexus 文件标签为 1），按真实游戏程序集（Subnautica + BepInEx 5.4.23 + Nautilus）重新编译。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。插件 GUID：`com.alterra.binoculars`。

## 安装

解压到游戏目录的 `BepInEx/plugins/`（得到 `BepInEx/plugins/AlterraBinoculars/`）：

```
BepInEx/plugins/AlterraBinoculars/
├── AlterraBinoculars.dll
├── Assets/                          # 原样保留，未改动
│   ├── Alterra_Binoculars.obj       # 运行时解析的 3D 模型（2.2 MB）
│   ├── Alterra_Binoculars.mtl       # 材质定义（颜色 / 自发光 / 光泽度）
│   ├── Alterra_Binoculars.fbx       # 上游附带源文件（运行时未使用）
│   ├── Alterra_Lens_Emission.png    # 镜片自发光贴图
│   └── Binoculars icon.png          # 背包/制造栏图标
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json                 # 仅作键表，不注册进 Nautilus English 行
└── LICENSE.txt
```

- 配方 / 物品已在启动时注册，**无需重启以外的额外操作**；配置在 `BepInEx/config/com.alterra.binoculars.cfg`。
- 语言：中文界面自动显示中文物品名、HUD、提示与 Mods 选项；英文回退英文。

## 物品与解锁

| 项 | 值 |
|---|---|
| 物品 ID（TechType / ClassID） | `AlterraBinoculars` |
| 显示名 | 阿尔特拉望远镜 / Alterra Binoculars |
| 背包尺寸 | 1 × 1 |
| 装备类型 | 手持（`EquipmentType.Hand`），快捷栏 `Selectable` |
| 制作位置 | 制造器（Fabricator）→ Personal → Tools |
| 配方 | 钛（Titanium）×1 + 玻璃（Glass）×1，产出 1 |
| 解锁条件 | 开局即解锁（`unlockAtStart: true` + `KnownTechHandler.UnlockOnStart`），无需扫描或前置科技 |

备注：模型从 `Alterra_Binoculars.obj` 在首次创建物品时解析并缓存（约 1.2 万顶点 / 2.2 万三角面，9 个材质子网格），材质使用 `MarmosetUBER`，镜片使用 `Alterra_Lens_Emission.png` 自发光；若外部资源缺失会退回安全的基础几何体（两个圆柱 + 方块）。原版 `Alterra_Binoculars.fbx` 无法在运行时直接导入，仅为上游附带文件。

## 操作方式

装备后按右键进入/退出缩放（默认 **切换模式**，可在配置中改为按住模式）：

| 操作 | 默认按键（cfg 键） | 说明 |
|---|---|---|
| 进入/退出缩放 | 鼠标右键 `ZoomActivationKey` | `ToggleZoomMode=true` 时按一次切换；`false` 时按住保持 |
| 切换倍率 | 鼠标左键 `ZoomCycleKey` / 滚轮 | 2x → 8x → 16x 循环（左键循环）；滚轮上下逐档（不环绕） |
| 夜视开关 | `Z` `NightVisionKey` | 仅在缩放状态可用；相机前追加绿色聚光灯（角度 115°、距离 240m）+ 绿色滤镜 |
| 退出缩放 | `Esc` | 也可再按一次缩放键 |

缩放状态细节：

- 三档倍率 **2x / 8x / 16x**，对应视角 = `max(4°, 基础FOV / 倍率)`；鼠标灵敏度倍率 **0.6 / 0.25 / 0.12**（通过 `GameInput.GetLookDelta` 后缀缩放）。
- FOV 用 `ZoomLerpSpeed` 平滑插值（默认 10，范围 2~25）。
- 测距仪每 0.08 秒从相机中心前 0.4m 发射一条射线（忽略 Player 与 Ignore Raycast 层，最大距离由 `MaxRangefinderDistance` 决定，默认 500m，范围 100~1500）。
- 命中 `TechTag` 显示目标名称（随游戏语言，中文界面显示中文名，转为大写）；命中 `Creature` 时，若存活且带 `AggressiveWhenSeePlayer` / `AttackLastTarget` / `MeleeAttack` 则标为敌对（红橙色）。
- 若目标有 `PDAScanner` 条目，显示 `SCANNED` / `UNSCANNED`（中文：已扫描 / 未扫描）；敌对时合成为 `HOSTILE // UNSCANNED` 等。
- HUD 同时显示实时深度（米）、罗盘航向（度数 + 八方位）、当前倍率与 3 格倍率条、操作提示、双镜筒遮罩、光学准星与四角框。
- 缩放时隐藏第一人称模型、潜水镜/面罩渲染器、原版中央手部准星（`HandReticle`）；阻止滚轮/按键切快捷栏（`QuickSlots.SlotNext/SlotPrevious`）与手部交互（`GUIHand.OnUpdate`）。
- 以下情况自动强制退出缩放：打开 PDA / 暂停菜单 / 等待界面 / 载具（海蛾号、海虾号、驾驶中）/ 非普通玩家模式 / 主菜单 / 死亡或冻结时间。

## 配置项

cfg 文件：`BepInEx/config/com.alterra.binoculars.cfg`（BepInEx `ConfigFile`）。
其中前 9 项（除 3 个按键外）同时出现在 **选项 → Mods → 阿尔特拉望远镜**，中英文界面均本地化；3 个按键只能编辑 cfg。

### Controls

| cfg 键 | 默认值 | 范围 / 取值 | 说明 | Mods 选项 |
|---|---|---|---|---|
| `ZoomActivationKey` | `Mouse1`（鼠标右键） | `UnityEngine.KeyCode` | 装备时进入/退出缩放的按键或鼠标键 | 否（仅 cfg） |
| `ZoomCycleKey` | `Mouse0`（鼠标左键） | `UnityEngine.KeyCode` | 缩放状态下循环切换倍率（2x → 8x → 16x） | 否（仅 cfg） |
| `NightVisionKey` | `Z` | `UnityEngine.KeyCode` | 缩放状态下切换夜视 | 否（仅 cfg） |
| `ToggleZoomMode` | `true` | `true` / `false` | `true` 按一次切换缩放；`false` 按住保持缩放 | 是 |
| 其余 | | | | |

### Optics

| cfg 键 | 默认值 | 范围 | 滑块步长 / 格式 | 说明 |
|---|---|---|---|---|
| `ZoomLerpSpeed` | `10` | 2 ~ 25 | 0.01 / `F2` | 缩放时 FOV 平滑插值速度 |
| `MaxRangefinderDistance` | `500` | 100 ~ 1500 | 0.01 / `F2` | 激光测距最大距离（米） |
| `NightVisionIntensity` | `1.6` | 0.5 ~ 3 | 0.01 / `F2` | 夜视补光灯亮度 |

### Visuals

| cfg 键 | 默认值 | 说明 |
|---|---|---|
| `LowLightContrastTint` | `true` | 缩放时启用轻微弱光对比度青色滤镜（夜视开启时自动隐藏） |
| `ShowTargetName` | `true` | 测距读数旁显示识别到的物体/生物名称 |
| `ShowScanAndThreatStatus` | `true` | 显示 `[SCANNED]/[UNSCANNED]` 状态，并以红橙色标出敌对生物 |
| `ShowDepthAndCompass` | `true` | HUD 显示实时深度（米）与罗盘航向（度数 + 方位） |
| `HideVanillaCrosshair` | `true` | 缩放时临时隐藏原版中央手部准星，避免与光学准星重叠 |

> 配置修改后立即生效（`ModConfig` 每次读取 `ConfigEntry.Value`）；已有 cfg 不会被新默认值覆盖。

## 修掉的 bug 与性能清理

### 1. 缩放时每帧反射 + 全相机 Renderer 扫描

上游 `KeepDivingMaskHidden()`：

```csharp
if (_hiddenMaskRenderers.Count == 0)
{
    CollectAndHideMaskRenderers();   // typeof(Player).GetFields(...) + 相机下全部 Renderer 遍历
    return;
}
```

当玩家身上没有名字含 `mask` / `goggle` / `visor` 的 Renderer（或 `Player` 字段没匹配到）时，列表永远为空，于是**缩放期间每一帧**都会执行 `Player` 全部字段反射 + `GetComponentsInChildren<Renderer>(true)` 全量扫描。改为只在 `EnterZoom()`（`SetDivingMaskHidden(true)`）收集一次；`LateUpdate` 只负责把已记录并重新被启用的 Renderer 再次关闭。

### 2. 每帧重复写 FOV

上游 `UpdateCameraAndSensitivity()` 每帧调用一次 `ApplyFov(_currentFov)`，`LateUpdate()` 又调用一次；并且未缩放时也每帧把 FOV 强制写回基础 FOV。移除 `UpdateCameraAndSensitivity()` 里的重复写入，统一由 `LateUpdate()` 在缩放中或过渡阶段应用；`ExitZoom`/`ForceExitZoom` 退出时立即恢复基础 FOV。减少每帧两次相机 FOV 写入，也避免未缩放持握时与其他 FOV 修改互相覆盖。

### 3. 每帧重复状态检查

`Update()` 中 `ShouldForceExitZoom()` 原本在相邻两行各调用一次，改为开头缓存一次结果。

### 4. 日志与版本检测清理（按仓库规则）

- 未发现游戏/模组版本检测逻辑，无需移除行为检测。
- 删除的刷屏日志：`Alterra Binoculars vX initializing...`、`Assets directory: ...`、`Loaded AssetBundle prefab ...`、`Loaded runtime Alterra Binoculars mesh (...) from ...`、`Loaded lens emission texture from ...`、`Loaded inventory icon from ...`、`Registered TechType '...' (1x1) under Personal -> Tools.`、`Skipped optional FMOD sound '...'`（`LogDebug`）。
- 启动时只保留一条 `Alterra Binoculars 1.2.1 loaded.`；资源缺失/解析失败/图标回退等 `LogWarning`/`LogError`、Harmony 补丁失败与语言文件注册失败保留。
- `PlayVanillaSound` 的 `catch` 改为静默（可选音效失败不影响工具）。

### 5. 补丁保护与元数据还原

- 反编译丢失的 `[BepInDependency(...)]` 已从 IL 还原为 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]`（上游 IL 中为 `com.snmodding.nautilus` + flags=1）。
- `_harmony.PatchAll(...)` 包 `try/catch`，单个补丁异常不会拖垮插件初始化。

### 6. 本地化

- 新增 `Localization.cs` + `language/{English,Chinese (Simplified)}.json`（42 个键，键集合完全一致；`English.json` 仅键表，不注册到 Nautilus）。
- 中文语言文件通过 `LanguageHandler.RegisterLocalization` 注册，物品名（`AlterraBinoculars`）与 tooltip（`Tooltip_AlterraBinoculars`）随游戏语言显示中文；HUD 标题、状态标签、深度/航向、操作提示、方位词、Mods 菜单标题/选项标签/tooltip 均走语言文件。
- `BinocularsModOptions` 改为在 `BuildModOptions` 中 `RemoveItem` + 重建选项（Nautilus 规范：Awake 时 `Language.main` 未就绪，不能在构造函数里翻译）；选项 ID 统一为 `AlterraBinoculars_<cfg键>`，回调直接写回 BepInEx `ConfigEntry`，cfg 键/默认值/范围与上游一致。
- C# 源码中无中文字符串。

## 与上游 1.2.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 依赖声明 | 反编译产物丢失参数（IL 中为 `com.snmodding.nautilus` HardDependency） | 还原为 `[BepInDependency("com.snmodding.nautilus", HardDependency)]` |
| 日志 | 启动与加载资源时 8 条 LogInfo/LogDebug（含 v1.2.1 版本字样） | 仅 1 条 `loaded.` + 必要的 Warning/Error |
| 补丁初始化 | `PatchAll` 无保护 | `try/catch` 包裹，失败只记 Error |
| 缩放中面罩隐藏 | 列表为空时每帧反射 + 全相机 Renderer 扫描 | 仅进入缩放时收集一次，之后只维持已收集对象 |
| FOV 写入 | Update + LateUpdate 每帧各写一次；未缩放也强制写基础 FOV | 只由 LateUpdate 在缩放/过渡时写；退出时恢复 |
| 强制退出条件检查 | 每帧调用两次 `ShouldForceExitZoom()` | 每帧一次 |
| 本地化 | 仅英文硬编码；选项直接显示 cfg 键与英文描述 | 简体中文语言包 + HUD/状态/选项/物品名汉化；Mods 选项使用可读英文键并随语言翻译 |
| Mods 选项构建 | 构造时用 `ToModToggleOption`/`ToModSliderOption` 添加 9 项 | `BuildModOptions` 重建 9 项（ID、cfg 键、范围、默认值、步长、格式不变，仅本地化标签与 tooltip） |
| 物品 / 数值 / 配方 / 模型 / 失败回退 | — | **未改动**（TechType `AlterraBinoculars`、1x1、Hand/Selectable、Titanium+Glass、2x/8x/16x、灵敏度 0.6/0.25/0.12、灯光参数、OBJ/MTL 解析、Marmoset 自发光参数全部沿用） |

**没动的**：OBJ 解析与子网格顺序、MTL 解析、Marmoset 材质/自发光参数、512×288 双镜筒遮罩纹理生成、HUD 布局与颜色、测距 0.08s 间隔、夜视灯光（115°/240m/绿色）、`Alterra_Binoculars.fbx`（上游附带，运行时不加载）、资源缺失时的基础几何回退。原因：这些部分没有日志或代码层面的故障证据，保持上游手感与行为基线。

## 目录

- `src/AlterraBinoculars/`：C# 源码、`AlterraBinoculars.csproj`、`Properties/AssemblyInfo.cs`、`language/{English,Chinese (Simplified)}.json`（大体积 3D 资源不在源码目录，打包时从 `work/original/` 取）
- `work/`：`package.py`（生成 `release/阿尔特拉望远镜_Nautilus_v1.2.1.zip`）；`original/` 是上游原包解压内容（不入库）；`decompiled/` 为反编译产物（不入库）；`t1.txt` / `t2.txt` 为旧/新类型清单
- `README.md`：本文件
