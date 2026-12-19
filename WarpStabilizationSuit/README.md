# WarpStabilizationSuit（折跃稳定套装）

为《深海迷航》添加「折跃稳定套装（Warp Stabilization Suit）」与配套「折跃稳定手套（Warp Stabilization Gloves）」：同时装备在身体槽与手套槽后，裂空者（Warper）的折跃弹无法再把玩家传送位移；套装通过 SuitLib 使用强化潜水服的外观与属性（与原版强化潜水服同等的温度保护与减伤），并带有 Deathrun Remade 的耐压深度兼容。

> 来源：按 Nexus 成品包 `Warp Stabilization Suit 1.5.0 1326 1.5.0 2026-11-15T21-32Z YB78ZuBCR.zip` 内的 `WarpStabilizationSuit/WarpStabilizationSuit.dll` 反编译，并核对其上游源码仓库 `Indigocoder1/Indigocoder_SubnauticaMods` 的 `WarpStabilizationSuit`（提交 `778eb6a`「Update WarpStabilizationSuit for new Suit Lib」），按当前真实游戏程序集重新编译。
> 作者：Indigocoder。中文名：折跃稳定套装；英文名：Warp Stabilization Suit；程序集名：`WarpStabilizationSuit`；版本：**1.5.0**；插件 GUID：`Indigocoder.WarpStabilizationSuit`。
> 依赖：**BepInEx 5.4.x（x64）** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）+ **SuitLib**（`Indigocoder.SuitLib`，硬依赖，上游 2.1.0；本包**不**内置）；可选 **Deathrun Remade**（`com.github.tinyhoot.DeathrunRemade`，软依赖）。仅适用于初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `WarpStabilizationSuit`（zip 根目录即 `WarpStabilizationSuit/`）：

```
BepInEx/plugins/WarpStabilizationSuit/
├── WarpStabilizationSuit.dll
├── Assets/
│   ├── Textures/
│   │   ├── player_02_reinforced_suit_01_body_WARP.png        # 套装身体主贴图（2.39 MB）
│   │   ├── player_02_reinforced_suit_01_body_spec_WARP.png   # 套装身体高光贴图（0.61 MB）
│   │   ├── player_02_reinforced_suit_01_arms_WARP.png        # 手臂/手套主贴图（2.20 MB）
│   │   └── player_02_reinforced_suit_01_arms_spec_WARP.png   # 手臂/手套高光贴图（0.50 MB）
│   ├── warpStabilizationSuit.png                              # 套装物品/蓝图图标
│   ├── WarpStabilizationGloves.png                            # 手套物品/蓝图图标
│   ├── warpStabilizationEncyBanner.png                        # PDA 资料库横幅（1.06 MB）
│   └── warpStabilizationPopup.png                             # PDA 资料库弹窗小图
├── Recipes/
│   ├── EasySuitRecipe.json                                    # 默认（较易）配方
│   └── HardSuitRecipe.json                                    # 较难配方
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json                                           # 仅作键表，不注册进 Nautilus 的 English 行
└── LICENSE.txt
```

前置（都必须先装）：

1. **BepInEx 5.4.x**（x64）
2. **Nautilus**（`com.snmodding.nautilus`）
3. **SuitLib**（`Indigocoder.SuitLib`，上游 2.1.0；本模组依赖它的 `SuitLib.API.ModdedSuit` / `ModdedGloves` / `ModdedSuitsManager` 提供套装与手套的换装、模型切换、强化属性与温度保护）。发行包**不**内置 `SuitLib.dll`。

没有 `Configurations/*.json`；唯一的可调项由 BepInEx `ConfigFile` 保存于 **`BepInEx/config/Indigocoder.WarpStabilizationSuit.cfg`**。

## 玩法与参数

### 物品

