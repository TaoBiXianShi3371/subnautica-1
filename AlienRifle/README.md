# Alien Rifle（外星步枪）

把 Quarantine Enforcement Platform 玻璃柜里那把**外星遗物步枪**变成能用的武器：右键蓄力发射反射光束，
`F` 切换瞄准（持枪时准星旁会提示「按 F 瞄准」）。在 QEP 底层**扫描那把步枪**解锁蓝图，工作台制造。需要 **Nautilus**。

本版在上游 2.6.1 的基础上新增了 **MK2 / MK3** 两条升级线、全电池兼容，并修了日志里有证据的几处问题。

## 安装

```
BepInEx/plugins/AlienRifle/
├── AlienRifle.dll
├── alienrifle              # 资源包（模型、动画、材质）
├── Assets/                 # 三张图标
├── language/               # English.json（键表）、Chinese (Simplified).json
└── LICENSE.txt
```

装过旧版的**直接覆盖**即可。旧的 `config.json` 会在首次启动时自动导入到
`BepInEx/config/com.kaithebat.alienrifle.cfg` 然后删除；旧的 `Localization/` 文件夹可以删掉。

## 三种型号

| | 原版 | MK2 | MK3 |
|---|---|---|---|
| 配方 | 静态步枪 ×1、磁铁矿 ×3、塑钢锭 ×2、离子晶体 ×1 | **原版 ×1**、动力电池 ×2、反应堆控制棒 ×2、宝石盘碎片 ×2 | **MK2 ×1**、离子动力电池 ×2、反应堆控制棒 ×2、蓝晶石 ×2 |
| 蓄力时间 | 2.0 s | 1.4 s（−30%） | 0.8 s（−60%） |
| 每发耗能 | 40 | 28（−30%） | 16（−60%） |
| 伤害 | 250 | 325（+30%） | 400（+60%） |
| 配色 | 先驱者橙 | 离子青 | 蓝晶洋红 |

三把枪都在工作台的 **「枪械」标签页**里，点开直接就是三张蓝图；扫描同一个遗物解锁全部三张蓝图。
**装过上游版本的老存档**：只要遗物已扫描、或原版已解锁，下次读档会自动补解锁 MK2 / MK3（游戏只在扫描
那一刻查解锁表，不会为已经扫过的遗物解锁新蓝图；且这段要等存档里的科技与扫描数据都加载完才能判断）。

```
工作台
└── 枪械                 ← 标签页（图标：原版步枪）
    ├── 外星步枪         ← 蓝图
    ├── 外星步枪 MK2     ← 蓝图
    └── 外星步枪 MK3     ← 蓝图
```

**电池**：三种型号都接受电池、离子电池、动力电池、离子动力电池（默认值，可在 cfg 的 `AllowedBatteries` 里改）。
上游写死只收离子电池，而且电池模型表里的类型也是硬编码的，装上其他电池即使放进去也不显示。

### 配色说明

上游枪身用的是游戏里 `Alien_relic_07` 的材质，是**橙色**。MK2 / MK3 不改贴图，而是在运行时复制一份材质，
**保留原亮度、替换色相**（橙色乘任何颜色都变不成青色，所以不能用 tint），再把发光色设成同色：

- **MK2 离子青** `(0.15, 0.75, 1.00)`——和原版枪柄上那道青色指示灯同色系，"用离子科技重新校准"。
- **MK3 蓝晶洋红** `(1.00, 0.25, 0.85)`——蓝晶石的颜色，"蓝晶超载"。

橙、青、洋红在色相环上相距最远，一眼可辨。蓄力条发光也跟着变。颜色定义在
`src/AlienRifle/RifleVariant.cs` 的 `Mk2` / `Mk3` 里，改 RGB 即可。

图标由 `work/gen_icons.py` 从原图标生成（橙色像素替换为目标色 + 左下角 `MK2` / `MK3` 角标），
本机没有 PIL，脚本用 `zlib` 直接读写 PNG。

## 与上游 2.6.1 的差异

