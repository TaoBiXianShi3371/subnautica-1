# TimeControlSuit（时间控制套装）

为《深海迷航》添加一件身体槽装备「时间套装（Time Suit）」：装备后按热键在玩家位置展开一个持续数秒、半径 300 米的个人凝滞力场（复用原版凝滞枪的 `StasisSphere`），冻结周围所有动态刚体（生物、载具、掉落物等，玩家自身不受影响）；力场持续时间由充能决定——满充能 10 点、激活时每秒消耗 2 点（约 5 秒），松开/耗尽/卸下后自动取消，约 10 秒回满。

> 来源：反编译自 Nexus 成品 `TimeControlSuit-1954-1-0-0-1733449397.zip` 内的 `Plugins/TimeControlSuit/TimeControlSuit.dll`（BepInEx + Nautilus 版），按当前真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus` / 重建版 `EquippableItemIcons`）重新编译。
> 作者：EldritchCarMaker（插件 GUID `EldritchCarMaker.TimeControlSuit`）。程序集名 / 插件名：`TimeControlSuit` / `Time Control Suit`；版本：**1.0.0**。
> 版本说明：上游 DLL 的 `[BepInPlugin]` 写的是 `1.0.1`，而发布包文件名与 `AssemblyFileVersion` 都是 `1.0.0`；本版按发布包统一为 **1.0.0**（csproj / `[BepInPlugin]` / `AssemblyInfo` / `package.py` 一致）。
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`）+ **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，需本仓库重建的 1.4.1 版）。仅适用于初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `TimeControlSuit`（上游包里的 `Plugins/` 前缀已拉平）：

```
BepInEx/plugins/TimeControlSuit/
├── TimeControlSuit.dll
├── Assets/
│   ├── timesuiticonrotate.png     # HUD 图标 / 图标背景（原包原样）
│   └── timesuititem.png           # 物品栏 / PDA 图标（原包原样）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json               # 仅作键表，不注册进 Nautilus 的 English 行
└── LICENSE.txt
```

前置（都必须先装）：

1. **BepInEx 5.4.x**（x64）
2. **Nautilus**（`com.snmodding.nautilus`）
3. **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1；本仓库成品 `release/可装备物品图标_Nautilus_v1.4.1.zip`）——HUD 图标、按键触发、充能与 `Activate`/`Deactivate` 回调都由它提供；发行包**不**内置该 DLL。

上游 2024 年的旧版 `EquippableItemIcons.dll` 引用了当前游戏已移除的 `Atlas.Sprite`，需要安装按当前游戏/Nautilus 重新编译的 1.4.1 版本。没有 `Configurations/*.json`；配置由 Nautilus `ConfigFile` 生成在 `BepInEx/config/TimeControlSuit/config.json`。

## 玩法与参数

- **物品 ID（TechType / ClassID）**：`TimeSuitItem`
- **显示名 / 描述**：`Time Suit` → 时间套装；`suit that allows use of a short lasting, but quick charging, personal Time` → 「可释放短暂但快速充能的个人时间静止力场。」
- **物品图标**：`Assets/timesuititem.png`（`ImageUtils.LoadSpriteFromFile(..., TextureFormat.BC7)`）
- **Prefab**：`CloneTemplate(prefab.Info, TechType.ReinforcedDiveSuit)`（克隆原版加固潜水服，522）并设置背包尺寸 `Vector2int(2, 2)`（2×2 格）
- **装备槽**：**身体（`EquipmentType.Body`，枚举值 3）**——上游 `(EquipmentType)3` 即身体槽
- **PDA 分类**：**Personal → Equipment**（`TechGroup.Personal`=2 / `TechCategory.Equipment`=6）
- **解锁条件**：`SetUnlock(TechType.StasisRifle, 1)` —— 解锁原版**凝滞枪（Stasis Rifle，TechType 755）**蓝图时，通过 `KnownTech` 分析表自动解锁时间套装蓝图；无需额外扫描碎片。
  - 老存档兜底：`PDAScanner.Deserialize` 后缀若发现存档已解锁凝滞枪（`KnownTech.Contains(StasisRifle)` 或 `KnownTech.analyzedTech` 含 `StasisRifle`）而尚未解锁 `TimeSuitItem`，则静默 `KnownTech.Add(TimeSuitItem, false)`（幂等，见下文；正常情况下 `KnownTech.Deserialize` 重放分析表已会自动补发）。
