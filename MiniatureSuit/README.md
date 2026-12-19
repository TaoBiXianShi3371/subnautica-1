# Miniature Suit（微缩套装）

穿上后可将玩家缩小到一半大小的套装：装备到身体槽后，屏幕快捷栏旁会出现一个可充能的套装图标，按 **F**（可改）即可在「原尺寸 ↔ 半尺寸」之间切换，激活时会消耗充能，耗尽自动恢复原尺寸。

> 来源：反编译自 Nexus 成品 `Miniature Suit-1952-1-0-0-1733449059.zip` 内的 `Plugins/MiniatureSuit/MiniatureSuit.dll` + `Assets/minisuititem.png` + `Assets/minisuiticonrotate.png`，按真实游戏程序集重新编译。  
> 作者 **EldritchCarMaker**；插件 GUID `EldritchCarMaker.MiniatureSuit`；程序集 `MiniatureSuit.dll`；版本 **1.0.0**（上游 DLL 的 `[BepInPlugin]` 写着 `1.0.1`、`AssemblyVersion` 为 `1.0.0.0`，压缩包版本为 `1.0.0`，本版按上游包版本统一为 `1.0.0`）。  
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。**不再依赖 Equippable Item Icons**（见下文「修复 / 清理」）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`（上游包在 `Plugins/MiniatureSuit/` 下，本版拉平为 `MiniatureSuit/`，DLL 文件名不变）：

```
BepInEx/plugins/MiniatureSuit/
├── MiniatureSuit.dll
├── Assets/
│   ├── minisuiticonrotate.png   # HUD 图标（原样，保留上游小写文件名）
│   └── minisuititem.png         # 物品图标（原样，保留上游小写文件名）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

- 前置：**BepInEx 5** + **Nautilus**。无需再安装 Equippable Item Icons。
- `Assets/` 必须与 `MiniatureSuit.dll` 同级；`language/` 必须与 DLL 同级。
- 上游压缩包内的贴图文件名是全小写（`minisuititem.png` / `minisuiticonrotate.png`），代码按 `MiniSuitItem.png` / `MiniSuitIconRotate.png` 读取，Windows 下大小写不敏感可正常找到（与上游完全一致）；打包时资源从 `work/original/` 原样复制，未改名未改动。
- `English.json` 仅作键表，不注册进 Nautilus 的 English 行。

## 玩法与参数

### 物品与配方

| 项 | 值 |
|---|---|
| 物品 ID（TechType / ClassID） | `MiniSuitItem`（Nautilus 自定义 TechType，运行时由 `EnumHandler` 分配） |
| 显示名 / 说明 | 英文 `Miniature Suit` / `suit that allows you to shrink down to half size`；中文 `微缩套装` / `穿上后可将身体缩小到一半大小的套装。` |
| 装备槽位 | `EquipmentType.Body`（身体槽，枚举值 3） |
| 预制体 | `CloneTemplate(PrefabInfo, TechType.ReinforcedDiveSuit)`：克隆原版**强化潜水服**（TechType 522）的模型/预制体 |
| 物品图标 | `Assets/MiniSuitItem.png`（Nautilus `ImageUtils.LoadSpriteFromFile`，`TextureFormat.BC7` = 25，与原版一致） |
| 物品栏尺寸 | **2 × 2**（`PrefabInfo.WithSizeInInventory(new Vector2int(2, 2))` → `CraftDataHandler.SetItemSize`） |
| 配方 | `TechType.AdvancedWiringKit`（高级接线盒）× **1** + `TechType.FiberMesh`（纤维布）× **2** + `TechType.PrecursorIonCrystal`（离子晶体）× **1** → 每次制作 **1** 件 |
| 制作位置 | 工作台 **Fabricator → Personal → Equipment**（`CraftTree.Type.Fabricator` = 1，`StepsToFabricatorTab = ["Personal", "Equipment"]`） |
| PDA 蓝图分类 | `TechGroup.Personal`（2）→ `TechCategory.Equipment`（6） |
| 解锁条件 | `SetUnlock(TechType.PrecursorIonCrystal, 1)`：解锁 **离子晶体**（拾取/分析 1 个离子晶体，即 Ion Cube）时同时解锁本蓝图（Nautilus 注册 `KnownTechHandler.SetAnalysisTechEntry(PrecursorIonCrystal → { MiniSuitItem })`）。未解锁时不会自动出现在工作台，也无开局解锁 |

