# UpgradedJumpJetModule（强化喷气背包模块）

为海虾号新增一个强化版喷气背包升级模块，装备后可在空中 / 水面持续喷气并获得更高的推力、跳跃力与空中加速度，同时**扩大海虾号喷气能量槽的容量**；四项数值均可在 Mods 选项里调节，**效果按模块数量叠加：1 个 = 配置值，每多装 1 个 +20%，6 个 = 2 倍配置值**。
英文名 **Upgraded Jump Jet Module**，作者 **Indigocoder**，版本 **1.1.7**，插件 GUID `Indigocoder.UpgradedJumpJetModule`。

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
从 1.1.5 升级时，旧 cfg 里已有的三项配置保持不变；新增的 `Jet capacity` 键会按默认值 `2` 自动写入。

## 使用方式与参数

- **物品**：新增 TechType `UpgradedJumpJetModule`（ClassID 同 TechType，显示名“Upgraded Prawn jump jet module” / 中文“强化海虾号喷气模块”，tooltip“With this upgrade module you can jump even more and your jet tank holds more energy! Effects stack: 1 module = the configured value, each extra module adds +20%, 6 modules = 2x the configured value (multiplier = 1 + 0.2 x (module count - 1)).” / “装备此升级模块后，你可以跳得更高更远，喷气能量槽容量也更大！效果可叠加：1 个 = 配置数值，每多装 1 个 +20%，6 个 = 2 倍配置数值（倍率 = 1 + 0.2 × (模块数 − 1)）。”）。
- **装备类型**：`EquipmentType.ExosuitModule`（海虾号升级槽），`QuickSlotType.Passive`；预制体克隆自原版 `ExosuitJetUpgradeModule`（喷气背包升级模块），背景类型 `CraftData.BackgroundType.Normal`，图标 `Assets/upgradedJumpJets.png`。
- **效果**（按背包中本模块数量 `count = modules.GetCount(UpgradedJetsModule.techType)` 叠加：`生效值 = 配置值 × 倍率`，`倍率 = 1 + 0.2 × (count − 1)`（`count ≥ 1`，等价 `0.8 + 0.2 × count`；1→1.0×，2→1.2×，3→1.4×，4→1.6×，5→1.8×，6→2.0×）；`count == 0` 时回退原版逻辑——有原版 `ExosuitJetUpgradeModule` 用原版升级值，否则用原版基础值；原版喷气模块与本模块同时存在时，本模块 `count > 0` 优先）：

| 项 | 本模块配置值（每个模块） | 默认 1 / 2 / 3 / 4 / 5 / 6 个模块 | 原版数值（升级后 / 未升级） | 作用 |
|---|---|---|---|---|
| 喷气推力（`Jet force`） | **10** | 10 / 12 / 14 / 16 / 18 / 20 | 8.5 / 6.5 | 按住跳跃键时的持续上升加速度（`Exosuit.FixedUpdate`） |
| 海虾号空中加速度（`Prawn acceleration`） | **0.5** | 0.5 / 0.6 / 0.7 / 0.8 / 0.9 / 1.0 | 0.3 / 0.22 | 离地时水平推进加速度乘数（`Exosuit.OverrideAcceleration`） |
| 跳跃力（`Jump force`） | **10** | 10 / 12 / 14 / 16 / 18 / 20 | 7 / 5 | 起跳瞬间的垂直速度冲量（`Exosuit.ApplyJumpForce`） |
| 喷气能量槽容量（`Jet capacity`） | **2.0** | 2.0× / 2.4× / 2.8× / 3.2× / 3.6× / 4.0× | 1× / 1×（原版无容量升级） | 喷气能量槽总容量倍率（`Exosuit.Update` 的 `thrustPower` 消耗 / 回充 + HUD 比例） |

