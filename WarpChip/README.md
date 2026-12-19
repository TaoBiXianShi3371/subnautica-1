# Warp Chip（折跃芯片）

给玩家添加一套「折跃」装备：**折跃芯片（Warp Chip）** / **终极折跃芯片（Ultimate Warp Chip）** 两枚芯片，以及 **折跃信标（Teleping beacon）**、**载具折跃模块（Teleping Vehicle Module）** 两件配套物品。装备芯片后按一个键即可向前方短距离折跃，长按同一按键约 5 秒可返回基地 / 命中的信标 / 装有模块的载具 / 逃生舱。

> 来源：反编译自 Nexus 成品包 `WarpChip-1948-1-0-0-1733446918.zip`（`Plugins/WarpChip/WarpChip.dll`），按真实游戏程序集（`Assembly-CSharp` / `Assembly-CSharp-firstpass` / `UnityEngine` / `BepInEx` / `Nautilus` / `EquippableItemIcons`）重新编译。
> 作者：EldritchCarMaker（插件 GUID `EldritchCarMaker.WarpChip`）。程序集名 `WarpChip`；版本 `1.0.0`。
> 版本说明：上游 DLL 的 `AssemblyVersion` / `AssemblyFileVersion` 为 `1.0.0.0`、发布包为 1.0.0，但 `[BepInPlugin]` 字符串写的是 `1.4.1`；本版按发布包统一为 **1.0.0**。
> 依赖：**BepInEx 5.4.23.x（x64）** + **Nautilus**（`com.snmodding.nautilus`）+ **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，本仓库同为 1946–1955 批次重建的 `release/可装备物品图标_Nautilus_v1.4.1.zip`，满足上游声明的 `>= 1.4.0`）。仅适用于初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `WarpChip`（上游包里多了 `Plugins/` 前缀，已拉平）：