- **制作位置**：制造机（`CraftTree.Type.Fabricator`）→ `Personal` → `Equipment`（即 制造机 → 个人 → 装备）
- **配方**（产出 1 个）：

  | 材料 | TechType | 枚举值 | 数量 |
  |---|---|---|---|
  | 凝滞枪（Stasis Rifle） | `StasisRifle` | 755 | 1 |
  | 纤维网（Fiber Mesh） | `FiberMesh` | 3 | 2 |
  | 先驱者离子动力电池（Precursor Ion Power Cell） | `PrecursorIonPowerCell` | 4209 | 1 |

- **使用方式**：
  1. 把时间套装装备到身体槽；HUD 快捷栏两侧出现时间套装图标（`ActivatedEquippableItem("TimeSuitItem", Assets/timesuiticonrotate.png, TimeSuitItem)`，`equipmentType = Body`）。
  2. 在正常游玩状态（`Player.Mode.Normal`、未驾驶载具、PDA 关闭、鼠标指针未显示）且**充能已满**时，按激活键（默认 **`F`**，`TimeSuitKey`）开启；再按一次可提前关闭。
  3. 开启时把 `StasisSphere` 移到玩家位置并启用：`radius = 300`、`time = 500`、`fieldEnergy = 1`，调用 `EnableField()`。`StasisSphere.LateUpdate` 每帧以 300 米范围 `OverlapSphere` 冻结范围内的非运动学刚体（玩家自身被原版逻辑排除），直到被取消。
  4. 激活期间每秒消耗 `drainRate` 点充能（默认 2/s）；充能耗尽、再次按键、卸下套装或离开世界时调用 `CancelAll()` 解冻全部目标并关闭力场。
  - **充能参数**（`ActivatedEquippableItem`，代码设定）：`MaxCharge = 10`、`ChargeRate = 1`（点/秒）、`DrainRate = config.drainRate`（默认 2 点/秒）、`MaxIconFill = 60`、`activationType = Toggle`（默认）、`DeactivateSound = null`（关闭无音效）、开启音效沿用前置库默认 `event:/sub/cyclops/install_mod`。
  - 也就是：满充能可维持约 **5 秒**（10 ÷ 2）；从空到满约 **10 秒**（10 ÷ 1）；必须满充能才能开启（`CanActivate`）。`sphere.time = 500` 只是力场自身的能量上限（500 秒），实际持续时间由充能决定。
  - 力场就绪前（`SetUpSphere` 协程加载原版凝滞枪 prefab 并实例化 `effectSpherePrefab` 期间，通常只有刚读档的一瞬间）无法开启。

### 配置项（Mods 选项 / cfg）

由 Nautilus `ConfigFile`（`[Menu("Time Control Suit")]`）生成，保存于 **`BepInEx/config/TimeControlSuit/config.json`**：

| 界面标签（英 / 中） | cfg 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| `Time Control Suit` / `时间控制套装` | `[Menu]` 标题 | — | — | Mods 页分类标题（`AddHeading` 前缀翻译） |
| `Shield Suit Key` / `时间套装按键` | `TimeSuitKey` | `KeyCode`（JSON 字符串） | `KeyCode.F`（102） | 装备时间套装时按此键开关时间静止。tooltip：`Press this key while you have a Time Suit equipped to activate it` / 「装备时间套装时按下此键启动时间静止」。**当前 Nautilus 1.0.0-pre.56 已移除 `ModKeybindOption`，Mods 页不会生成键位控件**（只记一条 warning），改键需直接编辑 `config.json` 并重启/重进存档（每次 `Player.Awake` 会重新读取并同步到 HUD 图标） |
| （无界面项） | `drainRate` | `float` | `2.0` | 激活时的充能消耗速度（点/秒）。上游为未加特性的普通 public 字段，只存在于 `config.json`，不显示在 Mods 页；越大持续时间越短（持续时间 = 10 ÷ drainRate 秒） |

