# Ramune's Workbench（拉穆恩工作台）

《深海迷航》的**可建造工作台**，用于集中制作 RamuneNeptune 系列模组新增的物品（例如水下推进器升级 MK1 / MK2 / MK3）。工作台自带 10 个分类标签页，并允许其它模组通过 Nautilus 全局消息把自己的标签页与配方挂进来。

> 来源：反编译自 Nexus 成品 `Ramune's Workbench (BepInEx) 1418 5.0.1` 的 `RamunesWorkbench.dll`（v5.0.1），按真实游戏程序集（`Assembly-CSharp` / `Assembly-CSharp-firstpass` / `UnityEngine.*` / `BepInEx` / `Nautilus`）重新编译。作者 **Ramune（RamuneNeptune）**，插件 GUID `com.ramune.RamunesWorkbench`。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`，目录名与上游一致（`RamunesWorkbench/`）：

```
BepInEx/plugins/RamunesWorkbench/
├── RamunesWorkbench.dll
├── Assets/
│   ├── Fancy.TabNode.png / Fancy.TabNodeHover.png
│   ├── Vanilla.TabNode.png / Vanilla.TabNodeHover.png
│   ├── RamunesWorkbench.png                 # 物品/建造图标
│   ├── RamunesWorkbench.Texture.png         # 工作台主体贴图
│   ├── RamunesWorkbench.Illum.png           # 自发光贴图
│   └── TabTools.png / TabEquipment.png / TabConsumables.png / TabPower.png / TabModules.png
├── Recipes/
│   ├── RamunesWorkbench.json
│   └── NoCompatibleMods.json
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json                         # 仅作键表，不注册进 Nautilus
└── LICENSE.txt
```

## 玩法

### 解锁与配方

- 工作台本身在开局即解锁（`KnownTechHandler.UnlockOnStart`），PDA 分类挂在「室内模块」中 `Workbench`（原版工作台，`TechType.Workbench`）之后。
- 工作台配方（`Recipes/RamunesWorkbench.json`，`craftAmount = 1`）：钛锭 `TitaniumIngot` ×1 + 铜线 `CopperWire` ×1 + 酸性蘑菇 `AcidMushroom` ×2。
- 模型复用原版工作台（`FabricatorTemplate.Model.Workbench`），主贴图 / 高光贴图替换为 `RamunesWorkbench.Texture.png`，自发光贴图替换为 `RamunesWorkbench.Illum.png`，并启用 `MARMO_EMISSION` 关键字。
- **无兼容模组提示物品**：`NoCompatibleMods`（克隆 `TechType.Aerogel` 外观），配方为 `Signal` ×1。若进入游戏场景 `Main` 时没有任何模组向工作台发过配方（`craftNodesAdded <= 0`），它才会被挂到工作台根节点，提示玩家安装兼容模组。

### 内置标签页

| 顶层标签页（内部 ID / 英文显示） | 子标签页 |
|---|---|
| `Tools`（工具）、`Equipment`（装备）、`Consumables`（消耗品）、`Power`（能源） | `Power` → `Batteries`（电池，图标 `TechType.Battery`）、`PowerCells`（能量电池，图标 `TechType.PowerCell`） |
| `Modules`（模块） | `Modules` → `Seamoth`（海蛾号，`TechType.Seamoth`）、`Prawn suit`（海虾号，`TechType.Exosuit`）、`Cyclops`（独眼巨人号，`TechType.Cyclops`） |

标签页内部 ID / 节点路径保持英文（`Tools`、`Equipment`…），**仅显示名随当前语言**（中文环境为工具 / 装备 / 消耗品 / 能源 / 电池 / 能量电池 / 模块 / 海蛾号 / 海虾号 / 独眼巨人号），因此第三方模组发送 `stepsToTab = ["Equipment", ...]` 等路径完全兼容。

### 工作台协议（对外 API）

其它模组通过 Nautilus `ModMessageSystem.SendGlobal("RamunesWorkbench", args)` 注册标签页与配方。`args` 必须是**恰好 7 个元素**的 `object[]`：

| 下标 | 含义 | 类型 |
|---|---|---|
| 0 | `IsTab`：`true` 注册标签页，`false` 注册配方 | `bool` |
| 1 | `Id`：标签页内部 ID；为 `null` 时使用 `TabName` | `string` |
| 2 | `TabName`：标签页显示名（`IsTab = true` 时必填） | `string` |
| 3 | `Sprite`：标签页图标（`IsTab = true` 时必填） | `Sprite` |
| 4 | `TechTypeString`：按字符串查 `TechType` 注册配方（`TechType` 为空时使用） | `string` |
| 5 | `TechType`：直接按 `TechType` 注册配方 | `TechType` 或 `null` |
| 6 | `StepsToTab`：父标签页路径（按内部 ID）；可为 `string[]` 或 `null`（`null` 归一为空路径） | `string[]` |

典型调用（与 SeaglideUpgrades / SeaglideBoosting / ShowLockedItems 自带的 `RamuneworkbenchUtils` 一致）：

```csharp
// 添加标签页：Equipment → "Seaglides"
ModMessageSystem.SendGlobal("RamunesWorkbench",
    new object[7] { true, null, tabName, sprite, null, null, stepsToTab });

