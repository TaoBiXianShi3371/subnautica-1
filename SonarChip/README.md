# Sonar Chip（声纳芯片）

一个可制造、装备在芯片槽的「声纳芯片」：装备后 HUD 快捷栏旁出现旋转的声纳图标，按一下热键就会从玩家位置发出一次声纳脉冲（`SNCameraRoot.main.SonarPing()`，效果与海蛾号声纳同款的声纳屏显特效）。

> 来源：反编译自 Nexus 成品包 `SonarChip-1955-1-0-0-1733449534.zip`（`Plugins/SonarChip/SonarChip.dll`），按真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus` / `EquippableItemIcons`）重新编译。
> 作者：EldritchCarMaker（插件 GUID `EldritchCarMaker.SonarChip`）。程序集名 `SonarChip`；版本 `1.0.0`。
> 版本说明：上游 DLL 的 `AssemblyVersion` 为 `1.0.0.0`、发布包为 1.0.0，但 `[BepInPlugin]` 字符串写的是 `1.0.1`；本版按发布包统一为 **1.0.0**。
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`）+ **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，本仓库同为 1946–1955 批次重建的 `可装备物品图标_Nautilus_v1.4.1.zip`）。仅适用于初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `SonarChip`（上游包里多了 `Plugins/` 前缀，已拉平）：