> 叠加公式：`生效值 = 配置值 × (1 + 0.2 × (count − 1))`（float × int 后按 float 使用）。四项数值各自独立按同一规则叠加，
> 配置滑块仍只调“每个模块”的基准值（即 1 个模块时的数值），改变滑块后所有已装模块的生效值立即按当前倍率重算。
> 例（默认配置）：1 个模块 = Jet force 10 / Prawn acceleration 0.5 / Jump force 10 / Jet capacity 2.0×；
> 2 个 = 12 / 0.6 / 12 / 2.4×；3 个 = 14 / 0.7 / 14 / 2.8×；4 个 = 16 / 0.8 / 16 / 3.2×；
> 5 个 = 18 / 0.9 / 18 / 3.6×；6 个 = 20 / 1.0 / 20 / 4.0×。仅作用于实际持有本模块的海虾号。

- 装备后 `Exosuit.IsUnderwater()` 视为恒为 `true`，因此在水面以上 / 陆地上也能喷气；离开水体（超过水面 +2 米或 `precursorOutOfWater`）且喷气激活时基础耗能系数 `thrustConsumption` 为 **0.35**，在水中或其他情况为原版 **0.09**；实际写入的系数再除以容量倍率（见下）。
- **解锁条件**：前置 TechType 为 `TechType.Exosuit`（海虾号蓝图）。解锁海虾号蓝图时一并解锁本模块蓝图；老存档若已解锁海虾号，读档时自动补齐（见下）。
- **制作站**：高级工作台（`CraftTree.Type.Workbench`）根级列表（无标签页），制作时间 **5 秒**，产出 **1** 个。
- **PDA 蓝图分组**：`TechGroup.Workbench` / `TechCategory.Workbench`（从默认 `Resources/BasicMaterials` 移出后加入）。

### 配方

| 产物 | 材料 |
|---|---|
| 强化海虾号喷气模块（`UpgradedJumpJetModule`）×1 | 喷气背包升级模块（`ExosuitJetUpgradeModule`）×1、硫磺（`Sulphur`）×2、蓝晶石（`Kyanite`）×1、钛（`Titanium`）×2 |

## 原理与叠加说明

### 三项数值在原版 `Exosuit` 里各自是什么

原版三个方法都写成三元表达式 `jumpJetsUpgraded ? 升级值 : 基础值`，IL 是 `ldfld jumpJetsUpgraded; brtrue.s 目标; ldc.r4 基础值; br.s 合并; 目标: ldc.r4 升级值; 合并: ...`：

| 方法 | 原版代码（关键行） | 生效位置 / 体感 |
|---|---|---|
| `Exosuit.ApplyJumpForce` | `AddForce(Vector3.up * (jumpJetsUpgraded ? 7f : 5f), ForceMode.VelocityChange)` | 起跳瞬间直接给垂直速度加 `JumpForce`（每 1 秒冷却、`onGround` 或落地 1 秒内按跳跃键触发）。`ForceMode.VelocityChange` 是**速度冲量**：忽略质量直接改变竖直速度 `v`，在重力场中上升高度约为 `v² / (2g)`，所以力度翻倍对应的高度增益远大于 2 倍（理想无阻力可到 4 倍），但会被持续喷气、阻力、落地判定等叠加影响。 |
| `Exosuit.FixedUpdate` | `useRigidbody.AddForce(Vector3.up * (jumpJetsUpgraded ? 8.5f : 6.5f) * num * num2, ForceMode.Acceleration)`，其中 `num = 0.8f + thrustPower * 0.2f`（0.8–1.0），`num2 = 1f + Clamp01(max(0, -velocity.y) / 6f)`（下落时 1–3） | 按住跳跃键且 `jetsActive && IsUnderwater() && thrustPower > 0` 时每物理帧施加的**持续上升加速度**（`ForceMode.Acceleration` 与质量无关）。它和重力、水的阻力 / 速度阻尼、以及 `num2` 的下落助推一起决定最终上升速度：数值翻倍只是净加速度变大，最终速度会趋近于阻力 / 重力平衡点，不会简单翻倍。 |
| `Exosuit.OverrideAcceleration` | 离地时 `float num = (jumpJetsUpgraded ? 0.3f : 0.22f); acceleration.x *= num; acceleration.z *= num;` | 空中水平推进输入的加速度乘数。乘以 0.3/0.22 后再受载具水平运动 / 阻力限制，体感是“空中横移响应更快”，不是线性速度翻倍。 |