```
BepInEx/plugins/WarpChip/
├── WarpChip.dll
├── Assets/
│   ├── WarpChipIcon.png          # 折跃芯片 / 终极折跃芯片的物品图标（原包原样）
│   └── WarpChipIconRotate.png    # 快捷栏两侧的 HUD 折跃图标（原包原样）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置（都必须先装）：

1. **BepInEx 5.4.x**（x64）
2. **Nautilus**（`com.snmodding.nautilus`）
3. **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1；本仓库成品 `release/可装备物品图标_Nautilus_v1.4.1.zip`）——本模组通过它的 `ActivatedEquippableItem` / `ChargableEquippableItem` / `Registries` 驱动 HUD 折跃图标与蓄力回城，发行包**不**内置该 DLL。

不要放进 `plugins/Tobey/...` 之类的包裹子目录。没有 `Configurations/` 目录；可调项由 Nautilus `ConfigFile` 保存在 **`BepInEx/config/WarpChip/config.json`**。

## 物品一览

| ClassID / TechType | 英文名 | 中文名 | 装备槽 | 制作位置 | 解锁 |
|---|---|---|---|---|---|
| `WarpChip` | Warp Chip | 折跃芯片 | `EquipmentType.Chip`（芯片） | 制造机 → Personal → Equipment | 完成扫描**裂空者（Warper）** 的 PDA 条目 |
| `UltimateWarpChip` | Ultimate Warp Chip | 终极折跃芯片 | `EquipmentType.Chip`（芯片） | 制造机 → Personal → Equipment | 解锁 **孵化酶（HatchingEnzymes）** 蓝图 |
| `telepingbeacon`（全小写） | Teleping beacon | 折跃信标 | `EquipmentType.Hand`（手持）+ `QuickSlotType.Selectable` | 制造机 → Machines | 解锁折跃芯片蓝图 |
| `TelePingVehicleModule` | Teleping Vehicle Module | 载具折跃模块 | `EquipmentType.VehicleModule`（载具模块）+ `QuickSlotType.Passive` | 载具升级站树（`SeamothUpgrades`）→ Root → CommonModules | 解锁折跃信标蓝图 |

四件物品的 PDA 蓝图归类：`WarpChip` / `UltimateWarpChip` / `telepingbeacon` 在 `TechGroup.Personal → TechCategory.Equipment`；`TelePingVehicleModule` 在 `TechGroup.VehicleUpgrades → TechCategory.VehicleUpgrades`。

### 1. 折跃芯片（`WarpChip`）

- 显示名 `Warp Chip` / 折跃芯片；描述 `Allows short range teleportation` / 「允许短距离折跃传送」。
- 模型克隆原版扫描室 HUD 芯片（`TechType.MapRoomHUDChip`，525）；物品图标 `Assets/WarpChipIcon.png`。
- 配方（产出 1 个，制造机 → Personal → Equipment）：

  | 材料 | 数量 | 游戏内中文名 |
  |---|---|---|
  | `PrecursorIonCrystal` (66) | 2 | 先驱者离子晶体 |
  | `ComputerChip` (44) | 1 | 计算机芯片 |
  | `PrecursorIonBattery` (4210) | 1 | 先驱者离子电池 |

- **解锁**：`PDAScanner.Unlock` 后缀——当任意扫描条目解锁且 `entryData.key == TechType.Warper`（2549，裂空者）时，若尚未拥有则执行 `KnownTech.Add(WarpChip, true)` 并提示「已合成折跃芯片蓝图」。
- 另有一条 Nautilus 分析绑定 `SetUnlock(TechType.PrecursorPrisonIonGenerator, 1)`（上游写的是 `(TechType)4242` = `PrecursorPrisonIonGenerator`，本版保留原值、同行为，见「与上游的差异」）。
- **老存档补解锁**：`PDAScanner.Deserialize` 后缀检查存档是否已完成裂空者扫描条目（`PDAScanner.ContainsCompleteEntry(TechType.Warper)`），有且尚无折跃芯片蓝图时静默 `KnownTech.Add(WarpChip, false)`。

### 2. 终极折跃芯片（`UltimateWarpChip`）

- 显示名 `Ultimate Warp Chip` / 终极折跃芯片；描述 `Allows for much faster short range teleportation with little cooldown` / 「大幅加快短距离折跃传送，且冷却时间更短」。
- 模型克隆 `TechType.MapRoomHUDChip`，图标 `Assets/WarpChipIcon.png`。
- 配方（产出 1 个，制造机 → Personal → Equipment）：

  | 材料 | 数量 | 游戏内中文名 |
  |---|---|---|
  | `PrecursorIonCrystal` (66) | 5 | 先驱者离子晶体 |
  | `PrecursorIonPowerCell` (4209) | 1 | 先驱者离子动力电池 |
  | `HatchingEnzymes` (1547) | 1 | 孵化酶 |
  | `WarpChip` | 1 | 折跃芯片 |

- **解锁**：`SetUnlock(TechType.HatchingEnzymes, 1)`（`KnownTechHandler.SetAnalysisTechEntry(HatchingEnzymes, { UltimateWarpChip })`）——解锁孵化酶蓝图时一并解锁。
- 与普通芯片的实际差别：同样使用配置里的折跃距离与冷却，但**每次折跃的充能消耗减半**，且**只要求充能达到一半（2.5 / 5）**即可发动。
- 备注：描述里的 "much faster / little cooldown" 在上游代码中并未改变折跃距离或充能速率，仅体现在上述"半充能即可发动 + 消耗减半"。

### 3. 折跃信标（`telepingbeacon`）

- 显示名 `Teleping beacon` / 折跃信标；描述 `A beacon combined with precursor technology to allow for teleportation when combined with the warp chip` /「结合了先驱者科技的信标，配合折跃芯片使用时可以进行传送」。
- 克隆原版信标（`TechType.Beacon`，508）并追加 `TelePingBeaconInstance` 组件（自带 `PingInstance`、半径 3 的触发器 `SphereCollider`）；图标取原版信标图标（`SpriteManager.Get(TechType.Beacon)`）。
- 配方（产出 1 个，制造机 → Machines）：

  | 材料 | 数量 | 游戏内中文名 |
  |---|---|---|
  | `Beacon` (508) | 1 | 信标 |
  | `PrecursorIonCrystal` (66) | 1 | 先驱者离子晶体 |

- **解锁**：`SetUnlock(WarpChipItem.thisTechType, 1)`——解锁折跃芯片蓝图时一并解锁折跃信标蓝图。
- **行为**：
  - 投掷时（`Beacon.Throw` 后缀）记录 `Player.main.precursorOutOfWater`（玩家当时是否处于先驱者设施的无水空气中）。
  - 长按回城选中它时：`Player.main.OnPlayerPositionCheat(); SetPosition(信标位置 + 0.5 × 前向); SetPrecursorOutOfWater(记录的布尔值)`。
  - 可传送条件（`TeleportAllowed`）：最近 0.5 秒内没有「非触发器且不属于玩家」的碰撞体停留在 3 米触发球内（`OnTriggerStay` 刷新时间戳）。
  - 地图/PDA 标记文字：`Teleping Beacon` /「折跃信标」。

### 4. 载具折跃模块（`TelePingVehicleModule`）

- 显示名 `Teleping Vehicle Module` / 载具折跃模块；描述 `A vehicle upgrade module, used to modify the vehicle's internal beacon into a teleping beacon and allow instant teleportation through the use of a warp chip` /「载具升级模块，可将载具内置信标改造成折跃信标，配合折跃芯片即可瞬间传送」。
- 模型克隆原版载具储物模块（`TechType.VehicleStorageModule`，2103）；图标取 `SpriteManager.Get(VehicleStorageModule)`。
- 配方（产出 1 个，载具升级站树 `CraftTree.Type.SeamothUpgrades` → `Root` → `CommonModules`，即月池载具升级控制台 / 海蛾号升级面板）：

  | 材料 | 数量 | 游戏内中文名 |
  |---|---|---|
  | `telepingbeacon`（折跃信标） | 1 | 折跃信标 |
  | `AdvancedWiringKit` (34) | 1 | 高级接线盒 |

