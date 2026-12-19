# UpgradesLIB（升级库 / 公共前置库）

《深海迷航》的**升级模块公共前置库**：提供「手持升级制造机」、可挂载到任意工具/装备上的自定义升级面板容器，以及给其它模组复用的升级模块 / 装备槽注册工具。自身只添加一台手持制造机（蓝图 + 配方 + 手持工具），其余内容由依赖它的模组（如 `AirBladderUpgrades`）通过公共 API 注册。

- 英文名：**UpgradesLIB**（程序集 `UpgradesLIB.dll`，插件名 `UpgradesLIB`）
- 插件 GUID：`com.lawabidingmodder.upgradeslib`
- 作者：lawabidingmodder（据 GUID；Nexus mod 2430）
- 版本：**1.4.0.2**（上游包名 `pre-1.4.0-2`；DLL 内 `[BepInPlugin]` 版本字符串为 `"1.4.0.2"`，本版保持一致）
- 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖 `DependencyFlags.HardDependency`，与上游特性字节一致）
- 适用：初代《深海迷航》（`Subnautica.exe`）
- 来源：反编译自 Nexus 2430 成品包 `ToolsUpgradesLIB/UpgradesLIB.dll`（BepInEx + Nautilus 版），按真实游戏程序集重新编译。

## 安装

```
BepInEx/plugins/UpgradesLIB/
├── UpgradesLIB.dll
├── Localization/
│   ├── English.json               # 上游原有 3 条 + 补全的英文键表
│   └── Chinese (Simplified).json  # 简体中文
└── LICENSE.txt
```

前置：BepInEx 5（x64）、Nautilus。上游包里的 `UpgradesLIB.pdb` 与 macOS `.DS_Store` **没有**带入成品包。

## 这个库做什么

### 1. 手持升级制造机（`HandHeldToolsFabricator`）

| 项目 | 数值 / 说明 |
|---|---|
| ClassID / TechType 名 | `HandHeldToolsFabricator`（显示名 `Hand Held Upgrades Fabricator` / 中文「手持升级制造机」） |
| 描述 | `The hand held fabricator for Upgrades that are specific to tools and equipment.` |
| 图标 | `SpriteManager.Get(TechType.Fabricator)`（复用原版制造机图标） |
| 配方（原版制造机 `Personal → Tools`） | 钛（`Titanium`）×2 + 电池（`Battery`）×1 + 铜（`Copper`）×1 + 宝石盘碎片（`JeweledDiskPiece`）×2，产出 ×1，制作时间 **3 秒** |
| 解锁 | 扫描/解锁 `TechType.Fabricator`（原版制造机，1 碎片）后解锁蓝图 |
| 装备槽位 | `EquipmentType.Hand`（1） |
| PDA 蓝图位置 | `TechGroup.EquipmentUpgrades`（显示 `Equipment Upgrade Modules`）→ `TechCategory.UpgradesLIB` |
| 自定义制造树 | 制造树名/枚举名 `HandHeldToolsFabricator`，两个一级标签：`Equipment`（装备）、`Tools`（工具）；配方路径从 `Tools/...` 起 |
| 电池 | `EnergyMixin` 默认 `Battery`，兼容 `Battery`、`PrecursorIonBattery`；电池槽名 `BatterySlot`；`HandHeldBatterySource`（只继承 `BatterySource`，不自动连接继电器） |
| 手持操作 | **右键**（`OnRightHandDown`）打开制造界面（`HandHeldFabricator` 的 `CraftTree.Type`）；制造中按 **G**（`Plugin.TryPickUpButton`，可改键）尝试拾取成品 |
| 提示文本 | `OpenFabText` + `OptionUpgradesLIBTryPickUp`（由语言文件翻译） |
| 缩放 / 物理 | 模型缩放 `Vector3.one / 2`（`Handheldprefab.PostScaleValue`），`WorldForces` 质量 5、水下重力 1、阻力 1；`FPModel` 第一人称/道具模型来自 `submarine_fabricator_01` |

### 2. 自定义升级面板容器（给依赖模组用）

依赖模组调用 `Utilities.CreateUpgradesContainer(...)`：

