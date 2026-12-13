# Stealth Module（隐身模块）

给载具（海蛾号 / 海虾号 / 独眼巨人号 / 载具框架载具）加**隐身模块**：让攻击性生物在一定距离外不会选中你作为攻击目标，并提供附近利维坦的距离指示。共 5 个等级，作者 Mikjaw。

## 使用方式

- 制造：改装站（Modification Station）→「隐身模块」标签 → 各等级模块。
- 解锁：随改装站一起解锁（上游行为，见「与上游的差异」）。
- 效果：装备后，超出对应距离的生物不会表现出攻击性；等级越高隐形距离越近（Mk1=80 米 → Mk5=3 米）。
- 选项：Mods → 隐身模块选项，可开关「利维坦距离指示器」与「效果日志」。

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 作者源码（`NeisesMike/SubnauticaMods`，`StealthModule/`，v4.0.0）+ 反编译 DLL 交叉核对，行为一致 |
| 配方 | 全部改为命名枚举（原 DLL 反编译为数字）：Mk1 纤维网/石英/金；Mk2 硅胶/锂/金；Mk3 芳纶纤维/镍/金；Mk4 潜行者牙齿/苯/聚苯胺；Mk5 离子晶体/红绿触手种子/聚苯胺 |
| 加固 | `MainPatcher.Start` 的 `Harmony.PatchAll()` 包进 `try/catch`，单个补丁失败让原版接手 |
| 汉化 | 5 个模块名 / 描述、标签页名、Mods 选项菜单与开关标签、利维坦距离指示器（生物名 + 米），外置 `language/`（英文 + 简体中文） |
| 未改动 | 隐身判定逻辑（`Creature.ChooseBestAction` 替换攻击动作为 `SwimRandom`）、距离阈值、升级注册链、图标 |

## 说明

- 依赖 **Nautilus** + **VehicleFramework**（`com.mikjaw.subnautica.vehicleframework.mod`）。
- 上游已知问题「新游戏开局即解锁模块」未改（属于 VehicleFramework 的 `UnlockAtStart` 默认值，保持行为基线）。
- 图标位于 `assets/SeamothStealthModuleIcon.png`，替换该文件即可换图标（上游说明）。