| TechType / ClassID | 显示名（英 / 中） | 描述（英 / 中） | 装备槽 | 背包尺寸 | 克隆模板 | 图标 |
|---|---|---|---|---|---|---|
| `WarpStabilizationSuit` | `Warp Stabilization Suit` / 折跃稳定套装 | `Protects you from being displaced by teleportation technology` / 保护你不被传送技术强制位移。 | **身体**（`EquipmentType.Body`，3） | 2×2 | `TechType.ReinforcedDiveSuit`（522） | `Assets/warpStabilizationSuit.png` |
| `WarpStabilizationGloves` | `Warp Stabilization Gloves` / 折跃稳定手套 | `Protects you from being displaced by teleportation technology. Works with the Warp Stabilization Suit` / 保护你不被传送技术强制位移。与折跃稳定套装搭配使用。 | **手套**（`EquipmentType.Gloves`，4） | 2×2 | `TechType.ReinforcedGloves`（529） | `Assets/WarpStabilizationGloves.png` |

- **PDA 蓝图分类**（套装）：`TechGroup.Workbench`（5）→ `TechCategory.Workbench`（10），即高级工作台的蓝图分类（手套无独立蓝图分类/独立配方）。
- **制作位置**：**高级工作台（Modification Station，内部 `CraftTree.Type.Workbench`，3）根节点**（`WithFabricatorType(CraftTree.Type.Workbench)`，未指定子标签页）；制作时间 **6 秒**。
- **产出**：每次制作产出 **1 件折跃稳定套装 + 1 副折跃稳定手套**（配方 JSON 的 `LinkedItems = ["WarpStabilizationGloves"]`）。手套不能单独制作。

### 配方（产出 1 套 + 1 双手套）

**默认（较易）配方** `Recipes/EasySuitRecipe.json`：

| 材料 | TechType | 游戏内中文名 | 数量 |
|---|---|---|---|
| 强化潜水服 | `ReinforcedDiveSuit`（522） | 强化潜水服 | 1 |
| 强化手套 | `ReinforcedGloves`（529） | 强化手套 | 1 |
| 聚苯胺 | `Polyaniline`（56） | 聚苯胺 | 2 |
| 接线盒 | `WiringKit`（33） | 接线盒 | 1 |
| 气凝胶 | `Aerogel`（59） | 气凝胶 | 2 |
| 离子晶体 | `PrecursorIonCrystal`（66） | 离子晶体 | 1 |

**较难配方** `Recipes/HardSuitRecipe.json`（在 Mods 选项页开启 `Use harder recipe` 后使用）：

| 材料 | TechType | 游戏内中文名 | 数量 |
|---|---|---|---|
| 强化潜水服 | `ReinforcedDiveSuit`（522） | 强化潜水服 | 1 |
| 强化手套 | `ReinforcedGloves`（529） | 强化手套 | 1 |
| 人造纤维 | `AramidFibers`（57） | 人造纤维 | 4 |
| 锂 | `Lithium`（40） | 锂 | 4 |
| 高级接线盒 | `AdvancedWiringKit`（34） | 高级接线盒 | 2 |
| 离子晶体 | `PrecursorIonCrystal`（66） | 离子晶体 | 2 |

### 解锁条件

- **扫描裂空者（Warper，`TechType.Warper` = 2549）**：
  - `SetUnlock(TechType.Warper, 1).WithAnalysisTech(...)` 以及启动时 `KnownTechHandler.SetAnalysisTechEntry(TechType.Warper, { WarpStabilizationSuit, WarpStabilizationGloves })`：分析/解锁裂空者条目时同时解锁套装与手套蓝图。
  - `PDAScanner.Unlock` 后置补丁：当解锁的扫描条目 `key == TechType.Warper` 时，若尚未拥有则 `KnownTech.Add(WarperSuit, true)`，并解锁 PDA 百科条目 `WarpStabilizationSuit` 与 `Warper`；读档时 `PDAScanner.Deserialize` 会对已完成条目重放 `Unlock`，因此已扫描过裂空者的老存档也会触发。