1. 注册一个新的 `EquipmentType`（名字 = `equipmentTypeName`）并记到 `Types[owner]`（供 `ClaimEquipmentTypes(owner)` 取回）；
2. 异步取 `tech` 的 prefab，在根节点挂一个名为 `storageName` 的子物体（`ChildObjectIdentifier.ClassId = storageClassID`），并在 prefab **根节点**添加 `ModdedUpgradeConsoleInput`（或泛型 `T`）组件；
3. 生成 `totalSlots` 个槽位名：`<EquipmentType 枚举名>1`、`<...>2`…，写入 `Equipment.slotMapping`；
4. 把槽位、标签、子物体名登记进 `DataTypes`；依赖模组的 `ModdedUpgradeConsoleInput.InitializeEquipment()` 会在物品实例 `Start` 时创建 `Equipment`、添加槽位并调用 `Recover` 把子物体里已有的升级物品重新放入槽位；
5. `uGUI_EquipmentPatches`（`uGUI_Equipment.Awake` 前缀）会为 `DataTypes.Slots` 里每个容器克隆装备界面槽位（克隆模板 `SeamothModule1..4`，图标节点 `Seamoth`，染色为 `Color(0, g/1.4, b, 0.25)`，缩放 ×2）；
6. `ModdedUpgradeConsoleInput.OpenPDA()` 将面板的 `Equipment` 设为当前使用中的储物（`Inventory.main.SetUsedStorage`）并打开 PDA 物品栏页。

### 3. 升级模块构建器（`UpgradesLIB.Items.Upgrades.UpgradeModule`）

给依赖模组快速定义可安装的升级模块：克隆 `TechType.VehiclePowerUpgradeModule` 的 prefab，挂 `MultiplierIdentifier` 并把倍率列表写进其 `Multipliers`；配方默认落在 `Tools/<tabs...>`（手持制造机），制作时间 5 秒，默认配方为钛 ×2，默认 `cat = TechCategory.Misc(24)`、`group = TechGroup.Personal(2)`。

### 4. 其它补丁 / 兼容

- `GhostCrafterPatches`：`GhostCrafter.OnHandHover` / `OnHandClick` 前缀——若物体带 `HandHeldFabricator`，把悬停/点击转交给 `pickupable`，否则原版接手。
- `ClosestFabricatorsPatches`：仅在安装 **EasyCraft**（`sn.easycraft.mod`）时生效，给 `EasyCraft.ClosestFabricators.Find` 加后置补丁，把玩家身上的 `GhostCrafter`（手持制造机）并入最近制造机列表。
- `uGUI_EquipmentPatches`：见上。
- 自定义输入按钮 `UpgradesLIBTryPickUp`：键盘默认 **G**，手柄默认 **LB（LeftBumper）**，Mods 输入分类 `UpgradeLIB`（显示「升级库」），可在游戏「选项 → Mods → Mod 输入」改键。

## 公共 API（binary-compatible）

命名空间、类型、公开字段/方法签名与上游 DLL 完全一致（旧依赖模组无需重编译）。新增的只有 `internal` 辅助类 `UpgradesLIB.GameAccess` 和 `ClosestFabricatorsPatches.Postfix`。

### `UpgradesLIB.Plugin : BaseUnityPlugin`

| 成员 | 说明 |
|---|---|
| `[BepInPlugin("com.lawabidingmodder.upgradeslib", "UpgradesLIB", "1.4.0.2")]`、`[BepInDependency("com.snmodding.nautilus")]` | 与上游一致（硬依赖） |
| `public static TechGroup toolupgrademodules` | 枚举项 `"Equipment Upgrades"`（显示 `Equipment Upgrade Modules`）；依赖模组把它当作升级模块分类的父 TechGroup（`AirBladderUpgrades` 使用） |
| `public static TechGroup equipmentupgrademodules` | 枚举项 `"EquipmentUpgrades"`（显示 `Equipment Upgrade Modules`）；`upgradelib` 分类与手持制造机蓝图所在组 |
| `public static TechCategory upgradelib` | 枚举项 `"UpgradesLIB"`（显示 `UpgradesLIB`），注册在 `equipmentupgrademodules` 下 |
| `public static GameInput.Button TryPickUpButton` | 自定义输入按钮 `UpgradesLIBTryPickUp`，默认键盘 G / 手柄 LeftBumper，分类 `UpgradeLIB` |
| `public static ManualLogSource Logger { get; private set; }` | 插件日志源 |

### `ToolsUpgradesLIB.PluginInfo`

