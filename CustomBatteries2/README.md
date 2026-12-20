# Custom Batteries (Purple Edition)（自定义电池·紫版）

为《深海迷航》添加可由文本包扩展的自定义电池 / 动力电池：内置 **21 个文本包**，共 42 个电池 / 动力电池（原有 **深层电池 / 深层动力电池** `MidGameBatteries` 250 / 500 电量、**酶充电离子电池 / 酶充电离子动力电池** `EnzymeChargedBatteries` 1000 / 2000 电量，另加 19 个社区文本包，见下方清单），并把电池与动力电池从工作台「资源 → 电子元件」拆到独立标签页。

- 来源：反编译自 Nexus 成品 `CustomBatteries2 1453 1.0.2 2026-11-02T02-17Z rIRhLtIbp.zip` 内的 `plugins/CustomBatteries/CustomBatteries.dll`（v1.0.2，BepInEx + Nautilus 版本），按真实游戏程序集重新编译；本版（1.0.3）在原 2 个文本包基础上加入 19 个附加文本包 `extra_packs/`。
- 插件 GUID：`com.mrpurple6411.CustomBatteries`；程序集：`CustomBatteries.dll`；版本：`1.0.3`。
- 作者 / 致谢：MrPurple6411（Purple Edition）；内置文本包由 PrimeSonic（MidGameBatteries）、SeraphimRisen（EnzymeChargedBatteries）以及 19 个社区包作者创建（见各包文本内注释）。
- 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖 `1.0.0.56`）。与旧 SMLHelper（`com.ahk1221.smlhelper`）声明不兼容。
- 发布文件名：`release/自定义电池_Nautilus_v1.0.3.zip`（旧版 `v1.0.2` 保留）。

## 安装

解压到 `BepInEx/plugins/`，目录结构：

