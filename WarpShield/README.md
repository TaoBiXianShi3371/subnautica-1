# Warp Shield（折跃护盾）

为海蛾号（Seamoth）与海虾号（Prawn Suit）增加一个载具升级模块——**相位稳定模块（Phasic Stabilization Module）**：装在载具上后，裂空者（Warper）的折跃弹无法把驾驶员从载具里强行传送出去。作者 Oldark。

- 英文名：Warp Shield / 插件显示名 Phasic Stabilizer
- 版本：1.3.0（Nexus 1.3）
- 插件 GUID：`com.oldark.subnautica.warpshield.mod`
- 依赖：**Nautilus**（`com.snmodding.nautilus`，硬依赖）、BepInEx 5 + Harmony

## 安装

1. 确认已安装 BepInEx 5 与 Nautilus。
2. 把压缩包里的 `WarpShield/` 文件夹解压到 `Subnautica/BepInEx/plugins/`，最终结构：

```
BepInEx/plugins/WarpShield/
├── WarpShield.dll
├── Assets/WarpShieldModule.png
├── language/Chinese (Simplified).json
├── language/English.json
└── LICENSE.txt
```

3. 进入游戏，在 Mods 选项页可看到「折跃护盾」菜单。

## 物品与配方

- 物品 ID / TechType 名：`WarpShieldModule`
- 显示名：Phasic Stabilization Module（相位稳定模块）
- 描述：Stabilizes reality in the vicinity, preventing most forms of teleportation.
- 装备槽位：`EquipmentType.VehicleModule`（载具模块槽，海蛾号 / 海虾号通用）
- 数据库分类：`TechGroup.VehicleUpgrades` / `TechCategory.VehicleUpgrades`（载具升级）
- 制作位置：**载具升级控制台（Vehicle Upgrade Console）** → `CommonModules`（通用模块）
- 配方（产出 1 个）：

| 材料 | 数量 |
|---|---|
| 钻石（Diamond） | 3 |
| 高级接线盒（Advanced Wiring Kit） | 1 |
| 聚苯胺（Polyaniline） | 1 |

- 外观模板：克隆原版「载具加固模块」（`TechType.HullReinforcementModule`），图标替换为模组自带 PNG。

## 解锁条件

- **扫描裂空者**：扫描裂空者（`TechType.Warper`）的 PDA 条目解锁。
- **击杀裂空者**：击杀任意裂空者时解锁（`Warper.OnKill` 前缀）。
- **关闭「需要击杀」选项时**：首次被裂空者折跃攻击命中（`WarpBall.Warp` 目标为玩家）时解锁。
- 上游遗留：原 DLL 还调用 `KnownTechHandler.SetAnalysisTechEntry((TechType)4242, ...)`，4242 在当前游戏中是 `PrecursorPrisonIonGenerator`（先遣者监狱离子发生器），即解锁该蓝图时也会连带解锁本模块。本版按行为基线原样保留（见「与上游的差异」）。

## 效果

- 当折跃弹（`WarpBall.Warp`）命中玩家，且玩家处于**锁定驾驶模式**（`Player.Mode.LockedPiloting`，即坐在载具内）、所驾载具的模块槽中至少有 1 个相位稳定模块时，跳过原版 `Warp` 方法：不会把驾驶员弹出载具、不传送、不吃伤害、不播折跃滤镜。
- 只在载具里生效；玩家步行被命中不受保护。海蛾号与海虾号均可装备。

## Mods 选项 / 配置

选项页标题：折跃护盾（英文 Warp Shield）。配置由 BepInEx 保存在 `BepInEx/config/com.oldark.subnautica.warpshield.mod.cfg`。

| 选项（cfg 键） | 类型 | 默认值 | 说明 |
|---|---|---|---|
| `[General] Require Kill` / 显示名「需要击杀」 | bool | `true` | 开启：只能通过扫描或击杀裂空者解锁模块。关闭：首次被裂空者折跃攻击命中玩家时解锁模块。 |

- 旧版（1.2/早期 1.3）把该开关存在 Unity `PlayerPrefs` 的 `warpshield_requireKill` 键里；首次生成 cfg 时若发现 cfg 还没有该键、但 PlayerPrefs 里有旧值，会自动继承旧值。
- 改动立即生效，无需重启。

## 与上游的差异