`PLUGIN_GUID = "com.lawabidingmodder.upgradeslib"`、`PLUGIN_NAME = "UpgradesLIB"`、`PLUGIN_VERSION = "1.4.0.2"`。

### `UpgradesLIB.Utilities`（静态类）

| 成员 | 说明 |
|---|---|
| `public static IEnumerator CreateUpgradesContainer(TechType tech, string equipmentTypeName, string storageName, string storageClassID, string label, int totalSlots, BaseUnityPlugin owner, Action<GameObject> method = null)` | 非泛型入口，内部转调 `CreateUpgradesContainer<ModdedUpgradeConsoleInput>` |
| `public static IEnumerator CreateUpgradesContainer<T>(TechType tech, string equipmentTypeName, string storageName, string storageClassID, string label, int totalSlots, BaseUnityPlugin owner, Action<GameObject> method = null) where T : ModdedUpgradeConsoleInput` | 协程：创建面板容器（见上） |
| `public static uGUI_EquipmentSlot CloneSlots(uGUI_Equipment equipment, DataTypes moddedUpgradeConsoleInput, string copyTarget = "SeamothModule", string imageTarget = "Seamoth", Vector3[] slotPositions = null, float scale = 1f)` | 克隆装备界面槽位 |
| `public static List<EquipmentType> ClaimEquipmentTypes(BaseUnityPlugin owner)` | 取回该插件通过 `CreateUpgradesContainer` 注册的 `EquipmentType` 列表；未注册时记录错误并返回 `null` |
| `public static ModdedUpgradeConsoleInput GetPanel(GameObject instance, string storageName, string storageClassID = null)` | 查找物品实例上的升级面板（先根节点组件，再 `storageName` 子物体下，再按 `ChildObjectIdentifier.ClassId`） |
| `public static T GetPanel<T>(GameObject instance, string storageName, string storageClassID = null) where T : ModdedUpgradeConsoleInput` | 泛型版本 |
| `public static void Recover(this Equipment equipment, Transform root, IEnumerable<string> slots)` | 把 `root` 下的 `Pickupable` 物品重新放回 `equipment` 的空槽，放不下的销毁并记 Warning |

### `UpgradesLIB.ModdedUpgradeConsoleInput : MonoBehaviour`

| 成员 | 说明 |
|---|---|
| `public Equipment equipment` | 面板对应的 `Equipment`（可在外部读取/遍历物品） |
| `[SerializeField] private string[] slots`（`[FormerlySerializedAs("_slots")]`） | 面板槽位名 |
| `public void Start()` | `equipment == null` 时调用 `InitializeEquipment()` |
| `public virtual void InitializeEquipment()` | 从 `CraftData.GetTechType` 查 `DataTypes`，创建 `Equipment(gameObject, child.transform)`，设 `_label`、`AddSlots`、`Recover` |
| `public void OpenPDA()` | 设为当前使用储物并打开 PDA 物品栏（`PDATab.Inventory`） |

### `UpgradesLIB.DataTypes`

`public static readonly List<DataTypes> Slots`；`public static readonly Dictionary<TechType, string[]> Equipment`；`public static readonly Dictionary<TechType, string> Labels`；`public static readonly Dictionary<TechType, string> ChildObjects`；实例字段 `public string[] Strings`、`public TechType TechType`；构造 `DataTypes(string[] strings, TechType techType)`。

### `UpgradesLIB.MultiplierIdentifier : MonoBehaviour`

`public readonly List<float> Multipliers`（升级模块实例上的倍率列表，由 `UpgradeModule` 克隆模板写入）。

### `UpgradesLIB.Items.Equipment.Handheldprefab`

| 成员 | 说明 |
|---|---|
| `public static CustomPrefab Handheldfab` | 手持制造机 `CustomPrefab` |
| `public static PrefabInfo HandheldfabInfo` | `PrefabInfo`（ClassID `HandHeldToolsFabricator`） |
| `public static FabricatorGadget HandheldfabGadget` | 制造机 gadget；`.CraftTreeType` 是手持制造树类型（依赖模组用它 `AddTabNode` 加标签页） |
| `public static Vector3 PostScaleValue` | 手持模型缩放（`Vector3.one / 2`，在 prefab 工厂里赋值） |
| `public static CraftTree.Type HandheldfabTreeType` | 手持制造树的 `CraftTree.Type`（通过 `out` 赋值）；依赖模组用它 `WithFabricatorType(...)` 和拼标签页语言 key |
| `public static void Register()` | 注册手持制造机（`Awake` 内部调用） |

