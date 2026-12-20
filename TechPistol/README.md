# Tech Pistol（科技手枪）

一把多功能手持工具：可切换**激光**、**爆炸炮弹**、**放大**与**缩小**四种模式，并能在瞄准时显示目标名称与生命值。作者未在 DLL 中署名（Nexus 模组 ID 1141）。

> 来源：反编译自上游 `Tech Pistol` v2.0.0.1 成品 DLL，按真实游戏程序集（Assembly-CSharp + BepInEx + Nautilus 1.0.0.56）重新编译。本版发布版本号 `2.0.0.2`（在保留上游行为的基础上新增随工作台解锁与老存档读档补解锁）。依赖 **BepInEx 5.4.23** + **Nautilus**（`com.snmodding.nautilus`，最低 1.0.0.47）。上游已经是 BepInEx + Nautilus 插件，无需框架移植。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/TechPistol/
├── TechPistol.dll
├── Assets/
│   └── TechPistol            # 原版 asset bundle，未改动（2 MB）
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：**Nautilus**。配置文件由 Nautilus 自动生成在 `BepInEx/config/TechPistol/config.json`（首次启动后写入默认值）。

## 玩法与参数

### 物品与解锁

- 物品 ID（TechType / ClassID）：`TechPistol`（科技手枪）。
  - 装备槽：手持（`EquipmentType.Hand`），快捷栏类型 `Selectable`，背包占用 2×2。
  - PDA 分类：个人（`Personal`）→ 工具（`Tools`）。
- 碎片物品 ID：`TechPistolFragment`（科技手枪碎片）。
  - 扫描：每个碎片 5 秒，需要扫描 **3 个**，扫描后碎片销毁。
  - 碎片生成：11 个生物群系，每个群系数量 1、概率 0.05（5%）：
    深海大堡礁废弃基地内部/外部、浮岛废弃基地内部/外部、水母蘑菇洞废弃基地内部/洞穴地面/洞穴沙地、
    失落之河交汇处地面/湖底、失落之河走廊地面/湖底。
- 解锁链路：
  - 扫描 3 个 `TechPistolFragment` → 解锁 `TechPistolFragment` → 解锁 `TechPistol` 蓝图（原有路径保留）。
  - 解锁原版工作台（`TechType.Workbench`）时一并解锁 `TechPistol` 蓝图（Nautilus 分析表条目，合并进原版工作台条目、不覆盖原有解锁）。
  - 已解锁工作台但尚未解锁 `TechPistol` 的老存档：读档时由 `PDAScanner.Deserialize` 后缀静默补解锁 `TechPistol` 蓝图，并记一条 `LogInfo`；未解锁工作台的老存档不会被提前解锁。
- 制作：**制造机（Fabricator）→ 个人（Personal）→ 工具（Tools）**，耗时 5 秒，产出 1 个：
  - 钛锭（`TitaniumIngot`）× 1
  - 润滑剂（`Lubricant`）× 1
  - 高级接线套件（`AdvancedWiringKit`）× 1
  - 钢化玻璃（`EnameledGlass`）× 1
- 电池：兼容电池充电器与动力电池充电器的全部电池——`Battery`、`PrecursorIonBattery`、`PowerCell`、`PrecursorIonPowerCell`（电池/动力电池有各自的模型与位置）。

### 操作

- **Alt 工具键（默认鼠标中键）**：循环切换模式 `待机 → 激光 → 炮弹 → 放大 → 缩小 → 待机`。切换会重置当前动作；没电时显示「电量耗尽」并回到待机。
- **右键（工具主按键）**：按当前模式开火/缩放。
- **拆除键（默认 `X`，`GameInput.Button.Deconstruct`）**：在放大/缩小模式下把瞄准目标缩放重置为 1。
- 枪身 3D 文字显示：当前模式、瞄准目标名称与生命值/缩放比例、炮弹充能耗能。

### 模式与数值

