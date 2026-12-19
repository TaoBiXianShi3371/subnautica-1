# Shield Suit（护盾服）

为《深海迷航》增加一件可制作的装备 **护盾服**（TechType `ShieldSuitItem`，占身体槽位）：装备后按快捷键可开启短时个人护盾，期间免疫一切伤害；护盾耗尽后自动关闭并快速回充。蓝图随原版「独眼巨人号护盾发生器」（`CyclopsShieldModule`）一并解锁，在 **工作台（Fabricator）→ Personal → Equipment** 制造。

> 来源：反编译自 Nexus 成品 `ShieldSuit-1951-1-0-0-1733448875.zip` 中的 `Plugins/ShieldSuit/ShieldSuit.dll`（版本 1.0.0，作者 **EldritchCarMaker**，插件 GUID `EldritchCarMaker.ShieldSuit`），并对照作者仓库 `EldritchCarMaker/My-Subnautica-Mods` 的 `ShieldChip/`（ShieldSuit 源码）与 `EquippableItemIcons/`（依赖库源码）按真实游戏程序集重新编译。
> 依赖：**BepInEx 5.4.23.x** + **0Harmony**（BepInEx 自带）+ **Nautilus**（`com.snmodding.nautilus`，硬依赖）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。
> **不再依赖 Equippable Item Icons**：上游 DLL 引用的 `EquippableItemIcons.API` 是 QModManager/SMLHelper 时代的独立前置模组（本机环境未安装，且没有 BepInEx 版），本版把用到的 HUD 图标/装备检测/按键充能逻辑内嵌进 `ShieldSuit.dll`（命名空间 `ShieldSuit.Hud`），单 DLL 即可运行。

## 安装