- **解锁**：`SetUnlock(TelePingBeacon.ItemTechType, 1)`——解锁折跃信标蓝图时一并解锁。
- **行为**：适用于 `Vehicle` 的两类载具——**海蛾号（SeaMoth）与海虾号（Exosuit）**（`Vehicle.Awake` 前缀自动给所有载具挂 `TelePingVehicleInstance`）。当载具模块槽中至少有 1 个本模块、载具已通电（`IsPowered()`）且未停靠（`!docked`）时：该载具的 ping 可被长按回城选中，选中后执行 `Vehicle.OnHandClick(Player.main.guiHand)` 直接进入载具。不在上述条件时 ping 显示红色，满足时显示绿色（模块被移除后恢复 ping 原本颜色）。

### 按键与用法

- 装备 `WarpChip` 或 `UltimateWarpChip` 后，快捷栏两侧出现折跃 HUD 图标（`Assets/WarpChipIconRotate.png`）。触发键为配置项 `ControlKey`，默认 **`J`**（`KeyCode.J` = 106）。
- **短距离前向折跃（点按后松开）**：
  - 引擎为 `ActivatedEquippableItem`，`OnKeyDown = false`（监听 `Input.GetKeyUp`），`activationType = OnceOff`。
  - 可发动条件（`CanActivate`）：`itemIcon.charge == MaxCharge`（未装终极芯片时，满 5 点）/ `charge >= MaxCharge / 2`（装备终极芯片时，≥ 2.5 点）；且 `!Cursor.visible`、玩家对象存在、`!player.isPiloting`、`player.mode == Player.Mode.Normal`。
  - 距离：`player.IsInside()` 时取 `DefaultWarpDistanceInside`（默认 10），否则取 `DefaultWarpDistanceOutside`（默认 15），代码内 `Mathf.Clamp(…, 0, 25)`。若 `Targeting.GetTarget(player.gameObject, 距离, out _, out 命中距离)` 命中前方障碍，则实际距离 = `命中距离 - 1`。
  - 位移：`player.SetPosition(player.transform.position + player.camRoot.GetAimingTransform().forward * 实际距离)`；随后播放约 0.25 秒的 `TeleportScreenFXController` 折跃屏幕特效。
  - 充能消耗：`charge -= Mathf.Lerp(0, MaxCharge, 实际距离 / 最大距离)`（按位移比例扣 0–5 点，走满全程扣满 5 点；终极芯片减半）。
  - 回充：`MaxCharge = 5`，`DrainRate = 0`，`ChargeRate = MaxCharge / clamp(DefaultWarpCooldown, 0.1, 20)`。默认冷却 5 秒 → 回满 5 点需要 5 秒（1 点/秒）；回充持续进行，无额外延迟。
  - 音效：成功折跃 / 开始蓄力 `event:/creature/warper/portal_open`（`activateSound` / `ChargingReleasedSound`）；`DeactivateSound = null`、`ChargingStartSound = null`；条件不满足时的失败音效由 Equippable Item Icons 提供（`event:/tools/transfuser/fail`，受前置库 `SoundsActive` 开关控制）。
- **长按回城（Return to Base）**：
  - 按住同一按键时隐藏的 `chargingIcon`（`ChargableEquippableItem`，`ShouldMakeIcon = false`，不显示自己的图标）开始蓄力：`MaxCharge = 100`、`ChargeRate = 20/s`、`MinChargeRequiredToTrigger = 100`、`AutoReleaseOnMaxCharge = true` → **按住约 5 秒**蓄满后自动释放并回调 `ReturnToBase()`。
  - 蓄力期间 HUD 图标显示蓄力进度（`chargingIcon.charge >= 5` 时画蓄力填充，否则画短距离折跃充能填充）。
  - 回城后紧随的松键不会再触发一次短距离折跃（`justTeleportedToBase` 抵消一次 `TryTeleport`）。
  - `ReturnToBase()` 目标优先级：
    1. **可用的折跃信标 / 载具 ping**：`TelePingInstance.GetTelePing()` 选出当前可传送且朝向最接近准星的实例（`TelePingInstance` 启用期间注册到静态列表；准星判据为与视线方向点积，基准 0.9848 ≈ 10°）。折跃信标 → 传送到信标前 0.5 米并恢复无水状态（带 1 秒电影模式过渡）；载具 → 直接进入载具（无电影模式）。
    2. **当前所在基地/载具** `player.currentSub`：若通过有效性检查（`Player.CheckSubValid`：存活且漏水 ≤ 0.2）且内部有 `RespawnPoint`，传送到其出生点。
    3. **最近待过的有效基地/载具** `player.lastValidSub`：同样条件，传送到其出生点并 `player.SetCurrentSub(lastValidSub, false)`。
    4. **逃生舱**（仅当 `CanTeleportToLifepod = true` 时）：优先 `player.lastEscapePod`（本次游戏会话中进入过的逃生舱，`MaxDistanceToTeleportToLifepod` 为 0 时不限距离，否则要求距离 ≤ 该值）→ 提示「未找到安全的基地，正在传送至逃生舱」并 `RespawnPlayer()`；若上一个逃生舱为空或超距，且 `TeleportToLifepodOnOldSave = true`，则退回使用主逃生舱 `EscapePod.main`（同样受距离项约束）。
    5. 都不满足：提示「传送失败：未找到安全的传送地点」。
