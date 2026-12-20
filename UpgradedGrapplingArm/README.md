# UpgradedGrapplingArm（强化抓钩手臂模块）

为海虾号新增一个强化版抓钩手臂升级模块：装备到海虾号左 / 右手臂槽后，该手臂成为强化抓钩手臂——抓钩射程更远、飞行初速更快、牵引海虾号与被勾物体的力更大、使用冷却更短，全部数值可在 Mods 选项里实时调节。

英文名 **Grappling Arm Upgrade**，作者 **Indigocoder**，版本 **1.1.4**，插件 GUID `Indigocoder.GrapplingArmUpgrade`，程序集 `GrapplingArmUpgrade_BepInEx.dll`。

> 来源：反编译自 `Upgraded Grappling Arm.zip` 内的 `GrapplingArmUpgrade_BepInEx/GrapplingArmUpgrade_BepInEx.dll`（BepInEx + Harmony + Nautilus 模组），按真实游戏程序集重新编译。
> 硬依赖 **Nautilus**（`com.snmodding.nautilus`），前置 BepInEx 5.4.23.x + Harmony（随 BepInEx 自带）。

## 安装

```
BepInEx/plugins/GrapplingArmUpgrade_BepInEx/
├── GrapplingArmUpgrade_BepInEx.dll
├── Assets/
│   └── exosuitgrapplingarmmodule_Upgraded.png
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

把整个 `GrapplingArmUpgrade_BepInEx` 文件夹解压到 `BepInEx/plugins/`。无需配置文件预置，首次启动会自动生成 `BepInEx/config/Indigocoder.GrapplingArmUpgrade.cfg`。上游没有旧版包裹目录 / 旧配置文件需要清理。

## 使用方式与参数

- **物品**：新增 TechType `GrapplingArmUpgradeModule`（ClassID 同 TechType，显示名“Prawn suit upgraded grappling arm” / 中文“海虾号强化抓钩手臂”，tooltip“With this upgrade module all grappling arms on your Prawn will have enhanced capabilities!” / “装备此升级模块后，海虾号所有抓钩手臂的能力都将得到强化！”）。
- **装备类型**：`EquipmentType.ExosuitArm`（海虾号左右手臂槽，直接替换该侧手臂），`QuickSlotType.Selectable`（左键发射 / 松开收回）；背景类型 `CraftData.BackgroundType.ExosuitArm`，图标 `Assets/exosuitgrapplingarmmodule_Upgraded.png`，预制体克隆自原版 `TechType.ExosuitGrapplingArmModule`（抓钩手臂模块）。
- **生效方式**：装备后该侧生成原版抓钩手臂模型并附加 `UpgradedArm_Identifier` 标记，只有带标记的手臂使用下列强化数值；未装备 / 其他手臂保持原版数值。左、右臂槽都装本模块时两侧同时生效。`Enable` 关掉后所有数值与冷却立即回退原版。
- **效果与数值**（原版值来自 `ExosuitGrapplingArm` 常量）：

| 项 | 原版值 | 本模块默认 | cfg 范围 | 作用 |
|---|---|---|---|---|
| 抓钩使用冷却（`Grappling Use Cooldown`） | 2 秒 | **0.5 秒** | 0 – 5 秒 | 发射后再次使用抓钩的冷却 `cooldownDuration` |
| 抓钩最大距离（`Grappling Hook Max Distance`） | 35 米 | **50 米** | 35 – 100 米 | 抓钩飞行超过该距离自动收回（`FixedUpdate`） |
| 抓钩初始速度（`Initial Grappling Hook Speed`） | 25 | **50** | 25 – 100 | `OnHit` 里抓钩射出速度与无目标时瞄准点偏移（原版两处 `25f`） |
| 海虾号牵引加速度（`Prawn Grappling Acceleration`） | 15 | **20** | 15 – 30 | 勾住物体后每物理帧给海虾号施加的 `ForceMode.Acceleration` 加速度 |
| 被勾物体牵引加速度（`Attached Object Acceleration`） | 400 | **600** | 400 – 1000 | 勾住物体后每物理帧作用于被抓钩物体的 `ForceMode.Force` 力 |

- **解锁条件**：前置 TechType 为 `TechType.ExosuitGrapplingArmModule`（原版抓钩手臂模块，扫描碎片解锁其蓝图时一并解锁本模块）；老存档若已解锁原版抓钩手臂模块，读档时自动补齐本模块蓝图。
- **制作位置与配方**：高级工作台（Modification Station，`CraftTree.Type.Workbench`）根级列表（无标签页），制作时间 **5 秒**，产出 **1** 个；PDA 蓝图分组 `TechGroup.Workbench` / `TechCategory.Workbench`（从默认 `Resources/BasicMaterials` 移出后加入）。

| 产物 | 材料 |
|---|---|
| 海虾号强化抓钩手臂（`GrapplingArmUpgradeModule`）×1 | 抓钩手臂模块（`ExosuitGrapplingArmModule`）×1、聚苯胺（`Polyaniline`）×2、锂（`Lithium`）×2、芳纶纤维（`AramidFibers`）×1、氧化铝晶体（`AluminumOxide`）×1 |

## 选项

**选项 → Mods → 抓钩手臂升级选项**（英文界面 `Grappling Arm Upgrade Options`；cfg 段名 `Grappling Arm Upgrade Options`）：

| cfg 键 / 中文标签 | 范围 | 默认 | 步长 / 格式 | 说明 |
|---|---|---|---|---|
| `Enable` / 启用 | 开 / 关 | 开 | 开关 | 关闭后本模块按原版抓钩手臂数值工作 |
| `Grappling Use Cooldown` / 抓钩使用冷却 | 0 – 5 | 0.5 | 0.1 / `{0:F1}` | 抓钩收回后再次发射所需的冷却时间（秒） |
| `Grappling Hook Max Distance` / 抓钩最大距离 | 35 – 100 | 50 | 1 / `{0}` | 抓钩飞行超过该距离后自动收回（米） |
| `Initial Grappling Hook Speed` / 抓钩初始速度 | 25 – 100 | 50 | 1 / `{0}` | 抓钩射出后在空气中飞行的初始速度 |
| `Prawn Grappling Acceleration` / 海虾号牵引加速度 | 15 – 30 | 20 | 1 / `{0}` | 抓钩牵引时海虾号获得的加速度 |
| `Attached Object Acceleration` / 被勾物体牵引加速度 | 400 – 1000 | 600 | 1 / `{0}` | 抓钩牵引时被勾住的物体获得的加速度 |

- 配置在运行时每次读取 `ConfigEntry.Value`，拖动滑块 / 切换开关后立即生效，无需重启。
- 中文标签 / 提示由 `language/Chinese (Simplified).json` + Harmony 本地化补丁提供；`English.json` 仅作键表，**不注册**进 Nautilus 的 English 行。

## 修掉的 bug / 清理

### 1. `Enable` 开关上游完全不生效
- 现象：把选项里的“Enable”关掉后，强化数值与短冷却依然生效。
- 根因：`Main_Plugin.EnableMod` 只在 cfg 绑定与 Mods 选项里被引用，所有转译器 getter 与冷却补丁都没读它。
- 修法：新增 `Main_Plugin.IsEnabled`，在 `GetAcceleration` / `GetForce` / `GetMaxDistance` / `GetHookSpeed` 与 `OnUseDown` 后缀中检查；关闭后一律返回原版常量或走原版冷却逻辑，可即时切换。

### 2. 左右手臂槽都装本模块时只登记左臂
- 现象：两侧都装强化模块时，`Exosuit.grapplingArms` 只加入左臂；`Exosuit.GetIsGrappling()` 只遍历该列表，右臂抓钩状态被漏判。
- 根因：`UpdateExosuitArms` 后缀用 `if (left) ... else if (right) ...`。
- 修法：改成两个独立的 `if`；用 `is ExosuitGrapplingArm` 匹配，避免手臂为空 / 尚未生成时把 `null` 加进列表导致 `GetIsGrappling` 空引用。

### 3. 真实程序集下的私有成员访问
- 上游按 publicized `Assembly-CSharp` 编译，直接访问私有成员。本版改为：
  - `Exosuit.leftArm` / `Exosuit.rightArm` / `Exosuit.grapplingArms` → `ExosuitAccess` 里缓存的 `AccessTools.FieldRefAccess`；
  - `Exosuit.SpawnArm` 补丁由「前缀反射调用 `SpawnArm(2121)`」改为「后缀给生成的 `__result` 挂 `UpgradedArm_Identifier`」：`GetArmPrefab` 后缀已把本模块映射到原版抓钩手臂预制体，原版 `SpawnArm` 会正常实例化并返回 `ExosuitGrapplingArm`，不再需要访问私有方法，行为一致；
  - 反编译中的数字枚举全部换回当前游戏枚举名：`TechType.ExosuitGrapplingArmModule`、`EquipmentType.ExosuitArm`、`QuickSlotType.Selectable`、`CraftData.BackgroundType.ExosuitArm`、`TechGroup.Workbench` / `TechCategory.Workbench`、`TechGroup.Resources` / `TechCategory.BasicMaterials`。

### 4. 老存档看不到蓝图
- 现象：已解锁原版抓钩手臂模块（`TechType.ExosuitGrapplingArmModule`）的老存档装模组后，工作台没有强化抓钩手臂蓝图。
- 根因：`SetUnlock(TechType.ExosuitGrapplingArmModule, 1)` 挂在原版模块的 `AnalysisTech` 条目上，只在解锁原版模块那一刻触发；老存档不会再触发。
- 修法：新增 `PdaScannerDeserializePatch`（`PDAScanner.Deserialize` 后缀）：读档时若 `KnownTech.Contains(techType)` 为假且已拥有原版抓钩手臂模块，则 `KnownTech.Add(techType, false)` 静默补发。整段包 `try/catch`，不影响读档。

### 5. 空引用与补丁健壮性
- `GetArmPrefab` 后缀删掉 `val.name` 日志（`val` 为空的路径原本会 NRE），找不到原版手臂预制体时直接返回、不覆盖结果；`SpawnArm` 后缀 / `UpdateExosuitArms` 后缀均判空。
- 三个转译器（`FixedUpdate` / `OnHit`）每次 `MatchForward` 后先检查 `IsInvalid`，找不到特征指令时返回原始 IL，原版逻辑继续运行（上游会因越界抛异常拖垮补丁）。
- `harmony.PatchAll()` 包 `try/catch` 记录错误，单个补丁失败不打断插件初始化；`OnUseDown` 后缀对 `__instance` 判空。
- 给 `[BepInPlugin]` 补上明确的 `[BepInDependency("com.snmodding.nautilus")]`（上游反编译里该特性参数不可解码，类型清单确认其原本即声明 Nautilus 依赖）与 `[BepInProcess("Subnautica.exe")]`。

### 6. Mods 选项冗余回调
- `ToModToggleOption` / `ToModSliderOption` 本身已经把滑块 / 开关值写回对应的 `ConfigEntry`，上游又额外挂了 6 个 `OnChanged` 回调重复写同一个值（每个手柄 / 滑块各挂一次，共 6 个事件处理器与 6 个私有方法）。
- 修法：删掉多余回调与方法，只保留 Nautilus 自带写回；选项 ID / label / tooltip / 默认值 / 范围 / 步长 / 格式全部不变。

### 7. 版本检测、死代码与刷屏日志清理
- 删除 `Awake` 里对 `PiracyDetector.TryFindPiracy()` 的调用：启动时扫描工作目录 19 个疑似盗版文件名、命中就 `Console.WriteLine` + `ErrorMessage.AddError`；类本身保留但不再被调用（与 `Utilities.PatchIfExists` 同为上游从未 / 不再使用的公共辅助类，`IndigocoderLib` 三个类的类型清单保持一致）。
- 删除无用私有常量 `myGUID` / `pluginName` / `versionString`，删除从未赋值的 `public static bool TabsNeeded` 及 `if (TabsNeeded)` 死分支（恒为 false；若为 true 会重复 `SetRecipe` 再次注册同一配方 Gadget）。
- 删除启动日志 `"Patching module class"` 与每次 `GetArmPrefab` 命中的 `"Exosuit upgraded grappling arm prefab name = ..."`；只保留一条启动日志 `"Grappling Arm Upgrade 1.1.4 loaded."`，以及 Mods 选项文本首次加载时的一条 `"Loaded Chinese (Simplified) options text (n entries)"`。
- 上游没有版本检测 / 联网检查逻辑；`PiracyDetector` 的检测调用按上述移除。

### 8. 简体中文本地化
- 新增 `language/English.json`（键表，不注册进 Nautilus English 行）与 `language/Chinese (Simplified).json`（物品名、tooltip、Mods 菜单标题、6 个选项标签与 5 条 tooltip，以及 1.1.4 补的程序集名键 `GrapplingArmUpgrade_BepInEx`，共 15 条键完全一致）。
- 新增 `Localization.cs` 注册非 English 语言包；`OptionsLocalization.cs` 用 Harmony 前缀翻译 `uGUI_TabbedControlsPanel.AddHeading` / `AddToggleOption` / `AddSliderOption` 的 label，`uGUI_Controls.AssignTooltip` 后缀翻译 `MenuTooltip.key`。只替换语言文件里存在的字符串，其他模组不受影响。C# 源码中无中文字符串。

## 1.1.4 改动

- 语言包补程序集名键：`language/Chinese (Simplified).json` 增 `"GrapplingArmUpgrade_BepInEx": "强化抓钩手臂模块"`，`language/English.json` 增 `"GrapplingArmUpgrade_BepInEx": "Grappling Arm Upgrade"`（英文包仍仅作键表、不注册）。消除 `Cyclops Nuclear Reactor (Nautilus Edition)` 按程序集名查模组名字幕时的 `Missing language line: GrapplingArmUpgrade_BepInEx` 警告；其余功能与 1.1.3 相同。

## 与上游 1.1.3 的差异

| 类别 | 上游 1.1.3 成品 DLL | 本版 |
|---|---|---|
| 基线 / 标识 | 程序集 `GrapplingArmUpgrade_BepInEx.dll`、GUID `Indigocoder.GrapplingArmUpgrade`、版本 1.1.3 | 程序集、GUID 不变；本版 1.1.4 |
| 依赖声明 | 反编译仅见 `[BepInDependency("com.snmodding.nautilus")]`（参数不可解码） | 显式增加 `[BepInDependency("com.snmodding.nautilus")]` 与 `[BepInProcess("Subnautica.exe")]` |
| `Enable` 选项 | 写 cfg / 显示选项但从不读取，关闭无效 | 所有数值 getter 与冷却补丁检查 `IsEnabled`，关闭即回退原版 |
| 双臂登记 | `else if`，两臂都装时只登记左臂，且可能加入 null | 两个独立 `if`，`is ExosuitGrapplingArm` 判空后添加 |
| 私有成员访问 | publicized 程序集直接访问 `leftArm` / `rightArm` / `grapplingArms` / 私有 `SpawnArm` | `ExosuitAccess` FieldRef + `SpawnArm` 改为后缀挂标记，不再反射私有方法 |
| 枚举 | 数字强转 `(TechType)2121` / `(EquipmentType)15` / `(QuickSlotType)3` / `(BackgroundType)6` / `(TechGroup)5` / `(TechCategory)10` / `(TechGroup)0` / `(TechCategory)0` | 全部改为当前游戏枚举名 |
| 老存档蓝图 | 仅靠原版模块的 AnalysisTech 解锁条目 | 新增 `PDAScanner.Deserialize` 后缀补发 |
| 补丁保护 | `PatchAll` 裸调；转译器无失败保护；`GetArmPrefab` 命中日志在 `val` 为空时 NRE | `PatchAll` 包 `try/catch`；转译器 `MatchForward` 后检查 `IsInvalid` 并回退原始 IL；全部判空 |
| 日志 | `"Patching module class"`、`"Exosuit upgraded grappling arm prefab name = ..."` | 删除刷屏 / 调试日志，仅保留 1 条启动日志（+ 选项文本加载日志） |
| 死代码 | `myGUID` / `pluginName` / `versionString` 常量、`TabsNeeded` 恒 false 分支 | 删除 |
| 反盗版检测 | `Awake` 调用 `PiracyDetector.TryFindPiracy()` 扫 19 个文件，命中打印 Console + ErrorMessage | 移除调用；类保留未调用，不扫描、不输出 |
| 选项回调 | 6 个多余 `OnChanged` 回调重复写回 cfg | 删除，依赖 Nautilus `ToMod*Option` 自带写回 |
| 本地化 | 无语言文件，选项 / 物品全英文 | 新增 `English.json` + `Chinese (Simplified).json`（15 条）+ 选项 / 提示词汉化补丁 |
| 性能 | `FixedUpdate` 每次 `GetComponent` 找标记（每臂 3 次 / 物理帧）；`GetArmPrefab` 每次命中拼字符串日志 | 字符串日志已删；标记查询保持简单 `GetComponent`（每物理帧约 3 次原生调用，量级可忽略，未额外加缓存避免生命周期泄漏风险）；其余热路径为常量比较与静态 `FieldRef` |

**没动的**：
- 物品 ClassID / TechType `GrapplingArmUpgradeModule`、英文名 / tooltip、图标文件 `Assets/exosuitgrapplingarmmodule_Upgraded.png`、克隆模板 `TechType.ExosuitGrapplingArmModule`、`ModifyPrefab` 添加 `UpgradedArm_Identifier`。
- 装备槽 `EquipmentType.ExosuitArm`、快捷类型 `QuickSlotType.Selectable`、背景 `CraftData.BackgroundType.ExosuitArm`。
- 配方材料与数量（`ExosuitGrapplingArmModule`×1、`Polyaniline`×2、`Lithium`×2、`AramidFibers`×1、`AluminumOxide`×1）、制作站 `CraftTree.Type.Workbench` 根级、制作时间 5 秒、蓝图分组 `Workbench/Workbench`、解锁前置 `TechType.ExosuitGrapplingArmModule`。
- 6 个配置项的 cfg 段名 / key / 默认值 / 范围 / 步长 / 格式 / 英文描述（含 `accleration` 原文拼写，翻译键保持原样）。
- 转译器匹配的常量与替换位置：`FixedUpdate` 的 `15f` / `400f` / `35f`，`OnHit` 的两处 `25f`；`OnUpgradeModuleChange` 前缀调用 `MarkArmsDirty()` 并跳过原方法；`GetArmPrefab` 命中后 `EnsureComponent<ExosuitGrapplingArm>` 并返回原版抓钩手臂预制体；`OnUseDown` 后缀（方法名 `"IExosuitArm.OnUseDown"`）覆盖 `cooldownDuration`。已对照当前游戏 `Assembly-CSharp` 的 IL 逐条核对匹配位置与顺序。
- `GetArmPrefab` 在 `SpawnArm` 之前执行、原版 `SpawnArm` 负责实例化与挂父子节点的流程；`Exosuit.OnUpgradeModuleChange` 跳过对 `Vehicle.OnUpgradeModuleChange` 的调用（后者只处理 `VehiclePowerUpgradeModule` / `VehicleArmorPlating`，与手臂模块无关）。
- `IndigocoderLib.ImageHelper` / `PiracyDetector` / `Utilities` 三个公共类型保留（`PiracyDetector` 仅不再从 `Awake` 调用）。

## 目录

```
UpgradedGrapplingArm/
├── README.md
├── src/GrapplingArmUpgrade_BepInEx/     源码 + csproj + Assets/ + language/
└── work/
    ├── original/                        上游原包解压（不入库）
    ├── decompiled/                      上游反编译（不入库）
    ├── package.py                       打包脚本
    └── out/                             打包中间产物（不入库）
```

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build UpgradedGrapplingArm/src/GrapplingArmUpgrade_BepInEx/GrapplingArmUpgrade_BepInEx.csproj -c Release
```

打包（输出到 `release/强化抓钩手臂模块_Nautilus_v1.1.4.zip`）：

```bash
python UpgradedGrapplingArm/work/package.py
```
