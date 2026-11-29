# EasyCraft

让制造机 / 工作台 / 建造器**直接用附近储物柜里的材料**，缺的材料还能**自动在附近制造机上先合成**，
不用再来回翻柜子。鼠标停在配方上时，材料提示会显示储物柜里的数量而不是只看背包。

> 本目录是从上游 **1.1.6** 的成品 DLL 反编译后重写的源码。上游只发布了 DLL；
> 功能与算法与原版完全一致，只做了代码层面的清理与加固。

## 安装

需要 BepInEx 5.4.23.x，不依赖 Nautilus。把 `EasyCraft/` 目录解压到 `BepInEx/plugins/` 下即可：

```
BepInEx/plugins/EasyCraft/
├── EasyCraft.dll
└── LICENSE.txt
```

`settings.json` 在第一次修改设置时自动生成在同目录。

## 使用

进游戏后打开 **选项 → Mods → EasyCraft**：

| 选项 | 说明 |
|---|---|
| `Auto Craft` | 缺材料时自动在附近制造机上先合成（默认开） |
| `Use Lockers At Distance` | `Off` 只用背包；`Inside` 用同一基地 / 救生舱 / 载具内的柜子；`Range100` 用 100 米内所有柜子（默认） |
| `Return Surplus To` | 子配方多出来的材料放回 `Inventory` 背包还是 `Lockers` 柜子（优先自动分拣机） |

规则：

- 制造机、工作台、海蛾号 / 独眼巨人号升级台、扫描室的总控台都支持；**建造器、离心机、火箭**保持原版。
- 装备类物品（头 / 身 / 手 / 脚 / 氧气罐 / 芯片 / 载具模块）**永远不会被自动合成**。
- 储物柜名字末尾加 `*`（后面跟一个零宽空格）可以把该柜子排除在外。
- 其他模组可以在自己的目录里放一个 `easycraft.json`，格式同 `settings.json`，
  往 `disableAutoCraftRecipes` 里写 TechType 名就能禁止某些配方被自动合成。
- 子合成会按实际制造机的**电量**扣电；附近制造机没电时会提示 `NoPower` 并中止。

## 与上游 1.1.6 的差异

上游能正常工作，但代码有几处明显问题，本次全部处理：

| 问题 | 上游 | 现在 |
|---|---|---|
| **反射在热路径上反复查找** | `Constructable.Construct` 每帧调用，里面 4 次 `GetField/GetMethod`；每次合成 `GhostCrafter` 再反射 6 次 | 全部缓存为 `static readonly`，启动时验证一次 |
| **魔法数字** | `(int)type == 0 \|\| 8 \|\| 2 \|\| 10 \|\| 4 \|\| 5`、`(int)equipmentType == 3 \|\| 7 \|\| 8 ...`、`techType == 2003 / 5900` | 换成 `CraftTree.Type.Rocket`、`EquipmentType.SeamothModule`、`TechType.Cyclops` 等枚举名 |
| **补丁无条件接管原方法** | 三个 Prefix 都直接 `return false`；一旦内部抛异常，原版合成 / 建造会**永远卡住** | 反射失败或抛异常时 `return true`，让原版接手 |
| **静态构造即崩** | `uGUI_CraftingMenu` 补丁在字段初始化里直接 `nodeType.GetField(...)`，游戏版本一变整个补丁类在加载时炸 | 改用 Harmony `Prepare()`，布局不认识就跳过该补丁 |
| **日志刷屏** | 每次合成 `Console.WriteLine` 5~10 行 `Remove X` / `Add Y` | 改用 BepInEx `ManualLogSource`，正常流程 3 行，逐条取放降到 Debug |
| 死代码 | 空的 `Main.Update()`、从未被调用的 `Utils.VirtualMethodBase()` | 删除 |
| 空引用风险 | `Player.main` / `EscapePod.main` / `Inventory.main` 未判空 | 容器与制造机查找入口统一判空 |
| 配置解析 | 无效的 TechType 名会被当成 `None` 加入禁用列表 | 跳过并打一条 Warning |

## 已知限制

- 子配方最多嵌套 5 层（和上游一致）。
- 制造机的合成时间会把子配方时间累加，但封顶 20 秒（上游也是）。
- `Range100` 模式每 0.5 秒重新扫描一次场景内的载具 / 基地（上游也是），大型基地上没有明显开销。

## 目录

- `src/EasyCraft/`：源码与 csproj（`Patches/` 下是 6 个 Harmony 补丁）
- `work/`：`package.py` 打包脚本；`original/` 是上游原包与备份（不入库）
