# Armor Suit（装甲服）

《深海迷航》模组：新增可制造的装备 **装甲服（Armor Suit）** 与 **装甲手套（Armor Gloves）**，以及中间材料 **离子纤维（Ion Fibers）**。装甲服会对当前选定的伤害类型提供高额减伤（单件 45%，两件合计 90%），可通过热键在 8 种防御类型之间切换，或自动适应当前受到的伤害类型；外观会随防御类型变色，并替换强化潜水服的贴图。

> 来源：反编译自 Nexus 成品 `ArmorSuit-1947-1-0-0-1733446572.zip` 内的 `ArmorSuit.dll`，按真实游戏程序集（`Assembly-CSharp`、`Assembly-CSharp-firstpass`、UnityEngine、BepInEx、Nautilus）重新编译。
> 作者：EldritchCarMaker；插件 GUID `EldritchCarMaker.ArmorSuit`；程序集 `ArmorSuit.dll`；版本 **1.0.0**（压缩包与 `AssemblyVersion` 均为 1.0.0；上游 DLL 的 `BepInPlugin` 字符串写的是 1.0.3，本版统一为 1.0.0）。
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。不再依赖 `SuitLib`（`Indigocoder.SuitLib`）或 `EquippableItemIcons`。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── ArmorSuit/
    ├── ArmorSuit.dll
    ├── Assets/
    │   ├── armorgloves.png
    │   ├── armorsuit.png
    │   ├── armorsuitIcon-gloveless.png
    │   ├── armorsuitIcon.png
    │   ├── ColoredSuitArms.png
    │   └── ColoredSuitBody.png
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json          # 仅作键表，不注册进 Nautilus
    └── LICENSE.txt
