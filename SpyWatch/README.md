# SpyWatch（间谍手表）

为《深海迷航》添加一枚可装备在芯片槽的「间谍手表」：装备后按可配置按键（默认 `Z`）切换隐身，隐身期间玩家身体材质替换为隐身材质且不会被生物攻击；再次按键、卸下手表或离开世界后恢复原材质。

> 来源：反编译自 Nexus 成品 `SpyWatch-1949-1-0-0-1733448170.zip` 内的 `Plugins/SpyWatch/SpyWatch.dll`（BepInEx + Nautilus 版），按真实游戏程序集重新编译。
> 作者：EldritchCarMaker；插件 GUID：`EldritchCarMaker.SpyWatch`；程序集名：`SpyWatch`；版本：`1.0.0`。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`）+ **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，≥ 1.4.1，硬依赖）。

## 安装

解压到 `BepInEx/plugins/`，目录结构：

```
BepInEx/plugins/SpyWatch/
├── SpyWatch.dll
├── Assets/
│   ├── SpyWatch.shaders          # 上游 AssetBundle（隐身材质 Cloak_Material_mtl + 着色器 Invisibility）
│   ├── SpyWatchIcon.png          # 上游自带（本版代码未引用，原样保留）
│   ├── SpyWatchIconRotate.png    # HUD 图标 / 背景
│   └── SpyWatchItem.png          # 物品图标
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json              # 仅作键表，不注册进 Nautilus 的 English 行
└── LICENSE.txt
```

前置：

- **BepInEx 5.4.23.x**
- **Nautilus**（`com.snmodding.nautilus`）
- **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，上游 1.4.1）。HUD 图标、按键轮询、`active` 状态与 `Activate` / `Deactivate` 回调都由它提供。
  - 注意：上游 2024 年的旧版 `EquippableItemIcons.dll` 引用了当前游戏已移除的 `Atlas.Sprite`，需要安装按当前游戏/Nautilus 重新编译的 1.4.1 版本。

上游压缩包里的 `Plugins/SpyWatch/` 已拉平为 `SpyWatch/`；若旧版装在别处请删除旧目录，避免同一插件加载两次。

## 玩法与参数

- **物品 ID（TechType / ClassID）**：`SpyWatchItem`，显示名 `Spy Watch` / 间谍手表，描述 `Allows short length invisibility using membrain dna` /「利用脑膜树 DNA 实现短时间隐身。」。
- **类型 / 槽位**：装备品，装备槽 **芯片（`EquipmentType.Chip`）**（`SetEquipment(EquipmentType.Chip)`）。
- **克隆模板**：`CloneTemplate(Info, TechType.UltraGlideFins)`（TechType 805 = 动力脚蹼）。
  - 说明：上游以 `UltraGlideFins` 作为预制体模板，但实际注册的装备槽是 `Chip`，不是脚蹼槽；本版保持原样。
- **解锁条件**：前置科技 **高级接线盒（`TechType.AdvancedWiringKit`，TechType 34）**——`SetUnlock(TechType.AdvancedWiringKit, 1)`，通过 `KnownTech` 分析表触发：首次获得/拾取一次高级接线盒时解锁间谍手表蓝图（不是扫描碎片）。
  - 老存档兼容：`PDAScanner.Deserialize` 后缀补解锁——读档时若 `KnownTech.analyzedTech` 已包含 `AdvancedWiringKit` 且尚未解锁 `SpyWatchItem`，则静默 `KnownTech.Add(SpyWatchItem, false)`。
- **PDA 分类**：蓝图显示在 **Personal → Equipment**（`TechGroup.Personal` / `TechCategory.Equipment`）。
- **制作位置**：**制造机（Fabricator）→ Personal → Equipment**（`CraftTree.Type.Fabricator`，`StepsToFabricatorTab = { "Personal", "Equipment" }`）。
- **配方**（产出 1 个）：

  | 材料 | TechType | 数量 |
  |---|---|---|
  | 玻璃（Glass） | 15 | 1 |
  | 脑膜树种子（MembrainTreeSeed） | 3527 | 1 |
  | 高级接线盒（AdvancedWiringKit） | 34 | 1 |
  | 电池（Battery） | 504 | 1 |

- **使用**：
  - 将「间谍手表」装备到芯片槽后，按 **`Z`**（默认）切换隐身/现身；按键值来自配置项 `SpyWatchKey`。
  - 隐身开启（`SpyWatchMono.Activate`）：取玩家 `transform.Find("body")` 下所有 `Renderer`，跳过位于 `PlayerTool` 下的渲染器以及父物体名包含 `PDA` 的渲染器；把这些渲染器的所有材质槽替换为 AssetBundle 中 `Cloak_Material_mtl`（着色器 `Invisibility`）材质。
  - 隐身期间 `Player.CanBeAttacked()` 前缀返回 `false`，生物无法攻击玩家。
  - 隐身关闭（`Deactivate`）：把玩家身上在 `Player.Awake` 时记录过原始材质数组的 `Renderer` 恢复为原始材质。
  - 音效：开启 `event:/sub/cyclops/install_mod`，关闭 `event:/tools/builder/remove`（通过 `EquippableItemIcons` 的 `ActivateSound` / `DeactivateSound` 播放）。
  - 卸下手表时 `EquippableItemIcons` 会自动触发 `HandleDeactivation` → `Deactivate` 恢复材质；离开/重载世界时静态 `itemIcon` 的残留 `active` 状态会在新 `Player.Awake` 时清零。

### 配置项（Mods 选项页 / cfg 文件）

上游使用 Nautilus `ConfigFile` 特性配置，配置文件为 **`BepInEx/config/SpyWatch/config.json`**（JSON 键 = 字段名，KeyCode 用字符串表示，如 `"Z"`）。

| Mods 选项标签（中文） | 英文原文 / cfg 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| 间谍手表（分类标题） | `SpyWatch` / `[Menu]` | — | — | Mods 页标题；中文语言包显示「间谍手表」 |
| 间谍手表按键 | `Spy Watch Key` / `SpyWatchKey` | KeyCode | `Z`（`KeyCode.Z`） | 装备间谍手表时按下此键切换隐身；tooltip：`Press this key while you have a Spy Watch equipped to toggle it` |

- 当前 Nautilus（1.0.0-pre.56）已移除 `ModKeybindOption`：`[Keybind]` 字段在 Mods 选项页只生成一条 `Failed to add ModKeybindOption ...` 警告、不再显示键位控件；按键只能编辑 `config.json`（改完重启/重载存档生效）。菜单标题在 Mods 页通过 `AddHeading` 前缀补丁显示中文。
- 修改 `SpyWatchKey` 后，下一次 `Player.Awake` 时会把新键值写回 `itemIcon.activateKey`（旧版仅在首次创建图标时读取一次）。

## 修掉的 bug / 清理

### 1. 旧游戏 API `Atlas.Sprite` → 当前 `UnityEngine.Sprite`（必须迁移）

上游 DLL 与旧版 EquippableItemIcons 编译时游戏/Nautilus 仍返回 `Atlas.Sprite`（IL 里是 `['Assembly-CSharp']Atlas/Sprite`）。当前游戏的 `Assembly-CSharp.dll` 已移除 `Atlas.Sprite`，`uGUI_ItemIcon.SetForegroundSprite/SetBackgroundSprite` 与 Nautilus `ImageUtils.LoadSpriteFromFile` 均改用 `UnityEngine.Sprite`；旧 DLL 在当前游戏会因缺失类型/方法签名无法工作。本版源码统一使用 `UnityEngine.Sprite` 与 `TextureFormat.BC7`，并按当前 Nautilus + 重新编译的 EquippableItemIcons 1.4.1 编译。

### 2. 空引用与边界情况

- `SpyWatchMono.Awake` / `Deactivate` / `Activate` 增加判空：`player` 为空、`QMod.CloakMaterial` 未加载（AssetBundle/材质缺失）、`player.transform.Find("body")` 不存在时直接返回，不再 NRE 或把材质槽设成 `null`。
- 上游 `Activate` 里的 `new bool?(parent != null ? parent.name.Contains("PDA") : null).Value` 在 `transform.parent == null` 时抛 `InvalidOperationException`；改为 `parent != null && parent.name.Contains("PDA")` 跳过（与原本意图一致：没有父物体的渲染器照常替换）。
- `PlayerPatch.CanBeAttacked` 前缀在 `SpyWatchMono.itemIcon` 为 `null` 时原本会每帧/每次受击判定抛 NRE；增加 `itemIcon != null`、`QMod.CloakMaterial != null`、`__instance != null` 判断，失败时返回 `true` 放行原版逻辑。
- `SpyWatchMono.OnDestroy` 移除事件前先判 `itemIcon != null`。
- 静态 `itemIcon.active` 残留：从旧世界/旧 `Player` 留下的 `active == true` 会让新世界玩家在未隐身时也被判定为不可攻击；在新 `Player.Awake` 进入 `SpyWatchMono.Awake` 时把 `itemIcon.active` 清零，并重新同步 `activateKey = QMod.config.SpyWatchKey`。

### 3. 材质快照结构健壮性 / 性能

上游 `Dictionary<Material[], GameObject> materials` 以 `Renderer.materials` 返回的数组引用作键，`Deactivate` 里对所有渲染器做 `O(N²)` 嵌套遍历按 `GameObject.GetInstanceID()` 匹配。改为 `Dictionary<int, Material[]> originalMaterials`，键为 `renderer.gameObject.GetInstanceID()`，`Deactivate` 直接 `TryGetValue` 一次恢复（行为一致：恢复 `Awake` 时记录的全部玩家渲染器原始材质）。同时消除多个渲染器返回同一数组实例时 `Dictionary.Add` 可能抛 `ArgumentException` 的隐患。

### 4. 补丁保护

- `new Harmony(...).PatchAll(assembly)` 包进 `try/catch`，失败只记 `LogError`，不让异常中断插件启动。
- `SpyWatchItem.Patch()` 包进 `try/catch`，注册失败记错误日志；`Localization.Register()` 内注册语言文件失败只记警告。

### 5. 日志清理

- 删除上游启动时的 `Patching EldritchCarMaker_SpyWatch` 与 `Patched successfully!` 两行日志，只保留一行加载日志 `Spy Watch loaded.`；错误日志保留（AssetBundle/材质/着色器加载失败、补丁/注册失败）。
- 上游没有版本检测、更新检查或网络请求逻辑；无此类日志可删。
- 删除死代码：`SpyWatchMono.FixedFramesSinceCheck`（从未读写）、`SpyWatchItem.AssetsFolder`（未使用属性）；`bundlePath` 常量改为真正用于拼接 bundle 路径（上游是未使用的重复字面量）。

### 6. 老存档蓝图补解锁

`SpyWatchItem` 蓝图挂在 `AdvancedWiringKit` 的分析表上（`SetAnalysisTechEntry`），已有存档若早已分析过高级接线盒，重新读档不会再次触发 `KnownTech.Analyze`，永远看不到蓝图。新增 `SpyWatch.Patches.PDAScannerDeserialize_LegacyUnlock`（`PDAScanner.Deserialize` 后缀，反射读取 `KnownTech.analyzedTech`；在 `Player` 读档顺序中 `KnownTech.Deserialize` 先于 `PDAScanner.Deserialize`）：已包含 `AdvancedWiringKit` 且未解锁时静默 `KnownTech.Add(SpyWatchItem.thisTechType, false)`。

### 7. 本地化与依赖声明

- 新增 `language/Chinese (Simplified).json` 与 `English.json`（5 个键完全一致）：`SpyWatchItem` → 间谍手表、`Tooltip_SpyWatchItem`、Mods 标题 `SpyWatch`、按键标签与 tooltip。`English.json` 仅作键表，`Localization.Register()` 跳过它，不会覆盖 Nautilus 的 English 行。
- 新增 `Localization.cs`（语言懒加载 + `LanguageHandler.RegisterLocalization`）与 `OptionsLocalization.cs`（`uGUI_TabbedControlsPanel.AddHeading` 前缀翻译 Mods 页标题）。
- 补齐上游缺失的 `[BepInDependency("com.snmodding.nautilus")]` 与 `[BepInDependency("EldritchCarMaker.EquippableItemIcons")]`：上游直接引用这两个程序集却未声明依赖，缺前置时会抛 `TypeLoadException` 而不是被 BepInEx 阻止加载。

## 与上游 1.0.0 的差异

| 类别 | 上游（Nexus 包 1.0.0 / DLL） | 本版 |
|---|---|---|
| 版本号 | Nexus 压缩包标 1.0.0，DLL 内 `[BepInPlugin]` 写 1.0.1、`AssemblyFileVersion` 1.0.0.0 | 按上游发布版本统一为 **1.0.0**（csproj、`[BepInPlugin]`、AssemblyInfo、package.py 一致）；GUID `EldritchCarMaker.SpyWatch` 与显示名 `Spy Watch` 不变 |
| 依赖声明 | 无 `[BepInDependency]`，隐式引用 Nautilus + EquippableItemIcons | 显式 `[BepInDependency("com.snmodding.nautilus")]` + `[BepInDependency("EldritchCarMaker.EquippableItemIcons")]` |
| 精灵类型 | 编译期绑定已移除的 `Atlas.Sprite`（`ImageUtils.LoadSpriteFromFile` / `HudItemIcon.backgroundSprite` / `CustomPrefab` 图标） | 统一改为当前游戏的 `UnityEngine.Sprite`（`TextureFormat.BC7`）；配合重新编译的 EquippableItemIcons 1.4.1 |
| 材质快照 | `Dictionary<Material[], GameObject>`，`Deactivate` 双层嵌套按实例 ID 匹配 | `Dictionary<int, Material[]>` 以渲染器 `GameObject` 实例 ID 为键，`Deactivate` 直接 `TryGetValue` 恢复 |
| 空引用 / 边界 | `player` / `body` / `CloakMaterial` / `itemIcon` / `transform.parent` 未判空 | 全部判空；材质缺失不替换成 `null`；`CanBeAttacked` 前缀失败放行原版 |
| 共享图标状态 | 静态 `itemIcon` 跨 Player/存档复用，`active` 与 `activateKey` 不刷新 | 新 `Player.Awake` 清零 `itemIcon.active` 并同步 `activateKey`；`OnDestroy` 判空后再退订事件 |
| 补丁保护 | `PatchAll`、`SpyWatchItem.Patch()` 无 try/catch | 各自 `try/catch`，失败记日志并让原版逻辑接手 |
| 老存档解锁 | 无；只靠分析表触发 | 新增 `PDAScanner.Deserialize` 后缀补解锁（`analyzedTech` 含 `AdvancedWiringKit` → 静默解锁） |
| 日志 | 每次加载打印 `Patching ...` + `Patched successfully!` | 只保留一行 `Spy Watch loaded.`，保留必要错误日志；无版本检测（上游也没有） |
| 死代码 | `FixedFramesSinceCheck`、`AssetsFolder`、未使用的 `bundlePath` 常量 | 删除前两项，`bundlePath` 投入实际使用 |
| 本地化 | 仅英文物品名/描述/选项标签，无 `language/` | 新增 `language/Chinese (Simplified).json` + `English.json`（仅键表不注册）+ `Localization.cs` + `OptionsLocalization.cs`（Mods 标题） |
| 打包目录 | `Plugins/SpyWatch/`（大小写不统一、外层 `Plugins/`） | 拉平为 `SpyWatch/`，含 `SpyWatch.dll` + `Assets/` + `language/` + `LICENSE.txt`（MIT，根目录 `LICENSE` 原样） |

**没动的**：

- 物品 ClassID `SpyWatchItem`、英文显示名 `Spy Watch`、英文描述原文（含 `membrain dna`，与游戏内的 Membrain Tree 拼写一致）、图标 `SpyWatchItem.png`、克隆模板 `TechType.UltraGlideFins`、装备槽 `EquipmentType.Chip`、PDA 分类 `Personal / Equipment`。
- 配方：`Glass`×1、`MembrainTreeSeed`×1、`AdvancedWiringKit`×1、`Battery`×1，产出 1，制造机 `Personal → Equipment`。
- 解锁方式：`SetUnlock(AdvancedWiringKit, 1)`（首次获得高级接线盒解锁）。
- 默认按键 `Z`（`SpyWatchKey = KeyCode.Z`）、HUD 图标 `SpyWatchIconRotate.png`、HUD 图标精灵与背景设置、音效路径、隐身材质/着色器资源 `SpyWatch.shaders`（未改动，MD5 与上游一致）、`SpyWatchIcon.png` 原样保留。
- 隐身范围：仅替换 `body` 下、非 `PlayerTool`、父物体名不含 `PDA` 的渲染器；隐身期间 `Player.CanBeAttacked` 返回 `false`；隐身时 `itemIcon.active` 由 EquippableItemIcons 管理。
- 命名空间 `SpyWatch` / `SpyWatch.Patches`、类型名 `QMod`、`Config`、`SpyWatchItem`、`SpyWatchMono`、`PlayerPatch` 保持与上游一致；`AssemblyInfo` 的 GUID `9c751ecb-4e38-4389-8042-c86a2c96f521` 与版权年份保留。

**没动的及原因**：

- `Config` 类仍用 `[Keybind]` 特性（虽然当前 Nautilus 不渲染键位控件）：保持字段名 `SpyWatchKey` 与 `BepInEx/config/SpyWatch/config.json` 兼容，已有配置可直接读取；按键只能编辑 json。
- `SpyWatchMono` 用 `EquippableItemIcons` API 的 `ActivatedEquippableItem`（而不是自写 HUD/输入轮询）：行为与依赖库保持一致，避免复刻其图标布局/充电逻辑。
- `SpyWatchIcon.png` 未在代码中使用但保留在 `Assets/`：上游包资源原样保留，删掉可能影响未确认的外部引用/旧存档预览。

## 依赖

- BepInEx 5.4.23.x（x64）
- Nautilus（`com.snmodding.nautilus`，硬依赖：物品注册、ConfigFile/Mods、语言、ImageUtils）
- Equippable Item Icons（`EldritchCarMaker.EquippableItemIcons`，≥ 1.4.1，硬依赖：HUD 图标、按键、`Activate`/`Deactivate` 事件、`Utility.GetFmodAsset`）
- 游戏内运行库：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine.*`、`Newtonsoft.Json`（由游戏 / BepInEx 提供，不随包分发）
- 编译引用：`src/SpyWatch/lib/EquippableItemIcons.dll` 为按当前游戏重新编译的 EquippableItemIcons 1.4.1（不随本模组分发，仅用于编译期 API 对齐）

