# Ancient Sword（远古之剑）

在制造器里制作一把高伤害的近战古剑「远古之剑」：克隆先驱者监狱遗物 `Alien_relic_08` 的模型，
伤害 100（原版小刀 25）、攻击距离 6 米（原版小刀 2 米），动作、音效、采集判定沿用原版小刀。
作者 Senna，需要 **Nautilus**。

> 来源：反编译自 `Ancient Sword (BepInEx - Nautilus)-226-1-9` 的 `AncientSword.dll` v1.9，
> 按真实游戏程序集（Assembly-CSharp / Assembly-CSharp-firstpass / Nautilus）重新编译并归一化；
> 行为基线为原成品 DLL。本版 `v1.10` 在重构版基础上将伤害 50 → 100，并在物品描述中补充关键参数。

## 安装

```
BepInEx/plugins/AncientSword/
├── AncientSword.dll
├── Assets/AncientSword.png
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：Nautilus（`com.snmodding.nautilus`，硬依赖）。插件 GUID `com.senna.ancientsword`，
显示名 `AncientSword`，版本 `1.10`。不生成任何 `Configurations/*.json`，也没有 BepInEx `cfg` 配置项。

## 使用方式

1. 解锁：蓝图挂在小刀（`TechType.Knife`，505）的分析条目上 —— 获得 / 拾取小刀触发 `KnownTech.Analyze(Knife)`
   后解锁「远古之剑」蓝图，右上角提示 `Ancient Sword blueprint discovered!`（简体中文为「已发现远古之剑蓝图！」）。
2. 制作：**制造器** → **Personal（个人）→ Tools（工具）**。
3. 配方（`craftAmount = 1`）：

   | 材料 | 数量 |
   |---|---|
   | 钛（Titanium，16） | 3 |
   | 铜矿（Copper，7） | 2 |
   | 镍矿（Nickel，69） | 2 |
   | 钻石（Diamond，36） | 2 |

4. 制作后拿在手里，左键挥砍（`EquipmentType.Hand` / `QuickSlotType.Passive`，占 1×1 物品格）。

## 物品与参数

- 物品 ID / TechType 名：`AncientSword`（`PrefabIdentifier.ClassId` 同为 `AncientSword`）；
  英文名 `Ancient Sword`，中文名「远古之剑」。
- 物品描述（英文，`SwordPrefab` 基类构造第 3 参 / `English.json` 的 `Tooltip_AncientSword` 保持一致）：

  ```
  An ancient sword from Earth.
  Found in an ancient Precursor facility.
  Damage: 100
  Attack distance: 6 m
  No power consumption
  No durability
  ```

  中文（`language/Chinese (Simplified).json` 的 `Tooltip_AncientSword`）：

  ```
  来自地球的远古之剑。
  发现于一处远古先驱者设施。
  伤害：100
  攻击距离：6 米
  不耗电
  无耐久
  ```

  德 / 法 / 匈（`SwordPrefab.PrePatch()` 内 `RegisterLocalization`，同样补了参数行）：

  - German：
    ```
    Ein uraltes Schwert von der Erde.
    Gefunden in einer alten Precursor-Anlage.
    Schaden: 100
    Angriffsreichweite: 6 m
    Kein Stromverbrauch
    Keine Haltbarkeit
    ```
  - French：
    ```
    Une ancienne épée de la Terre.
    Trouvé dans une ancienne installation des Précurseurs.
    Dégâts : 100
    Portée d'attaque : 6 m
    Aucune consommation d'énergie
    Aucune durabilité
    ```
  - Hungarian：
    ```
    Egy ősi kard a Földről.
    Egy ősi idegen létesítményben találták.
    Sebzés: 100
    Támadási távolság: 6 m
    Nincs energiafogyasztás
    Nincs tartósság
    ```

- 图标：`Assets/AncientSword.png`（`ImageUtils.LoadSpriteFromFile(..., (TextureFormat)25)`）。
- `AncientSwordHandler`（继承 `PlayerTool`）：

  | 字段 / 行为 | 值 |
  |---|---|
  | `damage` | 100（v1.10 由 50 调整） |
  | `attackDist` | 6（米） |
  | `damageType` | 未显式赋值 = 0 = `DamageType.Normal` |
  | `vfxEventType` | `VFXEventTypes.knife`（3） |
  | `animToolName` | `"knife"`（沿用原版小刀动作） |
  | `GetUsesPerHit()` | 返回 1（与 `Knife` 一致；本模组没有耐久 / 耗电系统） |
  | 能耗 / 电池 | 无：未挂 `EnergyMixin`，不耗电 |
  | 冷却 / 攻速 | 无独立冷却字段，节奏由原版 `PlayerTool` + `knife` 动画决定 |
  | `vfxEventType` 播放 | `VFXSurfaceTypeManager.main.Play(...)` |
  | 音效 | 从 Knife 预制体克隆 `attackSound` / `underwaterMissSound` / `surfaceMissSound`，播放半径参数 20（原版 `PlayFMODAsset` 默认值） |

- 近战判定（照搬原版 `Knife` 逻辑）：
  - `UWE.Utils.TraceFPSTargetPosition(Player.main.gameObject, attackDist, ref closestObj, ref position, true)`；
    未命中时回退到 `InteractionVolumeUser.GetMostRecent()`。
  - `IsValidTarget(LiveMixin)`：无 `LiveMixin` 时返回 true（只播声音 / 特效、不造成伤害）；`weldable` 返回 false；
    `!knifeable` 返回 false；`EscapePod` 返回 false。
  - 命中 `LiveMixin` 时调用 `TakeDamage(damage, position, damageType, null)`；若目标可采集
    （`HarvestType.DamageAlive` 且命中前活着 / `HarvestType.DamageDead` 且已死亡）按原版小刀规则
    `TechData.GetHarvestOutput` + `GetHarvestFinalCutBonus` 进背包；命中 `TechType.Creepvine` 触发
    `GoalManager.main.OnCustomGoalEvent("Cut_Creepvine")`。
- 模型 / 碰撞（`SwordPrefab.ModifyGameObjectAsync`）：
  - 模板：`WorldEntities/Doodads/Precursor/Prison/Relics/Alien_relic_08.prefab`。
  - 把子节点 `alien_relic_08` 提为 `sword_model`：localPosition `(0.06, 0.27, 0.05)`、
    localRotation `(350, 265, 172)`、localScale `(0.63, 0.63, 0.63)`，并挂
    `VFXFabricating`（localMinY -0.4、localMaxY 0.2、posOffset `(-0.054, 0, -0.06)`、
    eulerOffset `(0, 0, 90)`、scaleFactor 1）。
  - 新建 `collider_container`：位置 `(0, 0.13, 0.02)`、旋转 `(7, 358, 355)`，`BoxCollider`
    size `(0.13, 0.83, 0.05)`、center `(0, 0.12, 0)`，作为 `PlayerTool.mainCollider`。
  - 移除 `Cube`、`alien_relic_08_world_rot`、`ImmuneToPropulsioncannon`、`CapsuleCollider`、`EntityTag`；
    添加 `PrefabIdentifier`、`TechTag`、`Pickupable`、`LargeWorldEntity`（`CellLevel.Near`）、`VFXSurface`、
    `EcoTarget`、`FMOD_CustomEmitter`、`StudioEventEmitter`、`SkyApplier`（`Skies.Auto`）、
    `Rigidbody`（`useGravity = false`）、`WorldForces`（`underwaterGravity = 1`、`handleGravity = true`、
    `aboveWaterDrag = 1`、`underwaterDrag = 1E-05`、`handleDrag = true`）、`AncientSwordHandler`
    （`socket = PlayerTool.Socket.RightHand`、`ikAimRightArm = true`）。
- 没有 Mods 选项、没有 cfg 键；物品蓝图位于 `TechGroup.Personal` / `TechCategory.Tools`，
  `EquipmentType.Hand`、`QuickSlotType.Passive`、`BackgroundType.Normal`、物品尺寸 1×1，无 PDA 百科条目、无碎片。

## 与上游的差异

| 类别 | 上游 v1.9 | 本版 |
|---|---|---|
| 依赖声明 | `[BepInDependency(/* blob */)]`（硬依赖 Nautilus） | 源码补回 `[BepInDependency("com.snmodding.nautilus")]`（BepInEx 默认硬依赖，与原 blob 的 `DependencyFlags = 1` 一致） |
| 编译基线 | 反编译 ILSpy 8.2 输出含 `((T)(ref x))`、`Object` 歧义、嵌套枚举丢失 | 用真实游戏程序集归一化重写：`CraftData.BackgroundType.Normal`、`CraftTree.Type.Fabricator`、`LargeWorldEntity.CellLevel.Near`、`Skies.Auto`、`PlayerTool.Socket.RightHand`、`UWE.Utils.TraceFPSTargetPosition`、`Utils.PlayFMODAsset` 等 |
| 死代码 | DLL 内打包了作者公共库 `Common.*`（IMGUI 窗口 7 类、配置解析 5 类、控制台命令框架 2 类、零引用 helper 10 余类） | 零引用且不影响行为，未进源码树；`NautilusExpander` 整套保留。类型对比仅少了这三十余个死类型及 `<PrivateImplementationDetails>` |
| 刷屏 / 启动日志 | `Awake` 里 `Logger.LogInfo("Awake")`；`NautilusExpander` 每次注册通过 `SNLogger.Log` → `Console.WriteLine` 打 `Async Patch completed.` / `Internal Patch completed.` | 删掉 `Awake` 日志与两条 patch 完成日志，只在加载成功时输出一行 `Ancient Sword loaded.`；保留真实错误日志。无版本检测逻辑（上游也没有） |
| 语言 / 汉化 | 仅代码内注册德语 / 法语 / 匈牙利语；中文玩家看到英文 | 新增 `language/Chinese (Simplified).json`（物品名、tooltip、蓝图解锁提示）+ `English.json`（仅作对照，不注册进 Nautilus English 行，避免覆盖英文 TechType 名）；`LanguageHandler.RegisterLocalization` 只注册非 English 语言；上游德 / 法 / 匈注册原样保留在 `PrePatch()` |
| 加固 | `transform.Find(...).gameObject`、`Knife` 预制体加载失败直接 `yield break`（`TaskResult<bool>` 默认为失败但没有显式置位） | 找不到遗物网格 / Knife 预制体 / `Knife` 组件时写错误日志、`success.Set(false)` 并结束，避免异常中断协程；`SkyApplier.renderers` 改用 `GetComponentsInChildren<MeshRenderer>(true)`（克隆体是未激活状态，默认不包含 inactive 会得到空渲染器列表，掉到世界里时天空光照 / 材质不更新） |
| 数值与描述（v1.10） | `damage = 50`；物品描述只有两句（英文 / 中文 / 德 / 法 / 匈），不含参数 | `damage = 100`；中 / 英 / 德 / 法 / 匈 `Tooltip_AncientSword` 及 `SwordPrefab` 英文描述统一追加 `Damage: 100`、`Attack distance: 6 m`、`No power consumption`、`No durability` 对应译文（德 / 法 / 匈按各自语言；中文为「伤害：100 / 攻击距离：6 米 / 不耗电 / 无耐久」） |
| 未改动 | 配方、解锁前置（分析 `Knife`）、模型变换 / BoxCollider 数值、距离 6、采集逻辑、音效来源、没有能耗 / 耐久 / 冷却、无配置项 | 同上，全部保持原样（伤害仅 50 → 100）。`AncientSwordHandler` 仅把 `((T)(ref x))` / `op_Implicit` 归一化为等价写法，行为不变 |

**没动的**：近战判定（`TraceFPSTargetPosition` + 交互回退 + `IsValidTarget` 四条规则）、攻击距离 6 米、
采集进背包与 `Cut_Creepvine` 目标事件、遗物模型与数值、配方与制作树路径、上游德 / 法 / 匈翻译措辞（仅追加参数行）。

## 已知说明

- 没有可调项：上游没有 cfg / JSON 配置，本版也不添加，因此不会在插件目录生成 `Configurations/*.json`。
- 解锁沿用上游的 `KnownTechHandler.SetAnalysisTechEntry(TechType.Knife, new[] { AncientSword }, "Ancient Sword blueprint discovered!")`。
  旧存档如果背包里已有小刀且未触发分析，重新制作或丢弃后拾取一把小刀即可。
- 蓝图解锁提示传入的是英文原文 `Ancient Sword blueprint discovered!`，游戏用 `Language.main.Get(...)` 翻译；
  简体中文语言包以同一英文串为 key 提供译文，英文环境查不到时直接回退原文。其他语言（德 / 法 / 匈）仍显示英文提示。
- 攻击节奏完全由原版 `knife` 动作驱动，没有独立冷却；目标判定不包含 `LiveMixin` 时仍会播放音效 / 特效（与原版小刀一致）。

## 目录

- `src/AncientSword/`：源码（`AncientSword.cs`、`SwordPrefab.cs`、`AncientSwordHandler.cs`、`Localization.cs`、
  `Main.cs`、`NautilusExpander/`、`Common/SNLogger.cs`）、`assets/AncientSword.png`、`language/`、csproj。
- `work/`：`package.py`（打包到 `release/远古之剑_Nautilus_v1.10.zip`）、`original/`（上游原始包解压，不入库）、
  `decompiled/`（反编译参考，不入库）、`t1.txt` / `t2.txt`（类型清单对比）。
