# Light Saber Mod（光剑）

> 1.1.1：新增「光剑音量」「光剑亮度」两个 Mods 滑块（默认分别 0.30 / 0.25，原版 0.75–0.8 与亮度 3.0 太亮太响已调低）。

在**工作台（Modification Station）**用一把热火刀加离子晶体等材料制作「离子光剑」（`Ionic Light Saber`，TechType / ClassID：`LightSaber`）。
光剑沿用热火刀的动作与近战判定，造成**灼热（Heat）**伤害：基础伤害 80 × 伤害倍率（默认 2 → 160），
基础攻击距离 5 米 × 距离倍率（默认 2 → 10 米），带持续嗡鸣、挥砍与命中音效。
作者 digaoness，硬依赖 **Nautilus**。

> 来源：反编译自 `LightSaberMod-2658-v1-1-0-1760055085.zip` 内的 `LightSaberMod/LightSaberModN.dll`（25.1 应用包版本 1.1.0；DLL 内 `BepInPlugin` 与 `PluginInfo` 写的是 1.0.0，本版统一为 1.1.0），
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass / Nautilus）重新编译并归一化；行为基线为原成品 DLL，`light saber` 资源包 `Assets/lightsaber` 与图标 `Assets/lightsabericon.png` 原样沿用。

## 安装

```
BepInEx/plugins/LightSaberMod/
├── LightSaberModN.dll
├── Assets/
│   ├── lightsaber            # 3.2 MB 原版 AssetBundle（模型 / 音效）
│   └── lightsabericon.png    # 物品图标
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json          # 仅作对照，不注册进 Nautilus
└── LICENSE.txt
```

前置：Nautilus（`com.snmodding.nautilus`，硬依赖）。插件 GUID `com.digaoness.lightsabermodn`，
显示名 `LightSaberModN`，版本 `1.1.0`。不生成 `Configurations/*.json`；配置在
`BepInEx/config/com.digaoness.lightsabermodn.cfg`。

## 使用方式

1. **解锁**：蓝图挂在离子晶体（`PrecursorIonCrystal`，TechType 66）的分析条目上
   （`SetUnlock(TechType.PrecursorIonCrystal, 1)` → `KnownTechHandler.SetAnalysisTechEntry(PrecursorIonCrystal, { LightSaber })`）。
   拾取 / 解析离子晶体触发 `KnownTech.Analyze(TechType.PrecursorIonCrystal)` 时解锁光剑蓝图，右上角提示
   默认的 `NotificationBlueprintUnlocked`。旧存档加载时 `KnownTech.Deserialize` 会对存档里已分析的
   TechType 重放 `Analyze`，已拾取过离子晶体（蓝图已解锁）的老存档也会自动解锁，无需重新扫描。
2. **制作**：**工作台（Modification Station / Workbench）** 根级配方（`CraftTree.Type.Workbench`，
   PDA 蓝图分组 `TechGroup.Workbench` / `TechCategory.Workbench`）。配方产出 1 把：

   | 材料 | 数量 |
   |---|---|
   | 热火刀（HeatBlade，801） | 1 |
   | 钛（Titanium，16） | 2 |
   | 高级接线盒（AdvancedWiringKit，34） | 1 |
   | 计算机芯片（ComputerChip，44） | 1 |
   | 离子晶体（PrecursorIonCrystal，66） | 2 |

3. **手持使用**：装备到手上（`EquipmentType.Hand`，占 1 个快捷栏位），左键挥砍；按住 / 收起时播放 / 暂停持续嗡鸣。

## 物品与参数

- **TechType / ClassID**：`LightSaber`（`PrefabIdentifier.ClassId` 同为 `LightSaber`）。
- **名称**：英文 `Ionic Light Saber`，中文「离子光剑」（`language/Chinese (Simplified).json` 的 `LightSaber`）。
- **描述**：英文 `A saber made of concentrated ionic energy, the high temperature and pressure of the blade make it able to slice through any solid matter.`
  中文「由浓缩离子能量构成的光剑，剑刃的高温与高压足以切开任何固体物质。」（`Tooltip_LightSaber`）。
