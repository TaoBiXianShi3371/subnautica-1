# Drill Tool（钻头工具）

把《深海迷航》里的**手持钻头**加进游戏：不用海虾号也能直接钻大型矿藏，伤害/耗能/命中间隔可调，掉落物可自动吸进背包。作者 cammin，版本 1.2.4（基于上游 1.2.1，新增「随海蛾号一起解锁」，补全 Mods 选项页汉化）。

> 来源：反编译自上游 1.2.1 成品 DLL（Nautilus 版，`DrillTool.dll`），按真实游戏程序集重新编译。
> 依赖 **BepInEx 5.4.23** + **Nautilus**；可选软依赖 **Deathrun Remade**（`com.github.tinyhoot.DeathrunRemade`）。

## 使用方式

### 解锁

- **随海蛾号一起解锁**：解锁海蛾号蓝图（`TechType.Seamoth`）时一并解锁钻头蓝图（Nautilus `SetUnlock(TechType.Seamoth, 1)`，在 `KnownTech` 分析表中挂 `Seamoth → DrillTool`）。
- 扫描 **2 个钻头碎片**（`DrillToolFragment`，每个 4 秒）解锁蓝图（与海蛾号解锁路径并存，任一满足即可）。
- 老存档补解锁：`PDAScanner.Deserialize` 后缀（`LegacyUnlockPatch.cs`）在已解锁海蛾号（`KnownTech.Contains(TechType.Seamoth)`）且尚未解锁钻头蓝图时静默 `KnownTech.Add(DrillTool, false)`（不弹通知、幂等、异常吞掉不影响读档）。
- 碎片出现在残骸货箱（`DrillToolFragmentCrate`，外观是打开的星舰货箱）里，按 `CreateFragment` 的刷点表分布在 8 个技术点/残骸群系：

| 生物群系（BiomeType） | 生成概率 |
|---|---|
| KooshZone_TechSite | 0.17 |
| KooshZone_TechSite_Barrier | 0.30 |
| MushroomForest_TechSite | 0.20 |
| MushroomForest_TechSite_Barrier | 0.30 |
| SparseReef_Techsite | 0.17 |
| SparseReef_Techsite_Barrier | 0.30 |
| CrashZone_Sand | 0.08 |
| CrashZone_TrenchSand | 0.06 |

- 没有独立的 TechType 前置；开局未解锁，可通过解锁海蛾号或扫描 2 个碎片解锁。

### 制作

- 制造器（Fabricator）→「个人 → 工具」标签页，5 秒。
- 普通难度配方：**钻石 ×3、钛 ×2、接线盒 ×1、电池 ×1**。
- 物品 ID（TechType）：`DrillTool`（钻头）、`DrillToolFragment`（钻头碎片）、`DrillToolFragmentCrate`（残骸箱生成载体）。
- 背包占 2×2 格，装备到手持槽（`EquipmentType.Hand`），PDA 蓝图分组：Personal → Tools，百科条目在 `Tech/Equipment`。

### 使用

- 手持后**按住鼠标右键**（`GameInput.Button.RightHand`）启动钻头，持续 0.45 秒后开始按间隔命中。
- 目标搜索：2.5 米内视线目标（`UWE.Utils.TraceFPSTargetPosition`）；找不到时回退到准星附近的交互体（`InteractionVolumeUser.GetMostRecent`），目标丢失有 0.1 秒缓冲。
- 命中矿藏（`Drillable`）：每次间隔调用 `Drillable.OnDrill`（采矿逻辑与海虾钻臂一致）。
- 命中生物 / 植物 / 建筑（`LiveMixin`）：每次间隔造成 `CreatureDamage` 点 `DamageType.Drill` 伤害（默认 4）。
- 命中其他可交互物：发送 `BashHit` 消息。
- 每次命中都消耗电池电量 `EnergyCost`（默认 0.07；矿藏最多约 320 次命中采完）。
- 屏幕提示与音效：钻矿时准星显示原版 `DrillResource` 提示 + 钻头图标，播放第一人称钻头动画（替换地球化工具的动作）与钻臂音效/粒子。
- 控制台命令（F3 → 控制台）：`RestoreDrillable` 恢复 10 米内最近矿藏；`CrumbleDrillable` 打碎 10 米内最近矿藏。

### Mods 选项（选项 → Mods → 钻头工具）