| # | 问题 | 证据 | 改了什么 |
|---|---|---|---|
| 1 | 工作台每次打开都报 `Prevented attempt to add node with duplicate id 'AlienRifleWeapon'` | 日志 4 条 | Nautilus 的 `CraftingGadget.Register()` 已经自动加节点，上游又手动 `AddCraftingNode` 了一次。删掉重复调用 |
| 2 | `Cannot instantiate objects with a parent which is persistent` | 日志 1 条，落在 prefab 注册阶段 | `Instantiate(heatPrefab, parent)` 的 parent 在 persistent 上下文里。改为无父级实例化再挂回去（原代码本来就有挂回去那一行） |
| 3 | 电池持久化有**两套机制并行**，且对象树那套**从来没工作过** | 存档里有枪没电池 | 见下节"电池丢失" |
| 4 | `storageRoot` 放在 `RifleMesh/Battery`，父物体无标识 | 代码 + 存档分析 | 见下节"电池丢失" |
| 4b | 老存档里原版已解锁，新蓝图 MK2 / MK3 **永远不会出现** | 日志 + `uGUI_CraftingMenu.UpdateTree` | 游戏只在扫描那一刻查 `AnalysisTech` 表；加 `KnownTech.Initialize` 后缀，原版已解锁时静默解锁 MK2 / MK3 |
| 5 | 只接受离子电池；`batteryModels.techType` 硬编码 | 用户需求 | 支持全部四种电池，模型表按实际电池类型生成 |
| 6 | `OnDestroy` / `OnDisable` 无条件写 `Player.main.armsController.animator` | 代码分析 | 退出游戏时 `Player.main == null` 会 NRE；枪从未拔出就被销毁时 `mainAnim == null` 会把手臂动画控制器清空。加判空 |
| 7 | `config.json`（JsonUtility） | 交付约定 | 改为 BepInEx cfg（`Settings.cs`），旧文件一次性导入数值后删除。电池列表**不导入**——上游默认就是"只收离子电池"，导入它等于让新功能失效 |
| 8 | `ModFolder` 用 `Assembly.Location` 减去硬编码的文件名长度 | 代码分析 | 改 `Path.GetDirectoryName` |
| 9 | 资源包为 null 时无判空 | 代码分析 | 加判空并记日志 |
| 10 | `ScannerPatch` 只给英文追加 PDA 提示，且每次 `Unlock` 都追加 | 代码分析 | 提示文本走语言文件（中英文各一条），追加前检查幂等 |
| 11 | 魔法数字 `(TechType)807` / `(CellLevel)0` / `(TechGroup)5` 等 | 代码 | 全部换成枚举名 |
| 12 | 上游 DLL 的 `[BepInDependency]` 反编译后丢参数 | 反编译 | 按 Nautilus 硬依赖写回 |
| 13 | 语言包在 `Localization/` | 日志 | 改到约定的 `language/`；CNR 的 `Missing language line: AlienRifle` 警告随之消失（它按程序集名到 sibling 的 `language/` 里找署名） |
| 14 | 背包里的枪每帧跑完整 `Update` | 性能扫描 | `heat` 冷却后，未持有且无蓄力时直接返回 |
| 15 | 上游没告诉玩家可以按 F 瞄准 | 用户需求 | 拔出后 2 秒内在准星旁显示「按 F 瞄准」/「Press F to aim」，再用 2 秒淡出（`HandReticle.TextType.Hand` + `compTextHand.alpha`，走语言文件） |

**没动的**：射击 / 反射算法、伤害与后坐力数值、动画覆盖、特效借用逻辑（海蛾号充能音、排斥炮射击音、热能刀热效应）、
bundle 与动画资源、`BulletLineFade`。

## 「重新加载存档后电池不见」的排查结论

上游在 2.5.1 的更新日志里写过 "No longer deletes battery on save reload"，实机也确实不丢——但读代码 + 翻存档
之后发现，**那是靠一个旁路文件硬撑着，对象树里的电池每次都在丢**。证据：当前存档的 `scene-objects.bin` 里有
1 个 `AlienRifleWeapon`、**0 个 `PrecursorIonBattery`**，而 `<存档>/AlienRifleData/rifle-<id>.dat` 里记着
`{"batteryType":4210,"charge":0.2}`。

游戏里所有电池工具持久化电池的方式都一样：电池物品挂在 `EnergyMixin.storageRoot`（一个 `ChildObjectIdentifier`）
下面，随对象树写进存档，加载时 `RestoreBattery()` 找回来。**上游把 `storageRoot` 放错了位置**：

1. `ProtobufSerializer.GetParentId()` 只往上看一层父物体，且要求父物体带 `UniqueIdentifier`。上游的 `storageRoot`
   是 `RifleMesh/Battery`，它的父物体 `RifleMesh` 没有任何标识 → 这个 `ChildObjectIdentifier` 序列化时 `Parent = null`。