| 模式 | 行为 | 耗能 / 伤害 |
|---|---|---|
| 激光（Laser） | 持续瞄准，每帧对目标 `LiveMixin` 造成 `LaserDamage` 点 `Heat` 伤害；同时每帧敲击 `BreakableResource`、钻取 `Drillable`；显示红色瞄准线 | 每秒消耗 `LaserDamage` 点电量（`LaserDamage × Time.deltaTime`） |
| 炮弹（Cannon） | 按住充能，松开发射；充能时显示「炮弹发射耗能」=`Charge × 10`（`Charge` 每帧 += `Time.deltaTime × CannonChargeSpeed`）；需充能 ≥ 20 点（`Charge ≥ 2`）才能发射；松手后由爆炸粒子触发范围伤害 | 伤害 = `CannonDamage ÷ CannonExplosionSize × Charge`；爆炸半径 = `CannonExplosionSize`；能量消耗 = `Charge × 10`；伤害类型 `Explosive`，对范围内 `LiveMixin`、`BreakableResource`、`Drillable` 生效 |
| 放大（Big） | 按住右键持续放大目标 `localScale` 每轴 `+ScaleUpspeed`；当任意轴 ≥ `ScaleKillSize` 且开启 `LethalResizing` 时杀死目标 `LiveMixin`、敲击一次 `BreakableResource`、钻空 `Drillable` | 每帧消耗 `1 × ScaleUpspeed` 点电量 |
| 缩小（Small） | 按住右键持续缩小目标每轴 `-ScaleDownspeed`，最小 0.01 | 每帧消耗 `1 × ScaleDownspeed` 点电量 |
| 待机（Standby） | 仅显示目标名称与生命值（激光/炮弹模式也会显示） | 无 |

- 缩放后的 `SubRoot`/载具：玩家进入被缩小的基地或驾驶被缩小的载具时，玩家自身 `localScale` 同步为目标的缩放；退出后恢复为 1（由 4 个 Harmony 后缀实现）。
- 创造模式（无能耗作弊，`GameModeOption.NoEnergy`）下所有动作不消耗电量；生存模式电量耗尽时无法使用（见「修掉的 bug」）。

### Mods 选项

**选项 → Mods → 科技手枪**（中文界面下显示中文；英文界面显示英文原标签）：

| 选项 | cfg 字段 | 范围 | 默认 | 说明 |
|---|---|---|---|---|
| 瞄准距离 | `TargetingRange` | 1 ~ 200，步长 1 | 40 | 激光/炮弹/缩放/生命探测的最大瞄准距离（米） |
| 炮弹伤害 | `CannonDamage` | 0 ~ 1000，步长 10 | 150 | 炮弹伤害系数；实际伤害 = 该值 ÷ 爆炸范围 × 充能层数 |
| 炮弹爆炸范围 | `CannonExplosionSize` | 1 ~ 100，步长 1 | 15 | 爆炸球体半径（米），同时作为伤害除数 |
| 炮弹充能速度 | `CannonChargeSpeed` | 1 ~ 10，步长 1 | 1 | 每秒增加的 `Charge`；1 秒充能 = 10 点耗能，20 点耗能 = 2 秒 |
| 激光伤害 | `LaserDamage` | 0 ~ 100，步长 1 | 1 | 激光每帧伤害；每秒耗能等于该值（上游滑块重置默认值写 2，实际字段默认 1，本版统一为 1） |
| 致命缩放 | `LethalResizing` | 开 / 关 | 开 | 开启后放大到致死尺寸会直接击杀/破坏目标 |
| 缩放致死尺寸 | `ScaleKillSize` | 10 ~ 100，步长 1 | 10 | 放大模式任意轴达到该 `localScale` 即触发致命效果 |
| 放大速度 | `ScaleUpspeed` | 0.01 ~ 0.3，步长 0.01 | 0.01 | 放大模式每帧每轴增加的缩放值 |
| 缩小速度 | `ScaleDownspeed` | 0.01 ~ 0.3，步长 0.01 | 0.01 | 缩小模式每帧每轴减少的缩放值 |

> 说明：`LaserDamage` 的实际激光伤害是按帧结算（每帧 `TakeDamage(LaserDamage)`），而耗能按秒结算（`LaserDamage × dt`），这是上游原有行为，本版未改。

## 修掉的 bug

### 1. 能量/作弊判定反转，生存模式可无限白嫖、创造模式反而被拦

上游 5 处电源判断都写成了 `GameModeUtils.IsCheatActive(GameModeOption.NoEnergy)`，但 `IsCheatActive` 只检查「作弊位」，与游戏模式自带的 `NoEnergy` 不同，且逻辑本身与注释相反：

