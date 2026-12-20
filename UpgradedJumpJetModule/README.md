# UpgradedJumpJetModule（强化喷气背包模块）

为海虾号新增一个强化版喷气背包升级模块，装备后可在空中 / 水面持续喷气并获得更高的推力、跳跃力与空中加速度，三项数值均可在 Mods 选项里调节；**效果按模块数量线性叠加（N 个模块 = N 倍配置值）**。
英文名 **Upgraded Jump Jet Module**，作者 **Indigocoder**，版本 **1.1.5**，插件 GUID `Indigocoder.UpgradedJumpJetModule`。

> 来源：反编译自 `Upgraded Jump Jet Module 1.1.4-1316-1-1-4-1755461046.zip` 内的
> `UpgradedJumpJetModule.dll`（BepInEx + Harmony + Nautilus 模组），按真实游戏程序集重新编译。
> 硬依赖 **Nautilus**（`com.snmodding.nautilus`），前置 BepInEx 5.4.23.x + Harmony（随 BepInEx 自带）。

## 安装

```
BepInEx/plugins/UpgradedJumpJetModule/
├── UpgradedJumpJetModule.dll
├── Assets/
│   └── upgradedJumpJets.png
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

把整个 `UpgradedJumpJetModule` 文件夹解压到 `BepInEx/plugins/`。无需配置文件预置，首次启动会自动生成
`BepInEx/config/Indigocoder.UpgradedJumpJetModule.cfg`。上游没有旧版包裹目录 / 旧配置文件需要清理。

## 使用方式与参数

- **物品**：新增 TechType `UpgradedJumpJetModule`（ClassID 同 TechType，显示名“Upgraded Prawn jump jet module” / 中文“强化海虾号喷气模块”，tooltip“With this upgrade module you can jump even more! Effects stack: N modules = N times the effect (1 module = normal, 2 = double, 3 = triple).” / “装备此升级模块后，你可以跳得更高更远！效果可叠加：装 N 个模块即获得 N 倍效果（1 个 = 当前数值，2 个 = 2 倍，3 个 = 3 倍）。”）。
- **装备类型**：`EquipmentType.ExosuitModule`（海虾号升级槽），`QuickSlotType.Passive`；预制体克隆自原版 `ExosuitJetUpgradeModule`（喷气背包升级模块），背景类型 `CraftData.BackgroundType.Normal`，图标 `Assets/upgradedJumpJets.png`。
- **效果**（按背包中本模块数量 `count = modules.GetCount(UpgradedJetsModule.techType)` 叠加：`生效值 = 配置值 × count`；`count == 1` 与旧版 1.1.4 完全一致；`count == 0` 时回退原版逻辑——有原版 `ExosuitJetUpgradeModule` 用原版升级值，否则用原版基础值；原版喷气模块与本模块同时存在时，本模块 `count > 0` 优先）：

| 项 | 本模块配置值（每个模块） | 默认 1 / 2 / 3 个模块 | 覆盖的原版数值（升级后 / 未升级） | 作用 |
|---|---|---|---|---|
| 喷气推力（`Jet force`） | **10** | 10 / 20 / 30 | 8.5 / 6.5 | 按住跳跃键时的持续上升加速度（`Exosuit.FixedUpdate`） |
| 海虾号空中加速度（`Prawn acceleration`） | **0.5** | 0.5 / 1.0 / 1.5 | 0.3 / 0.22 | 离地时水平推进加速度乘数（`Exosuit.OverrideAcceleration`） |
| 跳跃力（`Jump force`） | **10** | 10 / 20 / 30 | 7 / 5 | 起跳瞬间的垂直速度冲量（`Exosuit.ApplyJumpForce`） |

> 叠加公式：`生效值 = 配置值 × count`（float × int 后按 float 使用）。三项数值各自独立按同一规则叠加，
> 配置滑块仍只调“每个模块”的基准值，改变滑块后所有已装模块的生效值立即按 `× count` 重算。
> 例：`Jet force = 10` 时装 2 个 → 20，装 3 个 → 30；`Prawn acceleration = 0.5` 时装 2 个 → 1.0，装 3 个 → 1.5。
> 仅作用于实际持有本模块的海虾号。

- 装备后 `Exosuit.IsUnderwater()` 视为恒为 `true`，因此在水面以上 / 陆地上也能喷气；离开水体（超过水面 +2 米或 `precursorOutOfWater`）且喷气激活时耗能系数 `thrustConsumption` 为 **0.35**，在水中或其他情况为原版 **0.09**。
- **解锁条件**：前置 TechType 为 `TechType.Exosuit`（海虾号蓝图）。解锁海虾号蓝图时一并解锁本模块蓝图；老存档若已解锁海虾号，读档时自动补齐（见下）。
- **制作站**：高级工作台（`CraftTree.Type.Workbench`）根级列表（无标签页），制作时间 **5 秒**，产出 **1** 个。
- **PDA 蓝图分组**：`TechGroup.Workbench` / `TechCategory.Workbench`（从默认 `Resources/BasicMaterials` 移出后加入）。

### 配方

| 产物 | 材料 |
|---|---|
| 强化海虾号喷气模块（`UpgradedJumpJetModule`）×1 | 喷气背包升级模块（`ExosuitJetUpgradeModule`）×1、硫磺（`Sulphur`）×2、蓝晶石（`Kyanite`）×1、钛（`Titanium`）×2 |

## 选项

**选项 → Mods → 强化喷气背包模块选项**（英文界面 `Upgraded Jump Jet Mod Options`；cfg 段名 `Upgraded Jump Jet Module`）：

| cfg 键 / 中文标签 | 范围 | 默认（每个模块） | 步长 | 说明 |
|---|---|---|---|---|
| `Jet force` / 喷气推力 | 8 – 20 | 10 | 1 | 按住跳跃键时每个模块提供的推力；总效果 = 数值 × 模块数量 |
| `Prawn acceleration` / 海虾号空中加速度 | 0.3 – 2 | 0.5 | 0.1 | 在空中时每个模块提供的加速度；总效果 = 数值 × 模块数量 |
| `Jump force` / 跳跃力 | 5 – 20 | 10 | 1 | 从地面起跳时每个模块提供的推力；总效果 = 数值 × 模块数量 |

- 配置项描述（tooltip）同步注明叠加规则：`... (stacks: total = value x module count)` / 中文“···（可叠加：总效果 = 数值 × 模块数量）。”
- 配置在运行时每次读取 `ConfigEntry.Value`，拖动滑块后立即生效，无需重启；生效值再乘以当前模块数量 `count`。
- 中文标签 / 提示由 `language/Chinese (Simplified).json` + Harmony 本地化补丁提供；`English.json` 仅作键表，**不注册**进 Nautilus 的 English 行。

## 修掉的 bug / 清理

### 1. Mods 选项滑块互相串写（上游明显笔误）
- 现象：拖动“Jet force”或“Jump force”滑块时，“Prawn acceleration”的值也跟着被写成同一个数（例如把跳跃力 10 写进范围 0.3–2 的加速度，海虾号在空中乱飞）。
- 根因：`ToModSliderOption` 本身已经把滑块值写回对应的 `ConfigEntry`，上游又额外挂了三个回调，且接错：
  ```csharp
  val2.OnChanged += OnUpgradedJetForceChanged;   // 加速度滑块挂到 JetForce 回调
  val3.OnChanged += OnUpgradedJumpForceChanged; // JumpForce 回调却写 Accelerate
  // OnUpgradedJetForceChanged 里写的是 UpgradedJetAcceleration.Value = e.Value;
  // OnUpgradedJumpForceChanged 里写的也是 UpgradedJetAcceleration.Value = e.Value;
  ```
- 修法：删除三个多余回调及从未被使用的 `OnUpgradedJetAccelerationChanged`，只保留 Nautilus 自带的写回。每个滑块只修改自己的 cfg 键。

### 2. `jumpJetsUpgraded` 状态只置 true、不重算
- 现象：同时装备原版 `ExosuitJetUpgradeModule` 与本模块后卸下原版模块，原版分支把 `jumpJetsUpgraded` 置 false，但后置补丁只在 `techType == 本模块` 时才介入 → 转译后的方法走回原版硬编码数值（5 / 6.5 / 0.22），本模块 cfg 完全失效；反之卸下本模块后该字段又残留 true。
- 修法：`OnUpgradeModuleChange` 后缀每次模块变化都按当前槽位重算：
  `jumpJetsUpgraded = modules.GetCount(UpgradedJetsModule.techType) > 0 || modules.GetCount(TechType.ExosuitJetUpgradeModule) > 0`。

### 3. 卸下模块后 `thrustConsumption` 残留 0.35
- 现象：在空中喷气时卸下本模块，`Update` 前缀直接 `return`，`thrustConsumption` 停在 0.35（原版 0.09），此后无模块也按 4 倍速度耗能。
- 修法：模块数量为 0 时把 `thrustConsumption` 复位为原版 0.09。

### 4. 老存档看不到蓝图
- 现象：已解锁海虾号（`TechType.Exosuit`）的老存档装模组后，工作台没有本模块蓝图。
- 根因：蓝图通过 `SetUnlock(TechType.Exosuit, 1)` 挂在海虾号的 `AnalysisTech` 表上，游戏只在解锁 / 分析海虾号那一刻查表。
- 修法：新增 `PdaScannerDeserializePatch`（`PDAScanner.Deserialize` 后缀）：读档时若 `KnownTech.Contains(TechType.Exosuit)` 且本模块 TechType 未知，则静默 `KnownTech.Add(techType, false)`。

### 5. 真实程序集访问私有成员 / 魔法数字枚举
- 上游按 publicized `Assembly-CSharp` 编译，直接读写私有 `Exosuit.thrustConsumption`、`Exosuit.jumpJetsUpgraded`、`Exosuit.jetsActive`（`_jetsActive`）。
  本版用 `ExosuitAccess` + `AccessTools.FieldRefAccess` 绑定这三个字段（热路径无反射）。
- 反编译中的数字枚举改为当前游戏枚举名：`CraftTree.Type.Workbench`（原 `(Type)3`）、`EquipmentType.ExosuitModule`（14）、`TechGroup.Workbench` / `TechCategory.Workbench`、`CraftData.BackgroundType.Normal`、`TechType` 常量（`ExosuitJetUpgradeModule` / `Sulphur` / `Kyanite` / `Titanium` / `Exosuit`）。

### 6. 补丁与注册健壮性
- `harmony.PatchAll()` 包进 `try/catch`，单个补丁失败不会打断插件初始化；三个 Transpiler 用 `CodeMatcher.IsInvalid` 判空，找不到特征指令时原样返回 IL；各补丁回调对 `__instance` / `modules` / `worldForces` 判空。
- 给装备 Gadget 显式补 `.WithQuickSlotType(QuickSlotType.Passive)`（与原版升级模块一致，同时消除 Nautilus 的 `QuickSlotType.None` 警告）。
- 添加 `[BepInDependency("com.snmodding.nautilus")]` 与 `[BepInProcess("Subnautica.exe")]`（上游只有 `BepInPlugin`，加载顺序无保证）。

### 7. 日志与死代码清理
- 删除刷屏 / 调试日志：`OnUpgradeModuleChange` 每次模块变化都打的 `"Jump jets upgraded = ..."`、注册时的 `"Registering module"` 两条 `LogInfo` 全部移除；只保留一条启动日志 `"Upgraded Jump Jet Module 1.1.5 loaded."`，以及 Mods 选项文本首次加载时的一条 `Loaded Chinese (Simplified) options text (N entries)`。
- 上游没有版本检测 / 联网检查逻辑。
- 删除从未赋值的 `Main_Plugin.TabsNeeded` 及 `if (TabsNeeded)` 死分支（恒为 false；若为 true 会重复调用 `SetRecipe` 产生重复 Gadget）。

### 8. 简体中文本地化
- 新增 `language/English.json`（键表，不注册进 Nautilus English）与 `language/Chinese (Simplified).json`（物品名、tooltip、Mods 菜单标题、三个滑块标签与 tooltip）。C# 源码中无中文字符串。

### 9. 1.1.5：效果按模块数量叠加（用户需求）
- 旧版：`GetJumpForce` / `GetJetForce` / `GetAccelerationForce` 只判断 `GetCount(UpgradedJetsModule.techType) > 0`，装多个模块仍只返回一份配置值；tooltip 写着 `Effects do not stack` / “效果不叠加”。
- 新版：三项均改为 `int count = exosuit.modules.GetCount(UpgradedJetsModule.techType); return 配置值 * count;`（`count > 0` 分支内），即 `生效值 = 配置值 × count`；`count == 0` 时原版分支不变（有原版升级模块 = 升级值，否则基础值）。`count == 1` 时数值与 1.1.4 完全一致。
- 默认配置示例（`Jet force = 10`、`Prawn acceleration = 0.5`、`Jump force = 10`）：1 个模块 = 10 / 0.5 / 10；2 个 = 20 / 1.0 / 20；3 个 = 30 / 1.5 / 30。
- 同步更新物品 tooltip（中英）、三个配置项 Description 与中英语言文件、README 数值与说明。

## 与上游 1.1.4 的差异

| 类别 | 上游 1.1.4 成品 DLL | 本版 1.1.5 |
|---|---|---|
| 加载依赖声明 | 仅 `[BepInPlugin]`，未声明 Nautilus 依赖 | 增加 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInProcess("Subnautica.exe")]` |
| Mods 选项回调 | 三个额外 `OnChanged` 回调接错，滑块互相覆盖加速度 | 删除多余回调，由 `ToModSliderOption` 自带写回 |
| `jumpJetsUpgraded` | 仅添加本模块时置 true | 每次模块变化按本模块 / 原版模块数量重算 |
| `thrustConsumption` | 无模块时早退，残留 0.35 | 无模块时复位 0.09 |
| 老存档蓝图 | 仅在解锁海虾号时由 AnalysisTech 发放 | 增加 `PDAScanner.Deserialize` 后缀补发 |
| 私有成员访问 | publicized 程序集直接访问 | `AccessTools.FieldRefAccess`（`ExosuitAccess`） |
| 枚举 | 数字强转 | 全部改为当前游戏枚举名 |
| 装备 Gadget | `SetEquipment(ExosuitModule)` 无 QuickSlotType | 追加 `.WithQuickSlotType(QuickSlotType.Passive)` |
| 补丁保护 | `PatchAll` 无 try/catch，Transpiler 无失败保护 | 全部加固 |
| 日志 | `"Registering module"`、`"Jump jets upgraded = ..."`、`"Loaded."` | 删除刷屏日志，仅保留 1 条启动日志（+ 选项文本加载日志） |
| 死代码 | `TabsNeeded` 恒 false 分支 | 删除 |
| 本地化 | 无语言文件 | 新增 `English.json` + `Chinese (Simplified).json` 与选项本地化 Harmony 补丁 |
| 本地化选项 | — | 中文标签 / 提示，实时读取 cfg |
| 多模块叠加 | `count > 0` 即返回一份配置值，多装不叠加（tooltip 写 `Effects do not stack`） | `生效值 = 配置值 × count`，1/2/3 个模块 = 1/2/3 倍；tooltip 改述叠加规则 |
| 版本号 | 1.1.4 | 1.1.5 |