> 注意：解锁事件挂在「离子晶体」蓝图上。老存档若在安装本模组之前就已经解锁过离子晶体，可能不会补触发事件（上游同样如此）；可在新档拾取一个离子晶体，或用控制台 `unlock MiniSuitItem` / `unlockall` 解锁。

### 使用与缩放

- **装备**：把微缩套装放入玩家的**身体槽**（`EquipmentType.Body`）。只有玩家自己背着快捷栏（`uGUI_QuickSlots.target` 为 `QuickSlots`）时才会显示 HUD 图标；驾驶载具、使用载具快捷栏等情况下图标隐藏。
- **HUD 图标**：装备后出现在**快捷栏右侧**（`uGUI.main.quickSlots` 下，`x = GetPosition(槽位数).x + 10`、`y = GetPosition(0).y`，缩放 1，旋转 `(0, 180, 180)` 使竖向填充从上往下淡出），图标素材为 `Assets/MiniSuitIconRotate.png`（`TextureFormat.BC7`）。图标同时是充能条：前景 + 背景材质的 `_FillValue` 随充能变化（`ShaderPropertyID._FillValue`）。
- **开关键**：默认 **F**（`KeyCode.F` = 102），来自配置 `MiniSuitKey`。按下（`Input.GetKeyDown`）的触发条件：已装备套装、`Player.main.GetMode() == Player.Mode.Normal`（非载具/非锁定/非坐下）、`!Player.main.isPiloting`、PDA 未打开、鼠标光标不可见（`!Cursor.visible`）。
- **切换效果**：激活时把 `Player.transform.localScale` 设为 `(0.5, 0.5, 0.5)`（整个玩家对象缩小到一半）；再次按下或卸下时恢复为 `Vector3.one`。激活瞬间播放音效 `event:/sub/cyclops/install_mod`；关闭无音效（上游把 `DeactivateSound` 设为 `null`）。
- **充能 / 持续时间**（复刻上游 Equippable Item Icons 的 `ActivatedEquippableItem` 默认参数，均为代码内常量）：

| 参数 | 值 | 说明 |
|---|---|---|
| `MaxCharge` | `100` | 最大充能；穿在身上的持续充能上限 |
| 初始充能 | `0` | 刚装备时为 0，需要先等充能（约 5 秒充满）才能维持缩小 |
| `ChargeRate` | `20` / 秒 | 未激活时充能速度（0 → 100 约 5 秒） |
| `DrainRate` | `5` / 秒 | 激活时消耗速度（满充能可维持约 **20 秒**） |
| 耗尽行为 | 自动关闭 | 激活时充能降到 `0` 立即触发关闭：恢复原尺寸、`active = false` |

- 切回原尺寸的时机：再次按开关键、充能耗尽、卸下套装（身体槽卸下）、玩家对象销毁（本版在 `OnDestroy` 里补了复原，避免角色销毁时仍保持 0.5 缩放）。
- **无 Mods 开关/滑块**：除开关键（无范围）外没有其它可调项。

### 配置（Nautilus ConfigFile）

- 配置文件：**`BepInEx/config/MiniatureSuit/config.json`**（由 Nautilus `ConfigFile` 自动创建；`[Menu("Miniature Suit")]`）。
- 字段：`MiniSuitKey`（`UnityEngine.KeyCode`，默认 `"F"` = 102），注释/提示为 `Miniature Suit Key` / `Press this key while you have a Miniature Suit equipped to use it`；改键后需**重启游戏**（配置在模组加载时读取）。

| 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| `MiniSuitKey` | `KeyCode`（JSON 里是按键名字符串，如 `"F"`、`"G"`、`"Mouse0"`、`"None"`） | `"F"`（`KeyCode.F`） | 装备微缩套装时切换缩小/恢复的按键；设为 `"None"` 表示禁用按键切换。游戏内只能编辑 `config.json`（见下）。 |