配置文件：`BepInEx/config/DrillTool/config.json`（Nautilus `ConfigFile` 自动读写）。

| 项 | cfg 键（字段） | 范围 | 默认 | 步长 | 说明 |
|---|---|---|---|---|---|
| 钻头耗能 | `DrillToolEnergyCost` | 0 ~ 1 | 0.07 | 0.01 | 每次命中的电池耗电（采矿与打生物都算） |
| 命中间隔 | `DrillToolHitInterval` | 0 ~ 0.5 | 0.13 | 0.01 | 每次命中的间隔（秒），越小越快；0.13 对齐海虾钻臂采矿速度 |
| 生物伤害 | `DrillToolCreatureDamage` | 0 ~ 100 | 4 | 1 | 对生物、植物、栖息地的每次伤害 |
| 自动收集 | `DrillToolAutoCollect` | 开/关 | 开 | — | 开启后钻出的掉落物飞向玩家（距离 ≤2 米自动进背包，类似海虾钻臂）；背包满会提示 `ContainerCantFit` |

## 与上游 1.2.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **框架 / 依赖** | BepInEx + Nautilus（硬依赖）+ 可选 Deathrun Remade（软依赖） | 相同；保留 `[BepInDependency(DeathrunRemade, SoftDependency)]` 与 `IgnoresAccessChecksTo("DeathrunRemade")` |
| **解锁条件** | 仅扫描 2 个 `DrillToolFragment` 碎片（1.2.1） | 保留碎片扫描路径（2 个碎片不变）；新增 `SetUnlock(TechType.Seamoth, 1)`——解锁海蛾号蓝图时一并解锁钻头蓝图；新增 `PDAScanner.Deserialize` 后缀（`LegacyUnlockPatch.cs`），对已解锁海蛾号的老存档静默补解锁（`KnownTech.Add(DrillTool, false)`，幂等、异常不影响读档） |
| **publicized 访问** | 直接访问 `ArmsController.animator`、`Exosuit.GetArmPrefab`、`Drillable.drillingExo` / `lootPinataObjects` / `renderers` / `GetDominantResourceType` | 改用 `PrivateAccess.cs` 的 `AccessTools`（`FieldRefAccess` / 缓存的 `MethodInfo`），行为一致 |
| **缺失 Config 目录会崩** | `ConfigFileLoader.LoadConfigFolder` 在 `Config/` 不存在时直接 return，`RecipeJson` 保持 null → 随后 `NormalIngredients()` 抛 NRE | 缺失目录或文件时回退到内置默认表（内置默认值与上游随包 `Config/DeathRunRecipes.json` / `DeathRunScans.json` 逐项一致）；用户仍可自建 `plugins/DrillTool/Config/` 覆盖 |
| **随包 Config 文件** | zip 内含 `Config/DeathRunRecipes.json`、`Config/DeathRunScans.json` | 不再随包分发（插件目录只留 DLL + Assets + language + LICENSE）；默认配方/扫描数不变 |
| **语言目录** | `Localization/`（含 40 种语言，`RegisterLocalizationFolder("Localization")`） | 改为仓库约定的 `language/`，只保留 `Chinese (Simplified).json` + `English.json`（键表）；英文文案由 `Localization.cs` 用 `LanguageHandler.SetLanguageLine(..., "English")` 写入，`English.json` 不注册。1.2.4 补齐菜单标题键 `"Drill Tool": "钻头工具"`（共 17 键，中英键表一致）；新增 `OptionsLocalization.cs`：`AddHeading`（`Priority.High`，先于 Nautilus 折叠标题前缀）翻标题，`AddToggleOption` / `AddSliderOption`（11 参签名）前缀兜底翻译标签并为 Nautilus 未传递的 `tooltip` 补语言 key，`AssignTooltip` 后缀把 `MenuTooltip.key` 改为中文；所有补丁判空 + `try/catch`，异常回退英文 |
| **刷屏日志** | `ArmsControllerPatcher` 每次替换 7 条 `LogInfo`；`ConfigFileLoader` 每条配置一条 `LogInfo`；`DeathrunRecipeChanges` 打印 `DeathRun Compatibility: Enabled/Disabled`、`Inserted DrillTool recipes & scans into DeathRun`；私有 `DisplayDeathrunChanges` 整表 `LogInfo` 转储 | 全部移除（`DisplayDeathrunChanges` 为未调用的私有方法一并删除）；只在 Deathrun 兼容生效时保留 1 条 `LogInfo`，语言注册保留 1 条 `LogInfo` |
| **健壮性** | `ArmsControllerPatcher.Start` 无判空；模型/动画 bundle 缺失时直接 NRE | `Initialize` / `Start` 检查 bundle、animator、动画表；补丁统一包在 `Plugin.Awake` 的 `try/catch` 里，失败时记录错误并让原版逻辑继续 |
| **魔法数字** | `(TechType)514/504/1107/2116/36/16/33/54/34`、`(Button)5/44`、`(IconType)7`、`(DamageType)9`、`(TechGroup)2/(TechCategory)7` 等 | 全部换成枚举名（`TechType.Terraformer`、`GameInput.Button.RightHand`、`DamageType.Drill` 等），数值逐一核对一致 |
| **编译参考** | 上游直接引用 `DeathrunRemade.dll` | 本机无 DeathrunRemade，新增 `src/DeathrunRemadeStub/`（仅编译期壳，不打包），运行时若装了 Deathrun Remade 会绑定到真实程序集；未装则不执行兼容分支 |
| **死代码** | `LogDeathrunSets`（public，无调用方） | 按类型清单保留（未改动），仅在 README 说明 |
| **prefab 激活状态** | 1.2.1 的碎片货箱工厂新建根物体处于激活态即调用 `PrefabUtils.AddBasicComponents` 并交给 Nautilus 缓存 | 1.2.3：`FragmentCrateAuthoring.MakePrefab` 新建根物体后先 `root.SetActive(false)` 再装配并返回；`FragmentAuthoring` / `DrillToolAuthoring` 走 `CloneTemplate`（Nautilus 内部先 `SetActive(false)` 再回调），无需改动。消除 `Calling PrefabUtils.AddBasicComponents ... while it is active` 与 `Adding prefab 'DrillToolFragmentCrate' to cache while it is active` 两条警告，模型与刷点不变 |