// 在 Equipment/Seaglides 下添加配方
ModMessageSystem.SendGlobal("RamunesWorkbench",
    new object[7] { false, null, null, null, null, techType, stepsToTab });
```

- 收件箱地址为 `"RamunesWorkbench"`（`ModInbox` 接受全局消息）。插件在注册收件箱后立即 `ReadAnyHeldMessages()`，因此比本模组先加载的模组发出的全局消息也不会丢失。
- 注册的配方 TechType 会记录到 `KnownTechPatch.ModdedTechTypeStrings`：`KnownTech.GetTechUnlockState(TechType, out int, out int)` 后缀对成员工艺（或 `Available` 但配方未解锁）显示为 `Locked`，使工作台节点在需要蓝图的模式下仍会显示（原版 `uGUI_CraftingMenu.Filter` 会隐藏 `Hidden` 节点）。
- 公共类型与成员（`Ramune.RamunesWorkbench.*`）与上游 5.0.1 保持一致。

### 外观与动画参数（代码内常量，上游原样保留）

| 项目 | 数值 / 行为 |
|---|---|
| 发光动画 `_GlowStrength` | 在 `initial = 1.5` 与 `result = -0.05` 之间往返，单程 `duration = 3.5s`；`config.animation = true` 时在 `Update` 中每帧写入 |
| 灯光颜色 `initialColor` | `(0.75, 0.45, 1.0)` 紫色；用于紫色点光源、激光束材质与火花粒子 |
| 开门灯光渐亮 | `light.intensity` → `10`，持续 `1.7s` |
| 关门灯光渐暗 | `light.intensity` → `0`，持续 `0.4s` |
| 灯光范围 | `light.range = 1.7`，初始强度 `0` |
| 标签页节点贴图 | `Vanilla.TabNode*.png`（原版）或 `Fancy.TabNode*.png`（精致，默认） |

### 选项（Mods 页：`RamunesWorkbench` / 拉穆恩工作台）

配置由 Nautilus `ConfigFile` 属性生成，保存在 `BepInEx/config/RamunesWorkbench/config.json`（字段名与上游完全一致）。中文界面下菜单标题、标签、tooltip 与下拉选项均已汉化（`language/Chinese (Simplified).json`）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 取值 | 说明 |
|---|---|---|---|---|
| `RamunesWorkbench` / `拉穆恩工作台` | `[Menu]` 标题 | — | — | Mods 页菜单标题 |
| `Configuration:` 分隔行 / `配置：` 分隔行 | `DividerCfg` | `false` | 开/关 | 仅视觉分隔（上游原样保留） |
| `Tab node style` / `标签页节点样式` | `tabStyle` | `Fancy` | `Vanilla` / `Fancy` | 标签页节点背景贴图样式，打开工作台界面时读取 |
| `Toggle light/glow` / `开启紫色灯光/光晕` | `light` | `true` | 开/关 | tooltip：`Requires restart! Toggles the purple light/glow around the workbench when you open it.`；仅在 `Awake` 读取，改动需重启 |
| `Toggle fade animation` / `开启明暗渐变动画` | `animation` | `true` | 开/关 | tooltip：`Toggles the smooth rise and fall animation of the workbench texture.`；每帧读取，可即时开关 |
| `Miscellaneous:` 分隔行 / `杂项：` 分隔行 | `DividerMisc` | `false` | 开/关 | 仅视觉分隔（上游原样保留） |
| ` • Enable this mod` / ` • 启用本模组` | `EnableThisMod` | `true` | 开/关 | tooltip：`Requires a restart to take effect, but allows you to disable the mod without uninstalling it`；关闭后下次启动不加载补丁、不注册工作台 |

配置示例：

```json
{
  "DividerCfg": false,
  "tabStyle": "Fancy",
  "light": true,
  "animation": true,
  "DividerMisc": false,
  "EnableThisMod": true
}
```

> 上游默认值与本版一致，旧 cfg 可直接沿用。

## 与上游 5.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **内嵌 RamuneLib 框架** | DLL 打包整份 RamuneLib（`RamuneLib.Piracy.*` 反盗版扫描：递归检查安装目录 / `steam_api64.dll` / 可疑文件名并注册十余个全局惩罚补丁；`Initializer` 版本检查；`CompatUtils` / `PatchingUtils` / `PingUtils` / `VehicleUtils` / `InputUtils` / `PrefabUtils` / `SceneUtils` / `LoggerUtils` 及大量未用扩展） | 整个移除；仅保留业务代码必需的 `RamuneLib.Utils.ImageUtils`（Assets 贴图缓存）与 `RamuneLib.Utils.JsonUtils`（Recipes 读取）。不再扫描安装目录、不联网查询版本、不注册任何反盗版/HUD 惩罚补丁 |
| **版本检测与刷屏日志** | 启动时 `Initializer.Initialize()` 先跑 `Piracy.Exists()`，再 `ModMessageSystem.SendGlobal("FindMyUpdates", "https://raw.githubusercontent.com/RamuneNeptune/SubnauticaMods/.../Version.json")`；打印 `Loading/Loaded harmony patches ...`；每注册一个标签页/配方都 `LogInfo` 一行；关门时打印 `>> If it says "Coroutine continue failure", don't worry about it.` | 版本检测、反盗版、所有刷屏日志全部移除；每节点注册降为 `LogDebug`（默认不写入日志）；仅保留启动成功一行 `RamunesWorkbench 5.0.1 loaded`、配置停用一行 Warning、补丁/初始化/收件消息异常时的 Error |
| **`Instance` 与 `logger`** | `Awake` 从未给 `Instance` 赋值，`logger => ((BaseUnityPlugin)Instance).Logger` 访问即 NRE | `Awake` 首行 `Instance = this`；`logger` 判空 |
| **补丁与初始化异常隔离** | `harmony.PatchAll()` 无 try/catch，任一补丁失败拖垮整个插件 `Awake` | `PatchAll` 与其余初始化分别 try/catch 并记录 Error；补丁失败时其余可用部分仍继续加载 |
| **跨模组消息时序** | 只 `RegisterInbox`，不读取持有消息；先于工作台加载的模组发出的全局消息会丢失 | 注册收件箱后立即 `ReadAnyHeldMessages()`；`StepsToTab` 为 `null` 时归一为 `Array.Empty<string>()`；消息字段解析异常改为记录 Error 而不是协程内抛异常；无效消息日志保留 |
| **灯光淡入淡出协程（真 bug）** | 用 `this.StartCoroutine` 启动 `FadeLight`，关门时却用 `CoroutineHost.StopCoroutine`（属于另一个常驻 MonoBehaviour）停止，实际停不掉；快速开关会叠加多条协程，上游还专门印 Warning 提示出现 “Coroutine continue failure” | 改为在当前组件 `StopCoroutine` 上停止并清空 `coroutines` 列表，再启动新的淡入/淡出；不再打印该 Warning |
| **灯光字段与空引用** | `public Light light = new Light();` 每个实例创建一个未挂载的 Unity 光源；关掉灯光配置时也不使用；激光束/火花元素无判空 | `public Light light;`；创建灯光时去掉多余的 `light.transform.parent = gameObject.transform`（自己挂自己的无效操作）；找灯光、激光束、粒子时全部判空 |
| **火花换色小 bug** | `SetColorsForFX` 遍历中遇到 `null` 元素用 `break`，跳过其后所有对象；`WaitForFX` 若私有字段缺失会无限等待 | 改为 `continue`；`WaitForFX` 在反射字段不存在时直接结束，避免协程死循环 |
| **publicized 私有成员适配** | 用 publicized `Assembly-CSharp` 直接访问私有成员（`Workbench.fxSparksInstances`、`uGUI_CraftingMenu.Node` / `GetNode`、`Workbench.OnOpenedChanged` 被改成 public） | `fxSparksInstances` 用缓存 `FieldInfo` 读取；`uGUI_CraftingMenu.Node` 无法直接引用，节点 `action`/`icon` 字段与 `GetNode` 方法改用缓存反射；`Monos.RamunesWorkbench.OnOpenedChanged` 改回 `protected override`；`CreateIcon` 补丁参数由私有嵌套类型 `Node` 改为 `object`（Harmony 按参数名注入，运行行为一致） |
| **枚举数值硬编码** | `(TechGroup)12`、`(TechCategory)23`、`(TechType)1500/59/504/43/2000/2001/2003`、`(int)node.action == 1` | 全部改为枚举名：`TechGroup.InteriorModules`、`TechCategory.InteriorModule`、`TechType.Workbench/Aerogel/Battery/PowerCell/Seamoth/Exosuit/Cyclops`、`TreeAction.Expand`（当前游戏程序集数值核对一致） |
| **Nautilus 预制体 DSL** | 依赖 RamuneLib 扩展方法（`WithPDACategoryAfter` / `WithJsonRecipe` / `WithFabricator` / `WithAutoUnlock` / `PrefabUtils`） | 直接调用 Nautilus API（`SetPdaGroupCategoryAfter` / `SetRecipe` / `CreateFabricator` / `KnownTechHandler.UnlockOnStart`），最终预制体配置与上游一致；`PrefabUtils.CreatePrefabWithLocalization` 的重构改为显式 `Localization.GetWorkbenchName/Description` 并提供英文回退 |
| **本地化** | 只有 `Localization/English.json`（`ramune.rw.*` 两个键），通过 `LanguageHandler.RegisterLocalizationFolder("Localization")` 也会把 English.json 注册进 Nautilus 英文行；内置标签页/选项全英文 | 改为 `language/Chinese (Simplified).json` + `language/English.json`（仅作键表，**不注册进 Nautilus English 行**）；`Localization.Register` 只注册非英文语言文件，并用 `SetLanguageLine` 写入 `ramune.rw.*` 的英文回退行；新增 `Localization` 与 5 个 `OptionsLocalization` 补丁（`AddHeading` / `AddToggleOption` / `AddSliderOption` / `AddChoiceOption` 前缀、`AssignTooltip` 后缀改 `MenuTooltip.key`），`Vanilla`/`Fancy` 选项文本与内置标签页显示名同步汉化；物品 `RamunesWorkbench` / `NoCompatibleMods` 名称与 tooltip 中文键补全 |
| **消息收件实现** | `RamuneLib.Utils.ModMessageUtils.RegisterGlobalInbox` 辅助类 | 在插件 `Awake` 内统一用 Nautilus `ModInbox` + `BasicModMessageReader` 实现，协议地址与载荷不变 |
| **死代码** | 除 `RamuneLib` 全套外，`SceneUtils.RegisterOnMainLoaded` 的 11 个场景回调字典只用到 `Main`；`NoCompatibleMods` 在每次加载 `Main` 场景时可能重复添加 | 删除整个 `SceneUtils`，直接订阅 `SceneManager.sceneLoaded` 并对 `NoCompatibleMods` 补节点加一次性标志，避免重复添加 |