```csharp
// 上游
private bool PowerCheck => energyMixin.charge > 0f || !GameModeUtils.IsCheatActive(GameModeOption.NoEnergy);
... ConsumeEnergy(cost) || !GameModeUtils.IsCheatActive(GameModeOption.NoEnergy)
... (!ConsumeEnergy(cost) && GameModeUtils.IsCheatActive(GameModeOption.NoEnergy))
... (Math.Round(Charge * 10f, 2) >= 20.0 && ConsumeEnergy(Charge * 10f)) || !GameModeUtils.IsCheatActive(GameModeOption.NoEnergy)
```

- 生存模式（未开作弊）下 `IsCheatActive(NoEnergy)` 为 `false`，`!false = true`：`PowerCheck` 恒为真；激光/缩放分支的 `|| true` 使电量耗尽后仍可激光伤害、免费缩放；炮弹的 `|| true` 直接绕过「至少 20 点充能」和耗能检查。
- 创造模式（游戏模式包含 `NoEnergy`，但 `IsCheatActive` 仍为 false；`EnergyMixin.ConsumeEnergy` 因 `RequiresPower()==false` 恒返回 false）下，本应免费使用的动作反而可能被 `!ConsumeEnergy` 拦住。

本版统一改为游戏标准判定 `GameModeUtils.RequiresPower()`（`!IsOptionActive(NoEnergy)`，会同时考虑游戏模式与作弊位）：

```csharp
private bool PowerCheck => energyMixin.charge > 0f || !GameModeUtils.RequiresPower();
// 消耗类：ConsumeEnergy(cost) || !RequiresPower()
// 激光：!ConsumeEnergy(cost) && RequiresPower() 时中止
// 炮弹：(Charge*10 >= 20 && ConsumeEnergy(Charge*10)) || !RequiresPower()
```

### 2. 滑块「激光伤害」重置默认值与实际默认值不一致

上游字段 `LaserDamage = 1f`（新存档首次写入 cfg 的实际值），但 `[Slider]` 特性写 `DefaultValue = 2f`，点击选项页重置会变成 2。本版把特性同步为 `DefaultValue = 1f`，保持运行时默认值不变。

### 3. 异步借用的音效/粒子尚未加载完就使用会 NRE

`Start()` 通过 Addressables 异步借用 RepulsionCannon / StasisRifle / PropulsionCannon / Welder 的音效。刚造出科技手枪立刻开火时，`laserShootSound.Play()`、`stasisRifleEvent.StartEvent()/Stop()` 可能命中 null。本版对这些字段以及 `LaserParticles` 下的粒子查找、碎片 prefab 的 `ChildObjectIdentifier` 加了判空。

### 4. 每帧 `transform.Find` 与重复写 TextMesh

- `CurrentMuzzlePosition` 每帧执行 `transform.Find("HandGun/GunMain/GunCylinder/Point")`；本版缓存枪口 `Transform`，只查找一次。
- 每帧给 `textMode` / `textName` / `textHealth` 赋值（含不变的「待机」「炮弹发射耗能」）会反复重建 TextMesh；本版加 `SetText` 仅在文本变化时赋值。
- `Reset()` 原来用 `SystemExtensions.ForEach` + 闭包，本版改成普通 `foreach` 并判空，少一次闭包分配。

### 5. 碎片 prefab 用零四元数实例化

上游 `PistolFragmentPrefab.GetGameObject()` 里 `EditorModifications.Instantiate(prefab, default(Vector3), default(Quaternion), false)` 传入的是 `(0,0,0,0)` 四元数（IL 为 `initobj Quaternion`），不是单位旋转；本版改为 `Quaternion.identity`。

### 6. 真实程序集访问级别适配（publicized 成员）

上游用 publicized 的 `Assembly-CSharp` 编译，直接访问了以下成员；本版按真实程序集改写：

| 上游写法 | 本版 |
|---|---|
| `BatteryCharger.compatibleTech` / `PowerCellCharger.compatibleTech`（private static） | `GameAccess` 用 `AccessTools.Field` 读取并缓存 |
| `uniqueIdentifier.classId = ...`（private 字段） | `uniqueIdentifier.ClassId = ...`（公开属性） |
| `resourceTracker.techType = ...`（private 字段） | 删除该赋值；`overrideTechType = TechType.Fragment` 已决定实际类型（`ResourceTracker.Start` 优先使用 `overrideTechType`） |
| `Targeting.GetTarget(..., ref ...)` / `Drillable.OnDrill(..., ref ...)` | 按当前签名改用 `out` |
| `PrefabDatabase.TryGetPrefabFilename(..., ref ...)` | 改用 `out` |
| `(TechGroup)2` / `(TechCategory)7` / `(TechType)xxx` 等数字 | 全部换回枚举名（`Personal`、`Tools`、`Battery` 等） |