### 为什么 1.1.5 “叠加后没翻倍”

1.1.5 在 `Main_Plugin.Awake()` 里用 `harmony.PatchAll()` 且三个 Transpiler 用
`matcher.SetInstructionAndAdvance(new CodeInstruction(OpCodes.Ldarg_0))` 替换了 `ldc.r4` 常量。
当前 BepInEx 自带 Harmony 的 `CodeMatcher.SetInstruction` 直接 `codes[Pos] = instruction`，**不会复制原指令上的 `labels` / `blocks`**；而这三个 `ldc.r4` 恰好是 `brtrue.s` 的三元分支跳转目标（真实 IL：`ApplyJumpForce` 的 `ldc.r4 7` 在 IL_0063、`FixedUpdate` 的 `ldc.r4 8.5` 在 IL_009e、`OverrideAcceleration` 的 `ldc.r4 0.3` 在 IL_0017，均被 `brtrue.s` 直接指向）。label 丢失后 Mono 生成动态方法时 `brtrue` 跳向一个从未 `MarkLabel` 的标签，抛出 `Label #N is not marked` → `IL Compile Error` → `PatchAll()` 中断，**所有补丁（三个 Transpiler、`IsUnderwater`、`Update`、`OnUpgradeModuleChange`、本地化、蓝图补发）全部没有打上**。所以 1.1.5 不是“叠加不生效”，而是“模组功能完全没生效”，物品注册 / 配方 / 选项页仍会显示。

1.1.6 修复：替换时用 `new CodeInstruction(matcher.Instruction) { opcode = OpCodes.Ldarg_0, operand = null }` 保留原指令的 `labels` / `blocks`（并把遗留的 float operand 清空）；同时 `Awake` 改为**按类型逐个** `CreateClassProcessor(type).Patch()` + 各自 `try/catch`，单个补丁失败不再拖垮其它补丁，并在日志汇总 `Harmony patches applied: N/N.`。

### 修复后的数值对照（默认配置，按 1.1.7 叠加曲线）

| 状态 | Jump force（起跳速度冲量） | Jet force（持续推力） | Prawn acceleration（空中乘数） | Jet capacity（喷气槽容量） |
|---|---|---|---|---|
| 无模块、无原版升级 | 5 | 6.5 | 0.22 | 1× |
| 仅原版 `ExosuitJetUpgradeModule` | 7 | 8.5 | 0.3 | 1× |
| 本模块 ×1 | 10 | 10 | 0.5 | 2.0× |
| 本模块 ×2 | 12 | 12 | 0.6 | 2.4× |
| 本模块 ×3 | 14 | 14 | 0.7 | 2.8× |
| 本模块 ×4 | 16 | 16 | 0.8 | 3.2× |
| 本模块 ×5 | 18 | 18 | 0.9 | 3.6× |
| 本模块 ×6 | 20 | 20 | 1.0 | 4.0× |

与原版升级模块相比：默认 1 个本模块的 Jump force 是 7→10（约 1.43 倍）、Jet force 是 8.5→10（约 1.18 倍）、Prawn acceleration 是 0.3→0.5（约 1.67 倍）、容量是 1×→2×；之后每多装 1 个 +20%（6 个 = 2 倍）。默认配置下 1 个模块的数值就是每模块配置值（对原版基础值 / 升级值均有提升，不是“等于原版”）。

## 喷气能量槽容量（1.1.6 新增）