- **HUD 图标颜色**：折跃信标与载具 ping 每帧刷新颜色——可传送为绿色 `(0,1,0)`，不可传送为红色 `(1,0,0)`（载具无模块时不改色）。

### 配置项（Mods 选项 / cfg）

由 Nautilus `ConfigFile`（`[Menu("Warp Chip")]`）保存到 **`BepInEx/config/WarpChip/config.json`**。7 个字段都会读写该 JSON；但上游只给前 3 个加了 Nautilus 选项特性，后 4 个没有 `[Slider]` 等特性（`MenuAttribute.MemberProcessing` 默认 `Explicit`），所以**只存在于 JSON，不会显示在 Mods 选项页**，需要手改 JSON 并重启游戏。

| JSON 字段 | 界面标签 / 中文 | 类型 | 默认值 | 范围 / 约束 | 说明 |
|---|---|---|---|---|---|
| `ControlKey` | `Warp Key` / 折跃按键（`[Keybind]`） | `KeyCode`（JSON 字符串，如 `"J"`） | `KeyCode.J`（106） | — | 装备芯片时按此键点按折跃 / 长按回城；只在首次创建 HUD 图标（首次进入世界）时读取一次，改键后需重启游戏 |
| `CanTeleportToLifepod` | `Can Teleport To Lifepod` / 可传送至逃生舱（`[Toggle]`，Mods 页可见） | bool | `false` | 开 / 关 | 回城找不到可用基地/信标/载具时，是否允许传送到逃生舱（同时是下一个开关的总开关） |
| `TeleportToLifepodOnOldSave` | `Teleport To Main Lifepod` / 传送至主逃生舱（`[Toggle]`，Mods 页可见） | bool | `false` | 开 / 关 | 本次会话未进入过逃生舱（`lastEscapePod` 为空）或超出距离时，是否仍传送至主逃生舱 `EscapePod.main` |
| `MaxDistanceToTeleportToLifepod` | —（仅 JSON） | int | `0` | `0` = 不限距离；非 0 时要求玩家与目标逃生舱距离 ≤ 该值（负数等价于永远超距） | 逃生舱距离上限（米） |
| `DefaultWarpDistanceOutside` | —（仅 JSON） | int | `15` | 使用时 `Clamp(0, 25)` | 水下/室外点按折跃的最大距离（米） |
| `DefaultWarpDistanceInside` | —（仅 JSON） | int | `10` | 使用时 `Clamp(0, 25)` | `player.IsInside()` 为真（基地/载具等室内）时的折跃最大距离（米） |
| `DefaultWarpCooldown` | —（仅 JSON） | float | `5` | 使用时 `Clamp(0.1, 20)` | 充能回满时间（秒）；`ChargeRate = 5 / 该值` |

`config.json` 示例：

```json
{
  "ControlKey": "J",
  "CanTeleportToLifepod": false,
  "TeleportToLifepodOnOldSave": false,
  "MaxDistanceToTeleportToLifepod": 0,
  "DefaultWarpDistanceOutside": 15,
  "DefaultWarpDistanceInside": 10,
  "DefaultWarpCooldown": 5.0
}
```

- **Mods 选项页**：显示分类标题「折跃芯片」与两个中文开关（标签/提示走 `language/Chinese (Simplified).json` + `OptionsLocalization`）。`[Keybind]` 项在当前 Nautilus（1.0.0-pre.56）因 `ModKeybindOption` 已被删除而不会生成可点的按键控件（与仓库其他系列一致，保留 `[Keybind]` 以维持上游配置结构）；改键请直接编辑 `config.json` 的 `ControlKey` 并重启游戏。
- 距离 / 冷却字段在每次使用时实时读取 `QMod.config` 的当前内存值；由于 Nautilus 只在启动 `Awake` 时加载一次 JSON，手改 JSON 后需**重启游戏**才生效。
- 中文选项标签/提示同时保留在语言文件中；物品名、tooltip、运行时消息（折跃信标标签、蓝图合成提示、回城提示）全部经语言文件解析，`English.json` 只作键表、**不**注册进 Nautilus 的 English 行。

## 修掉的 bug / 清理

### 1. publicized 程序集访问改为真实程序集可编译（`GameAccess.cs`）

上游用 publicized `Assembly-CSharp` 直接访问以下私有成员，真实程序集下编译报 CS0117/CS0122/CS1061，本版全部改为缓存的 `AccessTools` 访问器（字段一律 `FieldRef`，委托只创建一次）：