`config.json` 示例：

```json
{
  "TimeSuitKey": "F",
  "drainRate": 2.0
}
```

- 中文选项标题由外部语言包 `language/Chinese (Simplified).json` + `OptionsLocalization`（`AddHeading` 前缀、`AssignTooltip` 后缀）提供；物品名/描述通过 Nautilus `LanguageHandler.RegisterLocalization("Chinese (Simplified)", ...)` 注册，`English.json` 只作键表、**不**注册进 Nautilus 的 English 行。
- `drainRate` 改动后需重启/重载存档生效（HUD 图标在 `Player.Awake` 时同步该值）。

## 修掉的 bug / 清理

### 1. publicized 访问迁移：`StasisSphere` 私有成员 / `Atlas.Sprite`（必须迁移）

上游 DLL 是拿 publicized 的旧版 `Assembly-CSharp` 编译的：

- 直接读写 `StasisSphere.radius`、`time`、`fieldEnergy` 并直接调用私有方法 `EnableField()`、`CancelAll()`；当前真实游戏程序集里它们都是 `private`（直接编译会 `CS0122`/`CS1061`）。
- 精灵类型绑定旧版 `Atlas.Sprite`（`HudItemIcon.sprite` / `backgroundSprite` / `ImageUtils.LoadSpriteFromFile` 的旧签名）；当前游戏已移除 `Atlas.Sprite`。

本版用 `UnityEngine.Sprite` + 当前 Nautilus `ImageUtils.LoadSpriteFromFile(..., TextureFormat.BC7)` 重新编译，新增 `SphereAccess` 通过 `AccessTools.Field` / `AccessTools.Method` 缓存 3 个字段与 2 个方法（只在按键开关/取消时反射调用，不进每帧热路径），反射失败只记一次错误日志、不影响其他功能。

### 2. 跨存档重复注册 HUD 图标（图标越读越多 + 旧回调指向已销毁对象）

上游 `TimeSuitMono.hudItemIcon` 是**实例字段**，每次 `Player.Awake` 都 `new ActivatedEquippableItem(...)` 并 `Registries.RegisterHudItemIcon(...)`；而 `EquippableItemIcons` 的注册表是**进程级静态列表**且不随场景卸载清空：

- 旧 `HudItemIcon` 的 `container` 随旧 UI 场景销毁后，`Registries.UpdatePositions` 会因 `container == null && ShouldMakeIcon` 调 `makeIcon()` 给它重新建一个图标容器 → 每读一次档 HUD 就多一个时间套装图标；
- 旧图标的 `Activate`/`Deactivate`/`CanActivate` 委托仍绑在已销毁的旧 `TimeSuitMono` 上，按键时访问已销毁的 `sphere`/`player` 会抛 `MissingReferenceException`/NRE，中断 `HudItemIconManager.Update` 对后续图标的更新。

本版改为与同批次模组（SonarChip / BurstFins）一致：`hudItemIcon` 为 `static`，只在首次 `Awake` 创建并注册一次；事件绑定到静态包装 `OnActivate` / `OnDeactivate` / `OnCanActivate`，通过 `Instance` 转发给当前存活的 `TimeSuitMono`；每次新 `Player.Awake` 重置 `active = false`、`charge = 0` 并重新同步配置；`OnDestroy` 清 `Instance` 并把 `active` 复位。

### 3. 空引用与协程/场景边界

