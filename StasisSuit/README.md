# StasisSuit（停滞服）

为《深海迷航》增加一件可制作的身体槽装备 **停滞服**（TechType `StasisSuitItem`）：装备后按快捷键进入「停滞」状态，暂时冻结自身的生存需求（饥饿、口渴与水下氧气消耗）。蓝图随原版「凝滞枪 / 停滞枪」（`StasisRifle`）蓝图一并解锁，在 **工作台（Fabricator）→ Personal → Equipment** 制造。

> 来源：反编译自 Nexus 成品 `StasisSuit-1953-1-0-0-1733449214.zip` 内的 `Plugins/StasisSuit/StasisSuit.dll`（BepInEx + Nautilus 版），并对照作者仓库 `EldritchCarMaker/My-Subnautica-Mods` 的 `StasisSuit/` 源码，按当前真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus` / 重建版 `EquippableItemIcons`）重新编译。
> 作者：EldritchCarMaker（插件 GUID `EldritchCarMaker.StasisSuit`）。程序集名 / 插件名：`StasisSuit` / `Stasis Suit`；版本：**1.0.0**。
> 版本说明：上游 DLL 的 `[BepInPlugin]` 写的是 `1.0.1`，而发布包文件名、作者 `mod.json` 与 `AssemblyFileVersion` 都是 `1.0.0`；本版按发布包统一为 **1.0.0**（csproj / `[BepInPlugin]` / `AssemblyInfo` / `package.py` 一致）。
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`）+ **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，需本仓库重建的 1.4.1 版；成品 `release/可装备物品图标_Nautilus_v1.4.1.zip`）。仅适用于初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `StasisSuit`（上游包里的 `Plugins/` 前缀已拉平，DLL 文件名不变）：

```
BepInEx/plugins/StasisSuit/
├── StasisSuit.dll
├── Assets/
│   ├── stasissuiticonrotate.png   # HUD 图标 / 图标背景（原包原样，128×128）
│   └── stasissuititem.png         # 物品 / 蓝图图标（原包原样，128×128）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json               # 仅作键表，不注册进 Nautilus 的 English 行
└── LICENSE.txt
```

前置（都必须先装）：

1. **BepInEx 5.4.x**（x64）
2. **Nautilus**（`com.snmodding.nautilus`）
3. **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1；本仓库成品 `release/可装备物品图标_Nautilus_v1.4.1.zip`）——HUD 图标、按键触发、充能与 `Activate` / `Deactivate` / `OnUnEquip` / `CanActivate` 回调都由它提供；发行包**不**内置该 DLL。

上游 2024 年的旧版 `EquippableItemIcons.dll`（2022 年 QModManager 时代，mod.json 声明 1.2.2）属于旧前置且引用了当前游戏已移除的 `Atlas.Sprite`，必须使用按当前游戏重新编译的 1.4.1 版（仓库 `EquippableItemIcons/` 系列）。没有 `Configurations/*.json`；配置由 Nautilus `ConfigFile` 生成在 `BepInEx/config/StasisSuit/config.json`。

## 玩法与参数

### 物品

| 项目 | 值 |
|---|---|
| 物品 ID / TechType / ClassID | `StasisSuitItem`（显示名 `Stasis Suit` → 停滞服） |
| 描述（英文原文） | `suit that allows you to temporarily pause all internal bodily functions, including thirst and hunger.` |
| 描述（中文） | 可暂时让体内所有生理机能（包括口渴与饥饿）停止运转的潜水服。 |
| 图标 | `Assets/stasissuititem.png`（`ImageUtils.LoadSpriteFromFile(..., TextureFormat.BC7)`，128×128） |
| Prefab | `CloneTemplate(prefab.Info, TechType.UltraGlideFins)` —— 上游确实克隆 `UltraGlideFins`（805），经作者源码核对，**原样保留**（其它套装克隆强化潜水服，本模组不是；见「与上游的差异」） |
| 背包尺寸 | `Vector2int(2, 2)`（2×2 格） |
| 装备槽 | **身体**（`EquipmentType.Body`） |
| PDA 分类 | `TechGroup.Personal` → `TechCategory.Equipment`（个人 → 装备） |
| 制作位置 | 制造机 `CraftTree.Type.Fabricator` → `Personal` → `Equipment` |

