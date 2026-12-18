# 栖息地建造器（Habitat Builder）

《深海迷航》模组：新增一把**栖息地建造枪（Habitat Builder）**，使用 Terraformer 的模型与动画，但功能与原版建造枪（`BuilderTool`）完全一致——可建造、拆除基地设施并消耗手持工具的电量。原版建造枪不会被替换，可以同时在两种建造枪之间分别限制可用的标签页与蓝图。

> 来源：反编译自 Nexus 成品 `Habitat Builder 1.2.0`（`TrfHabitatBuilder.dll`），并对照作者仓库 `zorgesho/SubnauticaMods` 的 `TrfHabitatBuilder` 同版本源码，按当前真实游戏程序集（`Assembly-CSharp`、`Assembly-CSharp-firstpass`、BepInEx、Nautilus）重新编译。  
> 作者：**zorgesho**；版本 **1.2.0**；程序集 `TrfHabitatBuilder.dll`；插件 GUID `com.zorgesho.trfhabitatbuilder`。  
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── TrfHabitatBuilder/
    ├── TrfHabitatBuilder.dll
    ├── Assets/
    │   └── trfbuilder.png
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

前置：**Nautilus**（以及 BepInEx）。插件目录内没有任何 `Configurations/*.json` 或旧 `config.json`；配置文件由 BepInEx 生成在 `BepInEx/config/com.zorgesho.trfhabitatbuilder.cfg`，Mods 选项页里有 6 个常用开关/滑块，列表类设置直接在 cfg 里编辑（与上游编辑 `config.json` 的方式对应）。

## 玩法与参数

### 物品

| 项 | 值 |
|---|---|
| TechType / ClassID | `TrfBuilder` |
| 名称 / 描述 | 与上游一致：复制原版建造枪的文本。英文 `Habitat builder` / `Fabricates habitat compartments and appliances from raw materials.`；简体中文 `建造枪` / `可用于建设基地和基地设施的工具。` |
| 图标 | `Assets/trfbuilder.png`（原包图标，256×256） |
| 模型与动画 | 复用原版 `Terraformer`（`TechType.Terraformer`）预制体与 `terraformer_anim` 动画控制器，挂上 `BuilderTool` + `TrfBuilderControl` |
| 音效 | 建造循环音取自 Terraformer 的 `placeLoopSound`；完成音取自原版 `Builder` 的 `BuilderTool.completeSound` |
| 物品栏尺寸 | 默认沿用自定义物品默认尺寸；`bigInInventory=true` 时为 2×2 |
| 装备槽 | 手部 `EquipmentType.Hand`（Nautilus 自动设置 `QuickSlotType.Selectable`） |
| 电量 | 使用 `EnergyMixin` 电池；建造/拆除每秒耗电 `powerConsumption`，默认 `0.5`（与原版建造枪相同） |

### 解锁条件

- **开局直接解锁**（Nautilus `PrefabInfo.WithTechType(..., unlockAtStart: true)`，对应上游 `KnownTechHandler.UnlockOnStart`）。不需要扫描碎片、没有前置 TechType。

### 制作位置与配方

- 制作站：**制造机（Fabricator）→ Personal（个人）→ Tools（工具）**。
- 制作时间 7 秒，产出 1 个。
- 配方（与上游一致）：

| 材料 | 数量 |
|---|---|
| 电脑芯片 `ComputerChip` | 1 |
| 接线套件 `WiringKit` | 1 |
| 电池 `Battery` | 1 |

- PDA 蓝图分组：`TechGroup.Personal` / `TechCategory.Tools`，排在 `Flare` 之后（与上游 `addToGroup(Personal, Tools, Flare)` 一致）。
- 说明：Nautilus 的 `CraftingGadget` 只支持把节点追加到目标标签页末尾，因此 Fabricator 列表里新建造枪位于 Tools 标签页**末尾**；上游通过自定义插入排在 `Flare` 之后。仅列表顺序不同。