- `Activate()` / `Deactivate()` / `CanActivate()` 增加 `sphere`、`player`、`hudItemIcon` 判空：协程尚未实例化出 `StasisSphere`、或力场已随场景销毁时不再抛 NRE；`CanActivate` 在力场未就绪时返回 `false`。
- `SetUpSphere()` 对 `CoroutineTask`、`GetResult()`、`StasisRifle` 组件、`effectSpherePrefab`、实例化结果与 `StasisSphere` 组件逐级判空并记一条 warning；`yield` 返回后先检查 `this == null`（`CoroutineHost` 是全局宿主，玩家对象销毁后协程仍会继续），避免在已卸载场景里实例化残留力场。
- `OnDestroy()` 取消尚未结束的力场（`SphereAccess.Cancel`）并处理 `hudItemIcon` 为空的情况（上游直接 `hudItemIcon.Activate -= ...` 无判空）。
- `Awake()` 原先加载两次 `TimeSuitIconRotate.png`（一次赋给局部变量，一次在构造 `ActivatedEquippableItem` 时内联再读一次），改为只加载一次并复用同一 `Sprite`。

### 4. 老存档蓝图兜底补解锁

`SetUnlock(TechType.StasisRifle, 1)` 是在 `KnownTech` 的凝滞枪分析表条目上挂「解锁 → TimeSuitItem」。游戏读档时 `KnownTech.Deserialize` 会对存档 `knownTech` 列表逐个重放 `Analyze`（正常情况下已解锁凝滞枪的存档会自动触发该条目），但不同读档/迁移路径（例如科技集合与 `analyzedTech` 不一致）可能跳过重放。

新增 `Patches/LegacyUnlock.cs`（`[HarmonyPatch(typeof(PDAScanner), "Deserialize")]` 后缀，在 `KnownTech.Deserialize` 之后执行）：`TimeSuitItem` 已注册且尚未解锁时，检查 `KnownTech.Contains(TechType.StasisRifle)` 或 `KnownTech.analyzedTech` 含 `StasisRifle`，满足则 `KnownTech.Add(suit, false)` 静默补解锁并记一行 `LogInfo`；已解锁时直接返回（幂等）；异常只记 `LogWarning`。

### 5. 补丁保护 / 依赖声明 / 日志清理