### 7. 补丁加固与日志清理

- `Harmony.CreateAndPatchAll` 包进 `try/catch`，失败只记错误日志，原版逻辑继续。
- 4 个 `SubRoot` / `Vehicle` 缩放同步补丁加 `Player.main` / `Utils.GetEntityRoot` 判空。
- **上游没有版本检测与刷屏日志**（反编译只找到一行 `Logger.LogInfo("TechPistol loaded")`）；本版保留这一行简洁加载日志，仅在老存档补解锁时额外记一条 `LogInfo`，未新增调试日志。
- 移除了 3 个从未使用的 `Shader.PropertyToID` 死字段（`PistolPrefab` / `PistolFragmentPrefab`）以及 2 个未使用的 `*CompatibleTech` 属性实现（改为 `GameAccess`）。

## 与上游 2.0.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 基线 | 成品 DLL v2.0.0.1 | 同名程序集 `TechPistol.dll`、同 GUID `TechPistol`、同依赖 `com.snmodding.nautilus 1.0.0.47`；上游基线 `2.0.0.1`，本版 `2.0.0.2` |
| 解锁方式 | 仅扫描 3 个碎片解锁 | 保留碎片扫描解锁；新增解锁工作台（`TechType.Workbench`）时同时解锁 `TechPistol`；已解锁工作台的老存档读档时静默补解锁（`PDAScanner.Deserialize` 后缀） |
| 能源判定 | `!IsCheatActive(NoEnergy)` 反转，生存白嫖 / 创造拦截 | 5 处统一 `RequiresPower()`，正常消耗电量、创造模式免费 |
| 配置默认值 | `LaserDamage` 字段 1f、特性 DefaultValue 2f | 特性同步为 1f |
| 空引用 | 音效异步加载未完成即 `Play/StartEvent`；粒子/ChildObjectIdentifier 未判空 | 判空保护 |
| 性能 | 每帧 `transform.Find` 枪口；每帧重复写 TextMesh；Reset 闭包 | 缓存枪口；`SetText` 去重；`foreach` 无闭包 |
| 碎片旋转 | `default(Quaternion)` 零四元数 | `Quaternion.identity` |
| 补丁保护 | `CreateAndPatchAll` 裸调；补丁直接访问 `Player.main` | `try/catch`；`Player.main` / 实体根判空 |
| 访问级别 | publicized 程序集直访 private 字段 | `AccessTools` 反射 / 公开属性 / 删除冗余赋值 |
| 汉化 | 无语言文件，界面硬编码英文 | `language/Chinese (Simplified).json` + `English.json`（仅键表，不注册）；物品名/描述、Mods 标题、选项标签与 tooltip、枪身 HUD 文字、错误提示全走 `Localization`/`LanguageHandler` |
| 日志 | 1 行 `TechPistol loaded` | 1 行 `TechPistol loaded`（无版本检测/刷屏日志可删） |

**没动的**：物品 ID `TechPistol` / `TechPistolFragment`、配方（钛锭/润滑剂/高级接线套件/钢化玻璃 各 1）、制造机路径 `Personal/Tools`、5 秒制作时间、3 个碎片 / 5 秒扫描 / 11 个群系 0.05 生成概率、2×2 背包尺寸、PDA 分类 `Personal/Tools`、兼容电池列表、所有默认数值、激光每帧伤害与按秒耗能、炮弹 `Charge×10` 耗能与 `Damage/Size×Charge` 公式、爆炸 `OverlapSphere` 的 `UseGlobal` 触发模式、缩放最小 0.01、4 个缩放同步补丁的行为——均按上游保留。`Start()` 每次实例化异步加载 4 个音效的做法也保留（一次性开销，未改成静态缓存以降低风险）。

## 目录

- `src/TechPistol/`：源码、`TechPistol.csproj`、`language/`（`Chinese (Simplified).json`、`English.json`）
- `work/`：`package.py`；`original/` 为上游原包解压（DLL + 2 MB bundle，不入库）；`decompiled/` 为反编译产物（不入库）
- `release/科技手枪_Nautilus_v2.0.0.2.zip`：打包成品