### 操作与动画

- 手持时右键打开建造菜单、左键建造、`Deconstruct` 键拆除、耗电与提示等全部走原版 `BuilderTool` 逻辑。
- `QuickSlots.SetAnimationState` 收到 `trfbuilder` 时改为播放 `terraformer` 手臂动画。
- `TrfBuilderControl` 接管 `BuilderTool.LateUpdate`：驱动 `terraformer_anim` 状态机、3 条建造光束（从原版建造枪的 `beamRight` 复制，位置在 Terraformer 头部骨骼）、循环音效；`slowLoopAnim` 开启时把 `terF_use_open_panel_loop` 状态速度减半。

### 标签页索引（`limitBlueprints` 用）

`lockedTabs*` 使用从 0 开始的标签页索引，顺序与当前游戏 `uGUI_BuilderMenu.groups` 一致：

| 索引 | 标签页 |
|---|---|
| 0 | Base Pieces（基地部件） |
| 1 | Exterior Modules（外部模块） |
| 2 | Interior Pieces（室内部件） |
| 3 | Interior Modules（室内模块） |
| 4 | Miscellaneous（杂项） |

`lockedBlueprints*` 使用 TechType 枚举名（逗号分隔，不区分大小写），例如 `ThermalPlant,BaseWaterPark`；也支持 Nautilus 自定义 TechType 名。

## 配置项（Mods 选项页 + cfg 键）

BepInEx cfg 段名：`Habitat Builder`。键名沿用上游 `config.json` 字段名（嵌套列表拉平为 4 个字符串键）。

| cfg 键 | 默认值 | 范围 / 格式 | 选项页 | 说明 |
|---|---|---|---|---|
| `bigInInventory` | `false` | 开/关 | 开关 | 新建造枪在背包中占 2×2 格；**需要重启游戏** |
| `removeVanillaBuilder` | `false` | 开/关 | 开关 | 从制作菜单隐藏原版建造枪（已制作的不会删除）；**需要重启游戏** |
| `slowLoopAnim` | `false` | 开/关 | 开关 | 减慢旋转循环动画（`terF_use_open_panel_loop` 速度 ×0.5）；运行时生效 |
| `powerConsumption` | `0.5` | cfg 0–5，滑块步长 0.1，格式 `{0:F1}` | 滑块 | 建造/拆除每秒耗电量（原版 0.5）；运行时生效 |
| `limitBlueprints` | `false` | 开/关 | 开关 | 启用 `lockedTabs*` / `lockedBlueprints*` 限制；运行时生效 |
| `tabLockFix` | `true` | 开/关 | 开关 | 禁止用快捷键/手柄切到被锁定的标签页（需 `limitBlueprints`） |
| `lockedTabsTrfBuilder` | `3,4` | 0–4 索引，逗号分隔 | 仅 cfg | 新建造枪锁定的标签页（默认锁 Interior Modules、Miscellaneous） |
| `lockedTabsVanillaBuilder` | `0` | 0–4 索引，逗号分隔 | 仅 cfg | 原版建造枪锁定的标签页（默认锁 Base Pieces） |
| `lockedBlueprintsTrfBuilder` | `""`（空） | TechType 名，逗号分隔 | 仅 cfg | 新建造枪锁定的蓝图（默认不锁） |
| `lockedBlueprintsVanillaBuilder` | `ThermalPlant,BaseFiltrationMachine,BaseBioReactor,BaseNuclearReactor,BaseWaterPark` | TechType 名，逗号分隔 | 仅 cfg | 原版建造枪锁定的蓝图 |

- 校验：与上游一致，如果任一建造枪的 `lockedTabs*` 把 0–4 全部锁上，会强制关闭 `limitBlueprints` 并写一条警告日志。
- 锁定效果：标签页图标变暗（`OnLock`）且 `manager=null` 不可点；蓝图图标灰显（`SetChroma(0)`）且 `manager=null` 不可点。与上游一致。
- 旧版 `config.json` 不会自动迁移（格式/位置不同）；首次启动会生成 BepInEx 默认 cfg。