- 补上 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInDependency("EldritchCarMaker.EquippableItemIcons")]`：上游只引用了这两个程序集却没有声明依赖，缺前置时会在 `Awake` 抛 `TypeLoadException`/`FileNotFoundException`。
- `Harmony.PatchAll` 与 `TimeSuitItem.Patch()` 各自包 `try/catch`，失败只记 `LogError`；`PlayerPatch.Postfix` 显式标 `[HarmonyPostfix]` 并判空 `__instance`。
- 删掉上游 `Awake` 的 `Patching EldritchCarMaker_TimeControlSuit` 与 `Patched successfully!` 两行日志，合并为一行 `Time Control Suit loaded.`；错误路径保留 `LogError` / `LogWarning`。
- **版本检测**：上游 DLL 里没有游戏/模组版本检测、更新检查或网络请求逻辑，只有上述两行启动日志，无可删的版本检测；上游没有刷屏日志（无每帧/每次按键 `Debug.Log`）。

### 6. 简体中文与选项汉化

- 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（5 个键完全一致）：`TimeSuitItem`、`Tooltip_TimeSuitItem`、`Time Control Suit`、`Shield Suit Key`、`Press this key while you have a Time Suit equipped to activate it`。
- 物品名/描述走 Nautilus `LanguageHandler.RegisterLocalization("Chinese (Simplified)", ...)`；Mods 标题、tooltip 走 `OptionsLocalization`（`AddHeading` 前缀 / `AssignTooltip` 后缀）。
- C# 源码无任何中文字符串。

## 与上游 1.0.0 的差异

| 类别 | 上游（Nexus 包 1.0.0 / DLL） | 本版 |
|---|---|---|
| 版本号 | 包名与 `AssemblyFileVersion` 为 1.0.0，`[BepInPlugin]` 写 1.0.1 | 统一为 **1.0.0**（csproj / `[BepInPlugin]` / AssemblyInfo / package.py）；GUID、插件名、程序集名不变 |
| 依赖声明 | 无 `BepInDependency`，隐式引用 Nautilus + EquippableItemIcons | 补 `com.snmodding.nautilus` + `EldritchCarMaker.EquippableItemIcons` 硬依赖 |
| 私有成员访问 | 直接访问 publicized `StasisSphere.radius/time/fieldEnergy/EnableField/CancelAll` | 新增 `SphereAccess`，缓存反射 FieldInfo/MethodInfo，失败日志不影响原版逻辑 |
| 精灵类型 | 旧 `Atlas.Sprite` | 当前 `UnityEngine.Sprite` + `TextureFormat.BC7`，配合重建版 EquippableItemIcons 1.4.1 |
| HUD 图标生命周期 | 每个 `Player.Awake` 新建实例字段图标并重复注册进全局表；旧图标复活 + 旧委托指向销毁对象 | 静态单图标只注册一次；静态包装经 `Instance` 转发；每次新 Player 重置 `active/charge` 并同步配置；`OnDestroy` 取消力场并复位 |
| 空引用 / 边界 | `sphere`/`player`/`hudItemIcon`/协程结果/prefab 组件均未判空；`OnDestroy` 无判空 | 全部判空；力场未就绪时禁止激活；协程 `yield` 后检查对象是否销毁；`OnDestroy` 取消未结束力场 |
| 老存档解锁 | 仅分析表触发（读档重放依赖 `KnownTech.Deserialize`） | 额外加 `PDAScanner.Deserialize` 后缀幂等兜底（`KnownTech` / `analyzedTech` 含 `StasisRifle` → 静默解锁） |
| 补丁保护 | `PatchAll`、`TimeSuitItem.Patch()` 无 try/catch；Postfix 仅靠方法名约定 | 各自 `try/catch` 记错误日志；显式 `[HarmonyPostfix]` + `__instance` 判空 |
| 日志 / 版本检测 | `Patching ...` + `Patched successfully!` 两行；无版本检测 | 合并为一行 `Time Control Suit loaded.`；错误/补发解锁保留必要日志；无版本检测可删 |
| 本地化（新增） | 全英文硬编码，无 `language/` | `language/Chinese (Simplified).json` + `English.json`（仅键表不注册）+ `Localization.cs` + `OptionsLocalization.cs` |
| 打包目录 | `Plugins/TimeControlSuit/`（外层 `Plugins/`） | 拉平为 `TimeControlSuit/`，含 DLL + `Assets/` + `language/` + `LICENSE.txt`（根 MIT 原样） |

**没动的**（保持上游行为与数据）：

- 物品 ClassID `TimeSuitItem`、英文名 `Time Suit`、英文描述原文、图标 `timesuititem.png`、克隆模板 `ReinforcedDiveSuit`（522）、背包 2×2、装备槽 `EquipmentType.Body`（3）、PDA 分类 `Personal / Equipment`。
- 配方：`StasisRifle`×1 + `FiberMesh`×2 + `PrecursorIonPowerCell`×1，产出 1，制造机 `Personal → Equipment`。
- 解锁方式：`SetUnlock(TechType.StasisRifle, 1)`（解锁凝滞枪蓝图时解锁）。
- 使用逻辑：HUD 图标名 `"TimeSuitItem"`、图标/背景 `timesuiticonrotate.png`、`MaxCharge = 10`、`ChargeRate = 1`、`MaxIconFill = 60`、`DeactivateSound = null`、默认开启音效、力场参数 `radius = 300`、`time = 500`、`fieldEnergy = 1`、开启/关闭时机（按键切换、充能耗尽、卸下、离场）。
- 配置字段 `TimeSuitKey`（默认 `KeyCode.F` = 102）、`drainRate`（默认 2.0）、`[Menu("Time Control Suit")]`、`[Keybind("Shield Suit Key", Tooltip = ...)]`、cfg 路径 `BepInEx/config/TimeControlSuit/config.json`。
- 命名空间 `TimeControlSuit` / `TimeControlSuit.Patches`、业务类型名（`QMod`、`Config`、`TimeSuitItem`、`TimeSuitMono`、`PlayerPatch`）、Harmony ID `EldritchCarMaker_TimeControlSuit`、插件 GUID `EldritchCarMaker.TimeControlSuit`、`AssemblyInfo` 的 Guid `57758e09-a4a5-4a0c-8624-d233e428bd15` 与版权年份。
- 资源文件二进制原样（`timesuiticonrotate.png` / `timesuititem.png` 与上游 MD5 一致）；代码里的路径沿上游 `TimeSuitIconRotate.png` / `TimeSuitItem.png`（Windows 路径大小写不敏感，包内文件名保持上游小写）。

**没动的及原因**：

- 力场半径 300 米、`time = 500`：虽然 300 米 `OverlapSphere` 每帧调用开销较大，但这是模组玩法的核心参数（"个人时间"），且实际持续时间受 5 秒充能限制，按最小改动原则保持原值；未改 `StasisSphere` 本身。
- `[Keybind]` 特性保留：当前 Nautilus 已移除 `ModKeybindOption`，但保留该特性可维持上游 `config.json` 结构（`TimeSuitKey` 字段名/默认值不变），与 SpyWatch、SonarChip、BurstFins 处理方式一致。
- `drainRate` 未加 `[Slider]`：上游就是无特性的普通字段（只存在 cfg 中），本版不新增可调项，仅保留并在 README 说明。

## 依赖

- **BepInEx 5.4.23.x**（x64）
- **Nautilus**（`com.snmodding.nautilus`）：`ConfigFile` / Mods、`CustomPrefab` / `CloneTemplate` / `ImageUtils`、`LanguageHandler`
- **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，≥ 1.4.1）：`ActivatedEquippableItem` HUD 图标、按键与充能逻辑。需安装本仓库重建版（使用 `UnityEngine.Sprite`；原版 1.4.1 DLL 因 `Atlas.Sprite` 移除无法在当前游戏加载）
- 游戏内运行库：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine.*`、`Newtonsoft.Json`（由游戏 / BepInEx 提供，不随包分发）
- 编译期引用：`src/TimeControlSuit/lib/EquippableItemIcons.dll` 为本仓库重建的 EquippableItemIcons 1.4.1（仅用于编译期 API 对齐，不进入发行包）

