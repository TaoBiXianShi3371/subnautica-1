# Plasma Cannon Arm（海虾号等离子炮机械臂）

给海虾号（P.R.A.W.N）加一个**等离子炮机械臂**：发射小型等离子弹，对大型攻击性生物造成高额伤害。作者 Senna。

## 使用方式

- 解锁：**随海虾号蓝图一起解锁**（扫描海虾号碎片解锁海虾号时解锁；已解锁海虾号的旧存档读档时自动补解锁）。
- 制作：载具升级控制台 → 等离子炮机械臂（配方：钛锭 ×1、离子晶体 ×1、高级接线盒 ×1、电脑芯片 ×1）。
- 使用：装到海虾号手臂槽。**点击左键**立即发射普通弹；**按住左键蓄力**（每 1 秒 +1 层，上限 3 秒 / 3 层），松开时按层数发射；蓄满 3 秒会自动释放。
- 冷却 1 秒；左右两根炮管交替发射。

## 参数

| 项 | 基础值 | 每层蓄力（最多 3 层） |
|---|---|---|
| 伤害 | 100 | +200 |
| 弹速 | 50 m/s | 不随蓄力变化 |
| 寿命 | 2 秒 | +1 秒 |
| 耗能 | 0.5 | +5 |
| 冷却 | 1 秒（两发之间） | — |

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 反编译 DLL v1.8（Nautilus 版）。作者 GitHub 上的源码是 SMLHelper v1.4，与 DLL 版本/框架不一致，仅作逻辑参考 |
| 依赖适配 | 上游依赖独立的 `ModdedArmsHelper`，本仓库已把它合并进 SeamothArms，故 `BepInDependency` 改为 `com.senna.seamotharms` |
| 游戏 API 适配 | `Bullet` 的 `Awake/Update/OnHit/OnEnergyDepleted/speedDependsOnEnergy/shellRadius` 在当前版本是 `protected`（上游用 publicized 程序集按 public 编译），已改为 `protected override` |
| 解锁 | 前置从 `ExosuitTorpedoArmModule` 改为 `TechType.Exosuit`（海虾号）；新增 `PDAScanner.Deserialize` 后缀，旧存档已解锁海虾号时读档补解锁 |
| 冷却 / 炮管 | 冷却 0.5 秒 → **1 秒**；修复双炮管交替（原 `TryShoot` 的 `Mathf.Min(firstElapsed, secondElapsed) < 0.5f` 判断让右管分支永远不可达，只会从左管发射），现在左右交替 |
| 蓄力 | 新增按住左键蓄力：每 1 秒 +1 层（上限 3 层），每层伤害 +200、寿命 +1 秒、耗能 +5（弹速不变）；松开发射，蓄满 3 秒自动释放 |
| 代码清理 | 删掉未使用常量/字段和冗余重写（`Update`、`shellRadius`、`OnEnergyDepleted`、`lifeTime`/`speed` 字段、`verbose` 参数），重复的 Destroy 调用收成循环 |
| 汉化 | 手臂名 / 描述外置 `language/`（英文 + 简体中文），中文名「海虾号等离子炮机械臂」 |

## 说明

- 依赖 **Nautilus** + **SeamothArms**（提供 ModdedArmsHelper API）。
- 图标与手臂模型在 `assets/`（`PlasmaCannonArm.png` + `plasma_arm.asset`）。
- 上游提示：与其他同类机械臂模组冲突，请单独使用。