- **上游 / 1.1.5 情况**：1.1.4 原包（`work/original/UpgradedJumpJetModule/UpgradedJumpJetModule.dll`）与 1.1.5 重建版都**没有**任何容量相关逻辑；`Exosuit` 的 `thrustPower` 是原版 `0..1` 的归一化喷气量，`Update` 里 `thrustConsumption` 只改 0.09 / 0.35，没有容量上限字段。因此按用户预期在 1.1.6 新增此能力。
- **设计**：`thrustPower` 继续表示“喷气槽剩余比例 0..1”（HUD 的 `uGUI_ExosuitHUD` 直接把 `GetHUDValues` 的 `thrust = thrustPower` 写入 `_Amount`，必须是 0..1）。容量倍率 `capacity = UpgradedJetCapacity.Value × (1 + 0.2 × (count − 1))`（`count > 0`；无本模块时 = 1，完全走原版 0.09 / 0.35 消耗）。把 `Exosuit.Update` 使用的 `thrustConsumption` 除以 `capacity`：
  - 消耗：`thrustPower -= dt * (基础消耗 / capacity)` → 满槽可喷时间 = `capacity / 基础消耗`（线性 × capacity）；
  - 回充：`num = dt * (基础消耗 / capacity) * (0.7 水下 / 4 着地)` → 单位能量的回充速率不变，空槽回满时间 = `capacity × 原版`；
  - `FixedUpdate` 的 `0.8f + thrustPower * 0.2f`、`thrustPower > 0`、HUD 比例全部天然保持 0..1 原版语义，无需新 Transpiler / 不改 HUD 显示范围。
- **默认数值**（`Jet capacity = 2.0` 每模块，按 `1 + 0.2 × (count − 1)` 叠加）：

| 模块数 | capacity | 水中实际消耗系数 | 空中实际消耗系数 | 水中满槽喷射 | 空中满槽喷射 | 水中空槽回满 | 着地空槽回满 |
|---|---|---|---|---|---|---|---|
| 0（或仅原版升级） | 1× | 0.09 | 0.35 | 11.1 s | 2.86 s | 15.9 s | 2.78 s |
| 1 | 2.0× | 0.045 | 0.175 | 22.2 s | 5.71 s | 31.7 s | 5.56 s |
| 2 | 2.4× | 0.0375 | 0.146 | 26.7 s | 6.86 s | 38.1 s | 6.67 s |
| 3 | 2.8× | 0.0321 | 0.125 | 31.1 s | 8.00 s | 44.4 s | 7.78 s |
| 4 | 3.2× | 0.0281 | 0.109 | 35.6 s | 9.14 s | 50.8 s | 8.89 s |
| 5 | 3.6× | 0.025 | 0.0972 | 40.0 s | 10.3 s | 57.1 s | 10.0 s |
| 6 | 4.0× | 0.0225 | 0.0875 | 44.4 s | 11.4 s | 63.5 s | 11.1 s |

  （`thrustConsumption` 的 0.35 仅在离开水体且喷气激活时使用；容量与 `thrustConsumption` 的缩放都在现有 `Exosuit_Update_Patch` 前缀里完成，模块卸下 / 换数量后下一帧自动按新 `count` 重算，无残留状态。）

## 选项

**选项 → Mods → 强化喷气背包模块选项**（英文界面 `Upgraded Jump Jet Mod Options`；cfg 段名 `Upgraded Jump Jet Module`）：

| cfg 键 / 中文标签 | 范围 | 默认（每个模块） | 步长 | 说明 |
|---|---|---|---|---|
| `Jet force` / 喷气推力 | 8 – 20 | 10 | 1 | 按住跳跃键时每个模块提供的推力；1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值 |
| `Prawn acceleration` / 海虾号空中加速度 | 0.3 – 2 | 0.5 | 0.1 | 在空中时每个模块提供的加速度；1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值 |
| `Jump force` / 跳跃力 | 5 – 20 | 10 | 1 | 从地面起跳时每个模块提供的推力；1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值 |
| `Jet capacity` / 喷气容量 | 1 – 5 | 2.0 | 0.5 | 每个模块提供的喷气能量槽容量倍率；1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值（1 = 原版容量） |