| 类别 | 上游（DLL 1.3.0） | 本版 |
|---|---|---|
| 框架 | BepInEx + Harmony + Nautilus（`[BepInDependency]` 解码为 `com.snmodding.nautilus` 硬依赖） | 保持相同 GUID、版本、依赖与 Nautilus prefab 流程 |
| 配置 | 选项开关存 `PlayerPrefs`（`warpshield_requireKill`），菜单名/标签硬编码英文 `Warpshield` / `Require Kill` | 改为 BepInEx `ConfigFile`（`[General] Require Kill`，默认 `true`）+ Nautilus `ModOptions`；首次运行自动继承旧 PlayerPrefs 值 |
| 汉化 | 无语言文件，硬编码英文 | 新增 `language/Chinese (Simplified).json` 与作为键表的 `English.json`（不注册 English 行）；物品名/描述、选项标题/标签/提示、解锁提示均走语言 key |
| 解锁刷屏 bug | `WarpBall.Warp` 前缀里 `if (!requireKill) KnownTech.Add(...)` 对**所有被折跃的目标**执行——裂空者的折跃弹炸到鱼或杂物也会提前解锁模块 | 仅当 `Warp` 的目标是玩家（`GetComponent<Player>() != null`）时才解锁，符合「首次被裂空者命中时解锁」 |
| 空引用防护 | `PDAScanner.Unlock` 前缀直接访问 `entryData.key`（原版 `Unlock` 允许 `entryData == null`） | 增加 `entryData != null` 判空 |
| 补丁保护 | `Harmony.PatchAll` 无 try/catch，任一补丁失败会中断 `Awake` | 包进 `try/catch` 并记录错误；失败时原版逻辑接管 |
| 日志清理 | `Awake` 打印 `"Phasic Stabilizer 1.3.0 loaded."`（带版本号） | 去掉版本号与无意义版本信息，仅保留一行 `Warp Shield loaded.`；无周期/调试日志（上游本来也没有版本检测逻辑） |
| 死代码 | `MainPatcher` 里 `isSeamothWarpShielded` / `isPrawnWarpShielded` / `isWarperSlain` 三个从未使用的静态字段 | 删除 |
| 文案 | 物品名带前导空格 `" Phasic Stabilization Module"`；描述拼写错误 `teleportion` | 修正为 `Phasic Stabilization Module` 与 `teleportation` |
| 枚举可读性 | 反编译字节码中为数字枚举（1501/36/34/56/6/11/9/4242/2549） | 全部换成具名枚举（`HullReinforcementModule`、`Diamond`、`AdvancedWiringKit`、`Polyaniline`、`SeamothUpgrades`、`VehicleUpgrades`、`VehicleModule`、`PrecursorPrisonIonGenerator`、`Warper`），数值与当前游戏一致 |

### 没动的部分及原因

- **`SetAnalysisTechEntry(TechType.PrecursorPrisonIonGenerator, { WarpShieldModule })`**：这是上游 DLL 里写死的 `(TechType)4242` 的实际含义；看上去与「扫描/击杀裂空者」的描述无关，可能是作者笔误或历史遗留。由于行为基线是成品 DLL、且扫描与击杀裂空者的解锁路径已有独立补丁，本版未擅自更改其解锁关系；如确认是 bug 可改为 `TechType.Warper`。
- **玩法数值与配方**：克隆模板、配方材料/数量、制作位置、装备类型、数据库分类均未改动。
- **图标资源**：`Assets/WarpShieldModule.png` 原样保留，未重新绘制。
- **锁定模式判断**：仍只在 `Player.Mode.LockedPiloting` 下保护载具内玩家（原版行为）。

## 目录

```
WarpShield/
├── README.md
├── src/WarpShield/
│   ├── WarpShield.csproj
│   ├── MainPatcher.cs            BepInPlugin 入口、语言/配置/注册/补丁
│   ├── WarpShieldModule.cs       Nautilus prefab、配方、图标、解锁绑定
│   ├── WarpShieldConfig.cs       BepInEx cfg 与旧 PlayerPrefs 迁移
│   ├── Options.cs                Nautilus Mods 选项页（中文标签）
│   ├── Localization.cs           language/*.json 注册与翻译辅助
│   ├── PDAScannerUnlockPatch.cs  扫描裂空者解锁
│   ├── Warper_OnKill_Patch.cs    击杀裂空者解锁
│   ├── WarpBall_Warp_Patch.cs    阻止折跃弹传送载具内玩家
│   ├── Assets/WarpShieldModule.png
│   ├── language/English.json
│   └── language/Chinese (Simplified).json
└── work/
    ├── original/                 上游解压（不入库）
    ├── decompiled/               上游反编译（不入库）
    └── package.py                打包脚本
```