- **击杀裂空者（`Warper.OnKill` 后置）**：解锁 `WarpStabilizationSuit` 套装蓝图并解锁百科 `WarpStabilizationSuit`（上游行为：只解锁套装，不含手套）。
- **PDA 资料库条目**：key `WarpStabilizationSuit`，路径 `Tech/Equipment`，标题 `Warp Stabilization Suit`，解锁音效 `PDAHandler.UnlockImportant`，横幅图 `Assets/warpStabilizationEncyBanner.png`，弹窗图 `Assets/warpStabilizationPopup.png`；在首次 `Player.Start` 注册一次（附带 `LanguageHandler.SetLanguageLine("Tech/Equipment", "Warp Stabilization Suit", "English")`）。
- **上游附带修正**：`Player.Awake` 后置把 `PDAScanner.GetEntryData(TechType.PrecursorPrisonIonGenerator)`（4242，离子方块制造机）的 `blueprint` 设为自身 4242（上游原样保留，仅加判空）。

### 效果

- **防折跃传送**：`WarpBall.Warp(GameObject target, Vector3 position)` 前缀——若 `target` 是玩家，且同一时刻 **身体槽 == `WarpStabilizationSuit` 且手套槽 == `WarpStabilizationGloves`**，则销毁该折跃弹（`UnityEngine.Object.Destroy(__instance)`）并跳过原版 `Warp`：不传送、不播放折跃滤镜、不弹出载具、不吃该次折跃伤害。只穿其中一件不生效。
- **强化属性 / 外观（SuitLib）**：启动时向 `SuitLib.API.ModdedSuitsManager` 注册：
  - `ModdedSuit`：`VanillaModel.Reinforced`（3）、`Modifications.Reinforced`（1）、`tempValue = 15`（与强化潜水服同温度保护/减伤）；身体贴图 `_MainTex = body_WARP.png`、`_SpecTex = body_spec_WARP.png`；手臂贴图 `_MainTex = arms_WARP.png`、`_SpecTex = arms_spec_WARP.png`。
  - `ModdedGloves`：`VanillaModel.Reinforced`（3）、`Modifications.Reinforced`（1）、`tempValue = 6`；贴图同手臂/手套两张。
  - 贴图以 `ImageUtils.LoadTextureFromFile(path, TextureFormat.BC7)` 加载。
- **Deathrun Remade 兼容（软依赖）**：检测到 `com.github.tinyhoot.DeathrunRemade` 时，启动后一帧反射调用 `DeathrunRemade.DeathrunAPI.AddSuitCrushDepth(TechType, IEnumerable<float>)`，为套装注册耐压深度 `{ 1700f, 1600f }`（米）；上游 1.5.0 未注册氮气修饰，本版同样未加。
- **无耐久 / 充能 / 按键**：效果只取决于是否同时装备两件；没有耐久、充能条或快捷键。

### Mods 选项 / 配置项

| 界面标签（英 / 中） | cfg 段 / 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| `Warp Stabilization Suit Options` / `折跃稳定套装选项` | `[Menu]` 标题 | — | — | Mods 页分类标题（`AddHeading` 前缀翻译） |
| `Use harder recipe` / `使用较难的配方` | `[Warp Stabilization Suit]` → `Use harder recipe` | `bool` | `false` | tooltip：`Use the harder recipe for the Warp Stabilization Suit.` / 「为折跃稳定套装使用较难的配方。」开启后套装使用较难配方（人造纤维×4、锂×4、高级接线盒×2、离子晶体×2），立即调用 `CraftDataHandler.SetRecipeData` 切换配方（无需重启）；cfg 键名/段名/默认值与上游一致 |

`BepInEx/config/Indigocoder.WarpStabilizationSuit.cfg` 示例：

```ini
[Warp Stabilization Suit]

## Use the harder recipe for the Warp Stabilization Suit.
# Setting type: Boolean
# Default value: false
Use harder recipe = false
```