### 解锁条件

- `SetUnlock(TechType.StasisRifle, 1)`：蓝图挂在原版**停滞枪 / 凝滞枪**（`StasisRifle`，TechType 755）的分析解锁条目上——**解锁停滞枪蓝图时自动解锁停滞服蓝图**；没有单独的碎片或扫描目标。
- **老存档补解锁**（本版新增）：游戏只在 `StasisRifle` 解锁的瞬间查分析表；先解锁停滞枪、后装本模组的存档不会再次触发。`PDAScanner.Deserialize` 后缀检查 `KnownTech.Contains(TechType.StasisRifle)` 或 `KnownTech.analyzedTech` 含 `StasisRifle`，满足且尚无 `StasisSuitItem` 时静默 `KnownTech.Add(StasisSuitItem, false)`，只记一行 `LogInfo`。

### 配方（产出 1 个）

| 材料 | TechType | 枚举值 | 数量 |
|---|---|---|---|
| 高级接线盒 | `TechType.AdvancedWiringKit` | 34 | 1 |
| 磁铁矿 | `TechType.Magnetite` | 54 | 2 |
| 纤维布 / 纤维网 | `TechType.FiberMesh` | 3 | 2 |

### 停滞机制与数值

HUD 图标是前置库 `EquippableItemIcons.API.ActivatedEquippableItem("StasisSuitItem", Assets/stasissuiticonrotate.png, StasisSuitItem)`（`equipmentType = Body`，前景/背景同用该图，`InvertIcon` 倒置 `(0, 180, 180)`，图标定位/显示由 Equippable Item Icons 负责）。

| 项目 | 数值 / 规则 |
|---|---|
| 能量上限 `MaxCharge` | 100（前置库默认，未改） |
| 初始能量 `charge` | 0（首次装备 / 新读档从 0 开始，需先充能） |
| 关闭时充能速度 `ChargeRate` | **5 / 秒**（本模组设定；0 → 100 约 20 秒） |
| 开启时消耗速度 `DrainRate` | 5 / 秒（前置库默认，未改；满能量持续约 **20 秒**） |
| 图标能量显示 `MaxIconFill` / `MinIconFill` | **60**（本模组设定）/ -50（默认）；竖向填充 `_FillValue = Lerp(-50, 60, charge/100)` |
| 激活方式 | 按一下开关键（`toggle`，`Input.GetKeyDown`）；默认按键 **F**（`KeyCode.F` = 102） |
| 开启条件 `canActivate()` | 必须先**满能量**（`charge >= MaxCharge` 即 100），并且前置库 `CanActivateDefault()` 为真：`Player.main` 存在、未驾驶载具（`!isPiloting`）、`Player.GetMode() == Player.Mode.Normal`、PDA 未打开（或为空）、鼠标指针不可见（`!Cursor.visible`） |
| 激活效果 `Activate()` | `Player.FreezeStats()`：`freezeStatsCount++`，首次冻结时把 `Survival.freezeStats` 置 `true`。冻结期间 `Player.IsFrozenStats()` 为真：`Survival.UpdateHunger` 整段跳过（不再消耗食物/水分、不受饥饿伤害、饱食回血也暂停），`Player.Update` 中水下氧气消耗也被跳过。**不免疫**生物/环境伤害（`LiveMixin` 正常结算） |
| 结束 / 关闭 | 能量降到 0 自动关闭（约 20 秒）；脱下停滞服（`OnUnEquip`）自动关闭；`Player` 销毁时自动关闭。**开启后不能按键提前关闭**：能量一开始消耗就低于 `MaxCharge`，`canActivate()` 返回 `false`（前置库会播失败音效），这与上游逻辑一致 |
| 关闭效果 `Deactivate()` | `Player.UnfreezeStats()`（本版仅在确实由本模组冻结过时调用一次，避免计数下溢，见下文） |
| 充能 | 关闭（未激活）状态下每秒恢复 5 点，20 秒回满；必须回满后才能再次开启 |
| 激活音效 | 前置库默认 `event:/sub/cyclops/install_mod`（一次性播放） |
| 关闭音效 | `null`（本模组显式设为 `DeactivateSound = null`） |
| 失败音效 | 前置库默认 `event:/tools/transfuser/fail`（能量未满按开关键时） |
| 图标缩放 | 上游在注册后设 `container.localScale = (0.75, 0.75, 0.75)`；但 Equippable Item Icons 的 `UpdatePositions` 每 5 帧会把激活图标重置为 `iconSizeScale`（前置库配置，默认 1.0），实际显示倍率由前置库决定。本版保留该行并以判空保护 |