```

前置：**Nautilus**（以及 BepInEx）。插件目录内没有任何 `Configurations/*.json`；配置文件由 Nautilus `ConfigFile` 生成在 `BepInEx/config/ArmorSuit/config.json`。

## 玩法与参数

### 物品

| 项 | 值 |
|---|---|
| TechType / ClassID | `ArmorSuitItem` |
| 名称 | 装甲服（英文 `Armor Suit`） |
| 描述 | `A high tech adaptive suit which gives high damage reduction to a specific damage type`（高科技自适应装甲服，可对特定伤害类型提供高额减伤） |
| 克隆模板 | 原版强化潜水服 `TechType.ReinforcedDiveSuit`（522） |
| 物品栏尺寸 | 2×2 |
| 装备槽 | 身体（`EquipmentType.Body`） |

| 项 | 值 |
|---|---|
| TechType / ClassID | `ArmorGlovesItem` |
| 名称 | 装甲手套（英文 `Armor Gloves`） |
| 描述 | `A high tech adaptive pair of gloves which gives high damage reduction to a specific damage type`（高科技自适应装甲手套，可对特定伤害类型提供高额减伤） |
| 克隆模板 | 原版强化手套 `TechType.ReinforcedGloves`（529） |
| 物品栏尺寸 | 2×2 |
| 装备槽 | 手套（`EquipmentType.Gloves`） |
| 获取方式 | 无独立蓝图/配方；作为 `ArmorSuitItem` 配方的 `LinkedItems`，在制作装甲服时一并产出 1 个 |

| 项 | 值 |
|---|---|
| TechType / ClassID | `IonFiber` |
| 名称 | 离子纤维（英文 `Ion Fibers`） |
| 描述 | `Special fibers made using precursor energy sources which have a miraculous ability to adapt`（以先驱者能源制成的特殊纤维，具有不可思议的适应能力） |
| 克隆模板 | 原版芳纶纤维 `TechType.AramidFibers`（57） |
| 图标 | 原版芳纶纤维图标（`SpriteManager.Get(TechType.AramidFibers)`） |
| 物品栏尺寸 | 未显式设置（沿用克隆模板默认） |

### 解锁条件

- `IonFiber`：`SetUnlock(TechType.PrecursorIonCrystal, 1)`，挂在先驱者离子晶体（`PrecursorIonCrystal`，66）的分析条目上；**拾取先驱者离子晶体时解锁**。PDA 分类：`TechGroup.Resources` / `TechCategory.AdvancedMaterials`。
- `ArmorSuitItem`：`SetUnlock(TechType.ReinforcedDiveSuit, 1)`，挂在原版强化潜水服（`ReinforcedDiveSuit`，522）的分析条目上；**解锁原版强化潜水服蓝图（扫描 `ReinforcedDiveSuitFragment` 碎片）时解锁**。PDA 分类：`TechGroup.Personal` / `TechCategory.Equipment`。
- `ArmorGlovesItem`：没有解锁条件（随装甲服配方产出）。
- **老存档补解锁**：`PDAScanner.Deserialize` 后缀检查当前存档——已有 `KnownTech.Contains(TechType.PrecursorIonCrystal)` 时补发 `IonFiber` 蓝图；已有 `KnownTech.Contains(TechType.ReinforcedDiveSuit)`、`KnownTech.Contains(TechType.ReinforcedDiveSuitBlueprint)` 或 `PDAScanner.ContainsCompleteEntry(TechType.ReinforcedDiveSuitFragment)` 时补发 `ArmorSuitItem` 蓝图（静默 `KnownTech.Add(x, false)`，不弹通知）。

### 制作位置与配方

制作站均为 **制造器 / Fabricator**（`CraftTree.Type.Fabricator`），单次产出 1 个：

| 产物 | 标签页路径 | 配方 |
|---|---|---|
| `IonFiber` ×1 | `Resources / AdvancedMaterials` | 芳纶纤维 `AramidFibers`（57）×2 + 先驱者离子晶体 `PrecursorIonCrystal`（66）×1 |
| `ArmorSuitItem` ×1（并额外产出 `ArmorGlovesItem` ×1） | `Personal / Equipment` | 离子纤维 `IonFiber` ×2 + 强化手套 `ReinforcedGloves`（529）×1 + 强化潜水服 `ReinforcedDiveSuit`（522）×1 |

### 防御类型与减伤

- 每个 `DamageModifier`（挂在玩家身上的全部 `DamageType` 各一个）默认倍率 1。装备后，`ArmorSuitMono` 把「当前防御类型」覆盖的伤害类型倍率改为 `1 - 0.45 × 已装备件数`，其余伤害类型恢复 1：
  - 仅装甲服（或仅有装甲手套，已装备类型数 = 1）：受保护伤害 ×**0.55**（45% 减伤）。
  - 装甲服 + 装甲手套（已装备类型数 = 2）：受保护伤害 ×**0.10**（90% 减伤）。
  - 全部卸下：全部伤害 ×1。
- 8 种防御类型（`DefenseType` 枚举 / 配置列表顺序即热键循环顺序）：

| 顺序 | 防御类型（枚举名） | 中文 | 颜色（RGB 0–1 / 界面提示） | 覆盖的 `DamageType` |
|---|---|---|---|---|
| 1 | `Physical` | 物理 | `(0.6, 0.6, 0.6)` 灰 | `Normal`(0)、`Collide`(4)、`Puncture`(3)、`Drill`(9) |
| 2 | `Electrical` | 电击 | `(0, 0.235, 1)` 蓝 | `Electrical`(8) |
| 3 | `Thermal` | 热能 | `(1, 0.314, 0)` 橙 | `Heat`(1)、`Fire`(14) |
| 4 | `Acidic` | 酸蚀 | `(0, 0.75, 0)` 绿 | `Acid`(6) |
| 5 | `Poisonous` | 剧毒 | `(0, 1, 0)` 亮绿 | `Poison`(5) |
| 6 | `Cold` | 寒冷 | `(0, 0.725, 1)` 青 | `Cold`(10) |
| 7 | `Radioactive` | 辐射 | `(1, 1, 0)` 黄 | `Radiation`(12) |
| 8 | `Explosive` | 爆炸 | `(1, 0, 0)` 红 | `Explosive`(7) |

- 未列入任何防御类型的伤害：`Pressure`(2)、`Starve`(11)、`LaserCutter`(13)、`Undefined`(15)、`Smoke`(16) —— 不切换、不修改倍率。
- **自动适应（`Automatic = true`，默认）**：已装备任意一件时受到伤害，`OnTakeDamage` 查找覆盖该 `DamageType` 的防御类型并切换过去；关闭后只由热键手动切换。
- **热键切换**：已装备任意一件时，在玩家徒步状态（`Player.main != null && !isPiloting && GetMode() == Normal`、PDA 未打开、鼠标光标不可见）按下 `ArmorSuitKey`（默认 **X**，`KeyCode.X`），按上表顺序循环到下一种防御类型，并播放音效 `event:/sub/cyclops/install_mod`。
- 每次切换会显示 HUD 消息 `Defense type now <DefenseType>`（中文语言包下显示「当前防御类型：物理」等）。

### HUD 图标与外观

- 装备装甲服或装甲手套时，快捷栏右侧显示一个 HUD 图标（位置：快捷栏末槽位置 `+10`，高度 `50`，放大 1 倍，Y 轴翻转 180°）；仅当快捷栏目标是玩家 `QuickSlots` 或其子类时显示，进入载具等其它快捷栏时隐藏。
- 图标精灵：已装备类型数 >1（装甲服 + 装甲手套）时用 `armorsuitIcon.png`；否则（仅装甲服或仅装甲手套）用 `armorsuitIcon-gloveless.png`。图标颜色随当前防御类型变色，未装备时恢复白色。
- 装备装甲服时：
  - 隐藏原版潜水服身体模型 `diveSuit/diveSuit_body_geo`；
  - 激活强化潜水服身体模型 `reinforcedSuit/reinforced_suit_01_body_geo`；
  - 将其材质 0 的 `_MainTex` / `_SpecTex` 替换为 `ColoredSuitBody.png`，材质 1 的 `_MainTex` / `_SpecTex` 替换为 `ColoredSuitArms.png`。
- 装备装甲手套时：
  - 隐藏原版潜水服手套模型 `diveSuit/diveSuit_hands_geo`；
  - 激活强化手套模型 `reinforcedSuit/reinforced_suit_01_glove_geo`；
  - 将其材质 0 的 `_MainTex` / `_SpecTex` 替换为 `ColoredSuitArms.png`。
- 卸下时使用 `Player.Start` 时缓存的原始贴图恢复；同时 `SuitColors` 对 `reinforcedSuit` 下所有 `Renderer` 材质设置 `color` 与 `_SpecColor` 为当前防御类型颜色（未装备任何件时为白色）。
- 与上游 `tempValue = 0` 一致：装甲服/装甲手套不提供原版强化潜水服/强化手套的温度防护加成（`HasReinforcedSuit` / `HasReinforcedGloves` 只认原版 TechType）。

## 选项与配置（`BepInEx/config/ArmorSuit/config.json`）

配置由 Nautilus `ConfigFile` 自动生成/读写（JSON，字段名如下；新默认值不会覆盖已存在的旧 cfg）：

| JSON 键 | 默认值 | 类型 / 范围 | Mods 页 | 说明 |
|---|---|---|---|---|
| `ArmorSuitKey` | `"X"`（`KeyCode.X`，120） | KeyCode 字符串（如 `"X"`、`"F"`、`"MouseButtonRight"`） | **不显示**（见下） | 已装备时切换当前防御类型的热键 |
| `Automatic` | `true` | 开/关 | 显示为「自动适应」 | 开启后自动适应当前受到的伤害类型；关闭后保持手动指定的类型 |
| `DefenseInfos` | 见下方 8 条默认防御类型 | `DefenseInfo[]` | 不显示（仅 JSON 可编辑） | 每种防御类型的颜色 (`red`/`green`/`blue`)、`Type` 枚举名、`DamageTypes` 伤害类型枚举名数组 |

- **Mods 选项页**：Nautilus 1.0.0.56 的选项菜单标题为「装甲服」，只有一个开关「自动适应 / Automatic」，其 tooltip 为「开启后，装甲服会自动适应最近受到的伤害类型；关闭后则保持手动指定的类型」。
- **键位项说明**：当前 Nautilus（1.0.0.56）已移除 `ModKeybindOption`，`OptionsMenuBuilder` 对 `[Keybind]` 字段只会打一条 `Failed to add ModKeybindOption ...` 警告，不生成界面项（与 BuildingTweaks 相同）。因此 `ArmorSuitKey` 只能在 `BepInEx/config/ArmorSuit/config.json` 中手动修改（`"ArmorSuitKey": "X"`）。语言文件里 `Armor Suit Key` 的译文仍保留备用。
- `DefenseInfos` 默认值（JSON 序列化时枚举为字符串，`SuitColor` 属性带 `[JsonIgnore]` 不写入）：

```json
[
  { "red": 0.6, "green": 0.6, "blue": 0.6, "Type": "Physical", "DamageTypes": ["Normal", "Collide", "Puncture", "Drill"] },
  { "red": 0.0, "green": 0.235, "blue": 1.0, "Type": "Electrical", "DamageTypes": ["Electrical"] },
  { "red": 1.0, "green": 0.314, "blue": 0.0, "Type": "Thermal", "DamageTypes": ["Heat", "Fire"] },
  { "red": 0.0, "green": 0.75, "blue": 0.0, "Type": "Acidic", "DamageTypes": ["Acid"] },
  { "red": 0.0, "green": 1.0, "blue": 0.0, "Type": "Poisonous", "DamageTypes": ["Poison"] },
  { "red": 0.0, "green": 0.725, "blue": 1.0, "Type": "Cold", "DamageTypes": ["Cold"] },
  { "red": 1.0, "green": 1.0, "blue": 0.0, "Type": "Radioactive", "DamageTypes": ["Radiation"] },
  { "red": 1.0, "green": 0.0, "blue": 0.0, "Type": "Explosive", "DamageTypes": ["Explosive"] }
]
```

## 本次修复 / 清理

1. **移除外部依赖 SuitLib → 内置等效外观切换**
   - 上游 `BepInDependency("Indigocoder.SuitLib")` 且直接 `new ModdedSuit/ModdedGloves` 并 `ModdedSuitsManager.AddModdedSuit/AddModdedGloves`；SuitLib 未随包分发，缺它时插件 Awake 直接 `TypeLoadException`。
   - 本版 `ArmorSuitVisuals` 只实现本模组用到的 Reinforced 模型子集：`ColoredSuitBody.png` → 身体材质 0、`ColoredSuitArms.png` → 身体材质 1 与手套材质 0（均写 `_MainTex` / `_SpecTex`）；`Player.EquipmentChanged` 后缀隐藏/激活 dive/reinforced 模型；`Player.Start` 前缀缓存原版贴图，卸下时恢复。行为与 SuitLib 2.1.0 对该模组的处理一致（上游注册的 `tempValue = 0`、`modifications = None`，本模组原本也不会触发 SuitLib 的 `HasReinforcedSuit` / 温度替换分支）。
2. **移除外部依赖 EquippableItemIcons → 内置最小 HUD 图标**
   - 上游引用 `EquippableItemIcons.API.ActivatedEquippableItem` / `HudItemIcon` / `Registries`，但该 DLL 未在 `BepInDependency` 中声明，且环境不一定安装。
   - 本版 `ArmorHudIcon` 仅实现本模组用到的 OnceOff 激活图标：快捷栏右侧定位（读取私有 `uGUI._main` / `uGUI_QuickSlots.icons`、`target`、`GetPosition` 的反射访问器在 `GameAccess`）、`AutoIconFade = false`、`DetailedActivate` / `OnEquipChange` / `OnUnEquip` 回调、双精灵与染色、按键判定与 `event:/sub/cyclops/install_mod` 音效。不再读取 EquippableItemIcons 的 `iconSizeScale` / `SoundsActive` 配置（上游默认 1 / true，本版固定为 1 / 始终播放）。
3. **修复未覆盖伤害类型导致的 `NullReferenceException` / 错误回退**
   - 现象：开启 `Automatic` 且穿着装备时受到未列入任何防御类型的伤害（如 `Pressure`、`Starve`、`LaserCutter`、`Undefined`、`Smoke`），上游 `defenseInfos.FirstOrDefault(...)` 返回 `default(DefenseInfo)`（`DamageTypes == null`），`CurrentType` setter 在 `ArmorSuitDefense.EditDamageModifiers` 里调用 `defenseInfo.DamageTypes.Contains(...)` 抛 NRE，并先把 `_currentType` 写成黑色默认值。
   - 修复：`OnTakeDamage` 改为遍历匹配，找不到时不赋值（不切换、不报错、不弹提示）；`EditDamageModifiers` 对 `DamageTypes == null` 做兜底（视为无保护类型，倍率 1）。
4. **兼容真实（未 publicized）游戏程序集**：`Player.mode` 改用公开 `GetMode()`；`uGUI` / `uGUI_ItemIcon` / `uGUI_QuickSlots` 私有成员通过缓存反射访问；`CustomPrefab` / 配方 / 解锁改用当前 Nautilus 1.0.0.56 公开 API，`TechGroup` / `TechCategory` / `EquipmentType` 全部使用枚举名而非数字强转。
5. **老存档补解锁**：新增 `LegacyUnlockPatch`（`PDAScanner.Deserialize` 后缀），避免已解锁前置的旧存档永远看不到蓝图。
6. **贴图路径大小写修复**：上游代码写 `ArmorSuit.png` / `ArmorGloves.png` / `ArmorSuitIcon.png`，实际资源为小写 `armorsuit.png` / `armorgloves.png` / `armorsuitIcon.png`；本版代码改为与资源名完全一致（Windows 行为不变，大小写敏感环境不再失败）。
7. **补丁健壮性**：上游 `new Harmony(...).PatchAll(...)` 无 try/catch，一个补丁失败会中断整个 `Awake`（物品与贴图注册全不执行）；本版按补丁类逐个 `CreateClassProcessor(type).Patch()` 并 try/catch，物品/贴图注册也包 try/catch。
8. **日志清理与汉化**：
   - 移除启动时两条无意义刷屏 `LogInfo("Patching ...")` / `LogInfo("Patched successfully!")`，只保留一条 `ArmorSuit loaded.`；异常走 Error/Warning。
   - 新增 `language/Chinese (Simplified).json`（物品名/描述、Mods 选项标签与 tooltip、8 条防御类型切换提示全部汉化）；`English.json` 仅作键表不注册进 Nautilus；C# 源码 0 中文字符串。
9. **`DefenseInfo` 补齐 `GetHashCode`**：消除 `CS0659` / `CS0661` 警告（==/!= 仍按 `Type` 比较，与原版一致）。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 依赖 | Nautilus + `Indigocoder.SuitLib`（硬依赖）；运行时还要求 `EquippableItemIcons.dll` | 仅 Nautilus（+ BepInEx）；SuitLib / EquippableItemIcons 的用到的子集内置实现 |
| 版本号 | `BepInPlugin` 字符串 `1.0.3`，压缩包 / `AssemblyVersion` `1.0.0` | 三处统一 `1.0.0`（按任务要求保持上游版本号 1.0.0） |
| 套装贴图/模型切换 | SuitLib `ModdedSuit` / `ModdedGloves` / `ModdedSuitsManager` | `ArmorSuitVisuals`（Reinforced 模型专用等效逻辑；卸下时才恢复、未应用过不覆盖其它模组贴图） |
| HUD 图标 | EquippableItemIcons `ActivatedEquippableItem` + `Registries` 全局注册表 | `ArmorHudIcon` 内置（同样的快捷栏位置/精灵/颜色/按键/音效；固定图标倍率 1、始终播放音效） |
| 未覆盖伤害类型 | `FirstOrDefault` → `default(DefenseInfo)` → NRE 并回退 | 不切换、无异常、无多余提示 |
| 老存档蓝图 | 无补解锁 | `PDAScanner.Deserialize` 后缀按前置条件补发 `IonFiber` / `ArmorSuitItem` |
| 贴图文件名 | 大小写与实际资源不一致 | 代码改用实际文件名（`armorsuit.png`、`armorgloves.png`、`armorsuitIcon.png`） |
| 补丁注册 | `PatchAll` 无保护 | 逐类 try/catch |
| 日志 | 2 条启动 Info | 1 条启动 Info + 必要错误/警告 |
| 本地化 | 仅英文硬编码 | 中文语言包（物品/选项/提示）+ 保留英文回退 |
| Mods 键位项 | `[Keybind]`（在 Nautilus 1.0.0.56 同样不显示） | 保留 `[Keybind]`；说明只能改 `config.json` |

**没动的**：伤害减伤系数 `0.45` 与倍率公式、8 种防御类型的颜色/顺序/覆盖伤害列表、所有配方与解锁前置、物品尺寸（2×2）、装备槽、喷涂 `color`/`_SpecColor` 逻辑、`SuitColors` 类（其 `Update` 在原版与新版中同样因 `SetColor` 未被调用而空转，为保持类型对应原样保留）、HUD 图标位置公式与精灵切换条件、配置字段名与默认值、语言 key `"Defense type now ..."` 的英文原文。

## 资源清单（`Assets/`）

| 文件 | 大小 | 用途 |
|---|---|---|
| `armorsuit.png` | 13,551 B | 装甲服物品图标（`ArmorSuitItem.GetItemSprite`） |
| `armorgloves.png` | 17,406 B | 装甲手套物品图标（`ArmorGlovesItem.GetItemSprite`） |
| `armorsuitIcon.png` | 9,827 B | HUD 图标：装甲服 + 手套同时装备时 |
| `armorsuitIcon-gloveless.png` | 9,445 B | HUD 图标：仅单件装备时 |
| `ColoredSuitBody.png` | 172,969 B | 替换强化潜水服身体材质 0 的 `_MainTex` / `_SpecTex` |
| `ColoredSuitArms.png` | 112,023 B | 替换强化潜水服身体材质 1 与强化手套材质 0 的 `_MainTex` / `_SpecTex` |

以上 6 张 PNG 均小于 0.5 MB，直接随源码放在 `src/ArmorSuit/assets/` 并在构建时链接到输出 `Assets/`（保持上游文件名）。

## 目录

```
ArmorSuit/
├── README.md
├── src/ArmorSuit/              # 源码、csproj、assets/、language/、Properties/AssemblyInfo.cs
│   ├── QMod.cs                 # 插件入口 / Harmony 逐类打补丁 / 贴图注册
│   ├── Config.cs               # Nautilus ConfigFile 选项（含中文 LanguageId）
│   ├── ArmorSuitMono.cs        # 玩家组件：防御类型、减伤、配色、HUD 交互
│   ├── ArmorSuitVisuals.cs     # 内置 SuitLib 子集：贴图替换/恢复、模型显隐
│   ├── Hud/ArmorHudIcon.cs     # 内置 EquippableItemIcons 子集
│   ├── GameAccess.cs           # 真实程序集私有成员反射访问
│   ├── Items/IonFiber.cs       # 离子纤维物品/配方/解锁
│   ├── Mono/ArmorSuitDefense.cs
│   ├── Mono/SuitColors.cs
│   ├── Patches/PlayerPatch.cs  # Player Awake/Start/EquipmentChanged 补丁
│   ├── Patches/LegacyUnlockPatch.cs
│   ├── Patches/OptionsLocalization.cs
│   ├── Localization.cs
│   ├── PluginInfo.cs / Polyfills.cs
│   ├── assets/                 # 6 张 PNG
│   └── language/               # Chinese (Simplified).json / English.json
└── work/                       # package.py；original/、decompiled/ 等不入库
```