## 修掉的 bug / 清理

1. **移除版本检测与刷屏日志**：上游 `Common.Mod.init` 读取 `mod.json`，启动 15–75 秒后起后台线程用 `WebClient` 拉取 `mod.SN.json` 做更新检查（写 `latest-version.txt`），并通过 `MainMenuMessages` 的 transpiler 往主菜单塞红字提示；`Common.Debug`（MaterialDumper/ObjectDumper/PersistentScreenMessages/Profiler）、`SimpleJSON`、`VersionChecker`、`ConfigReloader`、`PersistentConsoleCommands`（`setcfgvar`/`getcfgvar` 调试控制台命令）全部随旧框架一起移除。本版只保留启动 1 条日志与语言注册 1 条日志；源码里上游的 `anim: ... onScreen().logDbg()` 在 Release 构建中已被条件编译剔除，本版也不再包含任何每帧调试输出。
2. **`uGUI_BuilderMenu.UpdateItems` 转译器失效**：当前游戏 `UpdateItems` 的 IL 已变化（现在以 5 个参数调用 `iconGrid.AddItem(id, sprite, background, locked, index)`，局部变量与分支都和 2020 年不同），上游按 `Stloc_S 4` / `Ceq` 偏移插桩的 transpiler 不再匹配。本版改为 `Postfix`：在 `UpdateItems` 结束后遍历 `items`，把被锁蓝图对应的图标 `SetChroma(0)` 并 `manager=null`，效果与上游一致，且不依赖 IL 细节。
3. **`TrfBuilderControl` 空引用与首帧时序**：
   - `setBeamsActive` / `updateBeams` 在 `init` 协程完成前访问 `cbeams[i]`（全为 null）会 NRE → 全部判空。
   - `AnimationHelper.animSpeeds` 原先只在 `init` 协程里初始化，`LateUpdate` 若先于协程运行会 NRE → `Awake` 里就初始化，`getAnimSpeed` 也做空保护。
   - 光束/动画根节点、`beamRight` 子物体按旧硬编码路径找不到时不再直接抛异常，改为路径查找 + 递归按名回退，并只打一条警告；`animator` 为空时跳过动画但仍可建造/拆除。
   - `ConstructionBeam.update` 对零向量跳过 `Quaternion.LookRotation`，避免日志刷 "Look rotation viewing vector is zero"。
4. **收起工具时建造音效可能卡住**：上游对 TrfBuilder 同时跳过了 `BuilderTool.OnDisable`；当前版本 `OnDisable` 只做 `buildSound.Stop()`，跳过会导致建造中途收起工具时循环音不停。本版只在 `buildSound == null` 时跳过，正常情况让原版 `OnDisable` 停止音效。
5. **当前游戏已删除 `BuilderTool.UpdateText()`**：`PlayerTool` 不再有该方法（`GetCustomUseText` 已改为动态计算），`TrfBuilderControl.Start` 里的调用已移除。
6. **当前游戏私有成员适配**：
   - `BuilderTool.isConstructing` / `constructable` 改为 `AccessTools.FieldRefAccess`（每帧读取，编译成委托，无反射开销）。
   - `uGUI_Toolbar.icons`、`uGUI_BuilderMenu.singleton` / `items`、`SetCurrentTab` / `UpdateItems` 改为启动时缓存 `FieldInfo` / `MethodInfo`。
   - `QuickSlots.SetAnimationState` 是私有方法：改为 Harmony 前缀把 `toolName` 参数从 `trfbuilder` 改写为 `terraformer`（`ref` 参数写回），不再直接调用私有方法。
   - `BuilderTool.Start` / `OnDisable` / `LateUpdate` 都是私有方法，补丁按字符串名匹配。