| 原访问 | 真实程序集 | 本版 |
|---|---|---|
| `player.mode` | `Player.mode` 为 `private` | `GameAccess.PlayerMode(player)`，比较 `Player.Mode.Normal` |
| `player.lastValidSub` | `private` | `GameAccess.PlayerLastValidSub(player)` |
| `player.lastEscapePod` | `private` | `GameAccess.PlayerLastEscapePod(player)` |
| `player.CheckSubValid(sub)` | `private` | `GameAccess.CheckSubValid(player, sub)`（缓存 `MethodInfo`，异常按 `false` 处理） |
| `__instance.poolPings` | `uGUI_Pings.poolPings` 为 `private` | `GameAccess.PingsPool(__instance)` |
| `__instance.pings` | `uGUI_Pings.pings` 为 `private` | `GameAccess.Pings(__instance)` |
| `ping._iconColor` | `uGUI_Ping._iconColor` 为 `private` | `GameAccess.PingIconColor(ping)` |
| `Player.main.armsController.guiHand` | `ArmsController.guiHand` 为 `private` | `Player.main.guiHand`（`public`，`ArmsController.Start` 即取自它，同一对象） |

其余数字枚举改成具名枚举（数值与当前游戏一致）：`TechType.MapRoomHUDChip` (525)、`TechType.Beacon` (508)、`TechType.VehicleStorageModule` (2103)、`TechType.PrecursorIonCrystal` (66)、`TechType.ComputerChip` (44)、`TechType.PrecursorIonBattery` (4210)、`TechType.PrecursorIonPowerCell` (4209)、`TechType.HatchingEnzymes` (1547)、`TechType.AdvancedWiringKit` (34)、`TechType.Warper` (2549)、`TechType.PrecursorPrisonIonGenerator` (4242)、`EquipmentType.Chip/Hand/VehicleModule`、`QuickSlotType.Selectable/Passive`、`ActivationType.OnceOff`、`CraftTree.Type.Fabricator/SeamothUpgrades`、`TechGroup.Personal/VehicleUpgrades`、`TechCategory.Equipment/VehicleUpgrades`、`SpriteManager.Group.Pings`。

### 2. 与本仓库重建的 Equippable Item Icons v1.4.1 兼容：共享 HUD 容器导致折跃图标被隐藏

上游把隐藏的蓄力对象 `chargingIcon`（`ShouldMakeIcon = false`，`IsIconActive` 恒为 `false`）的 `container` 直接指向 `itemIcon.container`。在原始 EQI 里，`UpdatePositions` 的隐藏循环在激活循环**之前**，共享容器最终由 `itemIcon` 重新激活，所以没暴露问题。

本仓库重建的 EQI 1.4.1 为减少无谓的 `SetActive` 切换，把「隐藏非激活图标容器」的循环移到了**激活循环之后**并只在状态变化时 `SetActive`。于是共享同一容器的 `chargingIcon`（永远非激活）每 5 帧就会把折跃图标容器隐藏掉，装备芯片后 HUD 折跃图标不可见。

本版处理（只改 WarpChip）：不再把 `chargingIcon.container` 指向 `itemIcon.container`（`chargingIcon` 只借用 `itemIcon` / `itemIconObject` 绘制蓄力填充，不需要容器）；并在 `WarpChipFunction.Update()` 每帧把 `itemIcon.itemIcon` / `itemIconObject` 同步给 `chargingIcon`，顺带修复了跨场景/读档重载后 EQI 重建 `itemIcon` UI 对象、`chargingIcon` 仍指向已销毁旧对象导致蓄力填充不再刷新的问题。

### 3. 空引用 / 健壮性

- `WarpChipFunction.OnDestroy()`：上游直接 `itemIcon.DetailedCanActivate -= …`，若图标创建失败（`itemIcon`/`chargingIcon` 为 null）会 NRE；本版先判空。
- `WarpChipFunction.Update()`：先判空 `itemIcon` / `chargingIcon`。
- `TelePingInstance.Update()`：`ping` 在 `uGUI_Pings.OnAdd` 执行前为 null，上游每帧 `ping.SetColor` 会 NRE；本版 `ping == null` 直接返回。
- `TelePingVehicleInstance`：`HasModule` 增加 `_vehicle != null && _vehicle.modules != null`；`Teleport()` 判空 `_vehicle` / `Player.main`；`Update()` 判空 `ping`。
- `TelePingBeaconInstance`：`Teleport()` / `OnTriggerStay()` 判空 `Player.main`。
- `BeaconPatchs`：判空 `Player.main`。
- `PDAScannerUnlockPatch`：判空 `entryData != null`，并检查 `WarpChipItem.thisTechType != TechType.None`。
- `WarpChipFunction.ReturnToBase()`：`player == null` 时直接返回；`TeleportFX()` 判空 `MainCamera.camera` / `TeleportScreenFXController` / `Player.main`。
- `QMod.Awake()`：`Harmony.PatchAll` 包进 `try/catch`，任一补丁失败只记一条 `LogError`，不再中断后面的物品注册（上游 `PatchAll` 裸调）。

### 4. 老存档已扫描裂空者却拿不到折跃芯片蓝图