### 配置项（Mods 选项 / cfg）

由 Nautilus `ConfigFile`（`[Menu("Stasis Suit")]`）生成，保存于 **`BepInEx/config/StasisSuit/config.json`**：

| 界面标签（英 / 中） | cfg 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| `Stasis Suit` / `停滞服` | `[Menu]` 标题 | — | — | Mods 页分类标题（`AddHeading` 前缀翻译） |
| `Stasis Suit Key` / `停滞服按键` | `StasisSuitKey` | `KeyCode`（JSON 字符串，如 `"F"`） | `KeyCode.F`（102） | 装备停滞服时的开关键；tooltip：`Press this key while you have a Stasis Suit equipped to use it` / 「装备停滞服时按下此键使用」。本版在 `Update` 里每帧同步该配置（上游只在 `Awake` 读取一次），代码层面改配置立即生效 |

`config.json` 示例：

```json
{
  "StasisSuitKey": "F"
}
```

- **当前 Nautilus（1.0.0-pre.56）限制**：`OptionsMenuBuilder.BuildModKeybindOption()` 对 `[Keybind]` 字段只记一条 `Failed to add ModKeybindOption with id StasisSuitKey to Stasis Suit` 警告，不再生成键位控件，Mods 页只显示中文分类标题「停滞服」。改键请直接编辑 `BepInEx/config/StasisSuit/config.json` 的 `"StasisSuitKey"`（按键名，如 `"F"`、`"G"`、`"Mouse0"`、`"None"`）并**重启游戏**。本版保留 `[Keybind]` 以维持上游 cfg 结构与字段名，与仓库其它系列处理一致。
- 中文选项标题/标签/tooltip 由 `language/Chinese (Simplified).json` + `OptionsLocalization` 提供；`Localization.Register()` 在 `Awake` 中把非 English 的 json 通过 `LanguageHandler.RegisterLocalization` 注册，`English.json` 跳过。`OptionsLocalization`：`AddHeading` 前缀（`Priority.High`，先于 Nautilus 折叠标题前缀）、`AddChoiceOption` 前缀（Nautilus 键位/选项若走该重载时翻译标签）、`AssignTooltip` 后缀改 `MenuTooltip.key`。
- 前置 **Equippable Item Icons** 自身另有两个配置项（存于 `BepInEx/config/EquippableItemIcons/config.json`）：`SoundsActive`（默认 `true`，Mods 页有开关）与 `iconSizeScale`（默认 `1.0`，仅 cfg）；它们影响本模组的图标缩放与音效，详见该系列 README。

## 修掉的 bug / 清理

### 1. 缺失前置声明与旧前置不兼容（必须修）