- 中文选项标题/标签/tooltip 由 `language/Chinese (Simplified).json` + `OptionsLocalization`（`AddHeading` 高优先级前缀、`AddToggleOption` 前缀、`AssignTooltip` 后缀改 `MenuTooltip.key`）提供；物品名/描述/百科标题与正文由 `Localization` 以 `LanguageHandler.RegisterLocalization("Chinese (Simplified)", ...)` 注册，`English.json` 只作键表、**不**注册进 Nautilus 的 English 行。
- 即改即生效的只有配方切换；若关闭/开启选项后制作界面未刷新，重新打开高级工作台即可。

## 对外 API（保持兼容）

- 插件类：`WarpStabilizationSuit.Main_Plugin : BaseUnityPlugin`，GUID `Indigocoder.WarpStabilizationSuit`，版本 `1.5.0`；公开字段保持不变：`logger`、`AssetsFolderPath`、`RecipesFolderPath`、`easySuitRecipe`、`hardSuitRecipe`、`UseHardRecipe`、`TabsNeeded`（历史遗留未用字段仍保留）。
- 物品 TechType（**下游 Mod 依赖，保持不变**）：`WarpStabilizationSuit`、`WarpStabilizationGloves`（`TechTypeExtensions.FromString` 可按名取到；本仓库 `MoreModifiedItems` 的 WSS 兼容分支即按这两个 TechType 名以及 SuitLib 的 `ModdedSuitsManager` 数据结构工作）。
- SuitLib 注册：启动时调用 `ModdedSuitsManager.AddModdedSuit` / `AddModdedGloves`，参数与上游 1.5.0 一致（Reinforced 模型、Reinforced 修改、温度 15 / 6）。
- 套装/手套类：`WarpStabilizationSuit.Items.Suit_Craftable`（`public static Color WarpColor`、`public static TechType techType`）、`Gloves_Craftable`（`public static TechType techType`）——internal 类，名称与成员保留。
- 内置辅助库 `IndigocoderLib`：`ImageHelper.GetSpriteFromAssetsFolder(string imageName, string asetFolderPath = null)`、`PiracyDetector`（`PiracyFiles` / `TryFindPiracy()`，保留类型但启动时不再调用）、`Utilities`（`PatchIfExists` / `FindType` / `FindAssembly` / `GetNameWithCloneRemoved`）均保留公开签名。
- 业务类型命名空间/类名与原 DLL 一一对应：`Main_Plugin`、`DeathrunComponentAdder`、`EncySetup`、`PDAScanner_Patch`、`WarpBall_Patch`、`Warper_Patch`、`Suit_ModOptions`、`Player_Patches`（空标记类）、`Patches.Player_Patch`、`Items.*`。

## 本次修复 / 清理

### 1. 真实程序集适配（必须）

上游用 publicized 的 `Assembly-CSharp` 编译，并用 `nameof(...)` 引用当前游戏的私有成员：`Player.Start`（private，`EncySetup`）、`PDAScanner.Unlock`（private static，`PDAScanner_Patch`）、`WarpBall.Warp`（private，`WarpBall_Patch`）。真实程序集下会 `CS0122`。本版改用字符串补丁目标 `[HarmonyPatch("Start")]` / `[HarmonyPatch("Unlock")]` / `[HarmonyPatch("Warp")]`；原 `PDAScanner.EntryData` 参数名、`WarpBall.Warp` 的 `target` 参数名与游戏一致，Harmony 按名绑定。所有数字枚举改为具名枚举（数值与当前游戏核对一致）：`TechType.ReinforcedDiveSuit`(522)、`ReinforcedGloves`(529)、`Warper`(2549)、`PrecursorPrisonIonGenerator`(4242)、`EquipmentType.Body/Gloves`、`TechGroup.Workbench`(5)、`TechCategory.Workbench`(10)、`CraftTree.Type.Workbench`(3)、`ModdedSuitsManager.VanillaModel.Reinforced`(3)、`Modifications.Reinforced`(1)。

### 2. 版本检测 / 反盗版检测 / 刷屏日志清理