- **关于 Mods 选项页**：当前 Nautilus（1.0.0-pre.56）已移除 `ModKeybindOption`，`[Keybind]` 字段不再生成可视化键位控件，`OptionsMenuBuilder.BuildModKeybindOption` 只会在打开选项页时往日志写一条 `Failed to add ModKeybindOption with id MiniSuitKey to Miniature Suit` 警告（这是 Nautilus 自身的行为，其它保留 `[Keybind]` 的模组相同）。Mods 页只显示分类标题，标题已汉化为「微缩套装」。想改键请直接编辑 `BepInEx/config/MiniatureSuit/config.json` 里的 `MiniSuitKey` 并重启。
- **汉化**：`language/Chinese (Simplified).json` 与 `language/English.json`（各 5 条，键完全一致）：`MiniSuitItem`（物品名）、`Tooltip_MiniSuitItem`（物品说明）、`Miniature Suit`（Mods 标题）、`Miniature Suit Key`、`Press this key while you have a Miniature Suit equipped to use it`（标签 / 提示）。`Localization.Register()` 在 `Awake` 中把非 English 的 json 通过 `LanguageHandler.RegisterLocalization` 注册（`English.json` 跳过）；`OptionsLocalization` 通过 Harmony 前缀/后缀把 Nautilus 选项标签与 tooltip 按当前语言替换（`AddHeading` 前缀加 `Priority.High`，确保先于 Nautilus 自己的 Mods 折叠标题前缀改写标签；`AssignTooltip` 后缀改 `MenuTooltip.key`）。

## 本次修复 / 清理