```
BepInEx/plugins/SonarChip/
├── SonarChip.dll
├── Assets/
│   ├── SonarChipIcon.png          # 物品栏 / PDA 图标（原包原样）
│   └── SonarChipIconRotate.png    # HUD 声纳图标（原包原样）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置（都必须先装）：

1. **BepInEx 5.4.x**（x64）
2. **Nautilus**（`com.snmodding.nautilus`）
3. **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1；本仓库成品 `release/可装备物品图标_Nautilus_v1.4.1.zip`）——本模组通过它的 `ActivatedEquippableItem` / `Registries` 管理 HUD 图标与充能，发行包**不**内置该 DLL。

不要放进 `plugins/Tobey/...` 之类的包裹子目录。没有 `Configurations/` 目录；可调项由 Nautilus `ConfigFile` 生成在 `BepInEx/config/SonarChip/config.json`。

## 玩法与参数

- **物品**：`TechType` 名 / ClassID `SonarChip`；英文名 `Sonar Chip`，中文名「声纳芯片」；英文 tooltip `Allows use of a sonar ping`，中文「允许使用声纳脉冲：装备后按声纳按键即可发出一次声纳脉冲。」
- **Prefab**：克隆原版 `MapRoomHUDChip`（扫描室 HUD 芯片，`TechType` 525）的 3D 模型/组件，图标用 `Assets/SonarChipIcon.png`。
- **装备槽**：芯片槽（`EquipmentType.Chip`，枚举值 7）。
- **解锁条件**：`SetUnlock(TechType.BaseMapRoom, 1)` —— 解锁原版**扫描室（Map Room）**蓝图时（即完成扫描室碎片扫描，`TechType.BaseMapRoomFragment` → `BaseMapRoom`）自动解锁声纳芯片蓝图，无需额外扫描。 
  - PDA 蓝图页归类：`TechGroup.Personal`（个人）→ `TechCategory.Equipment`（装备）。
  - **老存档补解锁**：`PDAScanner.Deserialize` 后缀检查存档里是否已有 `BaseMapRoomFragment` / `BaseMapRoom` / `KnownTech.BaseMapRoom` / `KnownTech.BaseMapRoomBlueprint`，有则静默 `KnownTech.Add(SonarChip, false)`（见下文"修掉的 bug"）。
- **制作位置**：制造机（`CraftTree.Type.Fabricator`）→ `Personal` → `Equipment`（即 制造机 → 个人 → 装备；与上游 `StepsToFabricatorTab = {"Personal","Equipment"}` 一致）。
- **配方**（产出 1 个）：

  | 材料 | 数量 | 游戏内中文名 |
  |---|---|---|
  | `Magnetite` (54) | 2 | 磁铁矿 |
  | `SpikePlantSeed` (3519) | 1 | 虎皮草种子 |
  | `CopperWire` (32) | 1 | 铜线 |

- **使用方式**：把声纳芯片装备到芯片槽后，快捷栏侧边出现 HUD 图标（`SonarChipIconRotate.png`）。在正常游玩状态（`Player.Mode.Normal`、未驾驶载具、PDA 关闭、鼠标指针未显示）按 **`J`**（默认；`KeyCode.J` = 106）发出一次声纳脉冲：`SNCameraRoot.main.SonarPing()` → `SonarScreenFX.Ping()`。
- **充能 / 冷却参数**（`ActivatedEquippableItem`，`activationType = OnceOff`，全部是代码内固定常量，无 Mods 滑块）：
  - `MaxCharge = 5`：最多储存 5 次脉冲。
  - `DrainRate = 1`：每发一次脉冲消耗 1 点充能。
  - `ChargeRate = 1`（点/秒）：`Time.time >= TimeCharge` 时按 `ChargeRate * deltaTime` 回复，直到 `MaxCharge`。
  - `RechargeDelay = 1`（秒）：发射后 `TimeCharge = Time.time + 1`，1 秒后才开始回充。
  - `charge` 初始为 0（`EquippableItemIcons` 基类默认值），所以刚进游戏/刚装备时约 1 秒后才有第一发；连按时最多连发 5 次，之后每秒回 1 发（脉冲成本 1、回充 1/s）。
  - 充能不足时 `EquippableItemIcons` 播放失败音效（`event:/tools/transfuser/fail`，受前置模组 `SoundsActive` 开关控制）。
  - 发射音效 `event:/sub/seamoth/sonar_loop`（`Utility.GetFmodAsset` 运行时构造的 `FMODAsset`）；`DeactivateSound = null`。
- **HUD 图标**：名 `SonarChipIcon`，`AutomaticSetup = true`（前置库按 `Utility.EquipmentHasItem(SonarChip, EquipmentType.Chip)` 判定是否显示，并自动摆在快捷栏两侧）。

### 配置项（Mods 选项 / cfg）

由 Nautilus `ConfigFile`（`[Menu("Sonar Chip")]`）生成，保存在 **`BepInEx/config/SonarChip/config.json`**：

| 界面标签（英 / 中） | JSON 字段 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| `Sonar Chip` / `声纳芯片` | `[Menu]` 标题 | — | — | Mods 页分类标题（`AddHeading` 前缀翻译） |
| `Sonar Key` / `声纳按键` | `ControlKey` | `KeyCode`（JSON 存字符串，如 `"J"`） | `KeyCode.J`（106） | 装备声纳芯片时按此键发出声纳脉冲；tooltip：`Press this key while you have a Sonar Chip equipped to let out a sonar ping` / 「装备声纳芯片时按下此键，发出一次声纳脉冲」 |

`config.json` 示例：

```json
{
  "ControlKey": "J"
}
```

- **当前 Nautilus（1.0.0-pre.56）限制**：`ModKeybindOption` 已被删除，`OptionsMenuBuilder.BuildModKeybindOption()` 只记录一条 warning，不再生成键位选项，所以 Mods 选项页里只有分类标题「声纳芯片」，没有可点的按键项；改键只能直接编辑 `BepInEx/config/SonarChip/config.json` 并重启游戏（`ControlKey` 在 `Player.Start` 创建 HUD 图标时读取一次）。本版与仓库其他系列（如 BuildingTweaks）一样保留 `[Keybind]` 特性以维持上游配置结构；标签/tooltip 的中文译文仍保留在语言文件中备用。
- 中文选项标题由外部语言包 `language/Chinese (Simplified).json` + `OptionsLocalization`（`uGUI_TabbedControlsPanel.AddHeading` / `AddToggleOption` 前缀、`uGUI_Controls.AssignTooltip` 后缀）提供；物品名称/tooltip 通过 Nautilus `LanguageHandler.RegisterLocalization("Chinese (Simplified)", ...)` 注册，`English.json` 只作键表，**不**注册进 Nautilus 的 English 行。

## 修掉的 bug / 清理

### 1. 旧游戏程序集不兼容：`Atlas.Sprite` 已被移除（必须重编译）

上游 `SonarChip.dll`（以及原版 `EquippableItemIcons.dll` 1.4.1）是拿旧版 publicized 程序集编译的，元数据里 `HudItemIcon.sprite` / `LoadSpriteFromFile` / `ActivatedEquippableItem` 构造函数用的是 `Atlas.Sprite`（定义在旧 `Assembly-CSharp`）。当前游戏 `Assembly-CSharp` 已没有 `Atlas.Sprite`，直接编译会报 `CS7069`，运行时加载 `HudItemIcon` / `ActivatedEquippableItem` 会 `TypeLoadException`。

本版按当前程序集重新编译：`SonarChipMono` 使用 `UnityEngine.Sprite`（Nautilus 当前 `ImageUtils.LoadSpriteFromFile` 返回值也是 `UnityEngine.Sprite`），并链接本仓库重建后的 `EquippableItemIcons`（v1.4.1，同样已改为 `UnityEngine.Sprite`，接口名不变）。编译期引用副本放在 `src/SonarChip/lib/EquippableItemIcons.dll`，**不**打进本模组发行包。

### 2. 补上缺失的 `BepInDependency`

上游 `QMod` 只有 `[BepInPlugin("EldritchCarMaker.SonarChip", "Sonar Chip", ...)]`，既没声明 Nautilus 也没声明 EquippableItemIcons，完全靠加载顺序碰运气；如果玩家装了 SonarChip 却没装 EquippableItemIcons，`SonarChipMono.Awake` 里 `new ActivatedEquippableItem` 会抛 `TypeLoadException`/`FileNotFoundException`。本版补上：

```csharp
[BepInDependency("com.snmodding.nautilus")]
[BepInDependency("EldritchCarMaker.EquippableItemIcons")]
```

### 3. 事件重复订阅 / `OnDestroy` 空引用

上游每次 `Player.Start` 都会 `EnsureComponent<SonarChipMono>` 并在 `Awake` 里对**静态** `itemIcon.Activate += Activate` 订阅实例方法，`OnDestroy` 里再 `-=` 且不判空：

- 跨存档/重载场景时静态 `itemIcon` 不会销毁；如果旧玩家的 `OnDestroy` 晚于新玩家 `Awake`（或旧组件未销毁），`Activate` 事件会重复挂订阅，一次按键触发多次 `SonarPing()`；
- 如果 `Awake` 中途创建图标失败（`itemIcon` 仍为 null），`OnDestroy` 执行 `itemIcon.Activate -= ...` 会 NRE。

本版改为静态方法 `Activate()`，只在首次创建 `itemIcon` 时订阅一次（图标与进程同生命周期，无需退订）；删掉未使用的 `private Player player;` 字段；`itemIcon != null` 时 `Awake` 直接返回。行为不变：每次触发仍只调用一次 `SNCameraRoot.main.SonarPing()`（并判空）。

### 4. 老存档已扫描扫描室碎片却拿不到蓝图

Nautilus `SetUnlock(TechType.BaseMapRoom, 1)` 只是在 `KnownTech` 的解锁表里挂一条 `BaseMapRoom → SonarChip`；游戏**只在 `BaseMapRoom` 被解锁的那一刻**查表。已经扫描过扫描室碎片、解锁了扫描室的老存档，装模组后永远不会触发这条记录，蓝图列表里看不到声纳芯片。

新增 `PDAScannerDeserialize_LegacyUnlock`（`[HarmonyPatch(typeof(PDAScanner), "Deserialize")]` 后缀）：

```csharp
bool mapRoomKnown = PDAScanner.ContainsCompleteEntry(TechType.BaseMapRoomFragment)
    || PDAScanner.ContainsCompleteEntry(TechType.BaseMapRoom)
    || KnownTech.Contains(TechType.BaseMapRoom)
    || KnownTech.Contains(TechType.BaseMapRoomBlueprint);
