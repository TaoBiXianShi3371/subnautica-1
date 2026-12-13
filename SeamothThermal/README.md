# Seamoth Thermal Reactor（海蛾号热能反应堆）

给海蛾号加一个**热能反应堆模块**：在高温区域（岩浆区）为动力电池自动充电。由上游 `MoreSeamothUpgrades` 拆分而来，作者 MrPurple6411。

## 使用方式

载具升级控制台制造 → 插入海蛾号模块槽 → 在高温区域驾驶时自动充电（不可叠加）。同时把海蛾号的温度伤害调整为「只在岩浆里掉血」。

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 作者源码（`MrPurple6411/My-Subnautica-Mods`，`SeamothThermal/`，行为与 Nexus v2.0.0.1 DLL 一致） |
| 游戏 API 适配 | `Vehicle.AddEnergy(float)` 在当前版本变为 `protected`，改用公开的 `EnergyInterface.AddEnergy(float)`；`CraftData.GetPrefabForTechTypeAsync` 的私有 3 参重载改为公开 2 参（返回 `CoroutineTask<GameObject>`，用 `GetResult()` 取结果） |
| 加固 | `Main.Awake` 的 `Harmony.CreateAndPatchAll` 包进 `try/catch`，单个补丁失败让原版接手 |
| 汉化 | 预制体名 / 描述外置 `language/`（英文 + 简体中文），中文名「海蛾号热能反应堆」 |
| 配方（按需改） | 钛锭 ×2、动力电池 ×2、磁铁矿 ×2、氧化铝晶体 ×2、铅 ×3、硅胶 ×5（上游原为蓝晶石 ×1 / 聚苯胺 ×2 / 接线盒 ×1） |
| 未改动 | 克隆海蛾号电防模块作模板、温度伤害参数、充电曲线逻辑均原样保留 |

## 说明

- 依赖 **Nautilus**（`com.snmodding.nautilus`）。
- 与 `com.ahk1221.smlhelper`（旧版 MoreSeamothUpgrades 的 SMLHelper 版）互斥。
- `#if SUBNAUTICA` 单游戏编译（本仓库只出 Subnautica 版）。