- 配置项描述（tooltip）同步注明叠加规则：`... (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value)` / 中文“···（可叠加：1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值）。”；容量描述为 `How much jet energy capacity each module gives (stacks: 1 module = value, each extra module adds +20%, 6 modules = 2x value; 1 = vanilla capacity)` / “每个模块提供的喷气能量槽容量倍率（可叠加：1 个 = 数值，每多装 1 个 +20%，6 个 = 2 倍数值；1 = 原版容量）。”
- 配置在运行时每次读取 `ConfigEntry.Value`，拖动滑块后立即生效（容量在下一帧 `Update` 生效），无需重启；生效值再乘以当前倍率 `1 + 0.2 × (count − 1)`。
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
- 修法：模块数量为 0 时把 `thrustConsumption` 复位为原版 0.09（1.1.6 起有模块时同时按 `Jet capacity × (1 + 0.2 × (count − 1))` 缩放）。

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
- （1.1.6 起）`Awake` 改为遍历带 `[HarmonyPatch]` 的类型逐个 `CreateClassProcessor(type).Patch()`，每个类型独立 `try/catch` + 错误日志，最后输出 `Harmony patches applied: N/N.` 或警告；一个补丁失败不会像 `PatchAll()` 那样中止后续所有补丁。
- 给装备 Gadget 显式补 `.WithQuickSlotType(QuickSlotType.Passive)`（与原版升级模块一致，同时消除 Nautilus 的 `QuickSlotType.None` 警告）。
- 添加 `[BepInDependency("com.snmodding.nautilus")]` 与 `[BepInProcess("Subnautica.exe")]`（上游只有 `BepInPlugin`，加载顺序无保证）。

### 7. 日志与死代码清理
- 删除刷屏 / 调试日志：`OnUpgradeModuleChange` 每次模块变化都打的 `"Jump jets upgraded = ..."`、注册时的 `"Registering module"` 两条 `LogInfo` 全部移除；保留启动日志 `"Upgraded Jump Jet Module 1.1.7 loaded."`、补丁应用摘要（`Harmony patches applied: N/N.`，失败时 `Harmony patch failed for <Type>` + 警告汇总），以及 Mods 选项文本首次加载时的一条 `Loaded Chinese (Simplified) options text (N entries)`。
- 上游没有版本检测 / 联网检查逻辑。
- 删除从未赋值的 `Main_Plugin.TabsNeeded` 及 `if (TabsNeeded)` 死分支（恒为 false；若为 true 会重复调用 `SetRecipe` 产生重复 Gadget）。

### 8. 简体中文本地化
- 新增 `language/English.json`（键表，不注册进 Nautilus English）与 `language/Chinese (Simplified).json`（物品名、tooltip、Mods 菜单标题、四个滑块标签与 tooltip）。C# 源码中无中文字符串；两份 JSON 键集合一致。

### 9. 1.1.5：效果按模块数量叠加（用户需求；1.1.7 起倍率曲线已调整，见 §11）
- 旧版：`GetJumpForce` / `GetJetForce` / `GetAccelerationForce` 只判断 `GetCount(UpgradedJetsModule.techType) > 0`，装多个模块仍只返回一份配置值；tooltip 写着 `Effects do not stack` / “效果不叠加”。
- 新版：三项均改为 `int count = exosuit.modules.GetCount(UpgradedJetsModule.techType); return 配置值 * count;`（`count > 0` 分支内），即 `生效值 = 配置值 × count`；`count == 0` 时原版分支不变（有原版升级模块 = 升级值，否则基础值）。`count == 1` 时数值与 1.1.4 完全一致。
- 默认配置示例（`Jet force = 10`、`Prawn acceleration = 0.5`、`Jump force = 10`）：1 个模块 = 10 / 0.5 / 10；2 个 = 20 / 1.0 / 20；3 个 = 30 / 1.5 / 30。（1.1.7 起改为 1 个 = 10 / 0.5 / 10，每多 1 个 +20%，6 个 = 20 / 1.0 / 20。）
- 同步更新物品 tooltip（中英）、三个配置项 Description 与中英语言文件、README 数值与说明。