- 上游 DLL 没有版本号/游戏版本比较或联网检查；只有 `PiracyDetector.TryFindPiracy()`：在 `Awake` 里扫描游戏目录 19 个盗版特征文件名，命中时 `Console.WriteLine` ×2 并弹 2 条 HUD 错误（原版返回值还被忽略）。本版**移除 `Awake` 中的调用**（`IndigocoderLib.PiracyDetector` 类型原样保留以兼容类型/API，但运行期不再扫描或输出）。
- `IndigocoderLib.Utilities.PatchIfExists` 的 `Console.WriteLine("Was not able to patch ...")` 删除（该类本模组未调用，仅保留公开方法；失败静默返回）。
- 启动日志由 `Warp Stabilization Suit 1.5.0 Loaded.` 收敛为一条 `Warp Stabilization Suit loaded.`；其余仅保留异常/警告路径的必要日志，无 `LogDebug`、无每次调用/每帧日志。

### 3. `EncySetup` 每次读档重复加载 1 MB 贴图 + 重复注册百科

上游 `Player.Start` 后置每次都：读取 `warpStabilizationEncyBanner.png`（1.06 MB）为 `Texture2D`、读取 `warpStabilizationPopup.png` 为 `Sprite`、再次 `PDAHandler.AddEncyclopediaEntry(...)`。Nautilus 对已存在的自定义百科条目每次都会记一条 `already has custom PDAEncyclopedia.EntryData. Replacing with latest.` 警告，并重复创建贴图。本版改为每会话仅注册一次（`registered` 标志），图片只加载一次；整个注册包 `try/catch`，失败只记一次 `LogWarning`，不打断 `Player.Start`。

### 4. 蓝图已先解锁时百科漏解锁

上游 `PDAScanner_Patch` / `Warper_Patch` 把百科解锁写在 `if (!KnownTech.Contains(Suit_Craftable.techType))` 分支内。扫描裂空者时 `KnownTech.Add(entryData.blueprint)` 会先触发 Nautilus 的分析表（`SetAnalysisTechEntry(Warper, {suit, gloves})`）把套装蓝图解锁，随后 `PDAScanner.Unlock` 后置再看到 `KnownTech.Contains(suit) == true` 就会跳过百科 `WarpStabilizationSuit` / `Warper` 的解锁。本版把蓝图与百科拆成独立的 `Contains` / `ContainsEntry` 判重：蓝图缺失才 `KnownTech.Add`，百科缺失就 `PDAEncyclopedia.Add`。
另在 `EncySetup` 首次注册后增加老存档兜底：若已拥有套装蓝图但百科条目尚未解锁（例如只通过分析表在旧存档重放解锁），补一次 `PDAEncyclopedia.Add("WarpStabilizationSuit", true)`。

### 5. 兼容当前 Nautilus API

- `ImageUtils.LoadTextureFromFile` / `LoadSpriteFromFile` 统一显式传 `TextureFormat.BC7`（当前 Nautilus 的默认参数即 BC7，IL 与上游 DLL 一致）。
- 物品注册使用当前 Nautilus 的 `PrefabInfo.WithTechType(...).WithIcon(...).WithSizeInInventory(...)`、`CustomPrefab(PrefabInfo)`、`CloneTemplate(PrefabInfo, TechType)`、`GadgetExtensions.SetRecipe/SetUnlock/SetEquipment/SetPdaGroupCategory`（与上游 1.5.0 源码一致）。
- SuitLib 使用 7 参 `ModdedSuit(..., Modifications.Reinforced, StillsuitValues: null, tempValue: 15f)` 与 6 参 `ModdedGloves(..., Modifications.Reinforced, StillsuitValues: null, tempValue: 6f)`（与上游二进制一致；原仓库源码写的 5 参调用无法匹配 SuitLib 2.1.0 构造函数）。
- `SuitLib` 原 DLL 引用 `Newtonsoft.Json 13.0.0.0`，而游戏自带 `Newtonsoft.Json` 为 `12.0.0.0`；本版编译引用游戏自带 12.0.0.0，`csproj` 将仅表示版本统一的 MSB3277 降为消息（二者 `JsonConvert` API 一致）。