**没动的**：

- 配方数值（工作台配方、`NoCompatibleMods` 的 `Signal` ×1）、PDA 分类位置、模型来源、贴图替换方式、`MARMO_EMISSION`。
- 工作台视觉参数：`initial = 1.5`、`result = -0.05`、`duration = 3.5`、`initialColor = (0.75, 0.45, 1.0)`、灯光 10 / 1.7s、0 / 0.4s、`range = 1.7`。
- 标签页层级、内部 ID、图标资源、`Tab node style` 的 `Vanilla` / `Fancy` 贴图。
- `ModMessageSystem.SendGlobal("RamunesWorkbench", ...)` 的 7 元载荷格式；外部依赖模组（SeaglideUpgrades / SeaglideBoosting / ShowLockedItems）自带的 `RamunesWorkbenchUtils` 无需修改。
- `Config` 字段名、默认值、`[Menu("RamunesWorkbench")]` 与 `[Choice]` 空选项数组（交给 Nautilus `Enum.GetNames` 生成 `Vanilla` / `Fancy`）、`[Toggle]` 标签与 tooltip 原文。
- 插件 GUID `com.ramune.RamunesWorkbench`、版本号 `5.0.1`、程序集名 `RamunesWorkbench`、`[BepInDependency("com.snmodding.nautilus", HardDependency)]`、`[BepInProcess("Subnautica.exe")]`。
- `Config.EnableThisMod` 停用逻辑：关闭时不加载补丁/不注册工作台，下次启动需重启。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖）
- 游戏内运行库：`Newtonsoft.Json`（由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/RamunesWorkbench/`：源码、csproj、`language/`、`Recipes/`
  - `RamunesWorkbench.cs`：插件入口（读取配置、注册本地化、`PatchAll`、注册工作台/提示物品与消息收件箱、`Validate` 消息处理协程、`Main` 场景兜底）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义（`NodeStyle`、`DividerCfg`、`tabStyle`、`light`、`animation`、`DividerMisc`、`EnableThisMod`）
  - `CraftHandler.cs`：工作台标签页初始化（10 个内置标签页，显示名本地化、节点 ID 保持英文）与全部 `AddCraft` / `AddTab` 公共静态方法
  - `Localization.cs`：`language/` 读取、非英文语言文件注册、选项标签/tooltip 与标签页显示名翻译
  - `Monos/RamunesWorkbench.cs`：`Workbench` 子类（灯光开关淡入淡出、发光呼吸动画、激光束/火花换色）
  - `Patches/KnownTechPatch.cs`：`KnownTech.GetTechUnlockState(TechType, out int, out int)` 后缀
  - `Patches/uGUI_CraftingMenuPatches.cs`：记录当前打开的工作台 CraftTree，替换 `Vanilla` / `Fancy` 标签页节点贴图
  - `Patches/OptionsLocalization.cs`：Mods 选项页标签 / tooltip / 下拉选项汉化
  - `Prefabs/Buildables/RamunesWorkbench.cs`：工作台预制体（图标、PDA 分类、JSON 配方、Fabricator、自动解锁、贴图/组件替换）
  - `Prefabs/Miscellaneous/NoCompatibleMods.cs`：无兼容模组提示物品（克隆 `Aerogel` 外观）
  - `RamuneLib/Utils/ImageUtils.cs`、`JsonUtils.cs`：精简保留的资源与配方读取工具
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（上游反编译参考，不入库）

## 打包产物

`release/拉穆恩工作台_Nautilus_v5.0.1.zip`（2.41 MB），解压后为 `RamunesWorkbench/`（DLL + `Assets/` 12 张贴图 + `Recipes/` + `language/` 中英两份 JSON + `LICENSE.txt`）。大贴图 `RamunesWorkbench.Texture.png`（1.32 MB）与 `RamunesWorkbench.Illum.png`（0.97 MB）按约定不复制进 `src/`，由 `work/package.py` 打包时从 `work/original/` 取用。
