# CrabsquidModule（蟹鱿防护模块）

为海蛾号 / 海虾号 / 独眼巨人号以及所有 VehicleFramework 载具新增一个被动升级模块：安装后，玩家驾驶载具（或身处独眼巨人号）时，蟹鱿的电磁脉冲（EMP）会被挡下，每次消耗少量能量。

英文名 **Crabsquid Protection Module**，作者 **Mikjaw**，版本 **2.1**，插件 GUID `com.mikjaw.subnautica.crabsquidmodule.mod`，程序集 `CrabsquidModule.dll`。

> 来源：反编译自 `CrabsquidModule 1609 2.1.zip` 内的 `CrabsquidModule/CrabsquidModule.dll`（BepInEx + Harmony + Nautilus + VehicleFramework 模组），按真实游戏程序集重新编译。
> 硬依赖 **Nautilus**（`com.snmodding.nautilus`）与 **VehicleFramework**（`com.mikjaw.subnautica.vehicleframework.mod`，最低版本 `2.0.7.269`），前置 BepInEx 5.4.23.x + Harmony（随 BepInEx 自带）。

## 安装

```
BepInEx/plugins/CrabsquidModule/
├── CrabsquidModule.dll
├── CrabSquidModuleIcon.png
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

把整个 `CrabsquidModule` 文件夹解压到 `BepInEx/plugins/` 即可（上游包本身就是扁平的 `CrabsquidModule/` 目录，无需额外处理）。本模组没有 cfg 配置文件，也没有 Mods 选项页。若之前装过上游版本，直接覆盖整个 `CrabsquidModule/` 目录（上游语言目录名为 `Localization/`，本版为 `language/`，覆盖后不会残留旧文件造成重复注册）。

## 玩法与参数

- **物品 ID（TechType / ClassId）**：`CrabsquidModule`（VehicleFramework `ModVehicleUpgrade` 注册，所有载具共用同一个 TechType）。
- **装备类型**：`QuickSlotType.Passive`（被动模块）；`UpgradeCompat` 为默认值（四类全部兼容）→ 可装入海蛾号、海虾号、独眼巨人号以及所有 VehicleFramework 模组载具的升级槽。
- **模块效果**：
  - **载具（海蛾号 / 海虾号 / VF 模组载具）**：`EnergyInterface.DisableElectronicsForTime` 前缀拦截；仅当 `Player.main.currentMountedVehicle` 就是装有本模块的载具时生效，用 `EnergyInterface.ConsumeEnergy(5f)` 从载具电池扣除 **5 点能量**并跳过电子设备瘫痪。
  - **独眼巨人号**：`PowerRelay.DisableElectronicsForTime` 前缀拦截；仅当玩家身处该独眼巨人号（`Player.main.currentSub` 匹配）且升级控制台里装有本模块时生效，用 `PowerSystem.ConsumeEnergy(5f)` 从反应堆电力扣除 **5 点电力**并跳过电子设备瘫痪。
  - **不生效的情况**：玩家未驾驶 / 未身处该载具；模块未安装；非载具的 `EnergyInterface`（例如手持工具被 EMP 命中）——这些情况都交还原版逻辑。
- **可调项 / 数值**：上游没有 cfg 配置项，也没有 Mods 选项页。数值为代码内常量：

| 常量 | 值 | 说明 |
|---|---|---|
| `EnergyInterfacePatcher.energyCost` | `5f` | 载具每次挡下 EMP 消耗的电池能量 |
| `PowerRelayPatcher.energyCost` | `5f` | 独眼巨人号每次挡下 EMP 消耗的电力 |
| 节流间隔 | `1f` 秒 | 每个补丁类一个 `mutex` 协程；1 秒内连续命中只扣一次能量（期间的 EMP 仍会被挡下，不额外扣能量） |

- **解锁条件**：无前置 TechType、无需扫描碎片。`ModVehicleUpgrade.UnlockAtStart` 默认 `true`，VehicleFramework 注册时以 `PrefabInfo.WithTechType(..., unlockAtStart: true)` 让蓝图开局即解锁（与 VF 制造器一起开局可用）。
- **制作位置与配方**：基地可建造的 **VF 制造器**（`VF Fabricator` / 中文“VF 制造器”）→ 标签页“载具模块”（`VF Vehicle Upgrades` / 中文“载具模块”）→ “一般”（`General` / 中文“一般”）。制作时间 **3 秒**（VF 默认 `CraftingTime`），PDA 蓝图分组 `TechGroup.VehicleUpgrades` / `TechCategory.VehicleUpgrades`。

| 产物 | 材料 |
|---|---|
| 蟹鱿防护模块（`CrabsquidModule`）×1 | 能量电池（`PowerCell`）×1、计算机芯片（`ComputerChip`）×1、高级接线盒（`AdvancedWiringKit`）×2、钛（`Titanium`）×1 |

- **图标**：`CrabSquidModuleIcon.png`（放在插件目录根下，由 VehicleFramework `SpriteHelper.GetSprite` 按相对程序集路径加载）。

## 语言对照

`language/Chinese (Simplified).json` 与 `English.json` 键完全一致（8 条）。除当前 VF 实际使用的 `CrabsquidModule` / `Tooltip_CrabsquidModule` 外，上游遗留的 `CrabsquidModuleSeamoth` / `Exosuit` / `Cyclops` 4 对键原样保留并翻译（旧版 VehicleFramework 的分车型 TechType 键，当前 VF 不再使用）。

| key | English | 简体中文 |
|---|---|---|
| `CrabsquidModule` | Crabsquid Protection Module | 蟹鱿防护模块 |
| `Tooltip_CrabsquidModule` | Equip to shrug off Crabsquid EMP at a small cost of energy. | 装备后可抵御蟹鱿的电磁脉冲，但会消耗少量能量。 |
| `CrabsquidModuleSeamoth` | Seamoth Crabsquid Protection Module | 海蛾号蟹鱿防护模块 |
| `Tooltip_CrabsquidModuleSeamoth` | An upgrade for the Seamoth. Equip to shrug off Crabsquid EMP at a small cost of energy. | 海蛾号升级模块。装备后可抵御蟹鱿的电磁脉冲，但会消耗少量能量。 |
| `CrabsquidModuleExosuit` | Exosuit Crabsquid Protection Module | 海虾号蟹鱿防护模块 |
| `Tooltip_CrabsquidModuleExosuit` | An upgrade for the Exosuit. Equip to shrug off Crabsquid EMP at a small cost of energy. | 海虾号升级模块。装备后可抵御蟹鱿的电磁脉冲，但会消耗少量能量。 |
| `CrabsquidModuleCyclops` | Cyclops Crabsquid Protection Module | 独眼巨人号蟹鱿防护模块 |
| `Tooltip_CrabsquidModuleCyclops` | An upgrade for the Cyclops. Equip to shrug off Crabsquid EMP at a small cost of energy. | 独眼巨人号升级模块。装备后可抵御蟹鱿的电磁脉冲，但会消耗少量能量。 |

## 修掉的 bug / 清理

### 1. 图标文件名大小写不一致（非 Windows 平台图标丢失）
- 现象：代码 `SpriteHelper.GetSprite("CrabsquidModuleIcon.png")` 请求的是小写 `s` 的文件名，压缩包里实际是 `CrabSquidModuleIcon.png`（大写 `S`）。Windows 不区分大小写所以看不出来；Linux 原生版 / 区分大小写的文件系统上 `ReadAllBytes` 失败，`SpriteHelper` 只打一条警告并返回 `null`，模块在工作台里没有图标。
- 修法：字符串改为与实际文件一致的 `"CrabSquidModuleIcon.png"`。

### 2. 语言注册方式与仓库约定冲突，且缺少简体中文
- 现象：上游 `Start()` 直接 `LanguageHandler.RegisterLocalizationFolder("Localization")`，会把 `English.json` 也注册进 Nautilus 的 English 行（与 Nautilus / PrefabInfo 已写入的英文名、tooltip 重复），而且只有英文。
- 修法：新增 `Localization.cs` 扫描 `language/` 目录，跳过 `English.json`，只注册其他语言文件（失败静默忽略，单个坏文件不影响插件）；目录名改为 `language/`；补 `Chinese (Simplified).json`（8 条键与 `English.json` 一一对应）。

### 3. `Harmony.PatchAll()` 无异常保护
- 现象：上游 `Start()` 直接 `new Harmony(guid).PatchAll()`，任一补丁失败会抛异常打断插件启动，模块注册 / 后续流程一起中断。
- 修法：包 `try/catch`，失败时 `Logger.LogError` 记录，单个补丁失败不拖垮整个插件（符合 skill 规则 4）。

### 4. 反编译数字枚举还原为命名枚举
- 配方 `(TechType)43 / 44 / 34 / 16` → `TechType.PowerCell / ComputerChip / AdvancedWiringKit / Titanium`（已对照当前游戏 `TechType` 枚举核对数值一致：43=PowerCell、44=ComputerChip、34=AdvancedWiringKit、16=Titanium）。行为不变。

### 5. 使用已废弃的 `UpgradeRegistrar.RegisterUpgrade`
- 上游调用 `UpgradeRegistrar.RegisterUpgrade(...)`，当前 VehicleFramework 已给它标 `[Obsolete("... Use UpgradeRegistrar.RegisterVFUpgrade as a drop in replacement.")]`（返回值 `UpgradeTechTypes` 上游也未使用）。
- 修法：改为 `UpgradeRegistrar.RegisterVFUpgrade(new CrabsquidModule())`，内部走同一个 `InternalRegisterUpgrade` 注册路径，行为一致，无编译警告，也不怕后续 VF 删除旧 API。

### 6. 空引用与 LINQ 小清理
- `EnergyInterfacePatcher` / `PowerRelayPatcher` 补 `Player.main == null`、`SubRoot == null` 判空（防止极端时机 NRE）；`GetCurrentUpgrades().Where(...).Count() == 0 / > 0` 改成 `.Any(x => x != null && x.Contains("CrabsquidModule"))`，少一层迭代器与计数，语义一致。

### 7. 版本号统一
- 上游 Nexus 压缩包 / 页面版本是 **2.1**，但 DLL 内 `[BepInPlugin]` 仍写着 `2.0`（作者发布时漏改）。本版按上游包版本统一为 **2.1**（csproj `<Version>`、`[BepInPlugin]`、`AssemblyInfo`、`package.py` 一致）。其余插件元数据保持：GUID `com.mikjaw.subnautica.crabsquidmodule.mod`、显示名 `CrabsquidModule`、依赖 `com.snmodding.nautilus` 硬依赖 + `com.mikjaw.subnautica.vehicleframework.mod` 最低 `2.0.7.269`（从 `[BepInDependency]` blob 还原，反编译里 Nautilus 那条显示为 `Could not decode`）。

### 8. 版本检测与刷屏日志
- 上游 DLL 反编译出的 4 个业务文件里**没有任何**版本检测、联网检查、`LogInfo`/`LogDebug`/`Debug.Log`/`Console.WriteLine` 调用。因此没有可移除的检测或刷屏日志；本版也未新增日志（仅 `PatchAll` 失败时记一条 `LogError`）。

### 未改动的（行为基线）
- **能量扣除逻辑与边界**：每次挡下 EMP 扣 5 点能量、1 秒互斥节流、节流窗口内仍挡 EMP 但不重复扣能量、载具能量为 0 时仍能挡下 EMP（上游边界行为，按基线保留）。
- **协程结构**：`MaybeConsumeEnergy` 仍为 `IEnumerator` + `CoroutineHost.StartCoroutine` + `WaitForSeconds(1f)`，保留原类型清单（包括编译器生成的状态机类）。
- **效果范围**：只在玩家驾驶载具 / 身处独眼巨人号时生效；不保护未乘坐的载具、不保护手持工具。
- **解锁与配方**：开局即解锁（`UnlockAtStart = true`）、3 秒制作时间、配方材料、PDA 分组、工作台标签页路径（VF 制造器 → 载具模块 → 一般）。
- **依赖最低版本**：仍为 `2.0.7.269`（当前安装的 VF 2.1.1.81 满足要求）。

## 与上游的差异

| 类别 | 上游（2.1 DLL） | 本版 |
|---|---|---|
| 编译方式 | 真实程序集 / 旧工具链编译，DLL 内版本写 2.0 | 真实游戏程序集 + 当前 Nautilus / VehicleFramework 重新编译，版本统一 2.1 |
| 图标文件名 | 加载 `CrabsquidModuleIcon.png`（与包内 `CrabSquidModuleIcon.png` 大小写不符） | 改为 `CrabSquidModuleIcon.png`，跨平台可加载 |
| 语言目录 / 注册 | `Localization/` + `RegisterLocalizationFolder`（English 也注册） | `language/` + 自带 `Localization.cs`（跳过 `English.json`，只注册其他语言） |
| 中文 | 无 | 新增 `Chinese (Simplified).json`（8 条） |
| 补丁保护 | `PatchAll()` 裸调用 | `try/catch` + `LogError` |
| 注册 API | `UpgradeRegistrar.RegisterUpgrade`（已废弃） | `UpgradeRegistrar.RegisterVFUpgrade`（同一内部路径） |
| 枚举 | 反编译数字 `43/44/34/16` | `PowerCell / ComputerChip / AdvancedWiringKit / Titanium` |
| 判空 / LINQ | 无判空，`Where.Count` | `Player.main`/`SubRoot` 判空，`.Any` |
| 版本检测 / 刷屏日志 | 无 | 未新增（无可移除项） |
| 玩法数值 | 5 能量 / 1 秒节流 / 开局解锁 / 配方 | 不变 |

## 目录

```
CrabsquidModule/
├── README.md
├── src/CrabsquidModule/
│   ├── CrabsquidModule.csproj
│   ├── CrabsquidModule.cs          # 模块定义（ClassId、配方、图标、描述）
│   ├── MainPatcher.cs              # 插件入口：注册语言、注册升级、Harmony 补丁
│   ├── EnergyInterfacePatcher.cs   # 载具（海蛾 / 海虾 / VF 载具）EMP 拦截 + 扣能量
│   ├── PowerRelayPatcher.cs        # 独眼巨人号 EMP 拦截 + 扣电力
│   ├── Localization.cs             # language/*.json 注册（跳过 English）
│   ├── Properties/AssemblyInfo.cs
│   ├── assets/CrabSquidModuleIcon.png
│   └── language/{English,Chinese (Simplified)}.json
└── work/
    ├── original/                   # 上游压缩包解压（不入库）
    ├── decompiled/                 # 反编译产物（不入库）
    ├── package.py                  # 打包脚本
    ├── t1.txt / t2.txt             # 旧 / 新类型清单
    └── out/                        # 打包暂存（不入库）
```