解锁只挂在 `PDAScanner.Unlock` 后缀上，只在"扫描完成的那一刻"触发；已经扫描过裂空者的老存档装模组后不会补发。新增 `PDAScannerDeserialize_LegacyUnlock`（`PDAScanner.Deserialize` 后缀）：`PDAScanner.ContainsCompleteEntry(TechType.Warper)` 为真且尚无折跃芯片蓝图时静默 `KnownTech.Add(WarpChip, false)`；只在真正补发时记一条 `LogInfo`，异常只记 `LogWarning`。

### 5. 日志 / 版本检测清理

上游 DLL **没有**版本检测、更新检查或网络请求，也没有刷屏日志；只有 `QMod.Awake` 每次启动打两条 Info：`Patching EldritchCarMaker_WarpChip` 与 `Patched successfully!`。本版删掉这两条，只保留一行 `Warp Chip loaded.`；`Harmony.PatchAll` 异常时一条 `LogError`；语言注册失败时一条 `LogWarning`；老存档补解锁时一条 `LogInfo`。没有周期性 / 每帧日志。

### 6. 死代码 / 不可达代码

- `WarpChipFunction.FramesSinceCheck`（未使用的 `public int` 字段）删除。
- `uGUI_PingsPatches.pings`（未使用的 `public static Dictionary<uGUI_Ping, bool>`）删除。
- `WarpChipFunction.TeleportFXWorld` 的编译器状态机里存在一段不可达的「`WaitUntil(LargeWorldStreamer.main.IsWorldSettled)` → 关闭电影模式 → `StopTeleport`」分支与对应 lambda：状态 1 直接 `yield break`，运行时永远不会执行到那段；本版按实际行为只保留 `yield return TeleportFX(1f, setCinematicMode)`，不再生成该无引用的 lambda/分支。
- `MaxTeleportDistance` / `teleportWallOffset` 常量改为在代码中实际引用（数值不变）。

### 7. 简体中文本地化与 Mods 选项汉化

- 新增 `Localization.cs`：启动时读取 `language/*.json`，跳过 `English.json`，其余（`Chinese (Simplified)`）通过 Nautilus `LanguageHandler.RegisterLocalization` 注册；运行时 `Localization.Translate(key)` 按 `Language.main.GetCurrentLanguage()` 懒加载对应语言文件（查不到回退英文 key）。
- 新增 `OptionsLocalization.cs`：`uGUI_TabbedControlsPanel.AddHeading` / `AddToggleOption` 前缀翻译标签，`uGUI_Controls.AssignTooltip` 后缀改写 `MenuTooltip.key`；只替换语言文件里有的字符串，不影响其他模组。
- 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（19 个键一一对应）：物品名 4 条、物品 tooltip 4 条（`Tooltip_<ClassID>`，Nautilus 约定）、折跃信标 ping 标签、蓝图合成提示、两条回城提示、Mods 菜单标题、按键标签与提示、两个开关标签与提示。
- 旧版 `"Teleping Beacon"`、`"synthesized blueprint for warp chip"` 等硬编码英文消息现在走语言 key；C# 源码中无任何中文字符串。

### 8. 依赖声明与版本号