```
BepInEx/plugins/CustomBatteries/
├── CustomBatteries.dll
├── Packs/                     # 21 个文本包（原 2 个 + extra_packs 里的 19 个）
│   ├── EnzymeChargedBatteries/
│   │   ├── CustomBatteriesPlugin.txt
│   │   ├── EnzymeBattery.png
│   │   └── EnzymePowerCell.png
│   ├── MidGameBatteries/
│   │   ├── CustomBatteriesPlugin.txt
│   │   ├── DeepBattery.png
│   │   └── DeepPowerCell.png
│   └── （其余 19 个包：BioBatteries、BloodBatteries、……、infinityBatteries，详见下方清单）
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

- `Packs/` 中前 2 个取自上游发布包，其余 19 个原样取自仓库 `extra_packs/`；脚本按子目录合并打包，每个子目录一个包（`CustomBatteriesPlugin.txt` + 图标 PNG 同目录），可以继续放入其它文本包。
- 本模组没有 `Configurations/`、`Config/` 或 BepInEx 配置文件：**不新增 cfg 键，也没有 Mods 选项页**。

## 新增物品与参数

21 个内置文本包各生成 1 个电池与 1 个动力电池（共 42 个 TechType）。所有物品都可装入对应容器（电池装入电池充电器/工具，动力电池装入动力电池充电器/载具），并在充电器中正常充放电；图标使用包目录内的 PNG（加载为 `RGBA32` Sprite）。

原有 2 个上游文本包：

| 文本包 | 物品 ID / TechType | 中文名 | 类型 | 电量 | 合成配方（每次产出 1 个） | 解锁条件 |
|---|---|---|---|---|---|---|
| MidGameBatteries | `DeepBattery` | 深层电池 | 电池 | 250 | 白蘑菇（`WhiteMushroom`）×3、锂（`Lithium`）×1、氧化铝晶体（`AluminumOxide`）×1、磁铁矿（`Magnetite`）×1 | 分析（拾取）白蘑菇 `WhiteMushroom` |
| MidGameBatteries | `DeepPowerCell` | 深层动力电池 | 动力电池 | 500 | 深层电池（`DeepBattery`）×2、硅胶（`Silicone`）×1 | 分析（拾取）白蘑菇 `WhiteMushroom` |
| EnzymeChargedBatteries | `EnzymeBattery` | 酶充电离子电池 | 电池 | 1000 | 先驱者离子电池（`PrecursorIonBattery`）×1、孵化酶（`HatchingEnzymes`）×2、铅（`Lead`）×1、铀晶矿（`UraniniteCrystal`）×2 | 分析（拾取）孵化酶 `HatchingEnzymes` |
| EnzymeChargedBatteries | `EnzymePowerCell` | 酶充电离子动力电池 | 动力电池 | 2000 | 酶充电离子电池（`EnzymeBattery`）×2、硅胶（`Silicone`）×1 | 分析（拾取）孵化酶 `HatchingEnzymes` |

新增 19 个附加文本包（原样放在仓库 `extra_packs/`，打包时进入 `Packs/`）：

| 打包目录 | `PluginPackName` | 电池 ID（名称） | 动力电池 ID（名称） | 电池 / 动力电池电量 | `UnlocksWith` | `UseIonCellSkins` |
|---|---|---|---|---|---|---|
| BioBatteries | BioBatteries | `BioBattery`（生物电池） | `BioPowerCell`（生物动力电池） | 300 / 600 | `BaseBioReactor` | false |
| BloodBatteries | BloodBattery | `BloodBattery`（血油电池） | `BloodPowerCell`（血油动力电池） | 250 / 500 | `AluminumOxide` | false |
| ChIonBatteries | ChIonBattery | `ChIonBattery`（深槽离子结晶电池） | `ChIonPowerCell`（深槽离子结晶动力电池） | 1200 / 2400 | `PrecursorIonBattery` | **true** |
| CreepBatteries | CreepBattery | `CreepBattery`（海藻种子电池） | `CreepPowerCell`（海藻种子动力电池） | 140 / 280 | `CreepvineSeedCluster` | false |
| CrySulfurBatteries | CrySulfurBattery | `CrySulfurBattery`（洞穴硫磺电池） | `CrySulfurPowerCell`（洞穴硫磺动力电池） | 400 / 800 | `Sulphur` | false |
| IonKyaniteBatteries | IonKyaniteBatteries | `IonKyaniteBattery`（蓝晶离子电池） | `IonKyanitePowerCell`（蓝晶离子动力电池） | 1000 / 2000 | `PrecursorIonBattery` | false |
| LanternBatteries | LanternBattery | `LanternBattery`（挂果树电池） | `LanternPowerCell`（挂果树动力电池） | 170 / 340 | `HangingFruit` | false |
| MagBatteries | MagBattery | `MagBattery`（磁铁矿电池） | `MagPowerCell`（磁铁矿动力电池） | 250 / 500 | `Magnetite` | false |
| MesmerBattery | MesmerBattery | `MesmerBattery`（浅眠者电池） | `MesmerPowerCell`（浅眠者动力电池） | 650 / 1300 | `AcidMushroom` | false |
| MushroomBatteries | MushroomBatteries | `MushroomBattery`（乳酸菌电池） | `MushroomPowerCell`（乳酸菌动力电池） | 300 / 600 | `TreeMushroomPiece` | false |
| PhazonBatteries | PhazonBatteries | `PhazonBattery`（Phazon电池（银河战士联名款）） | `PhazonPowerCell`（Phazon动力电池（银河战士联名款）） | 1500 / 3000 | `BaseNuclearReactor` | false |
| PlasmaChargedBatteries | PlasmaChargedBatteries | `PlasmaBattery`（南孚7号电池） | `PlasmaPowerCell`（南孚5号电池） | 7000 / 14000 | `BaseNuclearReactor` | false |
| Reaper Battery | Reaperbattery | `reaperbattery`（死神电池） | `ReaperPowerCell`（死神动力电池） | 30 / 60 | `Titanium` | false |
| SulfurBatteries | SulfurBattery | `SulfurBattery`（结晶硫电池） | `SulfurPowerCell`（结晶硫动力电池） | 175 / 350 | `CrashPowder` | false |
| TritiumBatteries | TritiumBatteries | `TritiumBattery`（氚电池） | `TritiumPowerCell`（氚动力电池） | 3000 / 6000 | `BaseNuclearReactor` | false |
| V81 | V81 | `V81Battery`（创世纪电池V8） | `V81PowerCell`（创世纪动力电池V8） | 300 / 600 | `BaseBioReactor` | false |
| V82 | V82 | `V82Battery`（诱变电池V8） | `V82PowerCell`（诱变动力电池V8） | 1250 / 2500 | `BaseNuclearReactor` | false |
| V83 | V83 | `V83Battery`（核诱变电池V8） | `V83PowerCell`（核诱变动力电池V8） | 5000 / 10000 | `PrecursorIonBattery` | false |
| infinityBatteries | infinityBatteries | `infinityBattery`（∞电池） | `infinityPowerCell`（∞动力电池） | 8000 / 16000 | `WhiteMushroom` | false |

- 附加包的合成材料直接取自各包 `BatteryParts` / `PowerCellAdditionalParts`（动力电池额外固定 `2 × 对应电池 + 1 × 硅胶`）；19 个包的图标文件（`BatteryIconFile` / `PowerCellIconFile`）均在各自包目录内。
- 所有包的 TechType 材料名（如 `fibermesh`、`titanium`、`powercell`、`quartz`、`treemushroompiece`、`acidmushroom`、`precursorionbattery`、`basebioreactor`）均由解析器 `Enum.Parse(..., ignoreCase: true)` 大小写不敏感解析，无需改动包文本或解析代码。
- 动力电池的电量固定为所属文本包 `BatteryCapacity × 2`。
- 物品名称与描述（tooltip）：原有 2 个包（英文文本）由文本包提供英文行、`language/Chinese (Simplified).json` 提供中文覆盖；新增 19 个包自带中文名称与描述，由 Nautilus `PrefabInfo.WithTechType(..., "English")` 注册为语言行并直接生效（中文界面走自定义语言回退显示原文），因此语言 json 无需为这 19 个包重复添加键。
- **标签页**：制造器（`CraftTree.Type.Fabricator`）→ `Resources` 下新增两个标签页：
  - `BatteryTab`（语言键 `FabricatorMenu_BatteryTab`，中文「电池」）
  - `PowCellTab`（语言键 `FabricatorMenu_PowCellTab`，中文「动力电池」）
- 原版 4 个物品会从「资源 → 电子元件」移到对应新标签页：电池（`Battery`）与离子电池（`PrecursorIonBattery`）→ 电池页；动力电池（`PowerCell`）与离子动力电池（`PrecursorIonPowerCell`）→ 动力电池页。自定义电池 / 动力电池注册后自动加入对应标签页。
- **解锁**：通过游戏分析表（`KnownTechHandler.SetAnalysisTechEntry`）挂在各包的 `UnlocksWith` 上（同一前置被多个包共用时 Nautilus 会合并 `unlockTechTypes`）；分析前置物品时同时解锁对应的电池与动力电池蓝图。已分析过前置物品的老存档会在读档时由补丁静默补解锁（见下）。
- **老存档**：`PDAScanner.Deserialize` 后缀会检查 `KnownTech` 的 `analyzedTech`（以及 `KnownTech.Contains`），若存档已分析前置物品则静默 `KnownTech.Add` 补发缺失蓝图，不需要重新捡前置物品。

### 文本包字段（`CustomBatteriesPlugin.txt`）

解析器（`EasyMarkup` + `EmTextPluginPack`）支持的字段与默认值：

| 字段 | 必填 | 默认 | 说明 |
|---|---|---|---|
| `PluginPackName` | 是 | — | 文本包标识 |
| `BatteryCapacity` | 是 | `0` | 电池电量；动力电池电量 = 该值 × 2 |
| `UnlocksWith` | 否 | `TechType.None` | 分析该 TechType 时解锁两件物品；`None` 表示开局即解锁 |
| `BatteryID` / `BatteryName` / `BatteryFlavorText` | 是 | — | 电池的 TechType ID、名称、描述（原 2 包为英文，新增 19 包为中文） |
| `BatteryParts` | 是 | 空 | 电池配方材料列表（逗号/分号分隔，重复材料自动合并计数；空列表回退为钛 ×1） |
| `BatteryIconFile` | 是 | — | 电池图标 PNG 文件名（与 txt 同目录） |
| `PowerCellID` / `PowerCellName` / `PowerCellFlavorText` | 是 | — | 动力电池的 TechType ID、名称、描述（原 2 包为英文，新增 19 包为中文） |
| `PowerCellAdditionalParts` | 否 | 空 | 动力电池的额外材料（配方固定为 `2 × 对应电池 + 1 × 硅胶 + 这些额外材料`） |
| `PowerCellIconFile` | 是 | — | 动力电池图标 PNG 文件名 |
| `UseIonCellSkins` | 否 | `false` | 设为 `true` 时复用离子电池 / 离子动力电池模型作为外观基础（21 个内置包中仅 `ChIonBatteries` 设为 `true`） |

## 兼容性说明

- **Deathrun Remade**（`com.github.tinyhoot.DeathrunRemade`）：检测到该模组时，把 `deathrunremade_acidbattery` / `deathrunremade_acidpowercell` 也从「资源 → 电子元件」移到对应新标签页（与上游一致）。
- **DecorationsMod**（`com.osubmarin.decorationsmod`）：读取其 `DecorationsMod.ConfigSwitcher.EnablePlaceBatteries` 静态字段；开启时把自定义电池的装备类型设为 `EquipmentType.Hand`、快捷栏类型设为 `QuickSlotType.Selectable`（与上游一致，配合可摆放电池功能）。
- **SMLHelper**：`BepInIncompatibility("com.ahk1221.smlhelper")`，与旧 SMLHelper 不同时加载。
- 不依赖 ECCLibrary；不修改任何第三方 prefab。

## 修掉的 bug / 清理与移植改动

| # | 问题 | 根因 | 修法 |
|---|---|---|---|
| 1 | 真实程序集下无法编译 / 访问私有成员 | 上游用 publicized 程序集直接访问 `BatteryCharger.compatibleTech`、`PowerCellCharger.compatibleTech`（private static）、`EnergyMixin.batterySlot`（protected）、`Ingredient._amount`（private） | 改为缓存的 `AccessTools.StaticFieldRefAccess` / `FieldRefAccess`；嵌套类型补全为 `Charger.SlotDefinition`、`EnergyMixin.BatteryModels`；`Object` 歧义加 `using Object = UnityEngine.Object;` |
| 2 | 老存档看不到自定义蓝图 | 蓝图通过分析表挂在原版 `WhiteMushroom` / `HatchingEnzymes` 上；游戏只在首次分析时查表，已分析过的老存档不会再触发 | 新增 `LegacyUnlockPatch`（`PDAScanner.Deserialize` 后缀）：读档时若 `analyzedTech` 已包含前置 TechType（或 `KnownTech.Contains`），则静默 `KnownTech.Add` 补发所有缺失的自定义 TechType |
| 3 | 多电池兼容列表漏加 | `EnergyMixinPatcher.AddMissingTechTypesToList` 从后往前遍历，遇到已存在的 TechType 时用 `break` 提前退出，导致排在前面、尚未加入的自定义电池被丢弃 | `break` 改为 `continue` |
| 4 | 装备自定义动力电池时可能点亮错误模型 / 空引用 | `NotifyHasBatteryPostfix` 的模型索引 `num` 初值为 `0`，未找到对应模型时会错误激活 `batteryModels[0]`；`batteryModels` 可能为 `null` | 初值改为 `-1`，仅 `num >= 0` 且模型非空时 `SetActive(true)`，并补 `batteryModels == null` 判空 |
| 5 | 充电器换装贴图补丁潜在 NRE | `ChargerPatcher.OnEquipPostfix` 在 `slots` / `item` / `item.item` 为空或找不到 `engine_power_cell_01/ion` 子物体时直接调用 `val.TryGetComponent` | 增加 `___slots`、`item`、`item.item`、`val` 判空 |
| 6 | 插件启用条件重复判断 | `CbDatabase.PlaceBatteriesFeatureEnabled` 条件写成 `(!HasValue || !HasValue)` 重复两次 | 改为 `!_placeBatteriesFeatureEnabled.HasValue` |
| 7 | 旧版 Unity / 游戏 API 差异 | `TryGetComponent`、`EnumHandler.TryGetValue`、`TechTypeExtensions.FromString` 的 `out` 被反编译成 `ref`；`CraftData.GetPrefabForTechTypeAsync(techType, verbose, result)` 已私有；`StringBuffer` 使用已过时的数组 `Contains` 扩展 | 改为 `out`；`GetPrefabAsync` 改用公开 `GetPrefabForTechTypeAsync(techType, false)` 返回的 `CoroutineTask` 再 `Set` 结果；数组查找改为 `Array.IndexOf(...) >= 0` |
| 8 | 硬编码数值与旧贴图格式 | 反编译产物大量 `(Type)1`、`(TechType)504`、`(EquipmentType)11/12`、`(TechGroup)0`、`(TechCategory)2`、`(TextureFormat)25`（`BC7`）等；`System.Type` 与 `CraftTree.Type` 冲突 | 改为 `CraftTree.Type.Fabricator`、`TechType.Battery/PowerCell/PrecursorIonBattery/PrecursorIonPowerCell`、`EquipmentType.BatteryCharger/PowerCellCharger/Hand`、`QuickSlotType.Selectable`、`TechGroup.Resources`、`TechCategory.Electronics`；贴图格式改为 `TextureFormat.RGBA32` |
| 9 | 移除版本日志与刷屏日志 | 上游每次加载输出版本号、`QuickLogger.Debug` ×2、每包读取 / 打补丁 / 收到 API 包的多条 `Info` | 删除 `"Start patching. Version: " + GetAssemblyVersion()`、两条 `Debug`、`"Reading plugin pack"`、`"Patching plugin pack"`、`"Received Custom ... pack"`；仅保留启动 1 条汇总 `Info` 与必要的 `Warning` / `Error`。上游没有联网/游戏版本检测逻辑 |
| 10 | Harmony 失败隔离 | 单个阶段抛异常会导致后续补丁与文本包都不加载 | `Awake` 中把标签页、文本包、Harmony 补丁分为独立 `try/catch`；补丁类内部也判空 / `try/catch` |
| 11 | 简体中文语言文件 | 上游没有语言文件，物品名 / 标签页全为英文 | 新增 `language/Chinese (Simplified).json`（4 个物品名、4 条 tooltip、2 个标签页标题）与 `language/English.json`（仅作键表，**不注册**进 Nautilus English 行）；`Localization.Register()` 在 `Awake` 读取 `language/` 下非 English 的 json 并 `LanguageHandler.RegisterLocalization` |

## 与上游的差异

| 类别 | 上游（1.0.2 成品 DLL） | 本版（1.0.3） |
|---|---|---|
| 加载框架 | BepInEx `BaseUnityPlugin` + Nautilus（已是新框架，无 QModManager/SMLHelper） | 保持 BepInEx + Nautilus（1.0.3） |
| 内置文本包 | 仅 2 个（MidGameBatteries、EnzymeChargedBatteries） | 21 个（原 2 个不变 + `extra_packs/` 19 个原样并入） |
| 私有成员访问 | publicized 程序集直接访问私有字段 | `AccessTools` 缓存 `FieldRef`，真实程序集可编译运行 |
| 老存档解锁 | 仅依赖分析表首次触发 | 追加 `PDAScanner.Deserialize` 后缀补解锁 |
| 补丁健壮性 | 补丁链单点异常会中断后续加载；部分路径空指针 | 分阶段 `try/catch`；关键对象判空；索引与列表循环 bug 修复 |
| 日志 | 版本号 + Debug + 每包多条 Info | 仅 1 条启动汇总 Info + 必要的 Warning / Error |
| 本地化 | 无语言文件 | 新增 `English.json`（不注册）与 `Chinese (Simplified).json`（自动注册）；新增 19 包自带中文名称/描述由 Nautilus 直接生效，不在 json 重复登记 |
| 枚举 / 贴图格式 | 数值强转、`BC7` 贴图格式 | 枚举名、`RGBA32` |

**没动的（行为基线）**：原有 4 个自定义物品的 ID、名称（英文）、描述（英文）、电量、配方与材料数量、解锁前置、图标文件，以及新增 19 个文本包的 `CustomBatteriesPlugin.txt` 与图标文件、标签页 ID/图标/结构、电池与动力电池充电器兼容逻辑、DecorationsMod 与 Deathrun Remade 联动逻辑、EasyMarkup 文本包解析器、公共 API（`CbBattery` / `CbPowerCell` / `CbItem` / `CustomBatteriesService` / `ICustomBatteriesService` / `IPluginPack` / `IModPluginPack` / `CustomPack` 等）全部保留；上游的公共辅助类（`Common.Updater`、`Common.Animation.*`、`Common.JsonUtil`、`Common.ConfigUtil`、`Common.MathUtil`、`Common.NumberFormatter`、`Common.Logging`）也按类型清单原样保留（当前业务代码未调用）。

## 目录

```
CustomBatteries2/
├── README.md
├── extra_packs/                19 个附加文本包（原样，入库，约 8.7MB）
├── src/CustomBatteries/        源码 + csproj + language/（无大型资源）
└── work/
    ├── original/               原始成品解压（不入库）
    ├── decompiled/             上游反编译（不入库）
    ├── package.py              打包脚本（DLL + Packs[原 2 包 + extra_packs 19 包] + language + LICENSE）
    └── out/                    打包中间产物（不入库）
```

- 打包产物：`release/自定义电池_Nautilus_v1.0.3.zip`（zip 内 `CustomBatteries/Packs/` 共 21 个包目录，每个包含 `CustomBatteriesPlugin.txt` 与图标 PNG）。

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build CustomBatteries2/src/CustomBatteries/CustomBatteries.csproj -c Release
```

打包：

```bash
python CustomBatteries2/work/package.py
```
