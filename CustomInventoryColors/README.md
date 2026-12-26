# Custom Inventory Colors（物品栏颜色自定义）

给**物品栏 / 快捷栏里物品的图标背景**按类别换色或换成自定义图标：16 个物品类别（普通物品、海虾号手臂、水生/陆生植物与种子、生物、先驱者物品、工具、装备、载具、升级模块、建造物、机器、食物、饮品）各自可在 Mods 选项里选择 11 种内置纯色或 `Assets/Custom/` 下的任意自定义 PNG。

> 本地版 2.0.1：Mods 选项默认值与用户 2026-12-26 设置一致；汉化 Assets/Custom 选项值。
> 来源：反编译自 Nexus 成品 DLL **v2.0.0**（`CustomInventoryColors.dll`），按真实游戏程序集重新编译。作者 **CustomInventoryColors**（插件 GUID `CustomInventoryColors`）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，最低 `1.0.0.57`）。仅适用于初代《深海迷航》。

## 安装

解压到 `BepInEx/plugins/`，目录名 `CustomInventoryColors`（与上游一致，不要改 DLL 名或目录名）：

```
BepInEx/plugins/CustomInventoryColors/
├── CustomInventoryColors.dll
├── Assets/                       # 运行时按 DLL 同级的 Assets/ 读取，必须保留相对结构
│   ├── Grayscale.png             # 明度参考图（2×33）
│   ├── SaturationSource.png      # 饱和度来源图（2×33）
│   ├── Default/                  # 原版各背景图标（Default 选项使用）
│   │   ├── Normal.png  Blueprint.png  PlantWater.png  PlantAir.png  ExosuitArm.png
│   │   └── README.txt
│   └── Custom/                   # 自定义颜色图标（放自己的 PNG 就会出现在选项里）
│       ├── BloodOrange.png  Blueprint.png  DeepBlue.png  ExoArm.png  PlantAir.png
│       ├── PlantWater.png  PrecursorTech.png  Rainbow.png  Seafoam.png
│       ├── TheRedPlague.png  Transparent.png
│       └── README.txt
├── language/                     # Mods 选项页与颜色名称的简中/英文
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

无 `Configurations/*.json`、无额外运行库。选项的保存文件由 Nautilus `ConfigFile` 放在
`BepInEx/config/CustomInventoryColors/config.json`。

## 玩法与参数

- 打开 **选项 → Mods → 物品栏颜色自定义**，为 16 个类别分别选择颜色/图标。
  修改只影响**之后新拾取/新创建图标**的物品（Nautilus 原版提示 "Only applies to newly picked up items while in-game."），
  背包里已经画好的图标要重新拾取（或重开存档/重进游戏）才刷新。
- 每个下拉选项的候选内容（索引依次为 0..N）：
  - `0` = `Default (...)`：保持原版背景，按类别显示原版配色（普通蓝、蓝图/海虾号手臂紫、水生紫罗兰、陆生绿）。
  - `1..10` = 内置纯色：`Red`、`Orange`、`Yellow`、`Green`、`Dark Green`、`Cyan`、`Purple`、`Pink`、`White`、`Gray`。
    选择纯色时用 `Assets/Grayscale.png`（明度）与 `Assets/SaturationSource.png`（饱和度来源）逐像素重着色生成背景精灵。
  - `11+` = `Assets/Custom/` 里的每个 `.png` 文件，名字显示为 `<文件名>.png (Custom)`（含扩展名）。
    选项文字颜色取自该图片**从上往下第 3 个像素**（`GetPixel(0, height - 3)`）的 RGB，用于在菜单里预览该自定义颜色。
- `Assets/Custom/` 图片规格（上游 `README.txt`）：
  - 仅支持 `.png`（扩展名大小写敏感，必须小写 `.png`）。
  - 建议 `2×N` 竖条：图片**顶部是圆环外缘，底部是圆心**；最顶行像素应为全透明，其下一行可作描边；
    菜单文字颜色取顶部往下第 3 个像素。
  - 想加新颜色直接把 PNG 放进 `Assets/Custom/` 重启游戏即可，无需改配置；内置的 11 张可自行删除。
  - 单张图片尺寸应 ≥ 4 像素高，否则取色回退到 `(0, 0)` 像素。
- `Assets/Default/` 是原版背景图（`Default` 选项），上游不建议改动；想改颜色建议复制到 `Assets/Custom/` 里改。
  注意 `Default/` 缺图或图片损坏会让插件启动（首次构建背景数据）失败，这是上游既有行为。

### 选项列表（Mods 页：物品栏颜色自定义）

16 个可选下拉框，全部由 Nautilus `ModChoiceOption<string>` 生成，菜单名 `Inventory Color Customization`，
每个下拉框带同一句提示。选项 ID 即保存到配置里的键（`BackgroundColorChoices` 字典的 key），默认值已按 2026-12-26 用户当前设置调整（见下表所列 4/3/5/…/17，不是全部 0）。

| 选项 ID（配置键） | 界面标签（英 / 中） | 作用的物品类别 |
|---|---|---|
| `NormalColor` | `Normal Item Color` / 普通物品颜色 | 未被其它规则归类的普通物品（原版 `CraftData.BackgroundType.Normal`） |
| `ExosuitArmColor` | `Exosuit Arms Color` / 海虾号手臂颜色 | 海虾号（Exosuit）手臂模块（`BackgroundType.ExosuitArm`） |
| `PlantWaterColor` | `Water Flora Color` / 水生植物颜色 | 水生植物（`PlantWater`） |
| `PlantWaterSeedColor` | `Water Seeds Color` / 水生种子颜色 | 水生种子（`PlantWaterSeed`） |
| `PlantAirColor` | `Air Flora Color` / 陆生植物颜色 | 陆生植物（`PlantAir`） |
| `PlantAirSeedColor` | `Air Seeds Color` / 陆生种子颜色 | 陆生种子（`PlantAirSeed`） |
| `CreaturesColor` | `Creatures Color` / 生物颜色 | 所有在 `CreatureData.behaviourTypeList` 里的生物（排除海蛾号 2000、海虾号 2001、独眼巨人号 2003、火箭基地 5900） |
| `PrecursorColor` | `Precursor Items Color` / 先驱者物品颜色 | 名称以 `precursorkey_`、`precursorion` 开头的科技（先驱者钥匙/离子晶体等） |
| `ToolsColor` | `Tools Color` / 工具颜色 | `TechCategory.Tools` 分类物品，以及工作台分类里 `EquipmentType.Hand` 的物品 |
| `EquipmentColor` | `Equipment Color` / 装备颜色 | `TechCategory.Equipment` 分类物品，以及 `EquipmentType` 为头/身/手套/脚/气瓶/芯片/诱饵槽的物品 |
| `VehiclesColor` | `Vehicle Color` / 载具颜色 | 出现在载具建造机（`CraftTree.Type.Constructor`）蓝图树里的科技 |
| `Upgrade ModulesColor` | `Upgrade Color` / 升级模块颜色 | `TechCategory.MapRoomUpgrades` 分类、工作台里 `EquipmentType` 为独眼/载具/海蛾/海虾模块的物品、名称以 `torpedo` 结尾的鱼雷 |
| `BuildableColor` | `Constructable Color` / 建造物颜色 | 科技组 `BasePieces`、`ExteriorModules`、`InteriorPieces`、`InteriorModules`、`Miscellaneous` 的全部物品 |
| `MachinesColor` | `Machine Color` / 机器颜色 | `TechCategory.Machines` 分类物品 |
| `FoodColor` | `Food Color` / 食物颜色 | `TechCategory.CookedFood`、`CuredFood` 分类，以及名称以 `cooked` / `cured` 开头的科技 |
| `DrinksColor` | `Drink Color` / 饮品颜色 | `TechCategory.Water` 分类物品（过滤水、消毒水等） |

> 说明：`BackgroundType.StringValue + "Color"` 直接拼 ID，所以含空格的类别键也带空格（`Upgrade ModulesColor`），
> 配置里的 key 就是 `"Upgrade ModulesColor"`；`Options` 里对应标签为 `Upgrade Color`。
> `BlueprintColor` 背景数据存在于 `BackgroundDataManager`（`Default/Blueprint.png`），但上游未给它提供独立选项，
> 蓝图类物品按归类规则使用普通/装备等背景，这里保持原样。

保存的配置（`BepInEx/config/CustomInventoryColors/config.json`）形如：

```json
{
  "BackgroundColorChoices": {
    "NormalColor": 4,
    "ExosuitArmColor": 3,
    "PlantWaterColor": 5,
    "PlantWaterSeedColor": 6,
    "PlantAirColor": 7,
    "PlantAirSeedColor": 8,
    "CreaturesColor": 8,
    "PrecursorColor": 9,
    "ToolsColor": 10,
    "EquipmentColor": 11,
    "VehiclesColor": 12,
    "Upgrade ModulesColor": 13,
    "BuildableColor": 14,
    "MachinesColor": 15,
    "FoodColor": 16,
    "DrinksColor": 17
  }
}
```

值为 `ColorChoiceManager.ColorChoices` 的索引：0 Default、1 Red、2 Orange、3 Yellow、4 Green、5 Dark Green、6 Cyan、
7 Purple、8 Pink、9 White、10 Gray、11+ 为 `Assets/Custom/` 按 `Directory.GetFiles` 顺序的自定义 PNG。
人工改过配置导致索引越界时，启动时 `EnsureSettingsAreValid` 会把越界项重置为 0。

### 资源清单（`Assets/`，全部原样取自上游）

| 路径 | 尺寸（像素） | 用途 |
|---|---|---|
| `Grayscale.png` | 2×33 | 内置纯色的明度参考图 |
| `SaturationSource.png` | 2×33 | 内置纯色的饱和度来源图（必须与明度图同尺寸） |
| `Default/Normal.png` | 2×33 | 原版普通背景 |
| `Default/Blueprint.png` | 2×68 | 原版蓝图背景 |
| `Default/PlantWater.png` | 2×33 | 原版水生植物背景 |
| `Default/PlantAir.png` | 2×54 | 原版陆生植物背景 |
| `Default/ExosuitArm.png` | 2×68 | 原版海虾号手臂背景 |
| `Default/README.txt` | — | 上游说明（不建议修改 Default） |
| `Custom/BloodOrange.png` | 2×32 | 自定义颜色 |
| `Custom/Blueprint.png` | 2×68 | 自定义图标 |
| `Custom/DeepBlue.png` | 2×68 | 自定义颜色 |
| `Custom/ExoArm.png` | 2×68 | 自定义图标 |
| `Custom/PlantAir.png` | 2×54 | 自定义图标 |
| `Custom/PlantWater.png` | 2×33 | 自定义图标 |
| `Custom/PrecursorTech.png` | 2×68 | 自定义图标 |
| `Custom/Rainbow.png` | 2×33 | 自定义渐变 |
| `Custom/Seafoam.png` | 2×68 | 自定义颜色 |
| `Custom/TheRedPlague.png` | 2×68 | 自定义颜色 |
| `Custom/Transparent.png` | 2×68 | 透明背景 |
| `Custom/README.txt` | — | 自定义图片规格说明 |

## 本次修复 / 清理

1. **`GetIsVehicle` 在蓝图树未就绪时 NRE + 日志刷屏**
   - 现象/根因：上游 `GetIsVehicle(TechType)` 取 `CraftTree.GetTree(CraftTree.Type.Constructor)`，为 `null` 时只打一条
     `LogError("Constructor is null")`，随后仍无条件遍历私有字段 `CraftTree.constructor.nodes` → `NullReferenceException`；
     该函数在 `PopulateDictionary` 里按 `techMapping` 每个科技调用一次，且 `AutomaticallyCategorize` 对每个科技都会走到这里，
     一旦树为空就是"每个科技一次报错 + 异常"。而 `RefreshAllBackgroundTypes` 在 `WaitScreenHandler` 晚加载任务里再跑一遍。
   - 修复：`tree == null` 时直接 `return false`（不再依赖私有 `constructor` 字段，直接遍历 `tree.nodes`）；去掉该条 `LogError` 刷屏。
2. **publicized 私有成员访问改为真实程序集可用方式**
   - `SpriteManager.slice9GridSprites.Add(sprite)`（私有静态集合）→ 公开的 `SpriteManager.SetProceduralSlice9Grid(sprite)`。
   - `CraftTree.constructor.nodes`（私有静态字段）→ 公开的 `CraftTree.GetTree(CraftTree.Type.Constructor)` 返回值。
   - `TechData.entries`（私有静态字典）→ 公开的 `TechData.TryGetValue(techType, out value)`。
   - `JsonValue.propertyType`（私有字段）→ `AccessTools.FieldRefAccess<JsonValue, JsonValue.Type>("propertyType")` 缓存委托（每次查背景时零反射）。
   - `CreatureData.behaviourTypeList`、`CraftData.groups`、`CraftData.techMapping`（私有静态字段）→ `AccessTools.Field` 缓存 `FieldInfo`，
     只在 `PopulateDictionary`（启动后一次 + 晚加载一次）读取；字段缺失时按空表跳过而不是抛异常。
   - `JsonValue.Keys` 为 `null`（非 Object 节点）时防护，不再 `foreach` 空引用。
3. **补丁失败不拖垮游戏**
   - `Harmony.CreateAndPatchAll` 上游无保护 → 包 `try/catch`，失败只记 Error，原版背景照常显示。
   - `SpriteManager.GetBackground` 前缀内部包 `try/catch`，任何异常 `return true` 让原版接手；失败只打一次 Warning（不刷屏）；
     并对配置索引做 `< 0 || >= ColorChoices.Count` 的越界判断。
   - 反射读取 `technMapping` 等私有字段为 `null`（数据尚未初始化）时安全跳过。
4. **`Assets/Custom` 目录缺失防护**
   - 上游 `CustomColorChoiceManager.LoadCustomFiles()` 无条件 `Directory.GetFiles`，玩家若删了 `Assets/Custom/` 会在 `Awake` 抛
     `DirectoryNotFoundException`，插件完全不加载。现在目录不存在时视为没有自定义颜色，其余功能正常。
5. **反编译归一化 / 编译错误**
   - `BackgroundType.EnumValue` 与 `DefaultColorChoice._backgroundSprites` 实际类型是嵌套枚举 `CraftData.BackgroundType`
     （ILSpy 误渲染为同名 `BackgroundType` 结构体）；`Options` 的 `(BackgroundType)0` 等改为 `CraftData.BackgroundType.Normal` 等枚举名。
   - 还原 `(KeyValuePair<TechType, BehaviourType>)` 遍历、`JsonValue` 键检查、`[BepInDependency]` 参数（`com.snmodding.nautilus`，`1.0.0.57`）。
   - 上游 file-local 类 `<SpriteManagerPatches>FB557B...__SpriteManagerPatches` 改为普通 `CustomInventoryColors.Patches.SpriteManagerPatches`。
   - 保留上游 IL 里的**无符号范围判断**语义（`(uint)(equipmentType - 8) <= 1` 等）：反编译文本里的有符号写法会把
     `EquipmentType.None`（0）也当成"装备/升级模块"，这里按 IL 原样还原为无符号比较，避免把无装备类型的科技误分类。
6. **性能小清理（非热路径）**
   - `PaintGrayscaleTexture`：去掉先把整张 `Color[]` 清空 `SetPixels`、再逐像素 `SetPixel` 覆盖全部像素的冗余初始化，
     直接逐像素写入后 `Apply()`；`LoadTextureFromFile` 的占位纹理格式由 `(TextureFormat)25`（BC7）改为等价的 `RGBA32`
     （`ImageConversion.LoadImage` 会按 PNG 实际格式重建纹理，结果一致）。
   - `HasCustomBackgroundSet` 从"每次遍历 `Keys`"改为 `ICollection<int>.Contains`（O(1)）再取值。
7. **日志收敛**
   - 上游没有版本检测逻辑（无需删除）；只有一条 `Plugin CustomInventoryColors is loaded!` 与 `GetIsVehicle` 的 `Constructor is null`。
     现在保留/收敛为：启动成功一行 `Custom Inventory Colors loaded`；首次加载语言文件一行 Info；补丁整体失败或单次着色失败各一条 Warning。
8. **新增简体中文汉化（上游全英文）**
   - 新增 `language/Chinese (Simplified).json`（33 条）与 `language/English.json`（同 key，英文原文；**不注册进 Nautilus 的 English 行**）。
   - `Localization` 懒加载当前语言文件（`Language.main` 未就绪时不缓存失败，切换语言自动重载），支持翻译被
     `<color=#...>...</color>` 富文本包裹的颜色名（含 Default 颜色名的嵌套标签）；查不到就原样返回。
   - `Patches/OptionsLocalization.cs`：`uGUI_TabbedControlsPanel.AddHeading` 前缀翻译菜单标题；
     `AddChoiceOption(int, string, string[], int, UnityAction<int>, string)` 前缀翻译标签并**原地**翻译显示用选项值数组
     （Nautilus 保存/回传仍用原始英文彩色名，`ChoiceNameToIndex` 匹配不受影响）；
     `uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key` 翻译 tooltip（只替换语言文件里存在的字符串，不影响其他模组）。
   - C# 源码无中文字符串；`English.json` 永远只当作键表。

## 与上游 2.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 插件元数据 | GUID `CustomInventoryColors`、名称 `Custom Inventory Colors`、版本 `2.0.0`、`BepInDependency("com.snmodding.nautilus", "1.0.0.57")` | 完全一致（`PluginInfo` + `BepInPlugin`）；AssemblyFileVersion `2.0.0.0` |
| 运行时资源 | `Assets/Default`、`Assets/Custom`、`Grayscale.png`、`SaturationSource.png` | 原样携带，并复制进 `src/CustomInventoryColors/assets/` 供构建输出 |
| 游戏程序集访问 | 以 publicized 程序集直接访问私有成员 | 真实程序集 + `AccessTools.Field` / `FieldRefAccess` / 公开 API |
| `GetIsVehicle` 空树 | 打一条 Error 后 NRE | 直接返回 false，无该日志 |
| 补丁异常 | `CreateAndPatchAll` 无保护；前缀无保护 | 均 try/catch；前缀异常回退原版背景 |
| `Custom` 目录 | 缺失时 `LoadCustomFiles` 抛出、插件加载失败 | 视为空列表 |
| 选项页文本 | 全英文（标题、16 个标签、tooltip、颜色名） | 简中 / 英文语言包 + Harmony 选项汉化；颜色名在菜单里显示中文，配置值/索引不变 |
| 反编译归一化 | — | 还原嵌套枚举类型、无符号范围判断、`BepInDependency` 参数；清理 ILSpy 影子代码 |
| 纹理占位格式 | `new Texture2D(2, 2, (TextureFormat)25, ...)`（BC7 占位，随后 `LoadImage` 覆盖） | `TextureFormat.RGBA32` 占位，行为一致 |
| 着色循环 | 先 `new Color[]` + 清空 + `SetPixels`，再逐像素 `SetPixel` 覆盖全部 | 直接逐像素 `SetPixel` + `Apply`，结果一致 |
| 日志 | 加载一行 Info + 可能的 Error 刷屏 | 加载一行 Info；语言加载一行 Info；异常一条 Warning |

**没动的**（与上游一致）：

- 16 个类别的归类规则与优先级：`behaviourTypeList` → 生物（排除 2000/2001/2003/5900）；`CraftData.groups` 各分类映射
  （Equipment/Tools/Machines/Water/CookedFood/CuredFood/MapRoomUpgrades/Workbench 特判/Buildable 五个 TechGroup）；
  `techMapping` 自动归类（`cooked`/`cured` → Food、`precursorkey_`/`precursorion` → Precursor、`torpedo` → Upgrade Modules、
  装备槽类型 → Equipment、Workbench 里 Hand → Tools / 模块 → Upgrade Modules、载具蓝图树 → Vehicles）；后写入者覆盖先写入者的顺序保持一致。
- 颜色数值：11 个内置纯色 `Color` 常量、`PaintGrayPixel` 的 HSV 混色公式 `HSV(hue, sourceSaturation * saturation, lightness * value)`、
  自定义颜色 `GetRepresentationalColor` 取 `(0, height - 3)` 像素并 alpha 置 1、`Default` 选项沿用 `Default/` 原版图。
- `Default (blue/purple/violet/green)` 的名称映射与 `DefaultColorChoice` 对字符串类别返回"默认蓝"彩色名的行为（含嵌套 `<color>` 标签）。
- 选项的 16 个 ID、英文标签原文、tooltip 原文、默认值 0、候选顺序（Default + 10 色 + Custom 目录文件）、保存配置字段名
  `BackgroundColorChoices` 与 `BepInEx/config/CustomInventoryColors/config.json` 路径、越界索引重置为 0。
- `ColorChoiceManager.RefreshAll`、`BackgroundDataManager.RefreshAll` 这两个上游未调用的辅助方法（死代码，保留不动）。
- 插件加载流程：`Awake` 加载自定义文件 → 初始化颜色列表 → 构建并注册 Mods 选项 → 打补丁 → 注册晚加载任务刷新背景归类。
- 无版本检测、无网络请求、无额外运行库、无 bundle。

## 目录

```
CustomInventoryColors/
├── README.md
├── src/CustomInventoryColors/    源码 + csproj + assets/ + language/（可独立编译）
└── work/
    ├── original/                 上游原始 zip 解压（不入库）
    ├── decompiled/               ilspycmd 反编译产物（不入库）
    ├── gamecls/                  游戏类型 IL/源码参考（不入库）
    └── package.py                打包 DLL + Assets + language + LICENSE → release/
```

## 构建与类型对比

- 构建：`DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build src/CustomInventoryColors/CustomInventoryColors.csproj -c Release` → **0 错误 0 警告**。
- `ilspycmd -l c` 新旧类型对比：业务类型
  `BackgroundData`、`BackgroundDataManager`、`BackgroundIconGenerator`、`BackgroundTypeAssociations`、`ColorChoiceManager`、
  `CustomBackground`、`CustomColorChoiceManager`、`Options`、`Plugin`、`SaveOptions`、`PluginInfo`、`ColorChoices.ColorChoice`、
  `ColorChoices.CustomColorChoice`、`ColorChoices.DefaultColorChoice` 一一对应；旧的 file-local 编译器命名补丁类
  `<SpriteManagerPatches>FB557B...__SpriteManagerPatches` 对应新的 `Patches.SpriteManagerPatches`；旧版多余的只有编译器 polyfill
  （`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Index/Range`、`<PrivateImplementationDetails>`）。
  新版独有的是本地化新增的 `Localization`、`Patches.AddHeading_Localize`、`Patches.AddChoiceOption_Localize`、`Patches.AssignTooltip_Localize`。
- 发布包：`release/物品栏颜色自定义_Nautilus_v2.0.0.zip`（24 个文件，26,772 字节），包含 DLL、完整 `Assets/`（含两个 README.txt）、
  `language/` 两份 JSON、`LICENSE.txt`。