### 10. 1.1.6：修复 Harmony `IL Compile Error`（三个 Transpiler 丢 label，全部补丁失效）+ 新增喷气能量槽容量
- 现象（来自 `BepInEx/LogOutput.log`）：加载 1.1.5 时出现
  ```
  [Error  :Upgraded Jump Jet Module] Harmony patch failed: HarmonyLib.HarmonyException: IL Compile Error (unknown location) --->
    System.ArgumentException: Label #3 is not marked in method `DMD<Exosuit::ApplyJumpForce>'
    at System.Reflection.Emit.ILGenerator.label_fixup (...)
    at System.Reflection.Emit.DynamicMethod.CreateDynMethod ()
    ...
    at HarmonyLib.PatchClassProcessor.Patch ()
    at HarmonyLib.Harmony.PatchAll ()
    at UpgradedJumpJetModule.Main_Plugin.Awake ()
  ```
  结果 `PatchAll()` 在第一个 Transpiler 目标 `Exosuit.ApplyJumpForce` 处抛异常，被 `Awake` 的 `catch` 吞掉，后续所有补丁一个都没打上（物品 / 配方 / 选项页正常，但所有喷气数值、`IsUnderwater`、`thrustConsumption` 全无效果）。
- 根因：三个 Transpiler 把三元分支的 `ldc.r4`（`ApplyJumpForce` 的 `7f` → IL_0063、`FixedUpdate` 的 `8.5f` → IL_009e、`OverrideAcceleration` 的 `0.3f` → IL_0017）替换为 `new CodeInstruction(OpCodes.Ldarg_0)`。这些 `ldc.r4` 正是 `ldfld jumpJetsUpgraded; brtrue.s` 的跳转目标，指令上带有 `Label`；而当前 Harmony 的 `CodeMatcher.SetInstruction` 只执行 `codes[Pos] = instruction`，**不复制 `labels` / `blocks`**（已用 `ilspycmd` 核对 `0Harmony.dll` 的 `HarmonyLib.CodeMatcher.SetInstruction`）。分支仍引用该 label，但已没有任何指令定义它，Mono 的 `DynamicMethod.CreateDynMethod` / `label_fixup` 校验失败报 `Label #3 is not marked`。上游 1.1.4 用 `SetOpcodeAndAdvance(OpCodes.Ldarg_0)` 是就地改原指令对象，所以 label 还在（但残留 float operand）；1.1.5 重写为 `SetInstructionAndAdvance(new CodeInstruction(Ldarg_0))` 时把 label 弄丢了。离线用 Mono.Cecil 读取真实 `Assembly-CSharp.dll` + 复现 `CodeMatcher` 变换验证：1.1.5 写法替换后带该 label 的指令数 = 0，1.1.6 写法 = 1，`brtrue.s` 的操作数仍指向同一 label。
- 修法：三个 Transpiler 改为复制原指令（含 `labels` / `blocks`）再改 `opcode` / `operand`：
  ```csharp
  CodeInstruction replacement = new CodeInstruction(matcher.Instruction)
  {
      opcode = OpCodes.Ldarg_0,
      operand = null
  };
  matcher.SetInstructionAndAdvance(replacement).Insert(new CodeInstruction(OpCodes.Call, ...));
  ```
  并把 `Main_Plugin.Awake` 从 `harmony.PatchAll()` 改为按类型逐个 `CreateClassProcessor(type).Patch()` + 每类 `try/catch`（失败只记录该类型错误），最后汇总 `Harmony patches applied: N/N.`。