### `UpgradesLIB.Items.Equipment.HandHeldFabricator : PlayerTool`

`public Fabricator fab`、`public PowerRelay relay`、`public HandHeldBatterySource battery`；`public override string animToolName`（`"seaglide"`）；`public override void Awake()`、`public void Start()`、`public override bool OnRightHandDown()`、`public void Update()`、`public override void OnDraw(Player p)`、`public override string GetCustomUseText()`。

### `UpgradesLIB.Items.Equipment.HandHeldRelay : PowerRelay` / `HandHeldBatterySource : BatterySource`

`HandHeldRelay.Start()` 执行上游的电源继电器初始化（`InvokeRepeating("UpdatePowerState", 0.5s)`、`CanMakeConnection`、`UpdateConnectionAsync`、`UpdatePowerState`、`WaitScreen.IsWaiting` 时置满电）；`HandHeldBatterySource.Start()` 为空（`protected override`）。

### `UpgradesLIB.Items.Upgrades.UpgradeModule`

| 成员 | 说明 |
|---|---|
| 4 个构造函数 | `(PrefabInfo info)`、`(PrefabInfo info, params IEnumerable<float> multipliers)`、`(PrefabInfo info, List<Ingredient> ingredients)`、`(PrefabInfo info, List<Ingredient> ingredients, params IEnumerable<float> multipliers)`；元数据保留 `[ParamCollection]`（与上游一致） |
| `public readonly List<float> Multipliers`、`public PrefabInfo Info { get; private set; }`、`public TechType TechType { get; private set; }`、`public string ClassID { get; private set; }` | 状态 |
| `public void Register(EquipmentType type, TechType toolTech, IEnumerable<string> tabs, TechCategory cat = TechCategory.Misc(24), TechGroup group = TechGroup.Personal(2), List<Ingredient> ingredients = null, params IEnumerable<float> multipliers)` | 注册模块：克隆 `VehiclePowerUpgradeModule`，写 `MultiplierIdentifier`，配方 `Tools/<tabs...>`、5 秒、默认钛 ×2，解锁 `toolTech` 1 碎片，装备槽 `type`，PDA `group/cat` |

### 补丁类

- `UpgradesLIB.GhostCrafterPatches`：`OnHandHover_Patches`、`OnHandClick_Patches`。
- `UpgradesLIB.uGUI_EquipmentPatches`：`Awake_Patches`。
- `UpgradesLIB.ClosestFabricatorsPatches`：`TargetMethod()`、`Prepare(MethodBase)`、`PostFix(GhostCrafter[] returnedValues)`（原有公共方法保留）、`Postfix(ref GhostCrafter[] __result)`（新增的正确 Harmony 后置补丁）。