- 补上 `[BepInDependency("com.snmodding.nautilus")]`（上游只声明了 EquippableItemIcons；Nautilus 是 `Config` / `CustomPrefab` / `ImageUtils` / `LanguageHandler` 的硬依赖）。保留 `[BepInDependency("EldritchCarMaker.EquippableItemIcons", "1.4.0")]`。
- 版本统一：上游 `[BepInPlugin]` 写 `1.4.1`、`AssemblyVersion`/发布包 `1.0.0` → 本版 `BepInPlugin` / `AssemblyVersion` / `csproj` / `package.py` 全部 `1.0.0`。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **程序集兼容** | 用 publicized 程序集直接访问 `Player.mode/lastValidSub/lastEscapePod/CheckSubValid`、`uGUI_Pings.poolPings/pings`、`uGUI_Ping._iconColor`、`ArmsController.guiHand` | 真实程序集重编译；`GameAccess.cs` 缓存 `AccessTools` 访问器 + 公开属性 `Player.guiHand`；0 错误 0 警告 |
| **EQI 1.4.1 兼容** | `chargingIcon.container = itemIcon.container`（原版 EQI 下最终显示正常） | 不共享容器；每帧同步 `itemIcon/itemIconObject`。避免本仓库重建的 EQI 1.4.1 布局末轮把共享容器隐藏，并修复跨场景重载后蓄力填充失效 |
| **空引用防护** | `OnDestroy`、`Update`、`TelePingInstance.Update`、`TelePingVehicleInstance`、`TelePingBeaconInstance`、`BeaconPatchs`、`PDAScannerUnlockPatch` 等多处直接解引用 | 逐一判空；异常/失败只降级，不抛进游戏事件链 |
| **补丁保护** | `new Harmony(...).PatchAll(...)` 裸调 | `try/catch` 包裹，失败记 `LogError` 且继续注册物品 |
| **依赖声明** | 仅 `EldritchCarMaker.EquippableItemIcons` 1.4.0 | 补 `com.snmodding.nautilus` 硬依赖；保留 EQI ≥ 1.4.0 |
| **版本号** | `[BepInPlugin]` = 1.4.1；`AssemblyVersion` / 发布包 = 1.0.0 | 三处（`BepInPlugin` / `csproj` / `package.py`）= 1.0.0，`AssemblyVersion` = 1.0.0.0 |
| **日志** | `Patching EldritchCarMaker_WarpChip` + `Patched successfully!` 两行 | 一行 `Warp Chip loaded.`；无版本检测、无周期日志 |
| **老存档补解锁** | 无：已扫描裂空者的存档永远拿不到蓝图 | `PDAScanner.Deserialize` 后缀：已完成裂空者条目时静默补发蓝图 |
| **解锁分析绑定** | `SetUnlock((TechType)4242, 1)` = `PrecursorPrisonIonGenerator` | **保留原值、原行为**（改为具名枚举 `TechType.PrecursorPrisonIonGenerator`）；实际解锁仍由扫描裂空者的 `PDAScanner.Unlock` 后缀完成，未改成 `Warper`，否则会抢先解锁并吞掉「已合成折跃芯片蓝图」提示 |
| **死代码 / 不可达代码** | `FramesSinceCheck`、`uGUI_PingsPatches.pings`、`TeleportFXWorld` 不可达分支与未引用 lambda | 删除；行为不变 |
| **枚举可读性** | 数字枚举（525/508/2103/66/44/4210/4209/1547/34/2549/4242/1/6/7/9/3/…） | 全部换成具名枚举，数值与当前游戏一致 |
| **本地化（新增）** | 无语言文件；所有名称/提示为硬编码英文 | `language/Chinese (Simplified).json` + `English.json`（English 不注册）、`Localization.cs`、`OptionsLocalization.cs`；物品名/描述/ping 标签/提示消息/选项标签与提示全部中文化 |
| **包结构** | zip 内 `Plugins/WarpChip/{WarpChip.dll, Assets/*.png}` | 拉平为 `WarpChip/...`；新增 `language/` 与 `LICENSE.txt`；`Assets/*.png` 原样复制 |

**没动的**（保持上游行为）：

- 四件物品的 ClassID（含全小写的 `telepingbeacon`）、英文显示名/描述、PDA 分组分类、装备槽与快捷槽类型。
- 克隆模板（`MapRoomHUDChip` / `Beacon` / `VehicleStorageModule`）、物品图标与 HUD 旋转图标文件（二进制未改动）。
- 全部配方与数量、制造机路径（`Personal/Equipment`、`Machines`、`SeamothUpgrades` 的 `Root/CommonModules`）、`craftAmount = 1`。
- 解锁方式：折跃芯片靠扫描裂空者（`PDAScanner.Unlock` 后缀 + 提示消息）、终极折跃芯片靠解锁孵化酶、信标靠解锁折跃芯片、载具模块靠解锁信标；`SetUnlock(PrecursorPrisonIonGenerator, 1)` 原样保留。
- 芯片参数：`MaxCharge = 5`、`DrainRate = 0`、`ChargeRate = MaxCharge / clamp(DefaultWarpCooldown, 0.1, 20)`、`OnKeyDown = false`、`OnceOff`、`activationType`、`AutoIconFade = false`、`DetailedCanActivate` / `DetailedActivate` 的订阅与 `OnDestroy` 退订结构。
- 蓄力参数：`chargingIcon.MaxCharge` 用 EQI 默认 `100`、`ChargeRate` 默认 `20/s`、`MinChargeRequiredToTrigger = MaxCharge`、`AutoReleaseOnMaxCharge = true`、`ShouldMakeIcon = false`、`IsIconActive` 追加 `() => false`；蓄力/满蓄阈值 `5`。
- 折跃手感：默认距离（外 15 / 内 10，上限 25）、冷却 5 秒、撞墙距离 `命中距离 - 1`、消耗按距离比例、终极芯片半充能（2.5）发动且消耗减半、0.25 秒折跃特效、回城 1 秒电影模式（载具无电影模式）。
- ReturnToBase 的目标优先级与判定条件（信标/载具 ping → 当前基地 → 上次有效基地 → 逃生舱（受两个开关与最大距离约束）→ 失败提示）。
- 信标行为：投掷记录 `precursorOutOfWater`、传送落点在信标前 0.5 米并恢复该状态、3 米触发球与 0.5 秒碰撞冷却。
- 载具行为：`Vehicle.Awake` 前缀挂 `TelePingVehicleInstance`；`HasModule && IsPowered() && !docked` 才可传送；传送 = `OnHandClick(guiHand)`；无模块时不改 ping 颜色、有模块时记录/恢复原色。
- 按键默认 `KeyCode.J`（106）、配置字段名与默认值（`ControlKey`、`CanTeleportToLifepod=false`、`TeleportToLifepodOnOldSave=false`、`MaxDistanceToTeleportToLifepod=0`、`DefaultWarpDistanceOutside=15`、`DefaultWarpDistanceInside=10`、`DefaultWarpCooldown=5`）、`[Menu("Warp Chip")]`、`[Keybind]` / `[Toggle]` 标签与提示原文、cfg 路径 `BepInEx/config/WarpChip/config.json`。
- 命名空间/业务类型名（`QMod`、`Config`、`PDAScannerUnlockPatch`、`WarpChipItem`、`UltimateWarpChip`、`WarpChipFunction`、`PlayerPatch`、`Patches.BeaconPatchs`、`PlayerToolPatches`、`uGUI_PingsPatches`、`VehiclePatches`、`Monobehaviours.TelePingBeaconInstance`、`TelePingInstance`、`TelePingVehicleInstance`、`Items.TelePingBeacon`、`TelePingVehicleModule`）、Harmony ID `EldritchCarMaker_WarpChip`、插件 GUID `EldritchCarMaker.WarpChip`。
- 未改动任何第三方模组（未改 Nautilus、未改 Equippable Item Icons、未改游戏 prefab）。