**没动的**：物品 ClassID / TechType `UpgradedJumpJetModule`、显示名、图标、克隆模板 `ExosuitJetUpgradeModule`、装备类型 `ExosuitModule`、配方材料与数量、制作站 `Workbench` 与 5 秒制作时间、解锁前置 `TechType.Exosuit`、PDA 分组、三项配置的 section / key / 默认值 / 范围 / 步长、`GetJetForce` / `GetJumpForce` / `GetAccelerationForce` 的优先级逻辑（本模块 `count > 0` 优先，否则原版升级值 / 基础值）、喷气消耗系数 0.35 / 0.09 与 `IsUnderwater` 行为（是否在水下只看模块数量是否 > 0，不随数量变化）。

## 目录

```
UpgradedJumpJetModule/
├── README.md
├── src/UpgradedJumpJetModule/     源码 + csproj + Assets/ + language/
└── work/
    ├── original/                  上游原包解压（不入库）
    ├── decompiled/                上游反编译（不入库）
    ├── package.py                 打包脚本
    └── out/                       打包中间产物（不入库）
```

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build UpgradedJumpJetModule/src/UpgradedJumpJetModule/UpgradedJumpJetModule.csproj -c Release
```

打包（输出到 `release/强化喷气背包模块_Nautilus_v1.1.5.zip`）：

```bash
python UpgradedJumpJetModule/work/package.py
```