## 与上游（pre-1.4.0-2 成品 DLL）的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **真实程序集编译** | 用 publicized `Assembly-CSharp` 直接访问私有/受保护成员：`Equipment._label`、`GhostCrafter.powerRelay`、`GhostCrafter.opened` setter、`BatterySource.connectedRelay`、`Crafter.state`、`PowerRelay.lastCanConnect/isPowered/lastPowered/powerStatus/UpdateConnectionAsync`、`PlayerTool.savedIkAimLeftArm/savedIkAimRightArm` | 新增 `internal GameAccess`，用缓存好的 `AccessTools.FieldRefAccess` / `PropertySetter` / `MethodInfo` 访问（`HandHeldBatterySource.Start` 按基类真实访问级别改为 `protected override`，二进制虚调用不变） |
| **枚举初始化顺序 bug** | `Awake` 先 `InitializePrefabs()`（`Handheldprefab.Register()` → `SetPdaGroupCategory` 时 `equipmentupgrademodules/upgradelib` 还是默认枚举值 0 → 手持制造机蓝图落到原版 `Resources/BasicMaterials`），之后 `upgradelib.RegisterToTechGroup(equipmentupgrademodules)` 时 `equipmentupgrademodules` 仍是默认 0 → 分类 `UpgradesLIB` 注册到原版 `Resources` 组；新组 `EquipmentUpgrades` 是空组 | 先初始化枚举（`toolupgrademodules`、`equipmentupgrademodules`、`upgradelib` 并注册到 `equipmentupgrademodules`），再 `Handheldprefab.Register()`。手持制造机蓝图落在 `EquipmentUpgrades → UpgradesLIB`，原版 `Resources` 组不再被污染；`toolupgrademodules`（`AirBladderUpgrades` 使用的组）名字/值/行为不变 |
| **EasyCraft 补丁失效 bug** | `ClosestFabricatorsPatches.PostFix` 方法名大小写错误（`PostFix` 且无 `[HarmonyPostfix]` 特性），Harmony 只认 `Postfix` 或特性，该补丁从未生效 | 保留原 `PostFix` 公共方法签名，新增 `[HarmonyPostfix] Postfix(ref GhostCrafter[] __result)` 调用它；并补 `Player.main` / `returnedValues` 判空。未装 EasyCraft 时 `Prepare` 仍返回 false，不加载补丁 |
| **Harmony 补丁保护** | `Harmony.CreateAndPatchAll` 无异常保护 | 包进 `try/catch`，失败只记 `LogError`，不拖垮插件 |
| **空引用 / 健壮性** | `GetPanel` 对 `transform.Find(storageName)` 返回的 null 做 `foreach`（面板未建立或实例缺少子物体时抛 NRE）；`CloneSlot`/`CloneSlots` 直接解引用 `Find(...)` 结果；`CreateUpgradesContainer` 在 prefab 获取失败时 NRE；`ModdedUpgradeConsoleInput.InitializeEquipment` 直接索引 `DataTypes` 字典（缺项时 KeyNotFoundException）；EasyCraft postfix 未判空 `returnedValues` | `GetPanel` 找不到容器时安全跳过并继续按 `ChildObjectIdentifier` 查找；克隆槽位找不到模板/图标时跳过；异步 prefab 为空时 `yield break` 记 Warning；`InitializeEquipment` 用 `TryGetValue` 与子物体判空，缺项静默返回；`CreateUpgradesContainer` 用 `EnumHandler.TryGetValue` 取回设备类型；EasyCraft postfix 判空 |
| **刷屏 / 调试日志** | `Awake` 3 条 Info + `Handheldprefab.Register` 1 条 + `Utilities` 每次建面板 5 条 Info + `CloneSlots` 每条 1 条 Info 和 1 条颜色 Debug + `UpgradeModule.Register` 每个物品 1 条 Info；`ClaimEquipmentTypes` 失败 Error 保留 | 删除全部流程性 Info/Debug 刷屏，只保留 1 条 `LogInfo("UpgradesLIB loaded")`；保留 `ClaimEquipmentTypes` 缺失时的单条 `LogError` 和 `Recover` 销毁物品时的 Warning（仅异常路径触发） |
| **版本检测 / 反盗版** | 经反编译与 IL 检查，上游 DLL **不含**版本检测、联网检查或内嵌反盗版逻辑（只有 BepInEx/Nautilus 依赖特性） | 无可移除项；未新增 |
| **输入按钮初始化** | `CreateInput("", "", Language.main.GetCurrentLanguage(), ...)`：静态字段初始化早于 `Awake` 里的语言包注册，Nautilus 启动时会报“未指定显示名且找不到语言 key”Warning | `CreateInput("Pick up item", "Button for trying to pick up an item in the fabricator while crafting it", "English", ...)`，静态初始化不再读取 `Language.main`，也不打该 Warning；中文仍由 `Localization/Chinese (Simplified).json` 覆盖 |
| **本地化** | 仅 `Localization/English.json`（3 条：`OptionUpgradesLIBTryPickUp`、`OptionDesc_UpgradesLIBTryPickUp`、`OpenFabText`），其余显示名只有英文/靠 Nautilus 硬编码英文 | 保留 `Localization/English.json` 并补全键表（11 条），新增 `Localization/Chinese (Simplified).json`（11 条）：输入按钮名与说明、`OpenFabText`、两个 TechGroup（`GroupEquipment Upgrades` / `GroupEquipmentUpgrades`）、分类（`TechCategoryUpgradesLIB`）、手持制造机名称/描述（`HandHeldToolsFabricator` / `Tooltip_HandHeldToolsFabricator`）、两个标签页（`HandHeldToolsFabricatorMenu_Equipment` / `_Tools`）、输入分类 `UpgradeLIB`。仍由上游的 `LanguageHandler.RegisterLocalizationFolder("Localization")` 加载 |
| **空 `ModdedUpgradeConsoleInput` 数据** | 重复 `equipmentTypeName` 时只弹 `ErrorMessage`，随后仍用默认 `EquipmentType.None` 建槽位 | 仍弹 `ErrorMessage`（与上游一致），但随后复用已存在的 `EquipmentType`（`EnumHandler.TryGetValue`） |