| 项目 | 现象 / 根因 | 改动 |
|---|---|---|
| **外部依赖 Equippable Item Icons（原版直接无法加载）** | 上游 `MiniSuitMono` 的字段类型是 `EquippableItemIcons.API.ActivatedEquippableItem`，整个 HUD 图标/按键/充能都委托给第三方库 `EquippableItemIcons.dll`；但上游压缩包里并没有附带这个 DLL，当前游戏也没装。真实环境下加载 `MiniSuitMono` 会抛 `TypeLoadException`（找不到 `EquippableItemIcons` 程序集），整个模组在 `Player.Awake` 补丁处失效 | 移除该依赖，把上游实际用到的子集**内联重写**进 `MiniSuitMono`：在 `uGUI.main.quickSlots` 下创建 `uGUI_ItemIcon`（前景/背景同用 `MiniSuitIconRotate.png`、`Blending.AlphaBlend`、`FillMethod.Vertical`、倒置 `(0,180,180)`）、快捷栏右侧定位、装备检测（`Equipment.GetCount`）、开关键与 `Player.GetMode()`/PDA/光标条件、充能/消耗/自动关闭、激活音效、`_FillValue` 竖向填充（`-50 ~ 60`）。行为参数与上游库默认值一致（含 `iconSizeScale = 1`、`SoundsActive = true`） |
| **私有成员访问（真实程序集编译需要）** | 上游库依赖 publicized 程序集直接访问 `uGUI_QuickSlots.icons` / `.target` / `.GetPosition(int)`、`uGUI_ItemIcon.foreground` / `.background`、`Player.mode` | 改为静态缓存的 `AccessTools.Field` / `AccessTools.Method` 反射访问（`uGUI_QuickSlots` / `uGUI_ItemIcon` 每 5 帧才读一次位置；前景/背景在创建图标时取一次并缓存）；`player.mode` 改用公开的 `Player.GetMode()` |
| **图标贴图重复读盘** | 上游字段初始化器加载一次 `MiniSuitIconRotate.png`，`Awake` 里又 `LoadSpriteFromFile` 同一文件一次；文件缺失时 `ImageUtils` 返回 `null` 会在设置图标时 NRE | 改为懒加载一次并缓存（`spriteLoadAttempted`），失败后不再重复读盘/刷错误，图标不可用时缩小时逻辑仍继续工作 |
| **图标创建时机 / 生命周期** | 上游在 `Player.Awake` 里让 EII 立即访问 `uGUI.main.quickSlots`（此时 `uGUI.main` 可能还没就绪 → NRE）；EII 的静态注册表在玩家销毁后仍保留图标并在 `UpdatePositions` 里用旧图标重建容器（重新读档/新游戏会留下“复活”的幽灵图标） | 图标延迟到首次装备且 `uGUI.main.quickSlots` 就绪时创建，每帧安全重试；`OnDestroy` 销毁容器并清理引用，同时若仍处于激活态则恢复 `localScale = 1` |
| **补丁 / 注册异常隔离** | 上游 `Harmony.PatchAll(assembly)` 与 `MiniSuitItem.Patch()` 都没有 `try/catch`，任一失败会中断 `Awake`，后续逻辑不执行 | 按补丁类逐个 `CreateClassProcessor(type).Patch()` + 单类 `try/catch`（失败只记一条 `LogError`，其它补丁继续）；`MiniSuitItem.Patch()` 单独 `try/catch`；`PlayerPatch.Postfix` 判空 `__instance` |
| **空引用保护** | `Activate`/`Deactivate` 直接访问 `player.transform`；上游库 `CanActivateDefault` 直接 `player.GetPDA().isOpen` | `player`、`PDA` 判空；`IsEquipped` 判空 `Inventory.main` / `equipment`；`QMod.config` 判空；`KeyCode.None` 不调用 `Input.GetKeyDown` |
| **每帧材质写入** | 上游库每帧无条件对前景/背景材质 `SetFloat(_FillValue, ...)` | 记录上次填充值，仅当充能变化导致填充值改变时才写材质（满充能/静止时不再每帧写入）；仍每帧 `SetProgress(0, FillMethod.Vertical)`（内部已是幂等） |
| **日志 / 版本检测** | 上游正文没有版本/更新/游戏版本检测代码，也没有除启动日志外的刷屏日志；启动时打印 `Patching EldritchCarMaker_MiniatureSuit` 与 `Patched successfully!` 两条 `LogInfo`。附带依赖 EII 自身另有多条 `LogInfo`（`Recieved HudItemIcon`、`Finished setup of ...` 等） | 删除两条启动日志，只保留 1 行 `Miniature Suit 1.0.0 loaded.`；失败时保留 `LogError`。**上游没有版本检测逻辑，无版本检测可删**；EII 的日志随依赖一起去掉 |
| **依赖声明缺失** | 上游 `QMod` 没有 `[BepInDependency]`（也不声明 EII），只靠加载顺序 | 补上 `[BepInDependency("com.snmodding.nautilus", HardDependency)]` 与 `[BepInProcess("Subnautica.exe")]`；不再需要 EII |
| **版本号不一致** | 压缩包 `1.0.0`、`AssemblyVersion`/`FileVersion` 都是 `1.0.0.0`，但 DLL 内 `[BepInPlugin]` 写 `1.0.1` | 统一为上游包版本 **1.0.0**：`[BepInPlugin]`、csproj `<Version>`、`AssemblyInfo`、`package.py`、release 文件名一致 |
| **枚举魔数改写为枚举名** | 反编译为 `(TechType)522/34/3/66`、`(EquipmentType)3`、`(TechGroup)2`、`(TechCategory)6`、`(CraftTree.Type)1`、`(KeyCode)102`、`(TextureFormat)25` | 改为 `TechType.ReinforcedDiveSuit` / `AdvancedWiringKit` / `FiberMesh` / `PrecursorIonCrystal`、`EquipmentType.Body`、`TechGroup.Personal`、`TechCategory.Equipment`、`CraftTree.Type.Fabricator`、`KeyCode.F`、`TextureFormat.BC7`（已对照当前游戏程序集数值完全一致：522 / 34 / 3 / 66 / 3 / 2 / 6 / 1 / 102 / 25） |
| **本地化（新增）** | 物品与选项全英文，没有 `language/` | 新增 `language/Chinese (Simplified).json` + `English.json`（各 5 条，键一致）、`Localization.cs`、`OptionsLocalization.cs`（`AddHeading` / `AddToggleOption` / `AddSliderOption` / `AssignTooltip` 补丁） |

**没动的**：