### 6. 空引用 / 异常隔离 / 生命周期

- `Harmony.PatchAll`（上游无保护，一个补丁失败会中断整个 `Awake`，物品与 SuitLib 注册全部不执行）改为逐补丁类 `CreateClassProcessor(type).Patch()` 并分别 `try/catch`，失败只记 `LogWarning`；跳过无补丁方法的空标记类 `Player_Patches`。
- `Main_Plugin.Awake` 将配置绑定、Mods 选项注册、手套注册、套装注册、分析解锁绑定、SuitLib 贴图注册、Deathrun 组件挂载分别隔离异常，任何一步失败不会连坐其他步骤；`GetRecipeFromJson` 判文件存在并 `try/catch`，失败返回 `null` 并记 `LogError`；套装在配方缺失时记错误并仍尝试注册（不因 null 崩溃），硬配方缺失时回退到易配方。
- `WarpBall_Patch`：对 `__instance`、`target`、`Player`、`Inventory.main`、`Inventory.main.equipment` 判空；套装/手套 TechType 为 `None` 时不会误判为已装备。
- `PDAScanner_Patch` / `Warper_Patch`：`entryData == null`、`techType == None` 直接返回；解锁动作包 `try/catch` 防止异常刷屏。
- `Player_Patch`：`PDAScanner.GetEntryData(TechType.PrecursorPrisonIonGenerator)` 判空。
- `DeathrunComponentAdder.Start`：反射取 `DeathrunAPI` 与 `AddSuitCrushDepth` 全部判空，`Invoke` 包 `try/catch`，失败只记一次 `LogWarning`；无论成功失败都销毁临时组件。
- `Suit_Craftable` / `Gloves_Craftable` 的 `ModifyPrefab` 对 `Renderer` 判空；套装一次性取 `renderer.materials` 数组再写两张材质（上游每次 `renderer.materials[i]` 重复取数组），手套取一次 `renderer.material`。
- `Suit_ModOptions` 切换配方时对 `UseHardRecipe`、`Suit_Craftable.techType`、`RecipeData` 判空并 `try/catch`。

### 7. 本地化（新增）

新增 `language/Chinese (Simplified).json` 与 `language/English.json`（各 11 条，键完全一致；`English.json` 不注册进 Nautilus）、`Localization.cs`、`OptionsLocalization.cs`：物品名称/描述、PDA 百科标题与正文（保留 `\n\n` 分段与 `-` 列表格式）、Mods 标题、开关标签与 tooltip 均已中文；C# 源码 0 个中文字符串。`Use harder recipe` 新增英文 `ConfigDescription` 以让 Mods 页有 tooltip（cfg 段/键/默认值不变）。

## 与上游 1.5.0 的差异