**没动的**：

- 手持制造机的 TechType/ClassID、显示名、图标（`TechType.Fabricator`）、配方（钛×2 + 电池 + 铜 + 宝石盘碎片×2）、制作时间 3 秒、解锁条件（`Fabricator` 1 碎片）、装备槽 `EquipmentType.Hand`、电源/电池配置、模型缩放与物理参数、`FPModel` 模型来源全部保持上游值。
- `UpgradeModule` 的默认值（`cat = TechCategory.Misc(24)`、`group = TechGroup.Personal(2)`、默认配方钛×2、制作时间 5 秒、克隆模板 `VehiclePowerUpgradeModule`）与全部构造函数保持上游值。
- 槽位命名规则 `<EquipmentType.ToString()><1..N>`、`DataTypes` 四个静态容器、`Equipment.slotMapping` 写入、`CloneSlots` 克隆模板 `SeamothModule`/图标节点 `Seamoth`/颜色公式/×2 缩放均未改。
- 补丁目标 `GhostCrafter.OnHandHover` / `OnHandClick`、`uGUI_Equipment.Awake`、`EasyCraft.ClosestFabricators.Find` 与 Harmony ID `UpgradesLIB` 未改。
- 没有配置项（上游没有 BepInEx cfg / Nautilus `ConfigFile` / Mods 选项页），本版也未新增；没有 `Configurations/*.json`。

## 与 `AirBladderUpgrades/work/refs/UpgradesLIBStub/UpgradesLIBStub.cs` 接口对照

把 `AirBladderUpgrades` 的源码（原样，仅把 csproj 的 UpgradesLIB 引用指向本版 `UpgradesLIB.dll`）在本系列 `work/tmp/compat/AirBladder/` 下编译：**0 错误 0 警告**。逐项对照：

| 桩成员 | 真实 DLL | 结论 |
|---|---|---|
| `UpgradesLIB.ModdedUpgradeConsoleInput : MonoBehaviour` + `public Equipment equipment` + `public void OpenPDA()` | 同签名（另有 `Start`/`virtual InitializeEquipment`/`slots`） | 兼容 |
| `UpgradesLIB.Utilities.GetPanel(GameObject go, string storageName, string storageClassID)` | `GetPanel(GameObject instance, string storageName, string storageClassID = null)`，仅参数名与可选性不同，二进制签名一致 | 兼容 |
| `Utilities.CreateUpgradesContainer(TechType techType, string upgradeID, string storageName, string storageClassID, string label, int slots, BaseUnityPlugin plugin, Action<GameObject> callback)` | `CreateUpgradesContainer(TechType tech, string equipmentTypeName, string storageName, string storageClassID, string label, int totalSlots, BaseUnityPlugin owner, Action<GameObject> method = null)`，参数类型顺序一致（参数名不同不影响二进制绑定）；另有泛型 `CreateUpgradesContainer<T>` | 兼容 |
| `Utilities.ClaimEquipmentTypes(BaseUnityPlugin plugin)` → `List<EquipmentType>` | 同签名 | 兼容 |
| `UpgradesLIB.Plugin` 静态类 + `public static TechGroup toolupgrademodules` | `public class Plugin : BaseUnityPlugin`（BepInEx 插件必须非静态），`public static TechGroup toolupgrademodules` 值相同；额外有 `equipmentupgrademodules`、`upgradelib`、`TryPickUpButton`、`Logger` | 兼容（`AirBladderUpgrades` 只读 `toolupgrademodules`） |
| `UpgradesLIB.Items.Equipment.Handheldprefab`（桩为 `static class`） + `public static FabricatorGadget HandheldfabGadget`、`public static CraftTree.Type HandheldfabTreeType` | `public class Handheldprefab`（非静态），同名同类型静态字段（另有 `Handheldfab`、`HandheldfabInfo`、`PostScaleValue`、`Register()`） | 兼容（`AirBladderUpgrades` 读取 `HandheldfabTreeType`、`HandheldfabGadget.CraftTreeType`；静态类与非静态类的静态成员在 IL 层引用方式一致） |

