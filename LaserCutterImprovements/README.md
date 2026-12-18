# Laser Cutter Improvements（激光切割器改进）

给《深海迷航》的**激光切割器**增加两级可制作升级：**Mk2** 能灼烧生物 / 有机目标并采集植物，**Mk3** 进一步提高伤害、射程、切割与耗能表现，还能像海虾号钻臂一样直接开采 `Drillable` 矿藏。

- 中文名：激光切割器改进
- 英文名：Laser Cutter Improvements
- 版本：0.1.2b（Nexus 发布版本号；上游 DLL 内 `BepInPlugin` 写的仍是旧的 `0.0.2`，本版已按发布版本号统一为 `0.1.2b`）
- 作者：FalseLight
- 程序集：`LaserCutterImprovements.dll`
- 插件 GUID：`FalseLight.LaserCutterImprovements`
- 依赖：**BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus`，硬依赖）
- 来源：反编译自 Nexus 成品 `Laser Cutter Improvements - Hotfix 2-1442-0-1-2b-1718330425.zip` 内的 `Laser Cutter Improvements/LaserCutterImprovements.dll`，按当前真实游戏程序集重新编译。

## 安装

把压缩包里的 `LaserCutterImprovements/` 目录解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── LaserCutterImprovements/
    ├── LaserCutterImprovements.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

前置：**BepInEx 5.4.23+** 与 **Nautilus**。插件目录内没有任何配置文件；本模组**没有** BepInEx cfg 或 Mods 选项，所有数值都是代码内固定值（见下表）。

## 玩法与参数

### 解锁与制作

- 两个升级都是**在改造站（Modification Station，`CraftTree.Type.Workbench`）**制作，位于 **个人（Personal）→ 工具（Tools）** 分类，制作时间均为 **3 秒**，背包占 **1×1** 格，装备槽为手持（`EquipmentType.Hand`），快捷栏类型 `Selectable`，图标复用原版激光切割器图标。
- 解锁条件：两个蓝图都挂在**原版激光切割器蓝图**的分析表上（`SetUnlock(TechType.LaserCutter, 1)`）——解锁原版激光切割器（扫描 2 个激光切割器碎片）时，Mk2 与 Mk3 蓝图一起解锁。
- 老存档补解锁：`PDAScanner.Deserialize` 后缀在检测到存档已解锁原版激光切割器时，静默补发 Mk2 / Mk3 蓝图（`KnownTech.Add(..., false)`）。

| 物品 | TechType / ClassID | 配方 |
|---|---|---|
| 激光切割器 Mk2 | `LaserCutterMk2` | 激光切割器 ×1 + 接线盒（WiringKit）×1 |
| 激光切割器 Mk3 | `LaserCutterMk3` | 激光切割器 Mk2 ×1 + 计算机芯片（ComputerChip）×1 + 磁铁矿（Magnetite）×1 + 硫磺（Sulphur）×1 + 氧化铝（AluminumOxide）×1 + 钻石（Diamond）×1 |

### 行为与数值

- **Mk2**（`LaserCutterMk2`，`LaserRange = 2.5` 米）：
  - 每次 `OnToolUseAnim`（按住使用时由动画事件触发，不是每帧）：固定先消耗电量 `Time.deltaTime / 2`（`1 * dt / 2`）。
  - 目标搜索：`UWE.Utils.TraceFPSTargetPosition(Player.main, 2.5m, ..., true)`，找不到时回退 `InteractionVolumeUser.GetMostRecent()`。
  - 命中带 `LiveMixin` 的目标：每调用一次造成 `120 * Time.deltaTime` 点 `DamageType.Heat` 伤害；若该 TechType 的 `HarvestType != None`，再追加 `15 * Time.deltaTime` 点 `Heat` 伤害，并按 `GiveResourceOnDamage` 采集（见下）。
  - 命中无 `LiveMixin` 的目标：调用原版 `LaserCutter.LaserCut()`（切割密封门逻辑）。
  - 命中任何目标：`BreakableResource.HitResource()`（可破坏资源块），并在命中点播放 `VFXEventTypes.heatBlade` 表面特效。
  - 采集逻辑 `GiveResourceOnDamage`：全局冷却 **0.5 秒**（`kCooldownDuration`）；`TechType.Creepvine` 触发目标事件 `Cut_Creepvine`；当 `HarvestType.DamageAlive && wasAlive` 或 `HarvestType.DamageDead && !isAlive` 时，向背包添加 1 个 `GetHarvestOutput` 产物（击杀时再加 `GetHarvestFinalCutBonus`）。
  - 距离 ≤ 射程时启动原版激光特效 `StartLaserCuttingFX()`；距离 > 射程时恢复 IK 目标、停止特效、取消 `RandomizeIntensity`、关闭灯光。
  - 光效：`RandomizeIntensity` 后缀把 `lightIntensity` 改为 `Random.Range(0f, 1.8f)`；灯条沿用原版红色脉动（未改 `lightbarColor`）。
- **Mk3**（`LaserCutterMk3`，`LaserRange = 3.5` 米）：
  - 目标搜索同上（3.5 米）。
  - 每次调用基础伤害 `200 * Time.deltaTime` 点 `DamageType.Heat`；可采集目标追加 `20 * Time.deltaTime` 点 `Heat`；采集冷却 **0.3 秒**（`kCooldownDuration`）。
  - 命中 `Drillable`：冷却 **0.1 秒**（`jCooldownDuration`）调用一次 `Drillable.OnDrill(position, null, out hit)`（每次使矿藏模型生命 -5，和原版钻臂同一入口；不传 Exosuit）。
  - 耗电（每次调用）：无目标时 `dt / 3`；命中 `Drillable` 时 `dt`；命中 `LiveMixin` 时 `dt / 2`；命中非 `LiveMixin` 时走原版 `LaserCut()` 并额外消耗 `dt`。本版把 `laserEnergyCost` 设为 `0`（上游补丁本意，见下），所以 `LaserCut()` 不再按原版每次 1 点扣电。
  - 距离 ≤ 射程启动原版激光特效；距离 > 射程停止特效并恢复 IK。
  - 光效：`lightIntensity = Random.Range(0.7f, 1f)`；`UpdateLightbar` 后缀把 `lightbarColor` 设为 `Color.blue`。
  - `vfxEventType` 保持上游默认值 `0`（`VFXEventTypes.diamondBlade`），未在工厂中赋值。

### 可调项

本模组**没有配置文件 / Mods 选项**（上游 DLL 不含 `ConfigFile` 或 `Configurations/*.json`）。所有可调数值目前是源码内常量或 public 字段：

| 位置 | 字段 / 常量 | 数值 | 含义 |
|---|---|---|---|
| `LaserCutterMk2` | `LaserRange` | `2.5f` | Mk2 目标距离（米） |
| `LaserCutterMk2` | `kCooldownDuration` | `0.5f` | Mk2 采集冷却（秒） |
| `LaserCutterMk2` | 伤害/耗电系数（代码内） | `120 * dt`、`15 * dt`、`dt / 2` | 每次调用伤害 / 采集追加伤害 / 耗电 |
| `LaserCutterMk3` | `LaserRange` | `3.5f` | Mk3 目标距离（米） |
| `LaserCutterMk3` | `kCooldownDuration` | `0.3f` | Mk3 采集冷却（秒） |
| `LaserCutterMk3` | `jCooldownDuration` | `0.1f` | Mk3 钻矿间隔（秒） |
| `LaserCutterMk3` | 伤害/耗电系数（代码内） | `200 * dt`、`20 * dt`、`dt/3`、`dt/2`、`dt` | 每次调用伤害 / 采集追加伤害 / 各情况耗电 |
| `LaserCutterMk2` / `Mk3` | `healthPerWeld` | `28f` / `35f` | 上游遗留字段，**当前未被使用**（原版 `LaserCutter.LaserCut()` 内部固定用 25f） |

## 修掉的 bug / 清理

| # | 现象 / 问题 | 根因 | 改法 |
|---|---|---|---|
| 1 | 使用 Mk2 命中近距离目标、或使用 Mk3 任意一次 OnToolUseAnim 时日志刷 `NullReferenceException`（Nexus 页面也提醒有刷日志 NRE） | `laserCutStreak`、`laserCutFX`、`laserFX`、`Streak` 从未在 prefab 工厂赋值（始终为 null）；Mk2 直接 `Instantiate(null)` 并访问 `laserCutFX.transform`，Mk3 直接 `laserFX.transform.childCount` | 以上对象判空后再执行（`Instantiate` 与粒子系统循环都加 `if (x != null)`），效果不变且不再抛异常 |
| 2 | Mk3 每次调用 `OnToolUseAnim` 都给目标物体 `AddComponent<ExosuitDrillArm>()`，持续使用时目标上堆积大量无用组件 | 上游复制钻臂代码时残留；`loopHit = val2.loopHit` 之后从未使用 | 删除 `AddComponent<ExosuitDrillArm>()` 与 `loopHit` 赋值；保留 `loopHit` 字段以维持类型/反射兼容 |
| 3 | Mk3 对密封门使用原版 `LaserCut()` 时按原版 1 能量/次扣电；上游 `ChangeCutPowerCost` 补丁从未生效 | 补丁挂在 `LaserCutter.OnToolUseAnim` 后缀，但 Mk3 **重写**了 `OnToolUseAnim` 且不调用 `base`，补丁永远不触发 | 在 `LaserCutterMk3.Awake()` 与 prefab 工厂里直接设 `laserEnergyCost = 0f`（即补丁本意）；保留 `ChangeCutPowerCost` 补丁类以维持类型清单一致 |
| 4 | 老存档装上模组后看不到 Mk2 / Mk3 蓝图 | `SetUnlock(LaserCutter, 1)` 只是把新 TechType 挂进原版激光切割器分析表，游戏只在扫描解锁那一刻查表；已解锁激光切割器的老存档不会再触发 | 增加 `PDAScanner.Deserialize` 后缀（`LegacyUnlock.cs`）：`KnownTech.Contains(TechType.LaserCutter)` 时静默 `KnownTech.Add` Mk2 / Mk3（不重复添加，异常只记 Warning） |
| 5 | 用真实 `Assembly-CSharp.dll` 无法编译 | 上游用 publicized 程序集直接访问 `LaserCutter` 私有成员：`lightIntensity`、`lightbarColor`、`fxIsPlaying`、`playerIKTarget`、`LaserCut()`、`StartLaserCuttingFX()` | 新增 `GameAccess.cs`：字段用 `AccessTools.FieldRefAccess`，私有方法用 `AccessTools.MethodDelegate<Action<LaserCutter>>`（回退 `Delegate.CreateDelegate` / 缓存 `MethodInfo`） |
| 6 | 当前游戏版本 API 已变，编译报 CS0117 | `CraftData.GetHarvestTypeFromTech` / `GetHarvestOutputData` / `GetHarvestFinalCutBonus` 已移到 `TechData.GetHarvestType` / `GetHarvestOutput` / `GetHarvestFinalCutBonus`；`Drillable.OnDrill` 第三个参数改为 `out GameObject` | 改用当前 API 与 `out` 调用；语义与当前原版 `Knife.GiveResourceOnDamage` 一致 |
| 7 | 魔法数字（`(TechType)761/750/33/44/54/23/52/36`、`(DamageType)1`、`(VFXEventTypes)1`、`(CraftTree.Type)3`、`(EquipmentType)1`、`(QuickSlotType)3`、`(TechGroup)2`、`(TechCategory)7`、`2500`、`3/4`） | 反编译产物 | 全部还原为枚举名（`LaserCutter`、`Welder`、`WiringKit`、`ComputerChip`、`Magnetite`、`Sulphur`、`AluminumOxide`、`Diamond`、`DamageType.Heat`、`VFXEventTypes.heatBlade`、`CraftTree.Type.Workbench`、`EquipmentType.Hand`、`QuickSlotType.Selectable`、`TechGroup.Personal`、`TechCategory.Tools`、`TechType.Creepvine`、`HarvestType.DamageAlive/DamageDead`），数值逐一核对一致 |
| 8 | Harmony 补丁 / 预制体注册无保护，注册步骤重复 | `harmony.PatchAll()` 无 try/catch；prefab 工厂两次 `EnsureComponent`；Mk3 重复 `SetRecipe(...).WithCraftingTime(5f)` 再 `WithCraftingTime(3f)` | 按类逐个 `CreateClassProcessor(type).Patch()` 并独立 try/catch，Mk2 / Mk3 注册各自 try/catch（Mk2 先注册，Mk3 配方依赖 Mk2 TechType）；去掉重复 `EnsureComponent`；合并重复 `SetRecipe` 为最终值 3 秒（最终行为一致）；`fxLight` 等可空引用加判空 |
| 9 | 无中文物品名 / 提示 | 上游只有 `PrefabInfo` 的英文行 | 新增 `language/Chinese (Simplified).json` + `English.json`（键 `LaserCutterMk2` / `Tooltip_LaserCutterMk2` / `LaserCutterMk3` / `Tooltip_LaserCutterMk3` / `LaserCutterImprovements`），仅注册非 English 语言包（`English.json` 不注册） |

**日志 / 版本检测清理**：上游 DLL 本身没有版本检测、启动扫描或 `LogInfo`/`LogDebug`/`Debug.Log` 刷屏（只有 `Awake` 里 1 条 `Laser Cutter Improvements 0.0.2 Loaded.`）。本版未引入任何版本检测，保留 1 条启动日志、1 条语言包注册日志，老存档实际补解锁时各 1 条，异常才 Warning/Error。

## 与上游的差异

| 类别 | 上游 0.1.2b DLL | 本版 |
|---|---|---|
| 框架 / 插件信息 | BepInEx + Nautilus（硬依赖，`com.snmodding.nautilus`，无版本约束）；GUID `FalseLight.LaserCutterImprovements`；名字 `Laser Cutter Improvements`；DLL 内版本 `0.0.2` | 依赖、GUID、名字、程序集名相同；`BepInPlugin` 版本改为发布版本 `0.1.2b`（csproj `<Version>0.1.2</Version>`，NuGet 不接受 `0.1.2b`；打包文件名为 `v0.1.2b`） |
| 物品 / 蓝图 / 配方 | Mk2、Mk3 两个 Nautilus `CustomPrefab`；克隆 `TechType.LaserCutter`；解锁 `SetUnlock(LaserCutter, 1)`；改造站 3 秒 | 相同（去掉了 Mk3 的重复 `SetRecipe` 调用，最终仍为 3 秒）；新增老存档补解锁补丁 |
| 数值 / 逻辑 | `LaserRange` 2.5 / 3.5、伤害 120 / 200 每秒、采集追加 15 / 20 每秒、冷却 0.5 / 0.3、钻矿间隔 0.1、耗电系数 dt/2 等 | 相同（保持行为基线）；仅修掉 null FX 崩溃、Mk3 组件泄漏、Mk3 `laserEnergyCost` 补丁失效 |
| 私有成员访问 | publicized 直接访问 | `GameAccess.cs` 的 `FieldRef` / 方法委托 |
| 游戏 API | `CraftData.GetHarvestTypeFromTech` 等旧 API；`Drillable.OnDrill(..., ref hit)` | `TechData.GetHarvestType` 等当前 API；`OnDrill(..., out hit)` |
| Harmony 注册 | `harmony.PatchAll()` 无保护；嵌套补丁类 5 个 | 逐类打补丁 + try/catch；嵌套补丁类 5 个全部保留（含 `ChangeCutPowerCost`） |
| 本地化 | 仅英文显示名/描述 | 增加 `language/Chinese (Simplified).json` 与 `English.json`（键表，不注册） |

**没动的**：

- 上游的伤害、范围、耗电、冷却、钻矿间隔、特效类型、光强随机范围、灯条颜色等所有数值和行为（包括 Mk3 `vfxEventType` 默认 0、Mk2 的 `laserCutStreak` / `laserCutFX` / `fxcontrol` / `fxlight` 字段保持 public 可外部赋值）。
- 配方材料、工作台类型、制作时间 3 秒、PDA 分类（Personal / Tools）、装备槽 / 快捷栏类型。
- 上游未使用但保留的公开字段：`LaserCutterMk2.healthPerWeld` (28)、`LaserCutterMk3.healthPerWeld` (35)、`LaserCutterMk2.techType`、`LaserCutterMk3.loopHit`、`LaserCutterMk3.Streak`、`LaserCutterMk2.fxcontrol` 等（行为基线 = 成品 DLL，且避免破坏其它模组可能的反射）。
- 上游 `healthPerWeld` 字段实际不参与切割（原版 `LaserCutter.LaserCut()` 内部固定 25），描述里"Mk2 切割稍快"在成品 DLL 中并无对应实现——本版未擅自改动。

## 目录

- `src/LaserCutterImprovements/`：源码、csproj、`language/`
  - `Main_Plugin.cs`：插件入口（GUID / 版本 / 本地化 / 预制体注册 / 逐类 Harmony 补丁）
  - `LaserCutterMk2.cs`、`LaserCutterMk3.cs`：两个升级工具的逻辑与嵌套 Harmony 补丁
  - `LaserCutterMk2Prefab.cs`、`LaserCutterMk3Prefab.cs`：Nautilus 预制体与配方
  - `GameAccess.cs`：私有字段 / 方法访问器
  - `LegacyUnlock.cs`：老存档蓝图补解锁
  - `Localization.cs`：读取并注册 `language/<语言>.json`（跳过 English）
  - `RequiredMembersPolyfill.cs`、`Properties/AssemblyInfo.cs`
  - `language/English.json`、`language/Chinese (Simplified).json`
- `work/package.py`：打包 `DLL + language + LICENSE.txt` → `release/激光切割器改进_Nautilus_v0.1.2b.zip`
- `work/original/`：上游原包解压（不入库）；`work/decompiled/`、`work/gamecls/`：反编译产物（不入库）；`work/t1.txt` / `work/t2.txt`：旧 / 新类型清单对比