7. **Prefab 生成时序**：当前 `PlayerTool.Awake` 会把 `rightHandIKTarget` 等缓存为 `saved*` 字段。本版在克隆 Terraformer 预制体后先 `SetActive(false)` 再 `AddComponent<BuilderTool>()` 并复制 8 个 IK/拾取字段，保证激活时 `Awake` 缓存到的是复制后的值（否则首次手持时 IK 会被还原成 null）。
8. **配置热更新安全**：上游 `UpdateBuilderPanel` 在配置变更时无条件调用 `uGUI_BuilderMenu.singleton.UpdateItems()`，在主菜单（建造菜单单例尚未创建）改配置会 NRE；本版判空。`powerConsumption` 与 `slowLoopAnim` 现在运行时实时生效，`limitBlueprints` / `tabLockFix` / 锁定列表变更会立即刷新已打开的建造菜单。
9. **解锁/装备适配**：Nautilus `PrefabInfo.WithTechType(..., unlockAtStart: true)` 取代 `KnownTechHandler.UnlockOnStart`；`SetEquipment(EquipmentType.Hand)` 会按 Nautilus 约定把 `QuickSlotType` 设为 `Selectable`（上游只设了 `EquipmentType`，当前游戏手柄快捷栏导航需要 `Selectable`）。
10. **汉化**：新增 `language/Chinese (Simplified).json` 与 `language/English.json`（仅作键表，不注册进 Nautilus English 行）；物品名/描述在英文与简体中文下与上游复制原版建造枪文本的结果一致；Mods 选项标题、标签、tooltip 全部中文。其他语言回退到英文（上游是运行时复制原版建造枪在任意语言下的文本）。

## 与上游 1.2.0 的差异

| 类别 | 上游 | 本版 | 原因 |
|---|---|---|---|
| 加载框架 | QModManager + SMLHelper 2.9 + 作者共享库 `Common`（`mod.json` + `Main.patch()` 入口） | BepInEx `BaseUnityPlugin` + Nautilus | 当前游戏环境只有 BepInEx + Nautilus |
| 版本检测 / 更新检查 | 读 `mod.json`，后台 `WebClient` 拉取 `mod.SN.json`，主菜单红字提示 | 全部移除 | 规则要求移除版本检测；离线/隐私更好，不再起线程与改写主菜单 UI |
| 配置 | 插件目录 `config.json`（Newtonsoft，`Common.Configuration.Config`）+ 控制台 `setcfgvar`/`getcfgvar` | `BepInEx/config/com.zorgesho.trfhabitatbuilder.cfg` + Nautilus Mods 选项页 | 仓库交付约定禁止 `Configurations/*.json`，统一 BepInEx cfg |
| 锁定列表格式 | `lockedTabs.trfBuilder` / `lockedTabs.vanillaBuilder` / `lockedBlueprints.*` 嵌套数组 | 4 个逗号分隔字符串 cfg 键（`lockedTabsTrfBuilder` 等） | BepInEx `ConfigEntry` 无 List 类型；字符串语义等价 |
| 锁定标签页/蓝图 | `OptionalPatch` 动态挂载/卸载补丁 + `UpdateItems` transpiler | 补丁常驻，前缀/后缀按配置运行；`UpdateItems` 改 `Postfix` | 当前 `UpdateItems` IL 变化，transpiler 会错位；运行时判断等价 |
| 建造菜单打开补丁 | 补丁静态 `uGUI_BuilderMenu.Show` | 补丁实例 `uGUI_BuilderMenu.Open` | `Show` 仅转调 `Open`，实例方法可直接拿到 `__instance` |
| `BuilderTool.OnDisable` | 对 TrfBuilder 跳过 | 允许运行（仅 `buildSound == null` 时跳过） | 当前 `OnDisable` 只停止循环音，跳过会卡音 |
| `BuilderTool.Start` | 对 TrfBuilder 跳过 | 保留跳过 | TrfBuilder 预制体无 `BuilderTool.bar`，原版 `Start` 会 NRE |
| 建造音/完成音/光束/动画 | 原样 | 原样（参数一致） | 行为基线 |
| 配方 / 解锁 / 分组 / 制作时间 | ComputerChip+WiringKit+Battery，开局解锁，Personal/Tools（Flare 后），7 秒 | 相同 | 行为基线 |
| Fabricator 列表位置 | `Flare` 之后 | Tools 标签页末尾 | Nautilus `CraftingGadget` 只能追加到标签页末尾 |
| 装备槽快捷栏类型 | 只设 `EquipmentType.Hand` | `Hand` + `QuickSlotType.Selectable` | Nautilus `EquipmentGadget` 对手部工具的默认要求 |
| 物品名称/描述 | 运行时复制原版 Builder 的本地化文本（所有语言） | 英文/简体中文写入语言文件（与原版 Builder 对应语言文本一致）；其他语言回退英文 | 语言包外置约定；英文/中文玩家看到的文本与上游一致 |
| 日志 | `Common` 日志/错误弹窗 + 配置创建提示 | 启动 1 条 + 语言注册 1 条 + 必要警告 | 去刷屏 |