**没动的**：

- 钻头本体逻辑（`DrillTool.cs`）、钻头碎片（`DrillToolFragment.cs`）、碎片扫描解锁路径（`FragmentAuthoring.cs` 的 `CreateFragment(DrillTool, 4f, NormalScans=2, ...)`）、三个 prefab 工厂的模型/特效/动画拼装步骤与原版数值（位置、缩放、颜色、耗能、间隔、伤害、2.5m 搜索距离、0.45s 启动延迟、0.1s 丢失缓冲、2m 吸附距离；1.2.3 仅在碎片货箱工厂开头增加 `root.SetActive(false)`）。
- 自动收集的 `invalidatedAutoCollect` 开关语义、粒子/表面特效管理、`BashHit` 回退。
- Mods 选项 4 项的默认值、范围、步长、格式。
- 汉化沿用上游 `Chinese (Simplified).json` 并补齐 Mods 选项标题键 `Drill Tool`（17 条，key 与英文键表一一对应）；选项标签/提示仍走 Nautilus 的 `LabelLanguageId` / `TooltipLanguageId`，菜单标题由 `OptionsLocalization.cs` 翻译。

## 说明

- 依赖 **Nautilus**（`com.snmodding.nautilus`）。Deathrun Remade 兼容为可选：检测到 `com.github.tinyhoot.DeathrunRemade` 时，向 Deathrun 的 `RemoveBatteries` / `ToolCosts.<难度>` 配方表与碎片扫描表追加钻头条目（`RemoveBatteries` 配方中去掉电池）。
- 若想自定义配方/扫描数，可在 `BepInEx/plugins/DrillTool/Config/` 放入 `DeathRunRecipes.json` / `DeathRunScans.json`（结构与上游相同：`Normal` / `Hard` / `Deathrun` / `Kharaa`）。
- 资源包 `Assets/ui`、`Assets/firstpersonanimations`、`Assets/drillarmanimations` 原样取自上游包，不做修改。

## 目录

- `src/DrillTool/`：源码、csproj、`language/`（键表与中文）
- `src/DeathrunRemadeStub/`：Deathrun Remade 的编译期引用壳（不打包）
- `work/`：`package.py`；`original/` 是上游原包（不入库）；`decompiled/` 是反编译产物（不入库）
- `release/钻头工具_Nautilus_v1.2.4.zip`：打包成品（`DrillTool.dll` + `Assets/` + `language/` + `LICENSE.txt`，旧版 1.2.3 zip 保留）