## 目录

- `src/TimeControlSuit/`：源码 + csproj
  - `QMod.cs`：插件入口（`BepInPlugin` / `BepInDependency`、语言注册、`Harmony.PatchAll` try/catch、`TimeSuitItem.Patch()`、单行加载日志）
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("Time Control Suit")]`、`[Keybind("Shield Suit Key")] TimeSuitKey = KeyCode.F`、`drainRate = 2f`）
  - `TimeSuitItem.cs`：物品 Prefab、图标、配方、解锁 / PDA 分类、装备槽
  - `TimeSuitMono.cs`：HUD 图标创建与静态托管、加载原版凝滞枪力场 prefab、开关力场
  - `SphereAccess.cs`：`StasisSphere` 私有字段/方法反射封装
  - `Patches/PlayerPatch.cs`：`Player.Awake` 后缀挂载 `TimeSuitMono`
  - `Patches/LegacyUnlock.cs`：`PDAScanner.Deserialize` 后缀老存档补解锁
  - `Localization.cs` / `OptionsLocalization.cs`：语言文件读取与注册、Mods 标题/tooltip 汉化
  - `Properties/AssemblyInfo.cs`：程序集信息（Guid / 版本 1.0.0.0）
  - `assets/`：`timesuiticonrotate.png`、`timesuititem.png`（原包原样）
  - `language/`：`Chinese (Simplified).json`、`English.json`
  - `lib/EquippableItemIcons.dll`：编译期引用副本（来自本仓库重建的 EquippableItemIcons 1.4.1；不进入发行包）
- `work/original/`：上游原包解压（不入库）
- `work/decompiled/`：ilspycmd 反编译产物（不入库）
- `work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单（`ilspycmd -l c` 对比）
- `work/package.py`：打包 `release/时间控制套装_Nautilus_v1.0.0.zip`