- 上游 DLL 引用 `EquippableItemIcons.API`（`ActivatedEquippableItem` / `Registries` / `HudItemIcon`），但 `QMod` 没有任何 `[BepInDependency]`；缺前置时 `Player.Awake` 补丁会抛 `TypeLoadException` / `FileNotFoundException`，整个模组失效。
- 上游 `mod.json` 声明的是 QModManager 时代的 `SMLHelper 2.9.6` + `EquippableItemIcons 1.2.2`；旧 `EquippableItemIcons.dll` 引用当前游戏已删除的 `Atlas.Sprite`，无法在当前游戏加载。
- 本版补上 `[BepInDependency("com.snmodding.nautilus", HardDependency)]`、`[BepInDependency("EldritchCarMaker.EquippableItemIcons", HardDependency)]` 与 `[BepInProcess("Subnautica.exe")]`，并以本仓库重建的 `EquippableItemIcons` 1.4.1 为编译参考（`src/StasisSuit/lib/EquippableItemIcons.dll`，仅编译期、`Private=false`，不随包分发）。

### 2. 跨存档重复注册 HUD 图标 / 回调指向已销毁对象

上游 `StasisSuitMono.hudItemIcon` 是**实例字段**，每次 `Player.Awake` 都 `new ActivatedEquippableItem(...)` 并 `Registries.RegisterHudItemIcon(...)`；而 Equippable Item Icons 的注册表是**进程级静态列表**且不随场景卸载清空：

- 旧图标 `container` 随 UI 场景销毁后，`Registries.UpdatePositions` 会因 `container == null` 调 `makeIcon()` 重建 → 每读档/重开 HUD 多一个图标；
- 旧图标的 `Activate` / `Deactivate` / `OnUnEquip` / `CanActivate` 委托绑定在已销毁的旧 `StasisSuitMono` 上，按键或换装时访问已销毁的 `player` 会抛 `MissingReferenceException` / NRE。

本版改为与同批次模组一致：`hudItemIcon` 为 `static`，只在首次 `Awake` 创建并注册一次；事件绑定静态包装 `OnActivate` / `OnDeactivate` / `OnCanActivate`，经 `Instance` 转发给当前存活的 `StasisSuitMono`；每次新 `Player.Awake` 重置 `hudItemIcon.active = false`、`charge = 0` 并重新同步配置；`OnDestroy` 清理 `Instance` 并在冻结中时解冻。

### 3. `UnfreezeStats` 计数下溢（`UnfreezeStats when not frozen` 报错 / 破坏他方冻结）

上游 `StasisSuitMono.Deactivate()` 无条件调用 `player.UnfreezeStats()`，而前置库在两种情况下会调用它：

- `HudItemIcon.UpdateEquipped()` 检测到装备状态从「已装备」变为「未装备」时触发 `OnUnEquip += Deactivate`——**即使从未激活或早已关闭**也会触发；此时 `Player.freezeStatsCount` 为 0，`UnfreezeStats` 将其减为 -1 → `Debug.LogError("UnfreezeStats when not frozen")` 并重置计数（若此时玩家正处于其它系统冻结状态，例如传送期间 `WaitForTeleportation` 的 `FreezeStats`，还会被错误抵消）。
- 激活状态下脱下套装：`OnUnEquip` 先解冻一次，下一帧前置库 `Update` 检测到 `active && !equipped` 再走 `HandleDeactivation()` 又触发一次 `Deactivate` → 第二次下溢并报错。

本版用实例字段 `statsFrozen` 记录本模组是否真的冻结过：`Activate()` 仅在未冻结时调用一次 `player.FreezeStats()`；`Deactivate()` 仅在 `statsFrozen == true` 时置回 `false` 并调用一次 `player.UnfreezeStats()`；`OnDestroy()` 若仍处于冻结则先解冻。彻底消除下溢报错并保证与其它系统的冻结计数互不干扰。

### 4. 空引用 / 生命周期 / 健壮性