- **图标**：`Assets/lightsabericon.png`，`ImageUtils.LoadSpriteFromFile(path, TextureFormat.RGBA32)`。
- **物品尺寸**：未调用 `WithSizeInInventory`（沿用 Nautilus 默认）。
- **`LightSaber`（继承 `Knife`）行为**：

  | 字段 / 行为 | 值 |
  |---|---|
  | `animToolName` | `TechTypeExtensions.AsString(TechType.HeatBlade, true)` = `"heatblade"`（沿用热火刀动作） |
  | `damageType` | `DamageType.Heat`（1，灼热伤害） |
  | `damage` | `80 × Saber Damage Multiplier`（默认 2 → **160**；范围 0.2–20 → 16–1600） |
  | `attackDist` | `5 × Saber Distance Multiplier`（默认 2 → **10 米**；范围 0.2–20 → 1–100 米） |
  | `GetUsesPerHit()` | 返回 1（与 `Knife` 一致；无耐久 / 耗电系统） |
  | 能量 / 电池 | 无 `EnergyMixin`，不耗电 |
  | 冷却 / 攻速 | 无独立冷却字段，节奏由原版 `PlayerTool` + `heatblade` 动画决定 |
  | 近战判定 | 沿用 `Knife.OnToolUseAnim`：`UWE.Utils.TraceFPSTargetPosition(attackDist)` → 未命中回退 `InteractionVolumeUser.GetMostRecent()`；`LiveMixin` 判定（可焊 / 不可切 / 逃生舱不受伤；无 `LiveMixin` 仍播声音）→ `TakeDamage(damage, position, damageType)` + 采集产物 / `Cut_Creepvine` 目标事件 |
  | 音效组件 | 没有 `AudioSource` 时自动添加并设 `spatialBlend = 1`、`volume = 0.8` |
  | 持续嗡鸣 | `lightsaberconstant`，`loop = true`、`volume = 0.75`；`OnDraw` 重新 `Play()`，`OnHolster` `Pause()` |
  | 挥砍音效 | `Random.Range(0, 3)` 取 `lightsaberslash1/2/3` 之一 `PlayOneShot` |
  | 命中音效 | 伤害结算后再次做 `TraceFPSTargetPosition`，命中有效 `LiveMixin` 时 `Random.Range(0, 3)` 取 `lightsaberimpact1/2/3` 之一 `PlayOneShot` |
  | 刚体 / 碰撞 | `Rigidbody.isKinematic = true`；`Collider.isTrigger = true`（`Awake` 中设置） |

- **预制体构建**：实例化资源包内 `LightSaber` 预制体 → `SetActive(false)` → `LightSaber` 组件 →
  `PrefabUtils.AddWorldForces(mass 0.2, underwaterGravity 1, underwaterDrag 0, isKinematic true)` →
  `Pickupable` → `PrefabUtils.AddBasicComponents("LightSaber", TechType, LargeWorldEntity.CellLevel.Medium)`
  （添加 `PrefabIdentifier`、`TechTag`、`LargeWorldEntity`、`SkyApplier`）。
- 没有 PDA 百科条目、没有碎片、没有 Mods 以外的新开关。

## 配置项与 Mods 选项

BepInEx `ConfigFile`：`BepInEx/config/com.digaoness.lightsabermodn.cfg`，段 `General`，键名沿用上游（含空格），
旧 cfg 数值直接生效。两项同时出现在游戏 **Options → Mods → Light Saber Mod Options（光剑模组选项）** 的滑块里
（步进 0.1，格式 `{0:F1}`，界面 label / tooltip 均带简体中文）：

| cfg 键 | 默认值 | 范围 | 说明 |
|---|---|---|---|
| `Saber Damage Multiplier` | `2` | 0.2 – 20 | 光剑基础伤害 80 的倍率；默认 2 → 160 点伤害（原版小刀 `Knife.damage` 为 25） |
| `Saber Distance Multiplier` | `2` | 0.2 – 20 | 光剑基础攻击距离 5 米的倍率；默认 2 → 10 米（原版小刀 `attackDist` 为 2 米） |

- 数值在 `LightSaber.Awake` 的 Harmony 后缀里读取（`damage = 80 × 倍率`、`attackDist = 5 × 倍率`）。
  在 Mods 页拖动滑块会立即写入 cfg，但对**已生成的**光剑实例要等下次实例化才生效（重新读档，或新造一把）。
- 上游 DLL 只有 cfg、没有 Mods 选项页；本版新增 `LightSaberOptions`（Nautilus `ModOptions`）与中文语言包。
- `English.json` 仅作翻译对照，**不注册**进 Nautilus 的 English 行（避免覆盖英文 TechType 名）。

## 本次修复 / 改动

