# Large Ventgarden Spawns（大型花园水母生成）

在《深海迷航》的**沙丘（Dunes）**新增 **4 个成年花园水母（`LargeVentGarden`）固定生成点**，把《零度之下》的成年花园水母作为大型场景生物放进初代地图。

> 来源：Nexus Mods #4490 **Large Ventgarden Spawns** v1（上传者 `Username40054`，原始归档 `VentGarden Spawns 4490 1 2026-12-08T14-17Z 86PdSA6fz.rar`，仅含 1 个 2022 字节的 `VentGarden Spawns/AdultVentGardenSpawns.structure`，由 Mod Structure Helper 生成）。**纯数据模组：没有 DLL、没有源码、没有程序集、没有插件 GUID、没有配置文件**，所以本系列只保留原始数据与打包脚本，不需要编译。

| 项 | 值 |
|---|---|
| 中文名 | 大型花园水母生成 |
| 英文名 | Large Ventgarden Spawns（归档内文件夹名 `VentGarden Spawns`） |
| 版本 | 1（Nexus 页面 Version 1，保持上游版本号） |
| 作者 | `Username40054`（Nexus 上传者 / 创建者；鸣谢 Kallie23、Jbeast291） |
| 插件 GUID / DLL | 无（纯 `.structure` 数据文件，由外部加载器读取） |
| 数据文件 | `AdultVentGardenSpawns.structure`（JSON，2022 字节，4 个实体） |
| 依赖 | **Epic Structure Loader**（读取 `Structures/*.structure`）、**Below Zero Creatures**（提供 `LargeVentGarden` 预制体 / TechType）、**BZtoSNLoader**（Below Zero Creatures 运行时读取本机 BZ 资源的前置）、**Nautilus**、**BepInEx 5**（Tobey's BepInEx Pack）；以及本机安装的 **Subnautica: Below Zero** |

## 安装

把 `release/大型花园水母生成_Nautilus_v1.zip` 解压到 `BepInEx/plugins/`，直接合并到加载器目录：

```
BepInEx/plugins/
└── EpicStructureLoader/
    └── Structures/
        ├── AdultVentGardenSpawns.structure   # 上游数据文件，原样未改动
        └── LICENSE.txt
```

等价的手动装法：把 `VentGarden Spawns/AdultVentGardenSpawns.structure` 复制到 `BepInEx/plugins/EpicStructureLoader/Structures/`（加载器会递归扫描 `*.structure`）。上游说明要求同时装齐 **Below Zero Creatures**、**BZtoSNLoader**、**Epic Structure Loader**、**Nautilus**、**Subnautica: Below Zero**，否则 `LargeVentGarden` 预制体不存在、生成点不会生效。

本模组没有 BepInEx `.cfg`、没有 Nautilus Mods 选项页、没有 `Configurations/*.json`、没有语言文件、没有配方 / 蓝图 / 解锁条目。

## 内容摘要（`AdultVentGardenSpawns.structure`）

- 格式：JSON 对象，顶层 `Entities`（4 个实体）与 `Metadata`。
- 共 **1 种 classId、4 个固定生成点**，全部为 `LargeVentGarden`（成年花园水母 / Vent Garden）。
- 每个实体字段：`classId`、`id`（GUID，加载器生成后通常写回实体的 `UniqueIdentifier.Id`）、`position`、`rotation`、`scale`、`cellLevel`、`priority`。
- 公共参数：`rotation = (0, 0, 0, 1)`（单位四元数）、`scale = (1, 1, 1)`、`cellLevel = 3`（VeryFar / 远处地块）、`priority = 0`（Normal）。
- 坐标范围：x `−1639.19 ～ −1147.80`、y `−379.18 ～ −267.78`（水深约 268–379 m）、z `−245.52 ～ 909.89`，对应沙丘（Dunes）海域。