- `StasisSuitMono.Awake` 上游连续 `ImageUtils.LoadSpriteFromFile` 两次同一张 `stasissuiticonrotate.png`（局部 `sprite` 与构造参数各读一次盘），本版改为静态缓存、只加载一次；加载失败记一条 `LogWarning` 并安全退出，不抛异常。
- 资源文件名大小写对齐：原包两张 PNG 实际文件名为全小写（`stasissuititem.png` / `stasissuiticonrotate.png`），本版代码按实际文件名加载（Windows 行为不变，大小写敏感文件系统也不会找不到文件）。
- `player`、`hudItemIcon`、`hudItemIcon.container`、`QMod.config` 全部判空；`OnDestroy` 不再直接解引用 `hudItemIcon`（上游无判空）。
- `PlayerPatch.Postfix` 显式标 `[HarmonyPostfix]` 并判空 `__instance`；`QMod.Awake` 中 `StasisSuitItem.Patch()` 与每个 Harmony 补丁类各自 `try/catch`，一个补丁类失败不影响其它补丁与物品注册（上游 `PatchAll` 无保护）。
- 开关键改动无需重载存档：`StasisSuitMono.Update` 每帧同步 `QMod.config.StasisSuitKey`（上游只在 `Awake` 设置一次）。

### 5. 老存档已解锁停滞枪却拿不到蓝图

见上文「解锁条件」：新增 `Patches/LegacyUnlock.cs`（`PDAScanner.Deserialize` 后缀），补发蓝图并记一行 `LogInfo`。

### 6. 版本号与日志 / 版本检测清理

- 版本号统一为 **1.0.0**（上游 DLL `[BepInPlugin]` 是 `1.0.1`，包名 / `mod.json` / Assembly 都是 `1.0.0`）。
- **版本检测**：上游 DLL 内没有任何版本检测、联网更新或游戏版本比较逻辑（`mod.json` 的 `VersionChecker` 只是 QModManager 清单字段，未编进 DLL，本版也不打包 `mod.json`）；无版本检测代码可删。
- **刷屏 / 启动日志**：删除上游 `Patching EldritchCarMaker_StasisSuit` 与 `Patched successfully!` 两条 `LogInfo`，仅保留一行 `Stasis Suit 1.0.0 loaded.`；失败路径保留 `LogError` / 必要的 `LogWarning`。前置库 `EquippableItemIcons` 自身的启动日志属于前置，本版未改。

### 7. 本地化（新增）

新增 `language/Chinese (Simplified).json` 与 `language/English.json`（各 5 条，键完全一致）、`Localization.cs`、`Patches/OptionsLocalization.cs`：物品名、物品 tooltip、Mods 分类标题、开关键标签与 tooltip 均提供中文；`English.json` 仅作键表，**不**注册进 Nautilus 的 English 行（避免中文 TechType 名被覆盖回 ClassID）。C# 源码 0 个中文字符串。

### 8. 枚举魔数改为枚举名