把压缩包里的 `ShieldSuit/` 解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/ShieldSuit/
├── ShieldSuit.dll
├── Assets/
│   ├── ShieldSuitIconRotate.png   # HUD 图标（与物品图标同图，旋转 180° 作为充能条）
│   └── ShieldSuitItem.png         # 物品/蓝图图标
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json               # 仅作键表，不注册进 Nautilus 的 English 行
└── LICENSE.txt
```

前置：BepInEx 5（x64）、Nautilus。上游压缩包把 DLL 包在 `Plugins/ShieldSuit/` 下，本版按仓库约定拉平为 `ShieldSuit/`（DLL 文件名不变）。

## 玩法与参数

### 解锁条件

- 蓝图通过 Nautilus `SetUnlock(TechType.CyclopsShieldModule)` 挂在**独眼巨人号护盾发生器**（`CyclopsShieldModule`）的分析/解锁条目上：**解锁独眼巨人号护盾发生器蓝图时，护盾服蓝图同时解锁**。没有单独的碎片或扫描目标。
- PDA 蓝图位置：`TechGroup.Personal` → `TechCategory.Equipment`（个人 → 装备）。
- **老存档补解锁**（本版新增）：游戏只在 `CyclopsShieldModule` 解锁的瞬间查分析表，先解锁该模块再装本模组的存档不会触发。本版在 `PDAScanner.Deserialize` 后缀里检查存档是否 `KnownTech.Contains(CyclopsShieldModule)`，满足且尚无护盾服蓝图时静默补发（只记 Debug 日志）。

### 制作位置与配方

- 制造台：`CraftTree.Type.Fabricator`（工作台），标签页 `Personal` → `Equipment`。
- 配方（`craftAmount = 1`）：

| 产物 | 原料 |
|---|---|
| `ShieldSuitItem` ×1 | `AdvancedWiringKit`（高级接线盒）×1、`FiberMesh`（纤维布）×2、`Polyaniline`（聚苯胺）×1、`PrecursorIonPowerCell`（先驱者离子动力电池）×1 |

### 物品

- 物品 ID / TechType：`ShieldSuitItem`（显示名 `Shield Suit` / 护盾服）。
- 装备类型：`EquipmentType.Body`（身体槽位），克隆原版 `TechType.ReinforcedDiveSuit`（强化潜水服）prefab；背包占用 `2 × 2`。
- 物品描述：`suit that allows use of a short lasting, but quick charging, personal shield`（中文：内置个人护盾的潜水服。护盾持续时间较短，但充能速度很快。）。

### 护盾机制与数值

| 项目 | 数值 |
|---|---|
| 装备位置 | 身体槽（`EquipmentType.Body`），只有装备时才能充能/开启/显示 HUD 图标 |
| 护盾能量上限 `MaxCharge` | 100 |
| 开启时消耗 `DrainRate` | 5 / 秒（满能量可维持 **20 秒**） |
| 关闭时充能 `ChargeRate` | 20 / 秒（空能量约 **5 秒**回满；仅装备状态下充能） |
| 开启条件 | 玩家存在、未驾驶载具（`!player.isPiloting`）、`player.GetMode() == Player.Mode.Normal`（普通步行）、PDA 未打开、鼠标光标未显示；按默认快捷键 **F**（按下瞬间触发，`Input.GetKeyDown`） |
| 关闭条件 | 再按一次快捷键、能量降到 0、或护盾服被脱下（自动关闭） |
| 冷却/延迟 | 无 |
| 护盾效果 | `Player.liveMixin.shielded = true`，期间 `LiveMixin.TakeDamage` 的伤害被清零（生命值不掉） |
| 激活音效 | `event:/sub/cyclops/install_mod`（一次性，2D 位置在玩家身上）；关闭音效：无（上游把 `DeactivateSound` 设为 `null`） |
| 循环音效 | `event:/sub/cyclops/shield_on_loop`（挂在玩家身上的 `FMOD_CustomEmitter`，开启播放、关闭停止） |
| 护盾特效 | 从 `LightmappedPrefabs` 的 `Cyclops` prefab 克隆 `SubRoot.shieldFX`（`MeshRenderer`），挂到主相机下：缩放 `0.5, 0.5, 0.5`，局部旋转 `(0, 180, 0)`；`_Intensity` / `_ImpactIntensity` 通过 `MoveTowards(..., deltaTime / 2f)` 在约 2 秒内淡入/淡出，归零后隐藏；`_ImpactIntensity` 恒为 0 |
| 能量初始值 | 0（首次装备后需先充能约 5 秒才能有效开启；能量为 0 时按 F 会立刻关闭） |

### 可调项（Mods 选项）

配置使用 Nautilus `ConfigFile`（JSON 位于 `BepInEx/config/ShieldSuit/config.json`），在游戏 **选项 → MODS → 护盾服** 页显示（中文标签由本模组语言文件提供）：

| 项 | cfg 字段 / 类型 | 取值 | 默认 | 说明 |
|---|---|---|---|---|
| 护盾服开关按键 | `ShieldSuitKey` / `KeyCode` | 任意 `KeyCode`（下拉选择） | `F`（KeyCode.F = 102） | 装备护盾服时按此键切换护盾开/关；本版在每帧同步该配置，改动后立即生效，无需重载存档 |

上游的独立依赖 `EquippableItemIcons` 自带两个配置项（`SoundsActive` 默认 `true`、`iconSizeScale` 默认 `1`）。本版内嵌后不再有这两个 cfg：音效固定开启、图标缩放固定 `1.0`。

### HUD 图标

- 装备护盾服后，快捷栏右侧出现一个 HUD 图标（`Assets/ShieldSuitIconRotate.png`，前景 + 背景两层 `uGUI_ItemIcon`，容器旋转 `(0, 180, 180)` 使充能条自上而下消退；位置沿用上游公式：右槽位右侧 +10，交替左右排布、间距 80）；图标缩放 1.0；未装备或在载具快捷栏时隐藏。
- 充能进度通过 `uGUI_ItemIcon.SetProgress(0, FillMethod.Vertical)` + 前景/背景材质 `_FillValue = Lerp(-50, 60, charge / 100)` 显示（`MaxIconFill = 60`、`MinIconFill = -50`，`fadeBackground = true`）。
- 图标与充能逻辑由内嵌的 `ShieldSuit.Hud` 子集实现（`HudItemIcon` / `ActivatedEquippableItem` / `Registries` / `HudItemIconManager`），默认值、键位判定与上游 `EquippableItemIcons` 1.4.1 的 `ActivatedEquippableItem` 保持一致（`ActivationType.Toggle`、`OnKeyDown = true`、`AutoIconFade = true`）。

## 本次修复 / 清理

| 项目 | 现象 / 根因 | 改动 |
|---|---|---|
| 缺失前置依赖（无法编译/无法运行） | 上游引用 `[EquippableItemIcons]` 程序集的 `ActivatedEquippableItem` / `HudItemIcon` / `Registries`；该前置为 QModManager/SMLHelper 版模组，本机 BepInEx 环境未安装，直接编译报 `CS0246`，运行会 `FileNotFoundException` | 按作者仓库 `EquippableItemIcons` 源码内嵌所需子集到 `ShieldSuit.Hud`（去掉未使用的 `ChargableEquippableItem`、多物品/多模式分支），单 DLL 自包含 |
| publicized 成员访问 | 上游用 publicized 程序集直接访问 `uGUI_ItemIcon.foreground/background`、`uGUI_QuickSlots.icons/target/GetPosition()`、`Player.mode` | 改为缓存的 `AccessTools.FieldRefAccess` / `AccessTools.Field` / `AccessTools.Method` 反射访问；`player.mode` 改用公开的 `player.GetMode()` |
| 补丁注册无异常隔离 | 上游 `Harmony.PatchAll()` 无保护，任一补丁失败会中断 `Awake`（物品注册直接不执行） | 按类逐个 `harmony.CreateClassProcessor(type).Patch()`，每类独立 `try/catch` + Error 日志；物品注册也单独 `try/catch` |
| 启动刷屏日志 | 上游打印 `Patching EldritchCarMaker_ShieldSuit`、`Patched successfully!`；内嵌的 EII 还会在每次注册/等待时打印 `Recieved HudItemIcon`、`Finished setup of ...` 等 | 删除，仅保留一行 `Shield Suit loaded.`（本模组无版本检测逻辑） |
| HUD 图标创建时机 | 上游 `Awake` 注册图标时直接访问 `uGUI.main.quickSlots` 且不判空；`quickSlots.icons` 未就绪时依赖协程等待 | `MakeIcon()` 在 `uGUI.main/quickSlots` 为空时直接返回，由管理器每 5 帧检查并在 `container` 被销毁/为空时自动重建；`UpdatePositions()` 对 `icons == null` 直接跳过 |
| 图标 PNG 重复读盘 | 上游 `ShieldSuitMono.Awake` 每次进存档/每次新建 Player 都调用两次 `LoadSpriteFromFile`（前景/背景丢弃一个 Sprite），且 `Registries` 每次 `Awake` 又读一次 | 静态缓存，只在首次需要时加载一次 `ShieldSuitIconRotate.png` |
| 空引用防护 | 上游 `Activate()` 直接 `shieldFX.gameObject.SetActive(true)`、`Deactivate()` 直接 `sfx.Stop()`、`OnSubPrefabLoaded` 直接取 `SubRoot` 与 `sub.shieldFX`、`WaitForLMP` 条件不判空；Cyclops prefab 未加载完/加载失败/主相机为空时按 F 会 NRE | `Activate`/`Deactivate`/`OnSubPrefabLoaded`/`LoadIconSprite` 全部判空；主相机为空时销毁克隆特效不再挂载；特效加载完成时按当前护盾状态决定初始显隐；`Update` 在护盾已淡出到 0 时直接早退，不再每帧写材质 |
| 快捷键改动不生效 | 上游只在 `ShieldSuitMono.Awake` 把 `QMod.config.ShieldSuitKey` 写入图标一次，Mods 页改键后仍是旧键 | `ShieldSuitMono.Update` 每帧同步配置值（一次字段读取），改键立即生效 |
| 重复订阅事件 | 每次新建 `Player` 都会对静态 `hudItemIcon` 再 `+= Activate/Deactivate`；若旧 `OnDestroy` 未及时执行会重复触发 | 先 `-=` 再 `+=`，保证单订阅 |
| 老存档看不到蓝图 | 蓝图挂在 `CyclopsShieldModule` 的分析条目上，已解锁该模块的存档不会再触发解锁 | 新增 `LegacyUnlockPatch`（`PDAScanner.Deserialize` 后缀）静默补解锁 |
| 失效/未用字段 | 上游 `ShieldSuitMono.FixedUpdatesSinceCheck` 从未被读写 | 删除 |
| 版本号不一致 | 上游压缩包/`AssemblyVersion` 为 **1.0.0**，DLL 的 `[BepInPlugin]` 写的是 `1.0.1` | 统一为 **1.0.0**（`PluginInfo`、csproj `<Version>`、`AssemblyInfo`、`package.py`） |
| 依赖声明缺失 | 上游未声明 Nautilus 依赖，加载顺序靠其它模组保证 | 补 `[BepInDependency("com.snmodding.nautilus", HardDependency)]` |
| Mods 选项无中文 | 上游只有英文属性文本，且无语言文件 | 新增 `language/Chinese (Simplified).json` + `English.json`（键表），`Localization.cs` 在 Nautilus 里注册中文；`OptionsLocalization` 前缀改写标题/按键标签（`AddHeading` 用 `HarmonyPriority.High` 抢在 Nautilus 折叠标题前缀之前）、`AssignTooltip` 后缀改写 tooltip |

**没动的**：

- 物品定义全部字段：ClassID `ShieldSuitItem`、名称/描述文案、克隆模板 `TechType.ReinforcedDiveSuit`、背包尺寸 `2×2`、`EquipmentType.Body`、配方原料与数量、工作台标签 `Personal → Equipment`、解锁前置 `CyclopsShieldModule`、PDA 分组 `Personal → Equipment`。
- 装备检测逻辑（按 `Equipment.GetSlots(equipmentType)` 遍历槽位比较 TechType，对应上游 `Utility.EquipmentHasItem`）。
- 护盾数值与表现：`MaxCharge 100`、`ChargeRate 20`、`DrainRate 5`、`MaxIconFill 60`、`MinIconFill -50`、图标缩放 `1.0`、快捷键判定条件、音效路径 `event:/sub/cyclops/shield_on_loop` 与 `event:/sub/cyclops/install_mod`、特效从 `Cyclops` prefab 克隆 `SubRoot.shieldFX` 后的缩放/旋转/淡入淡出速度。
- 插件 GUID `EldritchCarMaker.ShieldSuit`、名称 `Shield Suit`、程序集名 `ShieldSuit.dll`、Harmony ID `EldritchCarMaker_ShieldSuit`、命名空间 `ShieldSuit` / `ShieldSuit.Patches`、类名 `QMod` / `Config` / `ShieldSuitItem` / `ShieldSuitMono` / `PlayerPatch`。
- 配置框架（Nautilus `[Menu("Shield Suit")]` + `[Keybind]`，JSON 存于 `BepInEx/config/ShieldSuit/`）与默认键 `KeyCode.F`。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 外部依赖 | 需要 `EquippableItemIcons.dll`（QModManager/SMLHelper 版前置） | 内嵌 `ShieldSuit.Hud` 子集，只依赖 BepInEx + Harmony + Nautilus |
| 私有成员访问 | publicized 程序集直写/直读 | `AccessTools` 缓存反射；`player.GetMode()` 取代 `player.mode` |
| 补丁注册 | `Harmony.PatchAll()` 无保护 | 逐类应用 + `try/catch` |
| 启动日志 | `Patching ...` / `Patched successfully!`（+ EII 日志） | 一行 `Shield Suit loaded.` |
| 版本号 | DLL 内 `1.0.1`，包/Assembly 为 `1.0.0` | 全部统一 `1.0.0` |
| 语言/汉化 | 无语言文件 | `language/` 中文 + 英文键表；中文物品名/tooltip、Mods 页标题/按键标签/提示 |
| 解锁 | 仅分析条目 | 分析条目 + 老存档 `PDAScanner.Deserialize` 补解锁 |
| 健壮性 | 多处无判空、图标重复读盘、改键需重载 | 判空、图标缓存、改键即时生效、事件去重 |
| 打包目录 | `Plugins/ShieldSuit/` | zip 根目录 `ShieldSuit/`（DLL 文件名不变） |

## 类型对比

`ilspycmd -l c` 旧 / 新对比：

- 只在旧版：全部是编译器生成的 polyfill / 特性（`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Index/Range.*`、`System.Runtime.Versioning.*`），无业务类型缺失。
- 只在新版：`ShieldSuit.Hud.HudItemIcon`、`ShieldSuit.Hud.ActivatedEquippableItem`、`ShieldSuit.Hud.Registries`、`ShieldSuit.Hud.HudItemIconManager`（+ 协程状态机）、`ShieldSuit.Localization`、`ShieldSuit.PluginInfo`、`ShieldSuit.Patches.PlayerStartPatch`、`ShieldSuit.Patches.LegacyUnlockPatch`、`ShieldSuit.Patches.OptionsLocalization` 三个补丁类——均为本次新增的辅助/内嵌类。
- 业务类型一一对应：`ShieldSuit.QMod`、`ShieldSuit.Config`、`ShieldSuit.ShieldSuitItem`、`ShieldSuit.ShieldSuitMono`（+ `<WaitForLMP>d__13`）、`ShieldSuit.Patches.PlayerPatch`。

## 目录

- `src/ShieldSuit/`
  - `QMod.cs`：BepInEx 入口（注册语言、注册物品、逐类打补丁、单行日志）
  - `PluginInfo.cs`：GUID / 名称 / 版本常量
  - `Config.cs`：Nautilus `ConfigFile` + `[Keybind]`（默认 `KeyCode.F`）
  - `ShieldSuitItem.cs`：`CustomPrefab` 注册（物品、配方、解锁、装备、PDA 分组）
  - `ShieldSuitMono.cs`：挂在 `Player` 上：HUD 图标创建与事件订阅、护盾特效加载/淡入淡出、音效
  - `Localization.cs`：注册 `language/` 并翻译 Mods 选项文本
  - `Polyfills.cs`：net472 下 `required` 成员特性的最小 polyfill
  - `Hud/HudItemIcon.cs`、`Hud/ActivatedEquippableItem.cs`、`Hud/Registries.cs`、`Hud/HudItemIconManager.cs`：内嵌的 Equippable Item Icons 子集
  - `Patches/PlayerPatch.cs`：`Player.Awake` 后加 `ShieldSuitMono`；`Player.Start` 后加 `HudItemIconManager`
  - `Patches/LegacyUnlockPatch.cs`：`PDAScanner.Deserialize` 后缀补解锁
  - `Patches/OptionsLocalization.cs`：Mods 页标题/按键标签/tooltip 汉化
  - `Properties/AssemblyInfo.cs`：程序集信息（保留上游 Guid `e91abb4b-b08d-4add-9093-bccda2bc8134`）
  - `language/`：`English.json`、`Chinese (Simplified).json`
  - `ShieldSuit.csproj`
- `work/package.py`：打包脚本（DLL + `work/original/.../Assets` 原样复制 + language + LICENSE）；`original/`、`decompiled/`、`ghsrc/`、`gamecls/` 不入库。

## 打包产物

`release/护盾服_Nautilus_v1.0.0.zip`（68,158 字节），解压后为 `ShieldSuit/`（DLL + `Assets/` 两张 PNG + `language/` 两份 JSON + `LICENSE.txt`）。
DLL MD5：`abc812d9576bdbd6e3d2a1e6e5be5736`；zip MD5：`0249638334df327dfde00aa3b8cc6288`。