- 新增容量：见上面「喷气能量槽容量（1.1.6 新增）」一节；`Exosuit_Update_Patch` 前缀在原有 0.09 / 0.35 基础上除以 `Jet capacity × count`（1.1.7 起改为除以 `Jet capacity × (1 + 0.2 × (count − 1))`），不新增 Transpiler，避免再次引入 IL 改写风险。
- 物品 tooltip、四个配置项描述 / 滑块标签与中英语言文件、README 同步更新；版本号 1.1.5 → 1.1.6。

### 11. 1.1.7：调整叠加曲线——每多装 1 个 +20%，6 个 = 2 倍（用户需求）
- 需求：装 6 个模块时，参数达到“原来”（单个模块时的配置值 / 基准值）的 2 倍；1 个模块的数值保持不变。
- 计算：1 个 = 1.0×；到 6 个要 2.0×，还差 1.0×，分给第 2~6 个共 5 次 → 每多装 1 个 +20%（0.2×）。
  - 公式：`倍率 = 1 + 0.2 × (count − 1)`（`count ≥ 1`，等价 `0.8 + 0.2 × count`）；`生效值 = 配置值 × 倍率`。
  - 验证：count 1→1.0×，2→1.2×，3→1.4×，4→1.6×，5→1.8×，6→2.0×。
- 实现（只改数值计算，**未动 Transpiler 结构**，1.1.6 的 label 复制修复原样保留）：
  - `Exosuit_ApplyJumpForce_Patch.GetJumpForce`：`UpgradedJumpForce.Value * (1f + 0.2f * (count - 1))`
  - `Exosuit_FixedUpdate_Patch.GetJetForce`：`UpgradedJetForce.Value * (1f + 0.2f * (count - 1))`
  - `Exosuit_OverrideAcceleration_Patch.GetAccelerationForce`：`UpgradedJetAcceleration.Value * (1f + 0.2f * (count - 1))`
  - `Exosuit_Update_Patch`：`capacity = UpgradedJetCapacity.Value * (1f + 0.2f * (count - 1))`（随后仍 `if (capacity > 1f) consumption /= capacity;`）
  - `count == 0` 分支不变（原版升级值 8.5 / 7 / 0.3 或基础值 6.5 / 5 / 0.22，容量系数 1）。
- 默认配置数值（1/2/3/4/5/6 个模块）：Jet force 10 / 12 / 14 / 16 / 18 / 20；Jump force 10 / 12 / 14 / 16 / 18 / 20；Prawn acceleration 0.5 / 0.6 / 0.7 / 0.8 / 0.9 / 1.0；Jet capacity 2.0× / 2.4× / 2.8× / 3.2× / 3.6× / 4.0×（即 6 个 = 4 倍原版消耗比）。
- 物品 tooltip、四个配置项 Description / 选项 tooltip、中英语言文件、README 的旧说明（“N 个 = N 倍 / 总效果 = 数值 × 模块数量”）全部改为新规则；版本号 1.1.6 → 1.1.7（`Main_Plugin.cs` 的 `[BepInPlugin]`、启动日志、csproj `<Version>`、`work/package.py` 的 `VERSION`）。

## 与上游 1.1.4 的差异