反编译产物中的 `(TechType)805` / `(TechType)755` / `(TechType)34` / `(TechType)54` / `(TechType)3` / `(EquipmentType)3` / `(TechGroup)2` / `(TechCategory)6` / `(CraftTree.Type)1` / `(KeyCode)102` / `(TextureFormat)25` 已改为枚举名，并对照当前游戏程序集数值一致：`UltraGlideFins` 805、`StasisRifle` 755、`AdvancedWiringKit` 34、`Magnetite` 54、`FiberMesh` 3、`EquipmentType.Body` 3、`TechGroup.Personal` 2、`TechCategory.Equipment` 6、`CraftTree.Type.Fabricator` 1、`KeyCode.F` 102、`TextureFormat.BC7` 25。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 依赖声明 | 无 `[BepInDependency]`；mod.json 依赖旧版 SMLHelper 2.9.6 / EquippableItemIcons 1.2.2 | 声明 Nautilus + Equippable Item Icons 硬依赖 + `BepInProcess("Subnautica.exe")`；编译参考重建版 EII 1.4.1（不随包分发，需另行安装） |
| HUD 图标生命周期 | 实例字段，每个 Player 新建并注册一个图标 | 静态共享图标，只注册一次；静态包装转发到当前 `Instance`；新 Player 重置 active/charge |
| 冻结计数 | `Deactivate()` 无条件 `UnfreezeStats()`（脱装/二次回调会下溢报错） | `statsFrozen` 配对，`OnDestroy` 兜底解冻 |
| 空引用 / 异常 | 多处无判空；`PatchAll` 与物品注册无 try/catch | 全部判空；逐类打补丁 + try/catch；图标加载失败仅 warning |
| 图标读取 | `Awake` 读盘两次同一 PNG | 静态缓存只读一次；按实际小写文件名加载 |
| 开关键生效时机 | 仅 `Player.Awake` 读取一次 | 每帧同步配置；`[Keybind]` 在当前 Nautilus 不显示控件，改 cfg 后需重启 |
| 老存档解锁 | 仅分析条目触发 | 额外 `PDAScanner.Deserialize` 后缀补解锁（检查 `KnownTech.Contains` 或 `analyzedTech`） |
| 版本号 | 包 / Assembly / mod.json 为 1.0.0，DLL `[BepInPlugin]` 为 1.0.1 | 统一 1.0.0 |
| 日志 | 2 条启动 `LogInfo`（`Patching ...` / `Patched successfully!`）；无版本检测代码 | 1 条 `Stasis Suit 1.0.0 loaded.`；错误/必要 warning 保留；无版本检测可删 |
| 语言 / 汉化 | 仅英文，无 `language/` | 中文本地化 + 英文键表 + 选项本地化补丁 |
| 打包目录 | `Plugins/StasisSuit/`（Plugins 前缀） | zip 根目录 `StasisSuit/`（DLL 文件名不变）；无 `mod.json` |

**没动的**：

- 物品定义全部字段：ClassID `StasisSuitItem`、英文名 / 描述原文、克隆模板 `TechType.UltraGlideFins`（上游刻意如此，作者源码确认；不改成 `ReinforcedDiveSuit`）、背包尺寸 2×2、`EquipmentType.Body`、配方（高级接线盒 ×1 + 磁铁矿 ×2 + 纤维布 ×2，产出 1）、制作台 Fabricator → Personal → Equipment、解锁前置 `StasisRifle`（分析数量 1）、PDA 分组 Personal → Equipment。
- 玩法数值与逻辑：`ChargeRate = 5`、`MaxIconFill = 60`、`DeactivateSound = null`、`container.localScale = 0.75`（保留调用；实际倍率由 EII `UpdatePositions` 的 `iconSizeScale` 覆盖为默认 1.0，这是上游与前置库交互的原有表现）；其余前置库默认值（`MaxCharge 100`、`MinCharge 0`、`DrainRate 5`、`MinIconFill -50`、初始 `charge 0`、toggle 按下触发、激活/失败音效路径）未改；`canActivate()` 要求满能量、激活后不能手动按键取消的规则保留。
- 配置结构：`[Menu("Stasis Suit")]`、`[Keybind("Stasis Suit Key", Tooltip = ...)]`、字段名 `StasisSuitKey`、默认 `KeyCode.F`、cfg 路径 `BepInEx/config/StasisSuit/config.json`。
- 插件 GUID `EldritchCarMaker.StasisSuit`、插件名 `Stasis Suit`、程序集名 `StasisSuit.dll`、Harmony ID `EldritchCarMaker_StasisSuit`、命名空间 `StasisSuit` / `StasisSuit.Patches`、类名 `QMod` / `Config` / `StasisSuitItem` / `StasisSuitMono` / `PlayerPatch`。
- 前置库 `EquippableItemIcons` 本身的行为（图标布局、倒置、音效、选项）未改。

## 类型对比

`ilspycmd -l c` 旧 / 新对比：