| # | classId | id（GUID） | position (x, y, z) | rotation | scale | cellLevel | priority |
|---|---|---|---|---|---:|---:|---:|
| 1 | `LargeVentGarden` | `ff7ed9c8-cf50-43c5-b141-2d9891774cb0` | (−1147.80151, −267.779327, −245.523941) | (0, 0, 0, 1) | (1, 1, 1) | 3 | 0 |
| 2 | `LargeVentGarden` | `cad7ca53-7b46-410e-a7ce-1f87a4004f6b` | (−1639.18921, −379.182739, 437.933075) | (0, 0, 0, 1) | (1, 1, 1) | 3 | 0 |
| 3 | `LargeVentGarden` | `eb79991d-151b-4b75-b147-1e49d5e9ba61` | (−1498.1405, −353.269379, 909.887) | (0, 0, 0, 1) | (1, 1, 1) | 3 | 0 |
| 4 | `LargeVentGarden` | `ca22baec-7c0b-4e45-b2c4-b3b1dc4ea3fb` | (−1324.9325, −351.726837, 266.324127) | (0, 0, 0, 1) | (1, 1, 1) | 3 | 0 |

`Metadata`（Mod Structure Helper 编辑器网格信息，仅编辑器用途，加载时不影响生成）：

| 键 | 值 |
|---|---|
| `gridSnappingDistance` | `"1.0"` |
| `gridRotationSnapping` | `"45.0"` |
| `gridCenter` | `{"x":0.0,"y":0.0,"z":0.0}` |
| `gridRotation` | `{"x":0.0,"y":0.0,"z":0.0}` |

### 玩法与解锁

- **解锁条件**：无。不需要扫描 / 蓝图 / 研究，加载存档即出现（由加载器在启动时把所有实体交给 `CoordinatedSpawnsHandler` 一类的固定生成点系统）。
- **获取 / 使用方式**：到达沙丘海域即可看到 4 只成年花园水母；它们不提供可制作物品、不掉落物、不新增扫描条目（TechType / 图鉴 / 名称继承自 **Below Zero Creatures** 的 `LargeVentGarden`）。
- **可调项**：无。坐标 / 朝向 / 缩放 / 地块层级均为结构文件固定值；想改位置直接改 `.structure` 里的 `position`。

## 与上游的差异

本模组为纯数据文件，**没有代码可重构、没有 bug 可修、没有日志 / 版本检测 / 汉化 / Mods 选项**。

| 类别 | 上游 | 本版 |
|---|---|---|
| 数据文件 | `VentGarden Spawns/AdultVentGardenSpawns.structure`（2022 字节） | **逐字节原样复用**（SHA-256 `eee2f794017abc54622948fad96313942c6b8fb84fa36a6b4f9d037f018eb72c`） |
| 包内路径 | 归档根目录 `VentGarden Spawns/` | 改为可直接解压到 `BepInEx/plugins/` 的 `EpicStructureLoader/Structures/`（文件名不变，加载器按 `*.structure` 递归读取，不依赖外层目录名） |
| 附加文件 | 无 LICENSE | 附仓库根 `LICENSE`（MIT）作 `LICENSE.txt` |
| 代码 / 构建 | 无 DLL | 无 DLL，无需编译；`work/package.py` 只打包数据 |

**没动的**：`.structure` 的任何一个字节（4 个实体的 id、坐标、旋转、缩放、cellLevel、priority 与 Metadata 全部保持上游原值）。

> 权限备注（Nexus 页面）：上游作者未开放二次上传 / 修改 / 转换 / 商用，AI 相关用途也要求先征得同意。本系列仅为本地归档打包，**没有修改数据文件**；如需公开发布请先获得 `Username40054` 许可，或直接改用上游原包。

## 目录

- `work/original/VentGarden Spawns/AdultVentGardenSpawns.structure`：上游归档解压原件（`work/original/` 被 `.gitignore` 忽略）
- `work/package.py`：打包脚本（复制原结构文件 + LICENSE → 暂存 `work/out/EpicStructureLoader/Structures/` → `release/大型花园水母生成_Nautilus_v1.zip`）
- `src/`：本系列无源码、无构建，故不建立
- `../release/大型花园水母生成_Nautilus_v1.zip`：成品包

## 已知限制 / 未验证

- 按要求未部署到游戏目录、未实机运行；未实际安装 `Epic Structure Loader`（当前游戏 `BepInEx/plugins/` 中未安装该加载器、BelowZeroCreatures、BZtoSNLoader）。
- 结构文件中的 `cellLevel`（3 = VeryFar）与 `priority`（0）按上游原值保留；若加载器不识别这两个字段则使用其默认值。
- 成年花园水母的实际尺寸 / 表现由 **Below Zero Creatures** 的 `LargeVentGarden` 预制体决定，本模组不修改其任何参数。