| 类别 | 上游 1.1.4 成品 DLL | 本版 1.1.7 |
|---|---|---|
| 加载依赖声明 | 仅 `[BepInPlugin]`，未声明 Nautilus 依赖 | 增加 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInProcess("Subnautica.exe")]` |
| Mods 选项回调 | 三个额外 `OnChanged` 回调接错，滑块互相覆盖加速度 | 删除多余回调，由 `ToModSliderOption` 自带写回 |
| `jumpJetsUpgraded` | 仅添加本模块时置 true | 每次模块变化按本模块 / 原版模块数量重算 |
| `thrustConsumption` | 无模块时早退，残留 0.35 | 无模块时复位 0.09；有模块时再除以 `Jet capacity × (1 + 0.2 × (count − 1))` |
| 老存档蓝图 | 仅在解锁海虾号时由 AnalysisTech 发放 | 增加 `PDAScanner.Deserialize` 后缀补发 |
| 私有成员访问 | publicized 程序集直接访问 | `AccessTools.FieldRefAccess`（`ExosuitAccess`） |
| 枚举 | 数字强转 | 全部改为当前游戏枚举名 |
| 装备 Gadget | `SetEquipment(ExosuitModule)` 无 QuickSlotType | 追加 `.WithQuickSlotType(QuickSlotType.Passive)` |
| 补丁保护 / 应用 | `PatchAll` 无 try/catch，Transpiler 无失败保护，且 1.1.5 写法丢 label 导致整批失败 | 按类型逐个 `Patch` + `try/catch` + 失败日志；Transpiler 保留原指令 label/block 并判空 |
| 日志 | `"Registering module"`、`"Jump jets upgraded = ..."`、`"Loaded."` | 删除刷屏日志，保留启动日志 + 补丁应用摘要（失败时错误 + 汇总警告）+ 选项文本加载日志 |
| 死代码 | `TabsNeeded` 恒 false 分支 | 删除 |
| 本地化 | 无语言文件 | 新增 `English.json` + `Chinese (Simplified).json` 与选项本地化 Harmony 补丁 |
| 本地化选项 | — | 中文标签 / 提示，实时读取 cfg |
| 多模块叠加 | `count > 0` 即返回一份配置值，多装不叠加（tooltip 写 `Effects do not stack`） | `生效值 = 配置值 × (1 + 0.2 × (count − 1))`，1 个 = 1×、每多 1 个 +20%、6 个 = 2×；tooltip / 选项 / 语言文件改述叠加规则 |
| 喷气能量槽容量 | 无（仅 `thrustConsumption` 0.09 / 0.35） | 新增 `Jet capacity`（默认 2.0 每模块，范围 1–5，步长 0.5）：`thrustPower` 保持 0..1 归一化，`thrustConsumption /= (Jet capacity × (1 + 0.2 × (count − 1)))`，满槽喷射 / 回充时间随容量倍率放大，HUD 比例不变 |
| 版本号 | 1.1.4 | 1.1.7（1.1.5 叠加重构因 label bug 实际未生效；1.1.6 修复 label 并新增容量；1.1.7 调整叠加曲线为每多 1 个 +20%、6 个 = 2×） |

**没动的**：物品 ClassID / TechType `UpgradedJumpJetModule`、显示名、图标、克隆模板 `ExosuitJetUpgradeModule`、装备类型 `ExosuitModule`、配方材料与数量、制作站 `Workbench` 与 5 秒制作时间、解锁前置 `TechType.Exosuit`、PDA 分组、原有三项配置的 section / key / 默认值 / 范围 / 步长、`GetJetForce` / `GetJumpForce` / `GetAccelerationForce` 的优先级逻辑（本模块 `count > 0` 优先，否则原版升级值 / 基础值）、`IsUnderwater` 只看模块数量是否 > 0（不随数量变化）且不影响原版无本模块时的行为。`thrustPower` 归一化语义与 `GetHUDValues` / `uGUI_ExosuitHUD` 未改（容量通过 `thrustConsumption` 缩放实现）。

## 目录

```
UpgradedJumpJetModule/
├── README.md
├── src/UpgradedJumpJetModule/     源码 + csproj + Assets/ + language/
└── work/
    ├── original/                  上游原包解压（不入库）
    ├── decompiled/                上游反编译（不入库）
    ├── tmp/harmonytest/           1.1.6 离线 IL / CodeMatcher 校验临时工程（不入库）
    ├── package.py                 打包脚本
    └── out/                       打包中间产物（不入库）
```

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build UpgradedJumpJetModule/src/UpgradedJumpJetModule/UpgradedJumpJetModule.csproj -c Release
```

打包（输出到 `release/强化喷气背包模块_Nautilus_v1.1.7.zip`）：

```bash
python UpgradedJumpJetModule/work/package.py
```
