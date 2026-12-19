# BuilderModule（建造模块）

给海蛾号 / 海虾号新增一个可选中的建造模块：不离开载具就能打开建造菜单、摆放蓝图、建造和拆解设施。
英文名 **Builder Module**，作者 **Sazava**，版本 **1.1.0**，插件 GUID `com.sazava.buildermodule`。

> 来源：反编译自 `BuilderModule-3816-1-1-0-1781156579.zip` 内的 `BuilderModule/BuilderModule.dll`
> （BepInEx + Harmony + Nautilus 模组），按真实游戏程序集重新编译。
> 硬依赖 **Nautilus**（`com.snmodding.nautilus`），前置 BepInEx 5 + Harmony（随 BepInEx 自带）。

## 安装

```
BepInEx/plugins/BuilderModule/
├── BuilderModule.dll
├── Assets/
│   └── BuilderModule.png
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

把整个 `BuilderModule` 文件夹解压到 `BepInEx/plugins/`。无需预置配置文件；选项修改后自动保存到
`BepInEx/config/BuilderModule/config.json`（Nautilus `ConfigFile` 自动生成，不是插件目录里的
`Configurations/*.json`）。上游没有旧版包裹目录或失效配置文件需要清理。

## 玩法与参数

- **物品**：新增 TechType `BuilderModule`（ClassID 同 TechType，显示名“Builder Module” / 中文“建造模块”，
  tooltip“Allows to build a base using Seamoth or Prawn without leaving them” / “允许在不出海蛾号或海虾号的情况下直接建造和拆除基地设施”）。
- **装备类型**：`EquipmentType.VehicleModule`（载具模块：游戏 `Equipment.IsCompatible` 同时兼容海蛾号
  `SeamothModule` 与海虾号 `ExosuitModule` 槽位），`QuickSlotType.Selectable` —— 装进海蛾号 / 海虾号升级槽后，
  按对应快捷栏数字键**选中**该模块才激活功能。预制体由 `CloneTemplate` 克隆原版 `TechType.SeamothSonarModule`
  （海蛾号声呐模块），图标来自 `Assets/BuilderModule.png`。
- **解锁条件**：`SetUnlock(TechType.Seamoth, 1)` —— 解锁海蛾号蓝图（扫描海蛾号碎片）时同时解锁本模块；
  已解锁海蛾号的老存档在 `PDAScanner.Deserialize` 后缀中自动补发本模块蓝图。
- **制作站**：海蛾号升级工作台（`CraftTree.Type.SeamothUpgrades`）→ `CommonModules` 标签页，制作时间 **5 秒**，产出 **1** 个。
- **PDA 蓝图分组**：`TechGroup.VehicleUpgrades` / `TechCategory.VehicleUpgrades`。

### 配方

| 产物 | 材料 |
|---|---|
| 建造模块（`BuilderModule`）×1 | 建造枪（`Builder`）×1、电脑芯片（`ComputerChip`）×1、钛（`Titanium`）×2 |

### 载具内操作（选中建造模块时）

- **右键（`GameInput.Button.RightHand`）**：在未放置蓝图、建造菜单未打开时打开建造菜单（`uGUI_BuilderMenu.Show()`）；
  选中蓝图后进入放置模式。
- **左键（`GameInput.Button.LeftHand`）**：
  - 放置模式：按下时 `Builder.TryPlace()`，放置成功后 `Builder.End()` 结束。
  - 非放置模式：射线（20 米）对准一个未建成的 `Constructable` 并按住 → 每帧调用 `Construct()` 推进建造，并按
    `EnergyPerSecond × Time.deltaTime` 消耗载具电量（`EnergyInterface.ConsumeEnergy`）。
- **拆除键（`GameInput.Button.Deconstruct`）**：
  - 对准 `Constructable`：已建成的按一下切回未建成状态（`SetState(false, false)`）；未建成的按住后逐帧调用
    `DeconstructAsync` 拆解（材料退回背包、背包满报错），每帧按 `EnergyPerSecond × Time.deltaTime` 耗电。
  - 对准基地结构 `BaseDeconstructable`（含 `BaseExplicitFace.parent`，射线距离 ≤ **15 米**）：按下直接
    `Deconstruct()`，单次消耗 `EnergyPerSecond × 2` 电量。
- **音效**：建造 / 拆解持续期间循环播放 `event:/tools/builder/loop`（`FMOD_CustomLoopingEmitter`）。
- **放置辅助**：模块被选中且玩家在载具内时——
  - `Builder.UpdateAllowed` 后缀在 `canPlace == false` 时强制置 `canPlace = true`（`<canPlace>k__BackingField`）；
  - 正在放置蓝图时 `AvatarInputHandler.IsEnabled()` 返回 `true`、`Vehicle.CanPilot()` 返回 `true`、
    `AvatarInputHandler.main.enabled = true`、`FPSInputModule.current.lockMovement = false`；
  - `Vehicle.FixedUpdate` 前缀在模块被选中时每帧清除 `FPSInputModule.current.lockMovement`。
- **海虾号**：模块被选中时屏蔽六个手臂槽位输入方法（`SlotLeftDown/Held/Up`、`SlotRightDown/Held/Up`），
  机械臂 / 鱼叉 / 钻头等在此槽位期间不响应。
- **海蛾号**：模块被选中时屏蔽 `ToggleLights.CheckLightToggle`，右键让位给建造菜单；电量耗尽 / 断电时的自动熄灯
  仍正常（见差异表）。

## 选项

**选项 → Mods → 建造模块**（英文界面标题 `Builder Module`）：

| 配置字段 / 英文标签 / 中文标签 | 范围 | 步长 | 默认 | 说明 |
|---|---|---|---|---|
| `EnergyPerSecond` / `Energy per second` / 每秒能耗 | 0 – 50 | 1 | **3** | 建造或拆除时每秒消耗的能量 |

- 存储位置：`BepInEx/config/BuilderModule/config.json`（键 `EnergyPerSecond`），改动即时生效（`Update` 每帧读字段），无需重启。
- 中文标签 / 提示由 `language/Chinese (Simplified).json` + `OptionsLocalization.cs`（Harmony 拦截
  `AddHeading` / `AddSliderOption` 标签与 `AssignTooltip`）提供；`English.json` 仅作键表，**不注册**进
  Nautilus 的 English 行。

## 修掉的 bug / 清理

### 1. 海虾号手臂屏蔽只对 6 个方法中的 1 个生效
- 现象：选中建造模块后，只有抬起右键（`SlotRightUp`）被拦截，左键按下 / 按住、右键按下 / 按住、左键抬起仍会触发
  海虾号机械臂（钻头、鱼叉、推进炮等随之工作）。
- 根因：上游在**同一个**前缀方法上叠加了 6 个 `[HarmonyPatch("Slot...")]` 特性。Harmony 2 的
  `AttributePatch.Create` 会把同一方法上的多个未完整 `HarmonyPatch` 特性 `Merge` 成一个，
  `methodName` 后写覆盖先写 —— 只剩最后一个 `SlotRightUp` 被注册。
- 修法：在同一个补丁类里拆成 6 个前缀方法，每个方法只带一个 `[HarmonyPatch("Slot...")]`；
  6 个事件全部按模块是否选中拦截。

### 2. 模块选中时电量耗尽不会自动关灯
- 现象：海蛾号开着灯、选中建造模块时，电量耗尽或断电后灯仍然亮着（`lightsActive` 停在 `true`）。
- 根因：上游前缀直接拦截了 `ToggleLights.SetLightsActive`。它拦住右键开灯的同时，也拦住了
  `ToggleLights.UpdateLightEnergy()` → `SetLightsActive(false)`（电量耗尽）和 `OnPoweredChanged(false)`（断电）的自动熄灯。
- 修法：改挂 `ToggleLights.CheckLightToggle` 前缀（类名保留 `ToggleLights_SetLightsActive_Patch`），只拦截玩家
  按右键切换灯光；`SetLightsActive` 恢复原样，自动熄灯正常。

### 3. 老存档看不到蓝图
- 现象：已经解锁海蛾号（扫描过海蛾号碎片）的存档装模组后，海蛾号升级工作台没有建造模块蓝图。
- 根因：蓝图挂在 `TechType.Seamoth` 的解锁表上，游戏只在解锁海蛾号那一刻查表，老存档不会再触发。
- 修法：新增 `PdaScannerDeserializePatch`（`PDAScanner.Deserialize` 后缀）：读档时若 `KnownTech.Contains(TechType.Seamoth)`
  且本模块 TechType 未知，则静默 `KnownTech.Add(techType, false)`。

### 4. 真实程序集编译（publicized 成员替换）
- 上游按 publicized `Assembly-CSharp` 编译，直接访问了真实程序集里非公开的成员。本版改用公开 API 或缓存委托
  （`GameAccess.cs`，热路径零反射）：
  - `Vehicle.activeSlot` → 公开 `GetActiveSlotID()`
  - `Vehicle.slotIDs[activeSlot]` → 公开 `GetSlotCount()` + `GetSlotBinding(activeSlot)`
  - `Builder.prefab != null` → 公开 `Builder.isPlacing`
  - `Vehicle.energyInterface`（private 字段）→ `AccessTools.FieldRefAccess<Vehicle, EnergyInterface>("energyInterface")`
  - `Builder.canPlace = true`（private setter）→ `AccessTools.StaticFieldRefAccess<bool>(<canPlace>k__BackingField)`

### 5. 补丁 / 生命周期健壮性
- `new Harmony(...).PatchAll()` 包进 `try/catch`，单个补丁失败不会拖垮插件初始化。
- `DeconstructRoutine` 改为正常迭代器并加 `try/finally`，保证 `isDeconstructingObj` 一定复位；回调结果判空同上游。
- `OnDestroy` 释放 `Awake` 里 `ScriptableObject.CreateInstance<FMODAsset>()` 创建的循环音效资源（`Destroy(buildLoopAsset)`）。
- 静态只读字段（`myAssembly` / `ModPath`）按原样保留；补丁回调对 `Player.main` / `Vehicle` / `FPSInputModule.current` 判空同上游。

### 6. 枚举与版本号
- 反编译数字枚举改为当前游戏枚举名：`TechType.Builder` / `ComputerChip` / `Titanium` / `Seamoth` /
  `SeamothSonarModule`、`CraftTree.Type.SeamothUpgrades`、`TechGroup.VehicleUpgrades` /
  `TechCategory.VehicleUpgrades`、`EquipmentType.VehicleModule`、`QuickSlotType.Selectable`、`TextureFormat.RGBA32`、
  `GameInput.Button.RightHand` / `LeftHand` / `Deconstruct`、`STOP_MODE.ALLOWFADEOUT`。
- 版本号：上游 `BepInPlugin` 写的是 `1.0.0`，但程序集文件版本与发布包都是 `1.1.0`；本版三处统一为 **1.1.0**
  （`PluginInfo.PLUGIN_VERSION`、csproj `<Version>`、`package.py` `VERSION`）。
- 补充 `[BepInProcess("Subnautica.exe")]`。

### 7. 日志清理
- 上游没有版本检测 / 联网检查 / 大量日志逻辑（唯一一条是 `Awake` 里的 `Logger.LogInfo("Awake")`，每次启动再 `LogInfo` 一次）。
  本版删除 `"Awake"`，仅保留一条启动日志 `"Builder Module 1.1.0 loaded."` 与出错时的 `LogError` / `LogWarning`；
  没有其它 `LogInfo` / `LogDebug` / `Debug.Log` 刷屏。

### 8. 简体中文本地化
- 新增 `language/English.json`（键表，不注册）与 `language/Chinese (Simplified).json`（物品名、tooltip、Mods 标题、
  滑块标签与 tooltip）。C# 源码中无中文字符串。

## 与上游 1.1.0 的差异

| 类别 | 上游 1.1.0 成品 DLL | 本版 |
|---|---|---|
| 海虾号手臂屏蔽 | 6 个 `[HarmonyPatch]` 叠在同一方法，实际只屏蔽 `SlotRightUp` | 拆成 6 个前缀，六个槽位事件全部屏蔽 |
| 海蛾号关灯 | 拦截 `SetLightsActive`，连带屏蔽耗尽 / 断电自动熄灯 | 改拦截 `CheckLightToggle`，只屏蔽玩家右键切换 |
| 老存档蓝图 | 只在解锁海蛾号时发放 | 增加 `PDAScanner.Deserialize` 后缀补发 |
| 私有成员访问 | publicized 程序集直接访问 | 公开 API + `GameAccess` 缓存 FieldRef |
| 枚举 | 数字强转 | 全部改为当前游戏枚举名 |
| 补丁保护 | `PatchAll` 无 try/catch | 包 try/catch |
| 资源释放 | `FMODAsset` 不释放 | `OnDestroy` 中 `Destroy` |
| 版本声明 | `BepInPlugin` 写 `1.0.0`（文件版本 1.1.0） | 三处统一 1.1.0；新增 `BepInProcess("Subnautica.exe")` |
| 日志 | `"Awake"` | 一条 `"Builder Module 1.1.0 loaded."` |
| 本地化 | 无语言文件，英文硬编码 | 中 / 英语言文件 + 选项标签 / tooltip / 标题汉化 |

**没动的（按最小改动保留，行为同上游）**：
- `Builder_UpdateAllowed_Patch` 在模块激活时无条件把 `canPlace` 置 `true`（绕过 `UpdateAllowed` 的碰撞 / 距离等校验）；
  这是作者让载具内放置可用的核心手段，未改。
- `Vehicle_FixedUpdate_Patch` 在模块被选中时无条件每帧清除 `lockMovement`（包括打开建造菜单 / 其它 UI 时）；未改。
- `AvatarInputHandler.main.enabled = true` 在放置期间每帧设置；未改。
- 建造 / 拆解不检查载具是否有足够电量（`ConsumeEnergy` 电量不足返回 0 但流程继续）、Constructable 拆除距离上限
  （射线 20 米，基地结构单独限制 15 米）、`Builder.TryPlace()` 后再调 `Builder.End()` 的双调用；均与上游一致。
- 上游没有配置文件预置、旧包裹目录或版本检测逻辑，因此未做相关删除。

## 目录

```
BuilderModule/
├── README.md
├── src/BuilderModule/          源码 + csproj + Assets/BuilderModule.png + language/*.json
└── work/
    ├── package.py              组 release zip（DLL + 原包 Assets + language + LICENSE）
    ├── original/               解压出的上游原包（不入库）
    ├── decompiled/             反编译产物（不入库）
    ├── gamecls/                反编译查 API 用的游戏类（不入库）
    ├── harmony/                查 Harmony 行为用的反编译产物（不入库）
    ├── out/                    打包暂存（不入库）
    └── t1.txt / t2.txt         新旧类型清单（不入库）
```

release 产物：`release/建造模块_Nautilus_v1.1.0.zip`（5 个文件，约 170 KB）。