## 目录

- `src/SpyWatch/`：源码 + csproj + `assets/`（4 个上游资源原样）+ `language/` + `lib/EquippableItemIcons.dll` + `Properties/AssemblyInfo.cs`
  - `QMod.cs`：BepInEx 入口（GUID/版本、依赖声明、Harmony try/catch、物品注册、AssetBundle 材质加载、单行加载日志）
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("SpyWatch")]`、`[Keybind("Spy Watch Key")]`，默认 `Z`）
  - `SpyWatchItem.cs`：`CustomPrefab` 物品、配方、制造机路径、解锁、PDA 分类、装备槽
  - `SpyWatchMono.cs`：隐身材质切换、原材质保存/恢复、HUD 图标事件注册
  - `Patches/PlayerPatch.cs`：`Player.Awake` 挂载 `SpyWatchMono`、`Player.CanBeAttacked` 前缀免疫
  - `LegacyUnlock.cs`：老存档蓝图补解锁
  - `Localization.cs` / `OptionsLocalization.cs`：语言包注册与 Mods 标题翻译
  - `Polyfills.cs`：net472 下 C# 11 `required` 成员所需编译器特性
- `work/original/`：上游原包解压（不入库）
- `work/decompiled/`：上游反编译参考（不入库）
- `work/package.py`：打包 `间谍手表_Nautilus_v1.0.0.zip` 到 `release/`