| 类别 | 上游 1.5.0 | 本版 |
|---|---|---|
| 构建程序集 | publicized `Assembly-CSharp`；`nameof(Player.Start)` / `nameof(PDAScanner.Unlock)` / `nameof(WarpBall.Warp)` 引用私有成员 | 真实游戏程序集；补丁目标改为字符串 `"Start"` / `"Unlock"` / `"Warp"`；其余公开 API 同名 |
| 依赖 | Nautilus + `Indigocoder.SuitLib` 硬依赖；Deathrun Remade 软依赖 | 相同；`src/.../lib/SuitLib.dll` 仅作编译期引用（`Private=false`，不随包分发） |
| 版本号 | `[BepInPlugin]` = 1.5.0；`AssemblyVersion` / `AssemblyFileVersion` = 1.0.0.0 | `BepInPlugin` / csproj / `package.py` = 1.5.0；程序集版本 1.5.0.0（统一） |
| 反盗版 / 版本检测 | `Awake` 调用 `PiracyDetector.TryFindPiracy()`（扫描目录、Console + HUD 报错） | 移除调用；`PiracyDetector` 类型保留；无版本检测可删（上游也没有游戏版本/更新检查） |
| 启动日志 | 1 条 `Warp Stabilization Suit 1.5.0 Loaded.` | 1 条 `Warp Stabilization Suit loaded.`；其余仅错误/必要警告 |
| 百科注册 | 每次 `Player.Start` 重读 1.05 MB 横幅贴图 + 重复 `AddEncyclopediaEntry` | 每会话只读一次、注册一次；异常隔离；新增老存档百科兜底 |
| 百科解锁逻辑 | `!KnownTech.Contains(suit)` 分支内同时解锁蓝图 + 百科，分析表先解锁蓝图时百科会被跳过 | 蓝图与百科各自判重解锁，互不依赖 |
| 补丁注册 / 异常 | `harmony.PatchAll()` 无保护；补丁与注册无判空、无 try/catch | 逐类打补丁并 try/catch；各步骤独立 try/catch；反射/前置判空 |
| 外观材质设置 | `renderer.materials[i]` 每次访问重复取数组；无 Renderer 判空 | 取一次材质数组；Renderer 判空 |
| 配方加载 / 切换 | 文件缺失/格式错直接抛异常中断 `Awake`；切换配方无保护 | 加载判存在 + try/catch；套装配方缺失时仍注册并记错误；切换判空 + try/catch |
| 选项 tooltip | `Use harder recipe` 无描述（Mods 页无 tooltip） | 增加 `ConfigDescription` 英文描述并配中文 tooltip（cfg 段/键/默认值不变） |
| 本地化 | 仅英文硬编码，无 `language/` | 中英语言文件 + `Localization` + `OptionsLocalization`（物品名/描述/百科/选项标题标签与 tooltip 中文）；C# 源码无中文字符串 |
| 包结构 | `WarpStabilizationSuit/{DLL, Assets/, Recipes/}` | 相同结构 + `language/` + `LICENSE.txt`；zip 根为 `WarpStabilizationSuit/` |
| 上游仓库未编译文件 | 同一提交源码里存在 `Patches/RangedAttackLast_Patch.cs`，但上游 `.csproj` 的 `<Compile>` 列表未包含它，发布 DLL 也没有该类型 | 以 DLL 为基线，**不加入** `RangedAttackLast_Patch`（行为与成品 DLL 一致） |

**没动的**：

- 两个 TechType ClassID / 英文显示名 / 描述原文 / 图标文件名与 2×2 背包尺寸；克隆模板 `ReinforcedDiveSuit` / `ReinforcedGloves`；装备槽 `Body` / `Gloves`。
- 套装 PDA 蓝图分类 `TechGroup.Workbench` → `TechCategory.Workbench`；制作站 `CraftTree.Type.Workbench` 根节点、制作时间 6 秒、`craftAmount = 1`、`LinkedItems` 同时产出 `WarpStabilizationGloves`。
- 两套配方的材料、数量与 JSON 文件内容（与上游包逐字节一致）。
- 解锁条件与绑定：`SetUnlock(TechType.Warper, 1).WithAnalysisTech(null, null, null)`、`KnownTechHandler.SetAnalysisTechEntry(TechType.Warper, {套装, 手套})`、`Warper.OnKill` 只解锁套装 + 百科、`PDAScanner.Unlock` 对 `key == Warper` 解锁套装 + `WarpStabilizationSuit` / `Warper` 百科、`Player.Awake` 设置 `PrecursorPrisonIonGenerator` 条目 `blueprint` 为自身。
- 百科条目：key `WarpStabilizationSuit`、路径 `Tech/Equipment`、英文标题/正文原文、`PDAHandler.UnlockImportant`、横幅/弹窗图片；`LanguageHandler.SetLanguageLine("Tech/Equipment", "Warp Stabilization Suit", "English")`。
- SuitLib 注册参数：贴图键 `_MainTex` / `_SpecTex`、`VanillaModel.Reinforced`、`Modifications.Reinforced`、`tempValue` 15/6；`SuitLib` 4 张大贴图的文件名与内容。
- 防折跃判定：必须 `WarpBall.Warp` 目标为玩家且身体 + 手套两件同时装备；只销毁折跃弹并跳过原版 `Warp`。
- Deathrun Remade 兼容：只调用 `AddSuitCrushDepth`，数值 `{1700f, 1600f}`；不注册氮气修饰。
- 公开字段与辅助类：`Main_Plugin.TabsNeeded`、`Suit_Craftable.WarpColor`（未被引用但 public）、`IndigocoderLib` 三个类及签名、`Player_Patches` 空标记类、`Suit_ModOptions` 构造/处理方法名与 `ModOptions` 菜单原名。

