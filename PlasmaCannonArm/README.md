# Plasma Cannon Arm（海虾号等离子炮机械臂）

给海虾号（P.R.A.W.N）加一个**等离子炮机械臂**：发射小型等离子弹，对大型攻击性生物造成高额伤害。作者 Senna。

## 使用方式

- 解锁：扫描先驱者枪械建筑里的「外星来复枪停滞装置」后自动解锁配方。
- 制作：载具升级控制台 → 等离子炮机械臂（配方：钛锭 ×1、离子晶体 ×1、高级接线盒 ×1、电脑芯片 ×1）。
- 使用：装到海虾号手臂槽，按住左键发射等离子弹（单发伤害 100）。

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 反编译 DLL v1.8（Nautilus 版）。作者 GitHub 上的源码是 SMLHelper v1.4，与 DLL 版本/框架不一致，仅作逻辑参考 |
| 依赖适配 | 上游依赖独立的 `ModdedArmsHelper`，本仓库已把它合并进 SeamothArms，故 `BepInDependency` 改为 `com.senna.seamotharms` |
| 游戏 API 适配 | `Bullet` 的 `Awake/Update/OnHit/OnEnergyDepleted/speedDependsOnEnergy/shellRadius` 在当前版本是 `protected`（上游用 publicized 程序集按 public 编译），已改为 `protected override` |
| 加固 | `CraftableModdedArm.Patch()` 已在 SeamothArms 内兜底；本模组无自建 Harmony 补丁 |
| 汉化 | 手臂名 / 描述外置 `language/`（英文 + 简体中文），中文名「海虾号等离子炮机械臂」 |
| 未改动 | 等离子弹逻辑（伤害 100、速度 50、寿命 2s）、双炮管交替射击与 0.5s 冷却、能量消耗、手臂模型（`plasma_arm.asset`）与发光管材质均原样保留 |

## 说明

- 依赖 **Nautilus** + **SeamothArms**（提供 ModdedArmsHelper API）。
- 图标与手臂模型在 `assets/`（`PlasmaCannonArm.png` + `plasma_arm.asset`）。
- 上游提示：与其他同类机械臂模组冲突，请单独使用。
