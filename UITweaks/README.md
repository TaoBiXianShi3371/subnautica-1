# UI Tweaks（界面微调）

《深海迷航》综合界面/操作优化模组：批量制作（滚轮改制作数量）、PDA 调整（标签页热键 / 物品计数 / 清通知 / 信标开关按钮）、储物优化（一体化悬停操作 / 内容与空槽提示 / 多行标签 / 自动命名）、背包内重命名信标、建造菜单热键、读档按钮显示槽位 ID、加载时隐藏消息。

> 来源：上游作者 [zorgesho/SubnauticaMods](https://github.com/zorgesho/SubnauticaMods) `master` 分支的 `UITweaks/` 与 `Common/` 源码（`UITweaks/mod.SN.json` 版本 **1.1.0**，与下载包 `UITweaks-562-1-1-0-1651554991.zip` 的 DLL 版本一致），以反编译 DLL 作行为基线，按当前真实游戏程序集（BepInEx 5.4.23 + Nautilus 1.0.0-pre.56 对应的游戏版本）重新编译。
> 作者：**zorgesho**；版本 **1.1.1**（本版基于上游 1.1.0 重构并修复）；程序集 `UITweaks.dll`；插件 GUID `com.zorgesho.uitweaks`（上游 `mod.json` 是 QModManager 格式没有 GUID，按作者域名拟定）。
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。原 QModManager / SMLHelper 依赖已移除。

## 安装

发布包文件名：`界面微调_Nautilus_v1.1.1.zip`。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── UITweaks/
    ├── UITweaks.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json     # 仅作键表，不注册进 Nautilus（避免覆盖其它模组的中文 TechType 名）
    └── LICENSE.txt
```

删掉旧 QModManager 版的 `QMods/UITweaks/`（含 `mod.json`、`config.json`、`run the game to generate configs`）避免重复加载。本版配置文件由 BepInEx 生成在 `BepInEx/config/com.zorgesho.uitweaks.cfg`；插件目录内没有任何 `config.json` / `Configurations/*.json`。

## 选项

**选项 → Mods → 界面微调**（中文界面下显示中文，标签与 tooltip 由 `language/Chinese (Simplified).json` 提供）。开启父项时子项才会显示（在下次打开选项页时刷新）。

> **1.1.1 默认值变更**：带显示条件的子开关（父项关闭即隐藏的「隐藏选项」，共 12 个：批量制作 3 个 / PDA 调整 4 个 / 储物调整 5 个）默认全部为**关**；顶层父开关 `Bulk crafting` / `PDA tweaks` / `Storage tweaks` 仍默认**开**。BepInEx 不会用新默认值覆盖已有 cfg：如果之前生成过 `BepInEx/config/com.zorgesho.uitweaks.cfg`，请删除该文件重新生成，或手动把对应项改为 `false`。

### 批量制作（Bulk crafting）

| 选项 | 默认 | 说明 |
|---|---|---|
| Bulk crafting（批量制作） | 开 | 在制作配方提示上用鼠标滚轮更改制作数量 |
| Change craft duration（更改制作耗时） | 关 | 按制作数量倍增制作耗时 |
| Change power consumption（更改耗电量） | 关 | 按制作数量额外消耗电力（每多 1 个多耗 5 点，与上游一致） |
| Faster animations for the items（加快物品飞入动画） | 关 | 制作材料与成品进出背包的飞行动画按队列长度加快（上限 3 秒 / 队列数） |

- 悬停工作台/制造机配方图标时滚动滚轮，最多可调到当前材料与电力允许的最大数量（装了 EasyCraft 时用 EasyCraft 的可用数量统计）。
- 选中数量后标题与材料列表按 Nautilus `RecipeData` 临时改写，制作/取走/关闭提示后恢复原配方；制作站为 `CraftTree.Type.Constructor` 时不生效（沿用上游逻辑）。
- 配方 `craftAmount == 0`（只产出副产物/关联物品）时保留原版的关联物品行为并压住主产物数量（与上游一致）。

### PDA 调整（PDA tweaks）

| 选项 | 默认 | 说明 |
|---|---|---|
| PDA tweaks（PDA 调整） | 开 | 下面几项的父开关 |
| Toggles for beacons（信标开关按钮） | 关 | 在信标管理器 Tab 加按颜色开关信标/信号的按钮 |
| Allow to clear notifications（允许清除通知） | 关 | 右键 PDA 标签页按钮清除该组通知 |
| Tab hotkeys（标签页快捷键） | 关 | 用 1-6 键（可改）切换 PDA 标签页；鼠标悬停在可绑定的背包物品上时不抢数字键 |
| Show item count（显示物品数量） | 关 | 在 PDA 标签页提示中显示该页数量（百科条数 / 蓝图数 / 信标数 / 通知目标数） |

- 信标开关按钮：按 cfg 里的 `Primary/Secondary/Tertiary ping type`（默认 `Beacon` / `Signal` / `MapRoomCamera`）给已有颜色的信标类型各生成 5 个颜色开关（三级类型 1 个总开关）。关闭某颜色后该颜色的信标在管理器里置灰、不可点，点「全部显示/全部隐藏」会跳过它；装了 SubnauticaMap 时同步隐藏地图上的对应图标。状态按存档保存在 `[临时存档目录]/UITweaks/pings.json`。
- 清除通知：右键 Tab 清除 `NotificationManager` 中该组的全部通知（当前游戏 `NotificationManager` 的通知表为私有，用缓存反射访问）。
- PDA 标签热键默认 `Alpha1`~`Alpha6` 对应 背包 / 日志（蓝图）/ 信标 / 画廊 / 日志 / 百科；在载具内按热键不会误关 PDA（针对旧版 SlotExtender 的 `TryUseSlotItem` 兼容前缀，类型不存在时自动跳过）。

### 储物调整（Storage tweaks）

| 选项 | 默认 | 范围 | 说明 |
|---|---|---|---|
| Storage tweaks（储物调整） | 开 | 开/关 | 下面几项的父开关 |
| All-in-one actions（一体化操作） | 关 | 开/关 | 悬停储物本体即可执行所有操作：打开（`LeftHand`）、重命名（`RightHand`）、打包/拾取（`AltTool`，小储物柜与行李箱包） |
| Show storage contents info（显示储物内容信息） | 关 | 开/关 | 悬停储物时在副标题显示内容摘要与槽位信息 |
| Max item count shown（最多显示物品数） | 5 | 0~10 | 内容摘要按数量降序最多显示前 N 种；超出时追加「以及其它物品」 |
| Show free slots count（显示空闲槽位数） | 关 | 开/关 | 显示「空闲槽位：x/y」；占满时显示「已满」；容器为空时只显示「空」 |
| Multiline labels（多行标签） | 关 | 开/关 | 允许小型储物柜 / 小储物箱标签换行（适配当前 TMP 文本）；要完全生效请重启到主菜单 |
| Storage auto-naming（储物自动命名） | 关 | 开/关 | 有标签的储物按内容自动改标签（取数量最多的前 N 种物品名）；手动改过的标签不再自动改，删掉标签可恢复自动命名 |
| Max item count for auto-naming（自动命名最多物品数） | 3 | 1~5 | 自动命名时取前 N 种物品 |

- 自动命名过的储物 ID 按存档保存在 `[临时存档目录]/UITweaks/storage-autoname.json`。
- 内容摘要缓存在组件里，只在容器增删物品或修改相关选项时失效重算。
- 装了老版 `Tweaks and Fixes` 时禁用其 `StorageContainer_Patch.OnHandHoverPrefix`（类型不存在自动跳过）。

### 通用（General）

| 选项 | 默认 | 说明 |
|---|---|---|
| Rename beacons in the inventory（在背包中重命名信标） | 开 | 背包里悬停信标按鼠标中键（或 cfg 自定义键）打开重命名输入框；信标提示里显示名称 |
| Hotkeys for builder menu tabs（建造菜单标签页快捷键） | 开 | 建造菜单打开时按 1~5 切换标签页 |
| Show save slot ID（显示存档槽位 ID） | 开 | 读档按钮的存档时长后追加 ` \| <槽位ID>` |
| Hide messages while loading（加载时隐藏消息） | 开 | 加载界面期间忽略 `ErrorMessage.AddError` 弹出的消息 |
| Options spacing（选项间距） | Default | Mods 选项页选项垂直间距：Default=15（应用默认值）、Tight=10、Compact=5 像素 |

### 隐藏 cfg 项（不在 Mods 选项页显示，写在 `BepInEx/config/com.zorgesho.uitweaks.cfg`）

| 段 / 键 | 默认 | 说明 |
|---|---|---|
| `PDA tweaks` / `Primary ping type` | `Beacon` | 第一组信标开关的 PingType（枚举名） |
| `PDA tweaks` / `Secondary ping type` | `Signal` | 第二组信标开关的 PingType |
| `PDA tweaks` / `Tertiary ping type` | `MapRoomCamera` | 第三级单个开关的 PingType |
| `PDA tweaks` / `Tab hotkey: Inventory` 等 6 项 | `Alpha1`~`Alpha6` | 各 PDA 标签页切换键的 `KeyCode` 名称 |
| `PDA tweaks` / `Show hotkeys in tooltips` | `false` | 在 PDA / 建造菜单 tooltip 里显示数字热键提示（上游默认同样隐藏此开关） |
| `General` / `Rename beacon hotkey` | `None` | 背包内重命名信标的按键，`None` 时用鼠标中键 |

### 控制台命令

注册到游戏 `DevConsole`（跨场景保留）：

| 命令 | 参数 | 效果 |
|---|---|---|
| `ui_setpingenabled` | `PingType` 枚举名 / 颜色索引 0~4 或 `-1` / `true|false` | 设置某个信标类型的开关状态（等同点按钮） |
| `ui_setoptionsspacing` | 像素间距（float） | 立即设置 Mods 选项页垂直间距 |

## 修掉的 bug 与清理

### 1. 移除版本检测 / 更新检查与启动副作用

上游 `Common.Mod.init()` 在启动时读取 `mod.json`、删除 `run the game to generate configs` 标记文件、用后台协程访问 `VersionURL` 做在线版本检查并在主菜单推「An update is available」消息；还通过反射调用 QModManager 的 `QModServices.AddCriticalMessage`。本版全部移除：不再读 `mod.json`、不联网、不做版本比较、不写标记文件，也没有 QModManager 提醒（`Common.Mod`、`Common.Utils.VersionChecker`、`Common.Utils.MainMenuMessages`、`Common.Utils.SimpleJSON` 均删除）。

### 2. 去掉刷屏日志与调试设施

- 上游 `Common` 里的调试日志默认都走 `#if DEBUG` 文件日志，但 `logDbg` 在定义 TRACE 的 Release 构建里仍会输出；本版把 `logDbg` 定义为 `[Conditional]` 空方法（编译期直接剔除调用），删除 `Profiler` / `MaterialDumper` / `ObjectDumper` / `PersistentScreenMessages` / 调试控制台命令，只保留错误/警告与一行「Loaded Chinese (Simplified) localization (53 entries)」信息日志。
- 旧 `Common.Debug.assert` 依赖 DEBUG，本版 Release 下为空实现，所有会导致空引用/静默失败的路径改成显式判空。

### 3. 配置系统整体迁移

上游 `Common.Configuration` 是自建 JSON `config.json` + 约 2500 行基于 SMLHelper `ModOptions` 的反射选项框架（hider / slider value / tooltip 注入 / 配置热重载 / 控制台变量绑定 / 属性动作）。当前环境没有 SMLHelper，且交付约定禁止插件目录 JSON 配置：

- `ModConfig` + `Common.Configuration*` 全部替换为 `Settings.cs`：BepInEx `ConfigFile`（`Config.Bind`）+ Nautilus `ModOptions`（`ModToggleOption` / `ModSliderOption` / `ModChoiceOption`）。
- 选项变更事件里更新 cfg 并调用 `HarmonyHelper.updateOptionalPatches()` 动态启停 Harmony 补丁；储物缓存/自动命名/间距等动作由 `Settings.applySideEffects(id)` 直接调用对应静态方法。
- 旧的 hider 改为 `BuildModOptions` 时按当前配置过滤子项（不再实时增删 GameObject，重新打开选项页即刷新）。
- 选项页按平坦列表展示，缩写/歧义标签改为更清晰的 `Max item count shown` / `Max item count for auto-naming`。

### 4. 适配当前游戏 API（2025 UI / TechData 重写）

上游 1.1.0 编译于 2022 年，当前游戏多个 UI 与配方接口已重写，逐项适配：

| 上游写法（旧游戏） | 当前游戏 / 本版 |
|---|---|
| `SMLHelper.V2.Utility.KeyCodeUtils` | 本版 `GameAccess.keyCodeToString`（0-9 映射数字，鼠标键映射 MouseButton*） |
| `TooltipFactory.Recipe(TechType)` + `uGUI_Tooltip` 追加 `Text` 子物体 | 当前 tooltip 改为 `TooltipData`（prefix / postfix / icons）。`TooltipFactory.CraftRecipe(TechType, bool, TooltipData)` 后缀负责生成初始提示并把动作提示追加到 `data.postfix`，不再改 `uGUI_Tooltip` 布局 |
| `uGUI_Tooltip.Awake/Set/OnUpdate/Rebuild` 注入与缩放 | 删除旧 tooltip 标签与重建补丁；`uGUI_Tooltip.Set` 前缀记录当前 `ITooltip`，`uGUI_Tooltip.OnUpdate` 前缀每帧轮询滚轮（仅在配方提示可见时），数量变化后调用 `Set` 重建缓存并刷新显示；后缀检查私有 `visible` / 配方状态并在提示隐藏或切换到非配方提示时恢复配方 |
| `uGUI_PDA.GetToolbarTooltip(int, ref string)`、`OnOpenPDA()` | 当前签名 `GetToolbarTooltip(int, TooltipData)`、`OnOpenPDA(PDATab)`；改后缀写 `data.prefix`，`OnOpenPDA` 后缀无参 |
| `CraftDataHandler.GetTechData` / `CraftData.techData[techType]` | 当前 `TechData` 为 JsonValue 存储；改用 Nautilus `CraftDataHandler.GetRecipeData` / `SetRecipeData(TechType, RecipeData)`，`Common.Crafting.TechInfo` 改与 `Nautilus.Crafting.RecipeData` 互转 |
| `CraftData.GetItemSize` | 当前已移除；改用 `TechData.GetItemSize` |
| `uGUI.FormatButton` | 当前已移除；储物一体化操作直接用 `HandReticle.GetText(text, translate, button)` |
| `StorageLabel` / `UI.Text` 标签 | 当前是 `ColoredLabel` + `uGUI_InputField : TMP_InputField` + `TMP_Text`；多行标签修正、行距/缩放、字符数限制改按 TMP 接口实现 |
| `MainMenuLoadButton.load` 子物体 `Text` | 当前为 `MainMenuLoadButton.saveGameLengthText`（TMP）；直接后缀追加 ` \| slotId` |
| `TooltipFactory.ItemActions/ItemCommons` 需写 `TooltipFactory.WriteAction/WriteDescription` 私有方法 | 保留原私有方法反射调用并带同格式回退；`Beacon.OnPickedUp` 适配当前私有 `OnPickedUp(Pickupable)` |
| `uGUI_PingTab.entries` 为公开 `Dictionary<int,...>` | 当前为私有 `Dictionary<string, uGUI_PingEntry>`；缓存反射访问。当前管理器已无 `ButtonAll` 层级，开关按钮在运行时用 `visibilityToggle` 父节点旁程序化构建（Toggle + Image + uGUI_Icon） |
| `uGUI_PingTab.SetEntriesVisibility` 转译器插指令 | 改为 Harmony 前缀：按交互状态跳过被模组禁用（置灰）的条目并更新「全部显示/隐藏」图标，不依赖 IL 结构 |
| `PingManager.onAdd/onColor/onRemove` 旧委托、`PingManager.Get(int)` | 当前 `OnAdd(PingInstance)` / `OnRemove(string)` / `OnColor(string, Color)`、`Get(string)`；事件订阅与状态哈希逻辑适配当前枚举值（Beacon=6/Signal=7/MapRoomCamera=8） |
| `NotificationManager.notifications/targets` 直接访问 | 当前为私有字段；`GameAccess` 缓存 `FieldInfo` 只读遍历；清除通知改用公开 `NotificationManager.Remove(group,key)` |
| `uGUI_BlueprintsTab.entries` / `uGUI_BlueprintEntry._progress.total` | 当前全部私有/嵌套类型；`GameAccess.blueprintCount` 用缓存反射统计未完成蓝图 |
| `StorageContainer.OnHandHover` 转译器注入 | 改为后缀（内容信息写 `HandReticle.TextType.HandSubscript`，一体化操作写 `Hand` 并调 `processActions`），不再依赖 IL 匹配 `HandReticle.SetIcon` |
| `ItemsContainer._items`、`EventWrapper` 反射事件 | 当前 `ItemsContainer` 公开 `onAddItem/onRemoveItem` 事件与 `GetItemTypes()/GetCount()`，直接订阅与读取 |
| `GameInput.OnBindingsChanged` 反射 | 当前为公开静态事件，直接订阅，并补充 `Language.OnLanguageChanged` 清理操作缓存 |
| `GhostCrafter.powerRelay` 直接访问 | 当前为 `protected`；`AccessTools.FieldRefAccess<GhostCrafter, PowerRelay>` 缓存委托 |
| `uGUI_BuilderMenu.singleton.SetCurrentTab` | 当前为私有静态实例字段/私有方法；在 `Open` 后缀拿 `__instance`，`SetCurrentTab` 反射调用（仅按键时） |
| `uGUI_IconNotifier` 队列 | 当前 `queue` 私有；反射取 `ICollection.Count`，`Play` 后缀计算 interval；开关切换时恢复初始 interval |
| `uGUI_TabbedControlsPanel.tabs` / `SetVisibleTab` | 当前 `SetVisibleTab` 与 `tabs` 均私有；选项间距改走后缀 + 遍历 `tabsContainer` 文本定位 Mods 标签 + 递归找 `Content` 的 `VerticalLayoutGroup` |
| `GameUtils.isLoadingState`（`uGUI._main.loadingBackground.state`） | 当前 `uGUI._main` 私有且 `uGUI_Fader` 没有 `state`；改用 `uGUI.isInitialized ? uGUI.main : null` + `loading.loadingBackground.canvasGroup.alpha > 0` |
| `PersistentConsoleCommands` 动态 AssemblyBuilder 代理 | 改用当前 `DevConsole.RegisterConsoleCommand(string, DevConsole.Callback, ...)` 直接注册并跨场景重注册 |

### 5. 其它改动

- **1.1.1 默认值调整**：所有带显示条件的隐藏子开关默认改为**关**（批量制作：`Change craft duration` / `Change power consumption` / `Faster animations for the items`；PDA 调整：`Toggles for beacons` / `Allow to clear notifications` / `Tab hotkeys` / `Show item count`；储物调整：`All-in-one actions` / `Show storage contents info` / `Show free slots count` / `Multiline labels` / `Storage auto-naming`）。顶层父开关 `Bulk crafting` / `PDA tweaks` / `Storage tweaks` 与滑块数值、通用选项默认值不变。已有 cfg 不会自动改默认值，需删除或手动修改。
- 删除仅 QModManager 可用的旧 `RenameBeacons` 模组合并检测（`Mod.isModEnabled("RenameBeacons")`）；BepInEx 环境下旧 QMM 模组不会共存，选项始终显示。
- 删除上游 Common 中本模组未使用的共享库（`Common.CraftHelper` 的 CraftableObject / PoolCraftableObject / CraftHelper / CraftNodesCustomOrder / PrefabUtils / UnlockTechHelper / PrefabProcessingBlocker、`Common.AssetsHelper`、`Common.UnityDebug`、`Common.Harmony` 的 CIHelper / PatchesValidator / PatchesReport / LazyPatcher 等）。
- 性能/副作用修正：
  - 批量制作**只在数量确实被滚轮改过（>1）时才写回配方**，并在滚回 1 时精确还原原始配方；修复当前 Nautilus `SetRecipeData` 会把每个只是被悬停过的原版配方都变成 `CustomRecipeData` 覆盖项的问题（旧版 `reset()` 无条件恢复）。
  - **1.1.1 修复滚轮批量制作**：旧重建版把滚轮轮询放在 `TooltipFactory.CraftRecipe` 后缀里，并依赖旧输入 API `Input.GetAxis("Mouse ScrollWheel")`；当前游戏 `uGUI_Tooltip` 的显示刷新发生在每帧的 `uGUI_Tooltip.OnUpdate`（`ManagedUpdate.Queue.PreCanvasTooltip`），`Set()` 只负责缓存 `prefix`/`postfix` 字符串。现将滚轮轮询移到 `uGUI_Tooltip.OnUpdate` 前缀：仅当鼠标悬停在可批量制作的配方提示上、`currentCraftAmountMax > 1` 且滚轮方向变化时调用 `changeAmount()`，随后重新调用 `uGUI_Tooltip.Set(当前 ITooltip)` 重建提示数据，使原 `OnUpdate` 在同一帧内刷新标题数量、材料列表和动作提示；轮询失败/异常只记录一次并回退。输入改为优先读取 `UnityEngine.InputSystem.Mouse.current.scroll.ReadValue().y`（游戏使用的 Input System 后端），不可用时回退到旧 `Input.mouseScrollDelta.y`。
  - 内容摘要使用公开 `GetItemTypes/GetCount`，不再反射私有容器字典。
  - PDA 标签热键列表缓存为数组，避免每帧解析配置/分配。
  - 选项变更时按需失效缓存，不每帧扫描对象。

**没动的**：批量制作的数量上限算法（材料 / 电力）、耗电常量 5f、动画间隔上限 3f、储物自动命名取前 N 种并按数量降序、探索/蓝图/百科计数来源、PDA 右键清通知逻辑、按键绑定与 tooltip 的配色和尺寸数值均保持上游行为。

## 与上游 1.1.0 的差异

| 类别 | 上游 1.1.0 | 本版 |
|---|---|---|
| 框架 | QModManager + SMLHelper 2.6（`mod.json`、`Main.patch`） | BepInEx `BaseUnityPlugin` + HarmonyX + Nautilus（`[BepInPlugin]` / `[BepInDependency]`） |
| 配置 | 自建 `config.json` + SMLHelper 选项框架（~2500 行） | BepInEx cfg（`com.zorgesho.uitweaks.cfg`）+ Nautilus Mods 选项页；`Settings.cs` |
| 选项显隐 | 运行时 hider 组件实时隐藏/显示 | 构建选项页时按当前配置过滤子项（收起/展开父项后重开选项页生效） |
| 隐藏选项默认值 | 隐藏子开关默认全部开启 | 1.1.1 起 12 个隐藏子开关默认关闭（顶层父开关保持开启） |
| 语言 | 官方字符串 + 中文靠游戏本体 / 内置 SMLHelper 语言包 | `language/Chinese (Simplified).json`（53 条）+ `English.json` 键表；`English.json` 不注册，游戏字符串经 Nautilus `LanguageHandler` |
| 游戏 API | 2022 年版 UI/Tooltip/RecipeData | 当前游戏版 `TooltipData`、TMP、`TechData` JsonValue → Nautilus `RecipeData`、私有成员反射（见上表） |
| 兼容补丁 | SlotExtender 旧类型 `SlotExtender.SlotExtender.TryUseSlotItem`；SubnauticaMap `Controller.UpdateIcons`；Tweaks and Fixes | 保留同款可选补丁（`CanBeAbsent`）。当前已安装的 SlotExtender 类型已改名，该补丁自动跳过；SubnauticaMap 目标存在且字段匹配 |
| 版本检测/日志 | 启动读 `mod.json` + 联网版本检查 + 调试日志/转储工具 | 全部移除（见「修掉的 bug 与清理」） |
| 代码体量 | 83 个源文件 / 346 个类型（含 Common 全量共享库） | 精简为仅所需的 Common 工具；业务类型一一对应（旧独有仅为被删死代码、替换的配置框架、旧 tooltip 标记/动作类） |

## 目录

- `src/UITweaks/`：源码、`UITweaks.csproj`、`language/`
- `work/`：`package.py`；`original/`（上游原包与 DLL，不入库）、`decompiled/`（反编译基线，不入库）、`ghsrc/`（作者仓库源码与 Nautilus 参考，不入库）