**没动的**：Terraformer 模型复用方式、`BuilderTool` 的建造/拆除/耗电/距离逻辑、3 条光束的端口坐标与旋转速度、动画状态速度（idle 1 / panels 3 / loop 1 或 0.5）、默认锁定列表（trfBuilder 锁 3,4；vanillaBuilder 锁 0 与 5 个蓝图）、`tabLockFix` 默认开启、配方与 7 秒制作时间、`powerConsumption` 默认 0.5、`bigInInventory` 默认 false。原因：这些是模组玩法基线，没有复现出问题。

## 旧框架 → 新框架映射（类型对比）

用 `ilspycmd -l c` 对比旧 DLL 与新 DLL：

- 旧版共有 165 个「仅旧版」类型，其中业务类 9 个在新版全部保留：`TrfHabitatBuilder.Main`、`ModConfig`、`TrfBuilder`、`TrfBuilderControl`（含 `ConstructionPoint` / `ConstructionBeam` / `AnimationHelper`）、`BuilderToolPatches`、`LockedTabsPatches`、`UpdateBuilderPanel`、`uGUIBuilderMenu_Show_Patch`、`uGUIBuilderMenu_UpdateItems_Patch`。
- 其余「仅旧版」类型均为 `Common.*` 共享库（约 150 个：`Common.Configuration.*`、`Common.Crafting.*`、`Common.Harmony.*`、`Common.Reflection.*`、`Common.Utils.*`、`Common.Debug.*`、`SimpleJSON` 等）及编译器闭包/迭代器，属于旧框架基础设施，已按上表由 BepInEx / Nautilus / 本版小型辅助类替代或删除。
- 旧版嵌套配置类 `ModConfig.LockedTabs` / `ModConfig.LockedBlueprints` 被拉平为 `ModConfig` 的 4 个 `ConfigEntry<string>` 与解析方法（语义相同）。
- 新版新增辅助类：`GameAccess`（缓存私有成员反射与 FieldRef）、`HabitatBuilderOptions`（Nautilus Mods 选项）、`Localization`（语言包注册与翻译），以及 net472 下 Nautilus `required` 成员所需的 `RequiredMembersPolyfill`。