## 目录

```
WarpStabilizationSuit/
├── README.md
├── src/WarpStabilizationSuit/        # 源码、csproj、language/、recipes/、lib/SuitLib.dll（编译期引用）
│   ├── Main_Plugin.cs                # 插件入口、Harmony 逐类打补丁、物品/配方/SuitLib 注册、Deathrun 组件
│   ├── Suit_ModOptions.cs            # Mods 页开关 Use harder recipe
│   ├── Localization.cs               # 读取并注册 language/ 下非 English 语言包
│   ├── OptionsLocalization.cs        # uGUI 选项标题/开关标签/tooltip 本地化补丁
│   ├── Polyfills.cs                  # net472 的 C# 11 required 成员 polyfill
│   ├── IndigocoderLib/               # ImageHelper / PiracyDetector / Utilities（公开签名保留）
│   ├── Items/Suit_Craftable.cs       # WarpStabilizationSuit 物品、配方、解锁、外观回调
│   ├── Items/Gloves_Craftable.cs     # WarpStabilizationGloves 物品、外观回调
│   ├── Patches/Player_Patch.cs       # WarpStabilizationSuit.Patches.Player_Patch：PrecursorPrisonIonGenerator blueprint
│   ├── Patches/Player_Patches.cs     # 空标记类（类型对应）
│   ├── Patches/EncySetup.cs          # PDA 百科注册（每会话一次）+ 老存档百科兜底
│   ├── Patches/PDAScanner_Patch.cs   # 扫描裂空者解锁套装 + 百科
│   ├── Patches/Warper_Patch.cs       # 击杀裂空者解锁套装 + 百科
│   ├── Patches/WarpBall_Patch.cs     # 同时装备两件时阻止 WarpBall.Warp
│   ├── language/                     # Chinese (Simplified).json / English.json
│   ├── recipes/                      # EasySuitRecipe.json / HardSuitRecipe.json（构建时输出到 Recipes/）
│   ├── lib/SuitLib.dll               # 上游 SuitLib 2.1.0 原 DLL，仅编译期引用
│   └── Properties/AssemblyInfo.cs
└── work/                             # package.py；original/、decompiled/、ghsrc/、new_decompiled/ 不入库
```

## 构建 / 打包验证

- `dotnet build src/WarpStabilizationSuit/WarpStabilizationSuit.csproj -c Release`：**0 错误 0 警告**（NuGet 还原仅框架包；`MSB3277` 作为消息抑制，原因见上）。
- `ilspycmd -l c` 新旧对比：旧版业务类型 0 缺失；新版仅多编译器 polyfill（`RequiredMemberAttribute` / `CompilerFeatureRequiredAttribute` / `SetsRequiredMembersAttribute` / `IsExternalInit` / `EmbeddedAttribute` / `RefSafetyRulesAttribute`）与新增辅助类（`Localization`、`AddHeading_Localize`、`AddToggleOption_Localize`、`AssignTooltip_Localize`）。
- 大贴图（2.39 MB / 2.20 MB / 1.06 MB / 0.61 MB / 0.50 MB）不进入 `src/`，只保存在 `work/original/`；`work/package.py` 从 `work/original/WarpStabilizationSuit/` 取 `Assets/` 与 `Recipes/`，加上构建的 DLL、`language/`、`LICENSE.txt` 打包为 `release/折跃稳定套装_Nautilus_v1.5.0.zip`。