| 类别 | 上游 v1.1.0 DLL | 本版 |
|---|---|---|
| 真实程序集编译 | 用 publicized 程序集编译：`Knife.IsValidTarget` 是 private、`GetUsesPerHit` 是 protected，反编译产物直接写成 `public override` / 直接调用 private 方法 | `GetUsesPerHit` 改回 `protected override`；`Knife.IsValidTarget` 用 `AccessTools.Method` 缓存 `MethodInfo` 后反射调用（每次命中一次，非每帧）；其余 `base.Awake()` / `base.OnToolUseAnim()` 等非虚调用归一化为 `base.…` |
| 空引用加固 | `OnToolUseAnim` 里 `if (slashes == null) Debug.LogWarning(...)` 后仍直接 `slashes.Length`；`impacts` 同理（判空后仍 `impacts.Length`）；未判 `saberAudio` / `Player.main` | 音效数组、单个 `AudioClip`、`saberAudio`、`Player.main`、`LiveMixin` 均判空后退化跳过，不再可能 NRE；音效行为不变 |
| 预制体构建 | 实例化后直接在激活状态调用 `PrefabUtils.AddBasicComponents`（Nautilus 会在 prefab 处于 active 时打警告，且要求模板在非激活状态装配以防组件重复初始化） | 实例化后先 `SetActive(false)` 再装配组件（与其它 Nautilus 模组一致） |
| 资源加载时机 | 资源包 / 图标 / 音频在 `Plugin` 静态字段初始化器里加载，缺文件会 `TypeInitializationException` 使整个插件类型永久不可用 | 移到 `Awake` 的 `LoadAssets()`，缺失时写一条错误日志并直接返回，不注册坏 prefab、不打 Harmony 补丁 |
| 刷屏日志 | `"Plugin com.digaoness.lightsabermodn is loaded!"`、`"Light saber prefab was succesfully initiated!"`、`"Successfully added audio to saber!"`、`"saberAudio was null now let's see..."`、`"Slashes array não inicializado!"`、`"impacts is null!"` 共 6 条每次启动 / 每个实例都打印 | 全部移除；只保留 1 条加载成功日志 `LightSaberModN 1.1.0 loaded.`、1 条语言包注册日志，以及真实错误日志（资源缺失、语言文件解析失败、Harmony 补丁失败）。上游没有版本检测逻辑（不检查游戏 / 模组版本），本版也没有 |
| 版本号 | 包名 / 发布版本 1.1.0，但 DLL 内 `BepInPlugin`、`PluginInfo` 仍是 `1.0.0` | 统一为 `1.1.0`（`BepInPlugin`、`PluginInfo`、csproj、package.py） |
| 依赖声明 | `[BepInDependency(/* blob */)]`，blob 解出为 `com.snmodding.nautilus` + `HardDependency`（1） | 源码补回 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` |
| 汉化 / 选项 | 仅英文硬编码文本，无语言文件，无 Mods 页 | 新增 `language/Chinese (Simplified).json` + `English.json`（不注册）；`LightSaberOptions` 把两个 cfg 项接进 Mods 页并翻译标题 / 标签 / tooltip |
| 枚举数值 | `(TechType)801/16/34/44/66`、`(TechGroup)5`、`(TechCategory)10`、`(CraftTree.Type)3`、`(EquipmentType)1`、`(DamageType)1`、`(CellLevel)1`、`(TextureFormat)25` | 按当前游戏枚举核对后改写为 `HeatBlade` / `Titanium` / `AdvancedWiringKit` / `ComputerChip` / `PrecursorIonCrystal`、`TechGroup.Workbench`、`TechCategory.Workbench`、`CraftTree.Type.Workbench`、`EquipmentType.Hand`、`DamageType.Heat`、`LargeWorldEntity.CellLevel.Medium`（原值 1，当前枚举 Medium = 1）、`TextureFormat.RGBA32`（25） |

**没动的**：基础伤害 80 与距离 5 的系数、cfg 段 / 键 / 默认值 2 / 范围 0.2–20、配方与数量、
解锁前置 `PrecursorIonCrystal`（1）、工作台制作位置与 PDA 分组、`EquipmentType.Hand`、
`animToolName = "heatblade"`、`DamageType.Heat`、`GetUsesPerHit() = 1`、无耗电 / 无耐久设计、
音效文件名与音量 / 循环参数、刚体 kinematic + Collider trigger、`Assets/lightsaber` 与 `lightsabericon.png` 原文件。
唯一保留的"重复工作"：伤害结算（`Knife.OnToolUseAnim`）之后再做一次 `TraceFPSTargetPosition` 仅用于命中音效——
与上游一致，只在挥砍瞬间发生两次射线，未改动。

## 目录

- `src/LightSaberModN/`：源码（`Plugin.cs`、`PluginInfo.cs`、`Localization.cs`、`LightSaberOptions.cs`、`Polyfills.cs`、
  `Items/Equipment/LightSaber.cs`、`Items/Equipment/LightSaberPrefab.cs`、`Patches/LightSaberPatch.cs`）、
  `assets/lightsabericon.png`、`language/`、`LightSaberModN.csproj`（AssemblyName `LightSaberModN`，Version 1.1.0）。
- `work/`：`package.py`（打包到 `release/光剑_Nautilus_v1.1.0.zip`；3.2 MB 的 `lightsaber` 资源包从
  `work/original/LightSaberMod/Assets/` 直接取，不进 `src/`）、`original/`（上游原始包解压，不入库）、
  `decompiled/`（反编译参考，不入库）、`t1.txt` / `t2.txt`（新旧 DLL 类型清单对比）。