- 玩法核心数值：缩小倍数 **0.5**、恢复 `Vector3.one`；`CloneTemplate` 来源 `TechType.ReinforcedDiveSuit`；物品 ClassID `MiniSuitItem`、英文名/说明文本；物品栏 2×2；装备槽 `Body`；配方（高级接线盒 1 + 纤维布 2 + 离子晶体 1，产出 1）；Fabricator → Personal → Equipment；解锁前置 `PrecursorIonCrystal × 1`；PDA 分类 Personal/Equipment。
- HUD / 充能参数（均为 EII 默认值）：`MaxCharge 100`、`ChargeRate 20/s`、`DrainRate 5/s`、初始充能 0、`MinIconFill -50`、`MaxIconFill 60`、`iconSizeScale 1`、图标倒置 `(0, 180, 180)`、快捷栏右侧偏移 `+10`、激活音效 `event:/sub/cyclops/install_mod`、无关闭音效、仅玩家 `QuickSlots` 目标时显示。
- 配置字段名 `MiniSuitKey`、默认 `KeyCode.F`、`[Menu("Miniature Suit")]`、`[Keybind]` 特性（保留，虽然 Nautilus pre.56 不再渲染控件）。
- 插件 GUID `EldritchCarMaker.MiniatureSuit`、插件名 `Miniature Suit`、程序集名 `MiniatureSuit`、Harmony ID `EldritchCarMaker_MiniatureSuit`、命名空间与 5 个业务类型（`QMod`、`Config`、`MiniSuitItem`、`MiniSuitMono`、`Patches.PlayerPatch`）、`AssemblyInfo` 的 Guid `c825b15d-a3b7-4137-b503-94a4fbe17cc3`。
- 贴图二进制未改动（`Assets/minisuititem.png` 8848 字节、`Assets/minisuiticonrotate.png` 9715 字节，原文件名原样打包）。
- 上游没有 `Configurations/*.json`、没有 Mods 开关/滑块，本版也没有新增；除 `language/` 外无其它语言文件。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 外部库依赖 | 依赖 `EquippableItemIcons.dll`（未随包分发） | 不依赖；HUD 图标/按键/充能内联在 `MiniSuitMono` |
| 私有成员访问 | publicized 程序集直接访问（EII 库内） | 缓存的 `AccessTools` 反射 + 公开 `Player.GetMode()` |
| 私有字段 / 图标加载 | `Awake`+字段初始化器读盘两次；`uGUI.main` 未就绪会 NRE | 懒加载一次并缓存；`uGUI` 就绪后按需创建图标，失败安全回退 |
| 生命周期 | 销毁后静态注册表仍保留图标并重建容器 | `OnDestroy` 清理容器与引用、恢复缩放；不保留静态图标表 |
| 补丁 / 注册 | `PatchAll` 无保护 | 逐类 try/catch + 注册 try/catch + 单行错误日志 |
| 每帧材质写入 | 每帧无条件 `SetFloat` | 仅填充值变化时写入 |
| 日志 | 2 条启动 `LogInfo`（另有 EII 的日志） | 1 条 `Miniature Suit 1.0.0 loaded.`，仅失败时 `LogError` |
| 版本检测 | 无（不存在此类代码） | 无；未新增 |
| 依赖声明 | 无 `BepInDependency` | `BepInDependency("com.snmodding.nautilus", HardDependency)` + `BepInProcess` |
| 版本号 | DLL 内 `1.0.1`，包与程序集 `1.0.0` | 全部统一为 `1.0.0` |
| 枚举魔数 | 数字强转 | 语义枚举名（数值核对一致） |
| 本地化 | 仅英文，无 `language/` | 简体中文 + 英文键表，物品名/说明与 Mods 标题汉化 |
| 打包目录 | `Plugins/MiniatureSuit/` | zip 根目录 `MiniatureSuit/`（DLL 名不变，资源原样） |

## 类型对比

`ilspycmd -l c` 旧 / 新对比：