| 旧框架 | 新框架 |
|---|---|
| `SMLHelper.V2.Assets.ModPrefab` / `ModPrefabCache` | Nautilus `CustomPrefab` + `PrefabInfo.WithTechType` + `SetGameObject` |
| `SMLHelper.V2.Handlers.TechTypeHandler.AddTechType` | Nautilus `PrefabInfo.WithTechType` / `EnumHandler.AddEntry<TechType>` |
| `SMLHelper.V2.Handlers.CraftDataHandler.*` | Nautilus `CraftDataHandler.*`（`SetRecipeData`、`SetEquipmentType`、`SetItemSize`、`SetCraftingTime`、`AddToGroup`、`RemoveFromGroup`） |
| `SMLHelper.V2.Handlers.CraftTreeHandler.*` | Nautilus `CraftingGadget` / `CraftTreeHandler.RemoveNode` |
| `SMLHelper.V2.Handlers.KnownTechHandler.UnlockOnStart` | `PrefabInfo.WithTechType(..., unlockAtStart: true)` |
| `SMLHelper.V2.Handlers.LanguageHandler.SetLanguageLine` + `LanguageHelper.substituteString` | Nautilus `LanguageHandler.RegisterLocalization` + `PrefabInfo.WithTechType` 英文行 |
| `Common.Configuration.Config`（`config.json`） | BepInEx `ConfigFile` + Nautilus `ModOptions` |
| `Common.Harmony.*`（Harmony 1、`OptionalPatches`、`CIHelper`） | HarmonyLib 2 `[HarmonyPatch]` / `Harmony.CreateAndPatchAll`（`try/catch` 保护） |
| `Common.Mod`（`mod.json`、版本检查、主菜单消息） | 移除（BepInEx 插件元数据 `[BepInPlugin]` / `[BepInDependency]`） |
| `Common.PersistentConsoleCommands` / `CfgVarBinder` | 移除（改用 Mods 选项页） |
| `Common.Debug.*` / `SimpleJSON` / `VersionChecker` / `ConfigReloader` | 移除（死代码/旧框架设施） |

## 目录

```
TrfHabitatBuilder/
├── README.md
├── src/TrfHabitatBuilder/
│   ├── TrfHabitatBuilder.csproj
│   ├── Properties/AssemblyInfo.cs
│   ├── Main.cs                  BepInPlugin 入口
│   ├── ModConfig.cs             BepInEx cfg 绑定、列表解析与校验
│   ├── Options.cs               Nautilus Mods 选项页（中文标签/tooltip）
│   ├── Localization.cs          注册 language/*.json（跳过 English.json）
│   ├── GameAccess.cs            私有成员缓存（FieldRef / FieldInfo / MethodInfo）
│   ├── TrfBuilder.cs            新工具注册、配方、Prefab 工厂
│   ├── TrfBuilderControl.cs     模型动画 / 建造光束 / 音效
│   ├── UpdateBuilderPanel.cs    配置变更刷新建造菜单
│   ├── Patches/                 BuilderTool / 建造菜单 / 标签页补丁
│   ├── RequiredMembersPolyfill.cs
│   ├── assets/trfbuilder.png
│   └── language/{English,Chinese (Simplified)}.json
└── work/
    ├── package.py               打包脚本（DLL + Assets + language + LICENSE）
    ├── original/                原包解压（不入库）
    ├── decompiled/              旧 DLL 反编译（不入库）
    ├── ghsrc/                   作者同版本源码参考（不入库）
    ├── gamecls/                 当前游戏类型反编译参考（不入库）
    └── t1.txt / t2.txt          旧/新类型清单（不入库）
```

## 未实机验证说明

按任务规则本次**未部署到游戏**，没有实机日志。代码中对当前游戏 `Assembly-CSharp` 的类型、方法签名、私有字段名（`BuilderTool.isConstructing` / `constructable`、`uGUI_Toolbar.icons`、`uGUI_BuilderMenu.singleton` / `items` / `SetCurrentTab` / `UpdateItems`、`PlayerTool` 的 IK 字段等）均已逐个反编译核对；Terraformer 与 Builder 预制体的子节点路径（`terraformer_anim/.../head_jnt`、`builder/builder_FP/.../beamRight`）无法离线读取，已加递归按名回退与缺失警告。