- 只在旧版：全部是编译器 polyfill / 特性（`System.Diagnostics.CodeAnalysis.*`、`System.Index.ThrowHelper`、`System.Range.HashHelpers/ThrowHelper`、`System.Runtime.CompilerServices.*`、`System.Runtime.Versioning.RequiresPreviewFeaturesAttribute`），允许，无业务类型缺失。
- 只在新版：`StasisSuit.PluginInfo`、`StasisSuit.Localization`、`StasisSuit.Patches.LegacyUnlock`、`StasisSuit.Patches.AddHeading_Localize`、`StasisSuit.Patches.AddChoiceOption_Localize`、`StasisSuit.Patches.AssignTooltip_Localize`（均为新增辅助/汉化类型），以及 `StasisSuit.StasisSuitMono.<>O`（静态方法组委托缓存，编译器生成）。
- 业务类型一一对应：`StasisSuit.QMod`、`StasisSuit.Config`、`StasisSuit.StasisSuitItem`、`StasisSuit.StasisSuitMono`、`StasisSuit.Patches.PlayerPatch`。

## 目录

- `src/StasisSuit/`
  - `QMod.cs`：BepInEx 入口（注册语言、注册物品、逐类打 Harmony 补丁、单行日志）
  - `PluginInfo.cs`：GUID / 名称 / 版本常量
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("Stasis Suit")]` + `[Keybind] StasisSuitKey = KeyCode.F`）
  - `StasisSuitItem.cs`：`CustomPrefab` 注册（物品、配方、解锁、装备、PDA 分组）
  - `StasisSuitMono.cs`：挂在 `Player` 上：HUD 图标创建/配置同步、静态事件包装、`FreezeStats` / `UnfreezeStats` 配对控制
  - `Localization.cs`：加载并注册 `language/`（跳过 English.json），按当前语言翻译
  - `Patches/OptionsLocalization.cs`：Mods 选项标题 / 标签 / tooltip 汉化
  - `Patches/PlayerPatch.cs`：`Player.Awake` 后缀加 `StasisSuitMono`
  - `Patches/LegacyUnlock.cs`：`PDAScanner.Deserialize` 后缀给老存档补解锁
  - `Polyfills.cs`：net472 下 `required` 成员特性的最小 polyfill
  - `Properties/AssemblyInfo.cs`：程序集信息（保留上游 Guid `a884359e-d474-4512-a69b-002cab1b68fe`）
  - `language/`：`English.json`、`Chinese (Simplified).json`（各 5 条，键一致）
  - `lib/EquippableItemIcons.dll`：编译期参考程序集（本仓库 EquippableItemIcons 1.4.1 重建版，`Private=false`，不随包分发）
  - `StasisSuit.csproj`
- `work/package.py`：打包脚本（DLL + `work/original/.../Assets` 原样复制 + `language` + `LICENSE`）；`original/`、`decompiled/`、`ghsrc/`、`gamecls/`、`out/` 不入库。

## 打包产物

`release/停滞服_Nautilus_v1.0.0.zip`（32,146 字节），解压后为 `StasisSuit/`（DLL + `Assets/` 两张 PNG + `language/` 两份 JSON + `LICENSE.txt`）。
DLL MD5：`f6bde63974b12f03ff20e9d12f4c800c`（17,408 字节）；zip MD5：`d6c732694d0793e65ff542b02b7e2e2b`。
构建结果：`dotnet build -c Release` **0 错误 0 警告**。

## 未解决 / 存疑

- 当前 Nautilus 1.0.0-pre.56 不渲染 `[Keybind]` 控件，开关键只能在 `BepInEx/config/StasisSuit/config.json` 里改（与仓库其它保留 `[Keybind]` 的系列相同）。
- 必须安装重建版 Equippable Item Icons 1.4.1（`release/可装备物品图标_Nautilus_v1.4.1.zip`），否则 BepInEx 会因缺少 `EldritchCarMaker.EquippableItemIcons` 硬依赖跳过本插件。
- 上游克隆模板为 `TechType.UltraGlideFins`（不是强化潜水服），作者源码亦如此；本版未改，若实机发现模型/行为异常再评估是否换模板。
- 本版按仓库规则未部署到游戏目录、未实机运行，运行时行为基于反编译、作者源码与真实程序集编译验证。