- 只在旧版：全部为编译器生成的 polyfill 特性/类型（`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Index/Range` 内嵌 ThrowHelper/HashHelpers、`System.Runtime.Versioning.RequiresPreviewFeaturesAttribute`），允许。
- 只在新版：`MiniatureSuit.Localization`（语言加载/翻译）与 4 个选项本地化补丁类 `MiniatureSuit.AddHeading_Localize`、`AddToggleOption_Localize`、`AddSliderOption_Localize`、`AssignTooltip_Localize`（均为新增辅助类型）。
- 业务类型一一对应：`MiniatureSuit.QMod`、`MiniatureSuit.Config`、`MiniatureSuit.MiniSuitItem`、`MiniatureSuit.MiniSuitMono`、`MiniatureSuit.Patches.PlayerPatch`。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖：配置 / Mods 选项 / 物品与配方注册 / 语言注册）
- 游戏运行库（不随包分发，仅编译期引用，`Private=false`）：`Assembly-CSharp`、`Assembly-CSharp-firstpass`（`ShaderPropertyID`、`FMODAsset`、`Radical.EnsureComponent`）、`UnityEngine`、`UnityEngine.CoreModule`、`UnityEngine.UIModule`、`UnityEngine.UI`、`UnityEngine.InputLegacyModule`、`Unity.Addressables`、`Newtonsoft.Json`、`BepInEx`、`0Harmony`
- **不再需要** Equippable Item Icons

## 目录

- `src/MiniatureSuit/`：源码 + csproj + `language/`
  - `QMod.cs`：BepInEx 入口（注册配置、本地化、逐类补丁、注册物品、单行加载日志）
  - `Config.cs`：`ConfigFile` 选项定义（`[Menu("Miniature Suit")]` + `[Keybind] MiniSuitKey = KeyCode.F`）
  - `MiniSuitItem.cs`：物品/配方/解锁/装备槽注册与图标加载
  - `MiniSuitMono.cs`：玩家组件（缩小/恢复 + 内联 HUD 图标、开关、充能、填充、音效）
  - `Patches/PlayerPatch.cs`：`Player.Awake` 后缀挂载 `MiniSuitMono`
  - `Localization.cs`：`language/*.json` 注册（跳过 English）与按语言懒加载翻译
  - `OptionsLocalization.cs`：Nautilus 选项标签 / tooltip 汉化补丁
  - `Properties/AssemblyInfo.cs`：程序集信息
  - `language/English.json`、`language/Chinese (Simplified).json`
  - `MiniatureSuit.csproj`
- `work/package.py`：打包脚本（DLL + `work/original/.../Assets` 原样复制 + language + LICENSE）；`work/original/`、`work/decompiled/`、`work/gamecls/`、`work/out/`、`t1.txt`、`t2.txt` 不入库。

## 打包产物

`release/微缩套装_Nautilus_v1.0.0.zip`（**28,708 字节**，zip MD5 `52e0c43453dcf0ebd31d2d6c5917f7c5`），解压后为 `MiniatureSuit/`：

```
MiniatureSuit/Assets/minisuiticonrotate.png   (9,715 B)
MiniatureSuit/Assets/minisuititem.png         (8,848 B)
MiniatureSuit/language/Chinese (Simplified).json
MiniatureSuit/language/English.json
MiniatureSuit/LICENSE.txt
MiniatureSuit/MiniatureSuit.dll               (18,432 B, MD5 a6d4d7349cacda3062a6faffd9bb5f84)
```

## 验证与说明

- `dotnet build -c Release`（net472，真实游戏程序集引用）：**0 错误 0 警告**。
- 类型对比通过（见上）；C# 源码 0 个中文字符串；两个语言文件各 5 条、键完全一致。
- 按任务要求**未部署到游戏目录、未实机运行**。进游戏后建议确认：获得第一个离子晶体时解锁「微缩套装」蓝图（Fabricator → Personal → Equipment，材料高级接线盒 ×1 + 纤维布 ×2 + 离子晶体 ×1）；制作并装入身体槽后快捷栏右侧出现圆形图标；按 F 变半尺寸、再按恢复；持续约 20 秒后自动恢复；按 F 期间图标从上往下消耗充能；卸下/死亡/载具中不显示，图标在载具快捷栏不出现；中文客户端物品名、说明与 Mods 页标题（微缩套装）显示中文；打开 Mods 页会看到 Nautilus 自身的一条 `Failed to add ModKeybindOption with id MiniSuitKey to Miniature Suit` 警告（当前 Nautilus 已不支持键位控件，非本模组异常）；改 `BepInEx/config/MiniatureSuit/config.json` 的 `MiniSuitKey` 后重启可换键。