if (mapRoomKnown && !KnownTech.Contains(chip)) KnownTech.Add(chip, false);   // 静默解锁
```

只在真正补发老存档时打一条 `LogInfo`，异常包 `try/catch` 只记 `LogWarning`。正常新存档由 `SetUnlock` 照常解锁。

### 5. 移除刷屏日志 / 版本检测

上游 DLL 里**没有**版本检测、更新检查或网络请求；只有 `QMod.Awake` 两行日志（`Patching EldritchCarMaker_SonarChip`、`Patched successfully!`）。本版合并为一行 `Sonar Chip loaded.`；`Harmony.PatchAll` 包进 `try/catch`，失败只打一条 `LogError` 且不影响 `SonarChipItem.Patch()` 注册物品。`Localization.Register()` 只在语言文件目录读取异常时打一条 warning。

### 6. 本地化 / 选项标题

- 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（5 个键一一对应：`SonarChip`、`Tooltip_SonarChip`、`Sonar Chip`、`Sonar Key`、`Press this key ...`）。
- 物品名 / tooltip 走 Nautilus `LanguageHandler.RegisterLocalization`；Mods 选项标题走 `OptionsLocalization`（`AddHeading` 前缀 + `AssignTooltip` 后缀）。
- C# 源码无任何中文字符串。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **程序集兼容** | 用旧 publicized 程序集编译，签名引用已移除的 `Atlas.Sprite` | 按当前真实程序集重编译；`UnityEngine.Sprite`；0 错误 0 警告 |
| **依赖声明** | 无 `BepInDependency` | 补 `com.snmodding.nautilus`、`EldritchCarMaker.EquippableItemIcons` 硬依赖 |
| **Activate 订阅** | 每个 `Player.Start` 都 `itemIcon.Activate += Activate`，`OnDestroy` 不判空地 `-=` | 图标创建时静态订阅一次；删除未使用的 `player` 字段；`itemIcon` 非空即返回 |
| **老存档解锁** | 无，已解锁扫描室的老存档永远没有声纳芯片蓝图 | 新增 `PDAScanner.Deserialize` 后缀按扫描室进度静默补解锁 |
| **日志 / 版本检测** | `Patching ...` + `Patched successfully!` 两行；无版本检测 | 仅一行 `Sonar Chip loaded.`；无版本检测；补丁异常隔离 |
| **本地化（新增）** | 全英文硬编码（物品名/tooltip/选项标题） | 新增 `Localization.cs`、`OptionsLocalization.cs`、`language/*.json`（中文 + 英文键表；`English.json` 不注册进 Nautilus English 行） |
| **版本号统一** | `[BepInPlugin]` 写 `1.0.1`，`AssemblyVersion` / 发布包为 `1.0.0` | 三处同步为 `1.0.0`（csproj / BepInPlugin / package.py） |
| **包结构** | zip 内 `Plugins/SonarChip/...` | 拉平为 `SonarChip/...`；增加 `language/` 与 `LICENSE.txt`；`Assets/*.png` 原样从原包复制 |

**没动的**（保持上游行为）：

- 物品 ClassID `SonarChip`、英文名 `Sonar Chip`、英文 tooltip `Allows use of a sonar ping`；克隆模板 `MapRoomHUDChip`（525）、装备槽 `EquipmentType.Chip`、PDA 分类 `Personal / Equipment`。
- 配方（`Magnetite ×2 + SpikePlantSeed ×1 + CopperWire ×1`，产出 1）、制造机路径 `Personal / Equipment`、解锁前置 `TechType.BaseMapRoom`（1 次）。
- HUD 图标名 `SonarChipIcon`、图标文件 `SonarChipIconRotate.png` 与物品图标 `SonarChipIcon.png`、`SonarChipIconRotate.png` 二进制未改动。
- 充能参数：`MaxCharge = 5`、`ChargeRate = 1`、`RechargeDelay = 1`、`DrainRate = 1`、`activationType = OnceOff`、发射音效 `event:/sub/seamoth/sonar_loop`、`DeactivateSound = null`；声纳脉冲 `SNCameraRoot.main.SonarPing()`。
- 配置字段 `ControlKey`（默认 `KeyCode.J` = 106）、`[Menu("Sonar Chip")]`、`[Keybind("Sonar Key", Tooltip = "...")]`、cfg 路径 `BepInEx/config/SonarChip/config.json`。
- 命名空间 `SonarChip`、业务类型名（`QMod`、`Config`、`PlayerPatch`、`SonarChipItem`、`SonarChipMono`）、Harmony ID `EldritchCarMaker_SonarChip`、插件 GUID `EldritchCarMaker.SonarChip`。
- 没有改任何第三方模组的 prefab；没有改 Nautilus / EquippableItemIcons。

## 依赖

- **BepInEx 5.4.23.x**（x64）
- **Nautilus**（`com.snmodding.nautilus`）：`ConfigFile` / Mods 选项、`CustomPrefab` / `CloneTemplate` / `ImageUtils`、`LanguageHandler`
- **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，v1.4.1）：HUD 图标注册与 `ActivatedEquippableItem` 按键/充能逻辑。需安装本仓库重建版（使用 `UnityEngine.Sprite` 的版本），原版 1.4.1 DLL 因 `Atlas.Sprite` 移除无法在当前游戏加载
- 游戏内运行库：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine.*`、`Newtonsoft.Json`（均由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/SonarChip/`：源码 + csproj
  - `QMod.cs`：插件入口（`BepInPlugin` / `BepInDependency`、语言注册、`Harmony.PatchAll` try/catch、`SonarChipItem.Patch()`、单行加载日志）
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("Sonar Chip")]`、`[Keybind("Sonar Key")] ControlKey = KeyCode.J`）
  - `PlayerPatch.cs`：`Player.Start` 后缀，给玩家对象挂 `SonarChipMono`
  - `SonarChipItem.cs`：物品 Prefab、图标、配方、解锁 / PDA 分类
  - `SonarChipMono.cs`：创建 `ActivatedEquippableItem`、注册 HUD 图标、静态 `Activate()` 调 `SNCameraRoot.SonarPing()`
  - `LegacyUnlock.cs`：`PDAScanner.Deserialize` 后缀，老存档补解锁蓝图
  - `Localization.cs` / `OptionsLocalization.cs`：语言文件读取 / 注册、Mods 标题与 tooltip 汉化
  - `Properties/AssemblyInfo.cs`：程序集信息（Guid / 版本 1.0.0.0）
  - `assets/`：`SonarChipIcon.png`、`SonarChipIconRotate.png`（原包原样）
  - `language/`：`Chinese (Simplified).json`、`English.json`
  - `lib/EquippableItemIcons.dll`：编译期引用副本（来自本仓库重建的 EquippableItemIcons v1.4.1；不进入发行包）
- `work/original/`：上游原包解压（不入库）
- `work/decompiled/`：ilspycmd 反编译产物（不入库）
- `work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单（`ilspycmd -l c` 对比；旧版仅少 `System.*` 编译器 polyfill，新版仅多本版辅助类与编译器闭包类）
- `work/package.py`：打包 `release/声纳芯片_Nautilus_v1.0.0.zip`
