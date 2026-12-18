# MoreEngineEfficiencyModules（更多引擎效率模块）

为海蛾号 / 海虾号新增两个更高等级的引擎效率模块 **MK2** 与 **MK3**，分别提供 MK1 的 1.75 倍与 2.5 倍引擎效率加成。
作者 Akari The Sloth，版本 1.0.0。

> 来源：反编译自 Nexus 成品 `More Engine Efficiency Modules 1.0.0-964-1-0-0-1649446187.zip` 内的
> `MoreEngineEfficiencyModules.dll`（原为 QModManager + SMLHelper 模组）。依赖 **Nautilus**（硬依赖）。

## 安装

```
BepInEx/plugins/MoreEngineEfficiencyModules/
├── MoreEngineEfficiencyModules.dll
├── Assets/
│   ├── EngineEfficiencyModuleMK2Sprite.png
│   └── EngineEfficiencyModuleMK3Sprite.png
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

前置：**BepInEx 5** + **Nautilus**（`com.snmodding.nautilus`）。与旧版 SMLHelper 不兼容（已声明 `BepInIncompatibility`）。

## 使用方式

- 新增两个载具升级模块（`EquipmentType.VehicleModule`，`QuickSlotType.Passive`），可装入海蛾号 / 海虾号升级槽：
  - `VehiclePowerUpgradeModuleMK2`（引擎效率模块 MK2）：引擎效率为 MK1 的 **1.75 倍**。
  - `VehiclePowerUpgradeModuleMK3`（引擎效率模块 MK3）：引擎效率为 MK1 的 **2.5 倍**。
- **解锁条件**：前置 TechType 为 `TechType.BaseUpgradeConsole`（载具升级控制台）。解锁载具升级控制台蓝图后，MK2 / MK3 蓝图一并解锁；老存档若已解锁控制台，读档时会自动补齐这两个蓝图。
- **制作站**：**高级工作台**（`CraftTree.Type.Workbench`），新增标签页 `EngineEfficiencyModUpgrades`（语言键 `WorkbenchMenu_EngineEfficiencyModUpgrades`，中文显示“引擎效率模块”）。
- 两个配方制作时间均为 **3 秒**，每次产出 1 个；无 Mods 选项 / 无可调配置项（上游也没有）。

### 配方

| 产物 | 材料 |
|---|---|
| 引擎效率模块 MK2（`VehiclePowerUpgradeModuleMK2`） | 引擎效率模块（`VehiclePowerUpgradeModule`）×1、电脑芯片（`ComputerChip`）×1、库什块（`KooshChunk`）×2、氧化铝晶体（`AluminumOxide`）×2 |
| 引擎效率模块 MK3（`VehiclePowerUpgradeModuleMK3`） | 引擎效率模块 MK2（`VehiclePowerUpgradeModuleMK2`）×1、高级接线盒（`AdvancedWiringKit`）×1、苯（`Benzene`）×2、蓝晶石（`Kyanite`）×2 |

### 引擎效率计算

- 未安装 **UpgradedVehicles** 时，模块装卸后由本模组重算载具的 `Vehicle.enginePowerRating`：
  `1 + count(VehiclePowerUpgradeModule) × 1 + count(MK2) × 1.75 + count(MK3) × 2.5`，
  并显示原版提示 `PowerRatingNowFormat`（“当前引擎效率为 …%”）。
- 检测到 **UpgradedVehicles**（`UpgradedVehicles.VehicleUpgrader.AddEfficiencyBonus`）时，注册 MK2 = 1.75、MK3 = 2.5，由 UpgradedVehicles 接管效率计算（与上游一致）。

## 修掉的 bug / 移植改动

### 1. QModManager + SMLHelper → BepInEx + Nautilus
- 原入口 `QMod`（`[QModCore]` / `[QModPatch]`、`mod.json`）改为 BepInEx `BaseUnityPlugin`（类名仍保留 `QMod`），依赖 `com.snmodding.nautilus`。
- 删除 `mod.json`（含 QModManager 的 `VersionChecker.LatestVersionURL` 联网版本检测与 QModManager 2.0.0 版本字段）。
- 旧 `Equipable` / `CraftTreeHandler` / `TechData` 改为 Nautilus `CustomPrefab`、`CloneTemplate`、`RecipeData`、`CraftingGadget`、`EquipmentGadget`、`ScanningGadget`；数值、配方、解锁、标签页、图标全部与上游一致。

### 2. 真实程序集下访问私有字段 `Vehicle.enginePowerRating`
- 上游用 publicized `Assembly-CSharp` 直接读写私有字段；本仓库使用真实程序集，改为
  `AccessTools.FieldRefAccess<Vehicle, float>("enginePowerRating")`。

### 3. 老存档看不到 MK2 / MK3 蓝图
- 现象：已解锁载具升级控制台（`BaseUpgradeConsole`）的老存档读完档后，高级工作台里没有 MK2 / MK3 蓝图。
- 根因：两个蓝图通过 `AnalysisTech` 挂在 `BaseUpgradeConsole` 上，游戏只在解锁该 TechType 的那一刻查表；老存档不会再次触发。
- 修法：新增 `PdaScannerDeserializePatch`（`PDAScanner.Deserialize` 后缀），读档时若 `KnownTech.Contains(TechType.BaseUpgradeConsole)` 则静默 `KnownTech.Add(MK2/MK3, false)`（参考 LaserCannon / HullReinforcementFix 的做法）。

### 4. UpgradedVehicles 兼容与加载顺序
- 上游 `VehicleUpgraderFix` 用 `static readonly Type = Type.GetType(...)` 缓存，且依赖 QModManager 的 `LoadAfter`；若 UpgradedVehicles 晚加载会永久缓存为 null。
- 改为每次懒查找（命中后缓存 `MethodInfo`，不缓存未命中），并在 `Start()` 及首次模块变更时重试注册；`QModServices.ModPresent("UpgradedVehicles")` 替换为对 `UpgradedVehicles.VehicleUpgrader.AddEfficiencyBonus` 的检测。

### 5. 补丁与注册安全加固
- `Harmony.CreateAndPatchAll` 包进 `try/catch`，补丁失败不会拖垮插件；`Postfix` 对 `__instance` / `modules` / `Language.main` 判空。
- MK2 TechType 在 MK2 构造函数中立即赋值，MK3 配方读取 `VehiclePowerUpgradeModuleMK2.thisTechType` 时不再依赖 `OnFinishedPatching` 的时序。
- 移除上游 QMod 的两条刷屏日志（“Patching AkariTheSloth_…”、“Patched successfully!”），只保留一条注册完成日志；无版本检测、无心跳/调试打印。
- 本地化：`language/English.json`（仅作键表，不注册进 Nautilus）与 `language/Chinese (Simplified).json`，物品名、tooltip 与标签页标题均为中文。

## 与上游的差异

| 类别 | 上游（1.0.0 成品 DLL） | 本版 |
|---|---|---|
| 加载框架 | QModManager + SMLHelper（`mod.json`，VersionChecker URL，Version 2.0.0） | BepInEx 5 + Nautilus（`QMod : BaseUnityPlugin`），删除 `mod.json`，版本保持 1.0.0 |
| 私有字段访问 | publicized `Assembly-CSharp` 直接访问 `Vehicle.enginePowerRating` | `AccessTools.FieldRefAccess` |
| 蓝图解锁（老存档） | 只在解锁 `BaseUpgradeConsole` 时由 AnalysisTech 发放 | 额外在 `PDAScanner.Deserialize` 后缀补齐，老存档也能看到蓝图 |
| UpgradedVehicles 检测 | `QModServices.Main.ModPresent("UpgradedVehicles")` + 静态缓存 `Type.GetType` | 懒查找 `UpgradedVehicles.VehicleUpgrader.AddEfficiencyBonus`，不缓存未命中，`Start()` 重试 |
| 补丁保护 | `PatchAll` / 批量 `Patch()` 无 try/catch | `Harmony.CreateAndPatchAll` 包 `try/catch` |
| 日志 | 每次加载两条 QMod `Logger.Log` + VersionChecker | 删除版本检测，只保留一条注册日志 |
| 本地化 | 无语言文件（英文硬编码） | 新增 `language/English.json` 与 `language/Chinese (Simplified).json` |
| 未改动 | — | 配方材料与数量、制作时间 3 秒、高级工作台标签页、`TechGroup/TechCategory = VehicleUpgrades`、解锁前置 `BaseUpgradeConsole`、1.75× / 2.5× 数值、贴图、无 Mods 选项 |

## 目录

```
MoreEngineEfficiencyModules/
├── README.md
├── src/MoreEngineEfficiencyModules/     源码 + csproj + Assets + language
└── work/
    ├── original/                        原始成品解压（不入库）
    ├── decompiled/                      上游反编译（不入库）
    ├── package.py                       打包脚本
    └── out/                             打包中间产物（不入库）
```

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build MoreEngineEfficiencyModules/src/MoreEngineEfficiencyModules/MoreEngineEfficiencyModules.csproj -c Release
```