运行流程核对：`AirBladderUpgrades.Awake` 先 `StartCoroutine(Utilities.CreateUpgradesContainer(...))`，紧接着 `Utilities.ClaimEquipmentTypes(this)[0]`。Unity 的 `StartCoroutine` 会同步执行到第一个 `yield`，本版（与上游一致）在 `yield return task` 之前已完成 `Types[owner]` 注册，因此 `ClaimEquipmentTypes` 能取到类型；`Plugin.toolupgrademodules` 在本版 `Awake` 的枚举初始化阶段已赋值，`AirBladderUpgrades` 因硬依赖在其后加载，可正常注册分类。`ModdedUpgradeConsoleInput.equipment` 在面板 `Start`/`InitializeEquipment` 后可用，`GetPanel` 返回 `null` 时 `AirBladderUpgrades` 自身已做判空。

## 已知限制 / 存疑

- 本版**未部署到游戏、未实机运行**（按要求不写入游戏目录）。编译、类型对比、API 兼容编译已通过；实机行为（尤其是手持制造机的模型/动画、`uGUI_Equipment` 槽位克隆、PDA 分类显示）需实机验证。
- 修复枚举初始化顺序后，手持制造机蓝图在 PDA 中从上游（bug 状态）的 `Resources → BasicMaterials` 变为 `EquipmentUpgrades → UpgradesLIB`；依赖该蓝图出现位置的原版行为无影响，但若玩家有老存档已把该蓝图归到旧分类，读档后由 Nautilus 按 `CraftData.groups` 重新归类（蓝图是否已解锁不受影响）。
- `GameAccess` 依赖当前游戏版本（本机 `Subnautica_Data/Managed`）里这些私有成员的名称与类型：`Equipment._label`、`GhostCrafter.powerRelay/opened`、`BatterySource.connectedRelay`、`Crafter._state`、`PowerRelay.lastCanConnect/isPowered/lastPowered/powerStatus/UpdateConnectionAsync`、`PlayerTool.savedIkAimLeftArm/savedIkAimRightArm`。游戏更新改字段名时需同步修改 `GameAccess`。
- `HandHeldRelay.Start()` 沿用了上游手写初始化（不调用 `base.Start()`），故不会执行当前版 `PowerRelay.Start()` 的 `RegisterRelay` / `MonitorCurrentConnection` / `powerPreview` 初始化；这是为了保持成品 DLL 行为基线。
- `UpgradeModule.Register` 使用了 C# 13 `params IEnumerable<float>`（上游程序集元数据中的 `[ParamCollection]`），csproj 使用 `<LangVersion>preview</LangVersion>` 编译以保持一致；调用方二进制签名只是 `IEnumerable<float>`。
- 没有真实 `AirBladderUpgrades` 运行时联测（本机未安装 UpgradesLIB/AirBladderUpgrades）；接口桩对照结论仅覆盖编译期契约。

## 目录

- `src/UpgradesLIB/`：重建源码（`Plugin.cs`、`PluginInfo.cs`、`Utilities.cs`、`ModdedUpgradeConsoleInput.cs`、`DataTypes.cs`、`MultiplierIdentifier.cs`、`GameAccess.cs`、`Items/Equipment/`、`Items/Upgrades/`、补丁类、`Localization/`）
- `work/original/ToolsUpgradesLIB/`：上游原包解压（含 `UpgradesLIB.dll`、`UpgradesLIB.pdb`、`Localization/English.json`、`.DS_Store`，不入库）
- `work/decompiled/`：上游 DLL 反编译产物；`work/new_decompiled/`、`work/new.il`、`work/t1.txt`、`work/t2.txt`：新 DLL 对比材料
- `work/tmp/compat/AirBladder/`：用本版 DLL 重新编译 `AirBladderUpgrades` 源码的兼容性验证工程
- `work/package.py`：打包 `release/升级库_前置_Nautilus_v1.4.0.2.zip`（DLL + `Localization/` 两个 json + `LICENSE.txt`；不含 `.pdb`、`.DS_Store`）
- `README.md`：本文件