## 依赖

- **BepInEx 5.4.23.x**（x64）
- **Nautilus**（`com.snmodding.nautilus`）：`ConfigFile` / `OptionsPanelHandler`、`CustomPrefab` / `CloneTemplate` / 配方与解锁 Gadget、`ImageUtils`、`LanguageHandler`
- **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1）：`ActivatedEquippableItem` / `ChargableEquippableItem` / `Registries` / `UtilityStuffs.Utility`。需安装本仓库重建版（`release/可装备物品图标_Nautilus_v1.4.1.zip`；原版 1.4.1 依赖已移除的 `Atlas.Sprite`，无法在当前游戏加载）
- 游戏内运行库：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine.*`、`Newtonsoft.Json`（均由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/WarpChip/`：源码 + csproj
  - `QMod.cs`：插件入口（`BepInPlugin` / `BepInDependency`、语言注册、`Harmony.PatchAll` try/catch、按序注册四个物品、单行加载日志）
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("Warp Chip")]`、`ControlKey`、两个 `[Toggle]` 与四个仅 JSON 的数值字段）
  - `WarpChipItem.cs` / `UltimateWarpChip.cs`：两枚芯片的 Prefab、图标、配方、解锁 / PDA 分类
  - `WarpChipFunction.cs`：挂在 `Player` 上的核心逻辑（HUD 图标创建、点按折跃、长按蓄力回城、`ReturnToBase`）
  - `Items/TelePingBeacon.cs` / `Items/TelePingVehicleModule.cs`：折跃信标与载具模块
  - `Monobehaviours/TelePingInstance.cs` / `TelePingBeaconInstance.cs` / `TelePingVehicleInstance.cs`：可传送标记点基类与两种实现
  - `Patches/uGUI_PingsPatches.cs`：接管折跃标记的 ping 图标创建
  - `Patches/BeaconPatchs.cs`：`Beacon.Throw` 后缀记录玩家无水状态
  - `Patches/PlayerToolPatches.cs`：`PlayerTool.animToolName` getter 后缀让折跃信标使用信标动作
  - `Patches/VehiclePatches.cs`：`Vehicle.Awake` 前缀挂载 `TelePingVehicleInstance`
  - `PlayerPatch.cs`：`Player.Start` 后缀给玩家挂 `WarpChipFunction`
  - `PDAScannerUnlockPatch.cs`：`PDAScanner.Unlock` 后缀（扫描裂空者解锁折跃芯片蓝图）
  - `LegacyUnlock.cs`：`PDAScanner.Deserialize` 后缀（老存档补解锁）
  - `GameAccess.cs`：publicized 私有成员 → `AccessTools` 访问器（新增）
  - `Localization.cs` / `OptionsLocalization.cs`：语言文件读取 / 注册、Mods 标题/标签/提示汉化（新增）
  - `Properties/AssemblyInfo.cs`：程序集信息（Guid `a4b7246f-d436-496f-9004-555d24da1929`、版本 1.0.0.0）
  - `assets/`：`WarpChipIcon.png`、`WarpChipIconRotate.png`（原包原样）
  - `language/`：`Chinese (Simplified).json`、`English.json`
  - `lib/EquippableItemIcons.dll`：编译期引用副本（来自本仓库重建的 EquippableItemIcons v1.4.1；不进入发行包）
- `work/original/`：上游原包解压（不入库）
- `work/decompiled/`：ilspycmd 反编译产物（不入库）
- `work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单（`ilspycmd -l c` 对比：旧版仅少 `System.*` 编译器 polyfill 与协程状态机编号差异，新版仅多本版辅助类 `AddHeading_Localize` / `AddToggleOption_Localize` / `AssignTooltip_Localize` / `GameAccess` / `Localization` / `PDAScannerDeserialize_LegacyUnlock` 与对应编号的协程类）
- `work/package.py`：打包 `release/折跃芯片_Nautilus_v1.0.0.zip`