2. 反序列化时 `ChildObjectIdentifier.ShouldMergeObject() = true` → `FindChildObject()` 拿 `null` 去找父 →
   找不到 → 建一个临时的 **"MISSING PARENT OBJECT"** 并把 `Id` 赋给它 → 电池被挂到这个临时物体上，**60 秒后一起销毁**。
3. 枪的 `storageRoot` 仍指向 prefab 里原来的空节点 → `Restore()` 什么都找不到。

原版工具（静态步枪、手电筒）的电池根节点都**直接挂在根物体下**，根物体有 `PrefabIdentifier`，链才完整。

本版的处理：

- 在根物体下新建 `battery_root` 作为 `storageRoot`；`RifleMesh/Battery` 只留作电池模型。
- **pin 住 `ChildObjectIdentifier.ClassId`**：它是 `[SerializeField]`、会随 `Instantiate` 复制，但首次访问才生成 GUID，
  不 pin 的话每次实例化都是新值，存档里的 `ClassId` 永远匹配不上新实例里的节点。
- **删掉文件存档**，只走原版机制。保留一个只读兜底：`OnProtoDeserialize` 记住旧 `.dat`，`Start()` 里等一帧后若对象树
  里**确实没有电池**才用它恢复一次。游戏加载存档是先把 slot 复制到 `TempSave/tmpXXXX` 再从那里读，所以路径都经
  `SaveLoadManager.GetTemporarySavePath()` 解析；清理 slot 里的正式文件要走游戏的 `.deleted` 标记机制，且标记必须在
  存档期间（`OnProtoSerialize`）写才会被采纳。
- prefab 工厂末尾显式调用完整的 `rifle.Awake()`（上游只调了基类版本），模板上的 `compatibleBatteries` /
  `batteryModels` 提前就绪。

## 汉化

- 三把枪的名字 / 提示、工作台「枪械」标签页、持枪时的「按 F 瞄准」提示、PDA 遗物词条的解锁提示、
  Mods 选项的标签与说明全部中文，见 `language/Chinese (Simplified).json`（16 条，key 与 `English.json` 一一对应）。
- `English.json` 只作为键表，**不**注册进 Nautilus（英文名由 `PrefabInfo.WithTechType` 直接写入）。
- 程序集名 `AlienRifle` 也在语言文件里，供 CyclopsNuclearReactor 的蓝图署名汉化使用。

## 配置（BepInEx cfg）

`BepInEx/config/com.kaithebat.alienrifle.cfg`，也可以在 选项 → Mods → Alien Rifle Mod 里改：

| 键 | 默认 | 说明 |
|---|---|---|
| `RifleDamage` | 250 | 每发伤害，三种型号共用 |
| `RifleEnergyCost` | 40 | 原版每发耗能；MK2 ×0.7，MK3 ×0.4 |
| `AllowedBatteries` | `Battery,PrecursorIonBattery,PowerCell,PrecursorIonPowerCell` | 可装载电池的 TechType 名，逗号分隔 |

## 已知限制（上游自带）

- 枪在**基地或潜艇内自动禁用**，这是上游有意为之。
- bundle 里没有 `AlienRifleEquip.anim` / `AlienRifleHolster.anim`，上游 `LoadAsset` 返回 null，
  拔出 / 收回用的是静态步枪自己的动画。本版行为一致。
- 瞄准镜（`F`）上游标注 "work in progress"，本版未动。
- Nexus 页面标注的 Cyclops 相关问题是指作者另一个模组。

## 目录

- `src/AlienRifle/`：源码、csproj、`assets/`（图标 + 资源包）、`language/`
  - `RifleVariant.cs` 三个型号的全部差异（ClassId、配方、倍率、配色、图标）
  - `RiflePrefab.cs` 注册与 prefab 工厂（三型号共用一个协程）
  - `RifleTool.cs` 武器逻辑
  - `Settings.cs` BepInEx cfg + 旧 `config.json` 导入
  - `ScannerPatch.cs` 扫描解锁、`Patches/OptionsLocalization.cs` 选项汉化
  - `GameAccess.cs` 对游戏私有成员的反射访问
- `work/`：`package.py`、`gen_icons.py`；`original/` 是上游原包与备份（不入库）
