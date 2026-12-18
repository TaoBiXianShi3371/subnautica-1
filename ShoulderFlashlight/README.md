# Shoulder Flashlight（肩部手电）

装备在**芯片槽**里的肩挂式手电：默认按 **L**（手柄北键）开关，光束跟随视角，解放双手。新增 1 个可制作物品，不改原版 Flashlight 本身。

> 来源：反编译自 Nexus 成品 **v1.6.0** 压缩包内的 `ShoulderFlashlightMod.dll`（作者标识 `LaMod`，据插件 GUID `com.lamod.subnautica.shoulderflashlight`），按真实游戏程序集重新编译。
> 注意：上游 DLL 的 `[BepInPlugin]` 与启动日志内部仍写着 `1.0.0`（与压缩包名 1.6.0 不一致）；本版统一为 **1.6.0**（`BepInPlugin` / `PluginVersion` / csproj / 打包脚本一致）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `ShoulderFlashlight`（与上游原包一致）：

```
BepInEx/plugins/ShoulderFlashlight/
├── ShoulderFlashlightMod.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

`language/` 必须与 `ShoulderFlashlightMod.dll` 同目录；`English.json` 仅作键表，不注册进 Nautilus 的 English 行。

## 玩法与参数

### 物品与配方

| 项 | 值 |
|---|---|
| 物品 ID（TechType / ClassID） | `ShoulderFlashlight`（Nautilus 自定义 TechType，运行时分配枚举值 ≥ 1000；`EnumHandler.AddEntry<TechType>`） |
| 显示名 / 提示 | 英文 `Shoulder flashlight` / `A shoulder-mounted flashlight that frees your hands while equipped in a chip slot.`；中文 `肩部手电` / `装备在芯片槽中的肩挂式手电，解放你的双手。` |
| 装备槽位 | `EquipmentType.Chip`（芯片槽，枚举值 7） |
| 预制体 | `CloneTemplate(PrefabInfo, TechType.Flashlight)`：克隆原版 `Flashlight`（TechType 507）的预制体 |
| 图标 | `SpriteManager.Get(TechType.Flashlight)`（原版手电图标） |
| 配方 | `TechType.Flashlight`（手电）× 1 + `TechType.ComputerChip`（计算机芯片，44）× 1 |
| 制作位置 | 工作台 **Fabricator → Personal → Tools**（`CraftTree.Type.Fabricator`，`Paths.FabricatorTools` = `["Personal", "Tools"]`） |
| 物品栏尺寸 | 1 × 1（`CraftDataHandler.SetItemSize(type, 1, 1)`） |
| PDA 蓝图分类 | `TechGroup.Personal` → `TechCategory.Tools` |
| 解锁条件 | `KnownTechHandler.UnlockOnStart(type)`：**开局即解锁**（老存档加载时 Nautilus 也会把它并入默认解锁列表）；上游另外挂了 `AddRequirementForUnlock(type, TechType.Flashlight)` 与 `SetAnalysisTechEntry(TechType.Flashlight, { type })`，即「解锁原版手电时同时解锁肩部手电」（因开局已解锁，实际为冗余保险，保持原样） |

### 开关按键

| 项 | 值 |
|---|---|
| 输入动作内部名 | `ShoulderFlashlightToggle`（`EnumHandler.AddEntry<GameInput.Button>`） |
| 显示名（key） | `OptionShoulderFlashlightToggle` → 英文 `Toggle shoulder flashlight` / 中文 `开关肩部手电` |
| 提示（key） | `OptionDesc_ShoulderFlashlightToggle` → 英文 `Toggles the shoulder flashlight while it is equipped in a chip slot.` / 中文 `装备在芯片槽时，开启或关闭肩部手电。` |
| 分类标题 | `Shoulder Flashlight` → 中文 `肩部手电` |
| 默认键盘键 | `L`（`GameInputHandler.Paths.Keyboard.L`） |
| 默认手柄键 | `ButtonNorth`（`GameInputHandler.Paths.Gamepad.ButtonNorth`） |
| 动作类型 | `InputActionType.Button` |
| 改键位置 | 游戏 **选项 → Mod Input** 标签页，分类「肩部手电 → 开关肩部手电」；可分别改键盘/手柄主键 |
| 行为 | 按下瞬间（`GameInput.GetButtonDown`）切换开关，受 `GameInput.IsInitialized` 保护；未装备时按键不会点亮（反而会确保灯处于关闭状态） |

### 肩灯参数（均为源码内常量，无 cfg）

| 参数 | 值 |
|---|---|
| 挂点 | `Player.main.viewModelCamera.transform`（即 `MainCamera.camera`，回退 `Camera.main.transform`）；随玩家视角移动/旋转 |
| 挂点局部坐标 | `(0.18, -0.12, 0.35)`（相对相机：右偏 0.18、下偏 0.12、前 0.35） |
| 局部旋转 | `Quaternion.identity`（沿相机正前 `+Z` 照射） |
| 光源类型 | `LightType.Spot`（聚光灯） |
| 颜色 | RGBA `(0.9, 0.96, 1.0, 1.0)`，略偏冷的白光 |
| 强度 | `1.35` |
| 范围 | `65` |
| 聚光角 | `54°` |
| 阴影 | `LightShadows.None`（不投射阴影） |
| 状态刷新间隔 | `0.25` 秒（`CheckInterval`；装备状态/灯开关/重新订阅事件） |
| 初始开关状态 | 每次进入游戏 `lightToggleEnabled = false`（需按一次键才点亮） |
| 光源对象 | `ShoulderFlashlight_Light`；首次需要点亮时才创建；禁用时仅 `enabled = false` 复用；`OnDestroy` 时销毁 |

逻辑：

- 每帧检查开关键；每 0.25 秒检查 `Inventory.main.equipment.GetCount(ShoulderFlashlightTechType) > 0` 与开关状态，决定 `Light.enabled`。
- 订阅 `Inventory.main.equipment` 的 `onEquip` / `onUnequip`：装备肩部手电时若开关为开则亮，卸下时立即熄灭（0.25 秒轮询兜底）。
- 光源挂点取不到（无玩家相机）时每 0.25 秒重试，并只打一次 Warning。
- 光源不消耗电量，不需要电池；物品本身没有额外组件逻辑（只用克隆的原版手电预制体作为芯片物品）。

### 配置项（cfg / Mods 选项）

**无**。上游与本版都没有 BepInEx `ConfigFile` 字段、Nautilus `ModOptions` 菜单或 `Configurations/*.json`。唯一可调项是上面的输入按键（保存在游戏自身的按键绑定设置里）。

## 与上游 1.6.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **刷屏日志** | 共 20 处日志（19 `LogInfo` + 1 `LogWarning`）：启动/注册/TechType/蓝图/订阅事件/每次任意装备变更（`Equipment equipped in slot ...`、`equipped count ...`）/按键按下/灯开关切换/创建光源/销毁光源/无相机警告等，全部直接写日志文件 | 只保留 3 处必要日志：`Shoulder Flashlight 1.6.0 loaded`（加载一行）、无玩家相机时的一次性 Warning（`loggedMissingParent` 限流）、语言文件解析失败的 Warning。删除纯日志字段 `lastLoggedEnabledState` 与 `LogStateChange` 方法；装备/卸下/按键/灯状态变化不再打日志 |
| **版本检测** | 上游没有版本检测 / 网络请求 / 更新检查代码（DLL 里不存在相关字符串与逻辑），无需移除 | 无 |
| **装备事件订阅失效（bug）** | 用 `bool subscribedToEquipmentEvents` 记录「已订阅」，绑定对象是当时的 `Inventory.main.equipment`。读档/重开新游戏后 `Inventory` 与 `Equipment` 换新实例，标志仍为 `true` → 不会重新订阅，新装备的 `onEquip`/`onUnequip` 永远不触发；`OnDestroy` 还会对当前（未订阅的）设备执行 `-=`（空操作） | 改为持有 `Equipment subscribedEquipment` 引用：每 0.25 秒比对 `Inventory.main.equipment`，实例变化时先退订旧实例再订阅新实例（切主菜单 `Inventory.main == null` 时退订并清空引用）；`OnDestroy` 对实际订阅过的实例退订。行为除恢复事件响应外不变 |
| **装备事件回调冗余/健壮性** | `OnEquip`/`OnUnequip` 都走 `LogEquipmentEvent(action, slot, item)`，用 `action == "equipped"` 字符串判断方向，逻辑与日志耦合 | 拆成 `OnEquip` / `OnUnequip`，共用 `IsShoulderFlashlight(item)` 判空（`item == null || item.item == null`）并比较 TechType；只对肩部手电响应（与上游一致） |
| **未使用常量** | 定义了 `CheckInterval = 0.25f` 但代码里写字面量 `0.25f` | 改用 `CheckInterval`（行为不变） |
| **硬编码枚举数值** | 反编译为 `(TechType)507`、`(TechType)44`、`(EquipmentType)7`、`(TechGroup)2`、`(TechCategory)7`、`(CraftTree/Type)1` | 改写为枚举名 `TechType.Flashlight`、`TechType.ComputerChip`、`EquipmentType.Chip`、`TechGroup.Personal`、`TechCategory.Tools`、`CraftTree.Type.Fabricator`；对照当前游戏程序集数值完全一致（507 / 44 / 7 / 2 / 7 / 1） |
| **`BepInDependency`** | 反编译丢失特性参数；IL 还原为 `com.snmodding.nautilus`，`DependencyFlags = 1`（HardDependency） | 恢复 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` |
| **版本号** | 压缩包名 v1.6.0，但 DLL 内 `[BepInPlugin]`、`PluginVersion`、启动日志均为 `1.0.0` | 统一为 `1.6.0`（`BepInPlugin` / `PluginGuid` 不变） |
| **本地化** | 仅英文：物品名/说明、输入项标签/提示、分类标题都只有 `SetLanguageLine(..., "English")`，无 language 文件夹，中文游戏里也显示英文 | 新增 `language/Chinese (Simplified).json` 与 `English.json`（键完全一致，各 6 条）；`Localization.Register()` 在 `Awake` 调用，读取 DLL 同目录 `language/*.json`，**跳过 `English.json`**（不注册进 Nautilus 的 English 行），其余语言经 `LanguageHandler.RegisterLocalization` 注册。中文键：`ShoulderFlashlight`（肩部手电）、`Tooltip_ShoulderFlashlight`、`Shoulder Flashlight`（分类标题）、`ShoulderFlashlightMod`、`OptionShoulderFlashlightToggle`、`OptionDesc_ShoulderFlashlightToggle`；`Localization.cs` 为新增辅助类，英文原文仍由上游代码里 `WithTechType` / `CreateInput` 注册，保证英文环境降级正确 |

**没动的**：

- 光源几何与数值：挂点选择（`viewModelCamera` → `Camera.main` 回退）、局部坐标 `(0.18, -0.12, 0.35)`、旋转 identity、`LightType.Spot`、颜色 `(0.9, 0.96, 1.0)`、强度 `1.35`、范围 `65`、聚光角 `54°`、无阴影、`ShoulderFlashlight_Light` 命名、首次点亮才创建、`OnDestroy` 销毁。这些是作者调好的手感，没有日志或实机反馈指出问题。
- 注册顺序与内容：先注册输入按钮再注册物品；`PrefabInfo.WithTechType("ShoulderFlashlight", ..., "English", false, null)` 的英文原文、`CloneTemplate(prefabInfo, TechType.Flashlight)`、图标、配方（手电 1 + 计算机芯片 1）、芯片槽、`Personal/Tools` 分类、1×1 尺寸、Fabricator 配方节点、`UnlockOnStart` + `AddRequirementForUnlock` + `SetAnalysisTechEntry` 全部保持上游写法与顺序。
- 按键注册：动作名 `ShoulderFlashlightToggle`、英文 label/tooltip、默认 `L` 与手柄 `ButtonNorth`、分类 `Shoulder Flashlight`、未加 `AvoidConflicts`（与上游一致；若与其它绑定冲突由游戏按键冲突提示处理，玩家可在 Mod Input 改键）。
- 轮询频率：每帧检查按键 + 每 0.25 秒轮询装备/灯状态（开销极小：一次静态字典查询 + 一次 `TryGetValue`，未做进一步降频）。
- 物品逻辑：芯片槽里仍使用克隆的原版手电预制体（`FlashLight`/`EnergyMixin` 原样保留，不耗电、不占手）；未改任何原版 prefab。
- 日志格式：仅删除冗余日志，没有新增游戏内 HUD 提示或通知。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖：物品/配方/输入按钮/语言注册）
- 游戏本体 / BepInEx / Nautilus 提供的依赖：`Unity.InputSystem`、`Newtonsoft.Json`、`Unity.Addressables`、`Assembly-CSharp-firstpass`、`UnityEngine.CoreModule`（不随包分发；csproj 只做编译期引用，`Private=false`）

## 目录

- `src/ShoulderFlashlightMod/`：源码、csproj、`language/`
  - `Plugin.cs`：插件入口（注册输入按钮、肩部手电物品/配方/解锁）
  - `ShoulderFlashlightController.cs`：光源对象、开关按键、装备状态轮询与装备事件、光源参数
  - `Localization.cs`：language 文件夹注册（跳过 `English.json`）
  - `language/Chinese (Simplified).json`、`language/English.json`：物品名/提示、输入项标签/提示、分类标题
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（反编译参考，不入库）、`t1.txt` / `t2.txt`（新旧类型清单对比，不入库）

## 类型对比

`ilspycmd -l c` 旧/新对比：

- 旧版独有：无
- 新版独有：`ShoulderFlashlightMod.Localization`（本地化辅助类）、`Microsoft.CodeAnalysis.EmbeddedAttribute`、`System.Runtime.CompilerServices.RefSafetyRulesAttribute`（编译器 polyfill）
- 业务类型 `ShoulderFlashlightMod.Plugin`、`ShoulderFlashlightMod.ShoulderFlashlightController` 一一对应

## 打包产物

`release/肩部手电_Nautilus_v1.6.0.zip`（7097 字节），解压后为 `ShoulderFlashlight/`（`ShoulderFlashlightMod.dll` + `language/` 2 个 json + `LICENSE.txt`）。

## 说明

- 本版只做了编译验证与静态检查（0 错误 0 警告），**未安装到游戏目录、未实机运行**（按任务要求不部署）。进入游戏后建议确认：Fabricator → Personal → Tools 出现「肩部手电」配方；制作并装入芯片槽后按 L 可开关聚光灯；选项 → Mod Input 出现「肩部手电」分类并显示中文标签/提示。
