# SeaStraw（海吸管）

《深海迷航》模组：新增可重复使用的水源 **海吸管（SeaStraw）** 与配套芯片 **补水芯片（Refiller Chip）**。海吸管装备在手上时，在水下按住鼠标右键可净化周围的水并充能，脱离水面后右键饮用；补水芯片装备在芯片槽后，会在水下为随身的海吸管缓慢自动补水。

> 来源：反编译自 Nexus 成品 `SeaStraw-2460-1-0-0-1753387472.zip` 内的 `SeaStraw.dll`（版本 1.0.0，22,016 字节），按真实游戏程序集（`Assembly-CSharp`、`Assembly-CSharp-firstpass`、UnityEngine、BepInEx、Nautilus）重新编译。
> 作者：DLL 内未记录作者信息（Nexus 模组编号 2460）；插件 GUID `SeaStraw`；程序集 `SeaStraw.dll`；版本 **1.0.0**（与压缩包、`BepInPlugin`、`AssemblyVersion` 一致，按任务要求保持上游版本号）。
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `SeaStraw`（与上游 DLL 名一致）：

```
BepInEx/plugins/SeaStraw/
├── SeaStraw.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json          # 仅作键表，不注册进 Nautilus
└── LICENSE.txt
```

`language/` 必须与 `SeaStraw.dll` 同目录；`English.json` 不会被注册到 Nautilus 的 English 行，英文物品名/提示由 `PrefabInfo.WithTechType` 写入。前置：**Nautilus**（以及 BepInEx）。插件目录内不包含任何 `Configurations/*.json` 或配置文件；配置由 Nautilus `ConfigFile` 保存于 `BepInEx/config/SeaStraw/config.json`。

## 玩法与参数

### 物品

| 项 | 海吸管（SeaStraw） | 补水芯片（Refiller Chip） |
|---|---|---|
| 物品 ID / TechType / ClassID | `seastraw` | `refillerchip` |
| 英文名 / 中文名 | `SeaStraw` / 海吸管 | `Refiller Chip` / 补水芯片 |
| 英文描述 / 中文描述 | `Purifies water around you for consumption.` / 净化周围的水，供你饮用。 | `Automatically fills every SeaStraw in your inventory.` / 自动为物品栏中的每根海吸管缓慢补水。 |
| 图标 | 原版消毒水 `TechType.DisinfectedWater`（4501）的图标 | 原版计算机芯片 `TechType.ComputerChip`（44）的图标 |
| 克隆模板 | 原版消毒水 `TechType.DisinfectedWater`（4501） | 原版地图室 HUD 芯片 `TechType.MapRoomHUDChip`（525） |
| 预制体修改 | 删除可能存在的 `PlayerTool` 组件，挂载 `Straw` 与 `StrawTool` | 无额外组件（沿用克隆模板） |
| 装备槽 | `EquipmentType.Hand`（手部） | `EquipmentType.Chip`（芯片槽） |
| 快捷栏类型 | `QuickSlotType.Selectable`（可选中） | —（装备类物品） |
| 手持动画 | 复用 `TechType.Knife`（"knife"）的动画名 | — |
| 蓝图分类（PDA） | `TechGroup.Survival` / `TechCategory.Water` | `TechGroup.Personal` / `TechCategory.Equipment` |
| 解锁条件 | `SetUnlock(TechType.ComputerChip, 1)`：**解锁「计算机芯片」后解锁蓝图** | `SetUnlock(TechType.ComputerChip, 1)`：**解锁「计算机芯片」后解锁蓝图** |

### 制作位置与配方

均在 **制造器 / Fabricator**（`CraftTree.Type.Fabricator`）制作，单次产出 1 个：

| 产物 | 标签页路径 | 配方 | 制作时间 |
|---|---|---|---|
| `seastraw` ×1 | `Survival` → `Water` | 消毒水 `DisinfectedWater` ×1 + 计算机芯片 `ComputerChip` ×1 + 接线套件 `WiringKit` ×1 | 1.5 秒 |
| `refillerchip` ×1 | `Personal` → `Equipment` | 计算机芯片 `ComputerChip` ×1 + 高级接线套件 `AdvancedWiringKit` ×1 + 钛 `Titanium` ×3 + 金 `Gold` ×3 | 1.1 秒 |

### 使用方式

- **直接补水（手持）**：把海吸管装备到手上，在水下**按住鼠标右键**，每秒恢复 `SeaStrawRegenerationRate` 点水量，最高 100。默认 1.5/秒，从 0 充满约 67 秒。松开右键即停止。
- **直接饮用（离水）**：不在水下时，手持海吸管**按下鼠标右键**，立即饮用最多 `Consume` 点水量（默认 12）；实际喝到的量受海吸管当前水量和玩家口渴值上限（100）限制，海吸管按实际喝掉的量扣水，物品本身不会被消耗。饮用时把玩家的水分补到上限；玩家饮水前水分低于 20 会播放一次原版生命体征提示音（沿用上游逻辑）。
- **随身补水面板 / 物品栏使用**：海吸管的 `Eatable.waterValue` 与 `Straw.waterValue` 同步（`Refresh()`），在物品栏里直接使用时会走原版 `Survival.Eat` 流程并被前缀接管，同样按上述规则补水而不消耗海吸管。
- **悬浮液位条**：鼠标悬停海吸管时，`TooltipFactory.GetBarValue(Pickupable)` 后缀把进度条改为海吸管水量百分比（水量 < 1 时显示 0，否则为 `waterValue / 100`，范围 0–1）。
- **补水芯片（被动）**：把补水芯片装备到芯片槽后，只要玩家在水下，就会为所有已登记的 `Straw` 每秒增加 `RefillerChipRegenerationRate` 点水量（最高 100），默认 0.05/秒（从 0 充满约 33 分 20 秒）。不在水下或未装备芯片时不补水。
- **物理碰撞**：海吸管在物品栏/容器中（有父物体）时关闭 `Rigidbody.detectCollisions`，丢到世界里（无父物体）时恢复碰撞。

### 配置项（Nautilus Mods 选项 / `BepInEx/config/SeaStraw/config.json`）

菜单标题：`SeaStraw`（中文显示「海吸管」）。配置文件为 Nautilus `ConfigFile`（JSON），字段名即配置键：

| 配置键（JSON 字段） | 选项标签（英 → 中） | 默认值 | 范围 | 步长 | 显示格式 | 说明 |
|---|---|---|---|---|---|---|
| `SeaStrawRegenerationRate` | `SeaStraw regeneration rate` → 海吸管补水速率 | `1.5` | `1.0`–`2.0` | `0.1` | `{0:F1}` | 手持海吸管在水下按住鼠标右键时，每秒恢复的水量 |
| `RefillerChipRegenerationRate` | `RefillerChip regeneration rate` → 补水芯片补水速率 | `0.05` | `0.05`–`1.0` | `0.01` | `{0:F2}` | 水下装备补水芯片时，每根海吸管每秒恢复的水量 |
| `Consume` | `Consume` → 单次饮水量 | `12` | `1`–`100` | 默认 `0.05`（上游未指定） | 默认 `{0:F0}`（上游未指定） | 每次饮用海吸管可喝到的最大水量（内部为浮点） |

- 修改后实时生效（每次补水/饮用都直接读取 `SeaStraw.Config` 当前值，无需重启）。
- 选项标签与悬停提示均通过 `LabelLanguageId` / 语言文件 key 汉化；中文文本在 `language/Chinese (Simplified).json`，`English.json` 为同键英文对照表。
- 配置文件路径沿用上游 Nautilus 默认：`BepInEx/config/SeaStraw/config.json`（字段名与上游一致，旧配置可直接沿用）。

## 修掉的 bug / 清理

| 类别 | 现象 | 根因 | 本版改法 |
|---|---|---|---|
| **遍历中修改列表** | 装备补水芯片时，若有海吸管被销毁变为 `null`，`Update` 抛出 `InvalidOperationException: Collection was modified`，该帧及之后的补水逻辑中断 | `Refiller.Update` 用 `foreach` 遍历 `Straws` 时直接 `Straws.Remove(straw)` | 改为倒序 `for` 循环，遇 `straw == null` 用 `RemoveAt(i)` 移除，其余调用 `RefillSlow()` |
| **空引用 / 生命周期** | 海吸管在 `Player` 的 `Refiller.Start()` 之前 `Awake`（或切换存档/场景后旧 `Refiller` 仍在）时，`Straw.Awake` 里 `Refiller.Main.Straws.Add(this)` 可能 `NullReferenceException` 或加入已废弃的静态实例 | `Refiller.Main` 与 `Straws` 在 `Start()` 才初始化；静态 `Main` 从不在销毁时清理 | `Straws` 改为字段初始化、`Main = this` 移到 `Refiller.Awake()`；`Refiller.OnDestroy` 仅在 `Main == this` 时清空；`Straw.Awake` 增加 `Main != null && Main.Straws != null` 判断；`Refiller.Start` / `GetEquipped` 对 `Inventory.main` / `equipment` 判空 |
| **基类调用与反编译陷阱** | 反编译产物为 `((PlayerTool)this).Awake()`，在 C# 里会按虚调用编译成 `callvirt`，重编译后变成无限递归 → `StackOverflow` 硬崩 | ILSpy 把 `base.Awake()` 的非虚 `call` 输出成了强制转换调用 | 改为 `base.Awake()`，并用 `ilspycmd -il` 确认新 DLL 为 `call instance void PlayerTool::Awake()`（非 `callvirt`） |
| **补丁健壮性** | 任一 Harmony 补丁应用失败会因 `PatchAll` 抛异常而拖垮整个插件；`Survival.Eat` 前缀或 `TooltipFactory.GetBarValue` 后缀内部异常会冒泡到游戏调用处 | 上游 `Harmony.PatchAll(...)` 无 `try/catch`；前缀/后缀无保护 | 改为按 `[HarmonyPatch]` 类逐个 `CreateClassProcessor(type).Patch()` 并各自 `try/catch` 记 Error；两个补丁内部各加 `try/catch`（`Survival.Eat` 前缀异常时回退 `return true` 交还原版；后缀异常只记 Warning）；`SeaStrawPrefab` / `RefillerChipPrefab` 注册也各自 `try/catch` |
| **反编译归一化 / 空值保护** | 反编译产物含 `ref`（实为 `out`）、`((PrefabInfo)(ref info)).TechType`、枚举数值字面量 `(TechType)4501` / `(EquipmentType)7` 等、以及多处未判空的组件访问 | ILSpy 输出与 publicized 风格 | `TryGetComponent` 改 `out`；`PrefabInfo` 属性直接初始化（无需强制 ref 转换）；枚举全部改回枚举名（`TechType.DisinfectedWater`、`ComputerChip`、`MapRoomHUDChip`、`EquipmentType.Chip`、`CraftTree.Type.Fabricator` 等）；`Straw` 对 `Eatable` / `Rigidbody` / `Player.main`、`StrawTool` 对 `Player.main` / `Straw` / `Survival` 增加判空，`Survival` 取不到时在 `OnRightHandDown` 延迟重取 |
| **性能微调** | 没有海吸管或未装备芯片时 `Refiller.Update` 每帧仍去查芯片槽 | 每帧先 `GetEquipped()` | `Straws.Count == 0` 时直接返回；`GetEquipped()` 内把 `RefillerChipPrefab.Info.TechType` 提到循环外，避免每槽重复读结构体 |
| **版本检测 / 刷屏日志** | 上游**没有**版本检测、游戏/模组版本比较、网络请求或刷屏日志；全部日志只有 `Awake` 末尾一条 `Logger.LogInfo("Plugin loaded.")` | — | 无版本检测可移除；仅保留一条启动日志（改为 `SeaStraw loaded.`），新增的日志仅限注册/补丁失败 Error、语言文件读取失败 Warning、补丁内部异常 Warning，不产生每帧日志 |

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 修复 | `Refiller.Update` 在 `foreach` 中 `Remove`；`Refiller.Main`/`Straws` 在 `Start` 初始化且静态引用不清理；`PatchAll` 无保护；前缀/后缀无异常保护 | 见上表逐项修复，行为基线（配方、数值、补水/饮用公式、解锁、动画、碰撞、物品栏液位条）保持不变 |
| 补丁注册 | `Harmony.PatchAll(Assembly.GetExecutingAssembly())` | 按补丁类逐个注册并 `try/catch`，补丁 class 与补丁目标不变（`Player.Awake` 前缀、`Survival.Eat` 前缀、`TooltipFactory.GetBarValue(Pickupable)` 后缀） |
| 日志 | 1 条 `Plugin loaded.` | 1 条 `SeaStraw loaded.`；失败路径才有额外 Error/Warning |
| 本地化 | 无语言文件，选项/物品只有英文 | 新增 `language/Chinese (Simplified).json` 与 `English.json`（键一致，各 11 条）；`Localization.Register()` 在 `Awake` 调用，注册除 `English.json` 外的语言文件（`Chinese (Simplified)`）到 Nautilus `LanguageHandler.RegisterLocalization`；Config 的三个滑块加 `LabelLanguageId` / `Tooltip` / `TooltipLanguageId`；`Localization.cs` 为新增辅助类 |
| 配置 | Nautilus `ConfigFile` + `[Menu]` / `[Slider]`，3 个滑块默认值与范围见上 | 字段名、默认值、范围、步长、格式、菜单标题、配置文件路径完全不变；仅补充中文标签与提示，不新增配置项 |
| 版本号 / 依赖 / GUID | GUID `SeaStraw`，版本 `1.0.0`，硬依赖 Nautilus（IL 还原：`com.snmodding.nautilus`，`DependencyFlags = 1`） | 一致：`[BepInPlugin("SeaStraw", "SeaStraw", "1.0.0")]`、HardDependency，csproj `<Version>1.0.0</Version>`、package.py `VERSION = "1.0.0"` |
| 反编译归一化 | 反编译产物 | `ref`→`out`、`PrefabInfo` 静态属性直接初始化、枚举数值恢复为枚举名；`StrawTool.Awake` 改 `base.Awake()` |

**没动的**（上游调好的行为与数值，没有证据需要改）：

- 两个物品的 TechType/ClassID（`seastraw` / `refillerchip`）、英文名与英文描述、图标、克隆模板、配方材料与制作时间、标签页路径、PDA 分类、解锁前置（`TechType.ComputerChip`，1 次扫描计数参数）。
- 海吸管装备槽 `EquipmentType.Hand` + `QuickSlotType.Selectable`，补水芯片 `EquipmentType.Chip`；海吸管手持动画沿用 `knife`。
- 水量公式：`Refill()` 使用 `SeaStrawRegenerationRate * Time.deltaTime`，`RefillSlow()` 使用 `RefillerChipRegenerationRate * Time.deltaTime`，均 `Clamp(0, 100)` 且仅在水下生效；`GetWaterToDrink()` 取 `min(waterValue, Consume)`；`Survival.Eat` 前缀按 `100 - water` 与 `waterToDrink` 的较小量扣海吸管、按 `waterToDrink` 补玩家并 Clamp 到 100；`waterPercentage = waterValue < 1 ? 0 : waterValue / 100`。
- `Survival.Eat` 前缀返回 `false`（不消耗海吸管、由模组自行加水）、低于 20 水分时播放 `vitalsOkNotification`、触发 `onDrink.Trigger(...)` 与 `GoalManager.main.OnCustomGoalEvent("Drink_Something")`。
- `Straw.OnEnable` / `OnDisable` 依据是否有父物体切换 `Rigidbody.detectCollisions`。
- 上游的设计局限保持原样（见下方"已知局限"），未擅自改功能。

## 已知局限 / 存疑

- **水量不持久化**：上游 `Straw.waterValue` 是普通 `public float` 字段、没有 `[SerializeField]`/存档序列化；`Awake` 每次都把 `waterValue` 归零。因此读档、重进游戏或重新生成海吸管后水量回到 0，需要重新补水。本版按最小改动保留。
- **补水芯片的描述与实现范围**：物品描述写 "every SeaStraw in your inventory"，但实现是给所有已 `Awake` 并登记到 `Refiller.Straws` 的海吸管补水（同一场景里丢在地上的海吸管实例如果未销毁也会被补水；首次读档时若背包物品未走 `Awake`，需拿出/装备一次后才登记）。上游逻辑未改。
- **仅编译与静态验证**：按任务要求未部署到游戏目录、未实机运行；已通过 `ilspycmd -l c` 对比业务类型、`ilspycmd -il` 核对 `base.Awake()` 为 `call`，并以真实游戏程序集 + Nautilus 重新编译 0 错误 0 警告。进入游戏后建议确认：Fabricator 的 `Survival/Water` 出现海吸管、`Personal/Equipment` 出现补水芯片；解锁 ComputerChip 后两者蓝图解锁；水下右键充能/补水、离水右键饮水、芯片槽装备补水芯片后缓慢自动补水；Mods 页「海吸管」标题与三个滑块标签/提示为中文。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖：`CustomPrefab` / `CloneTemplate` / 配方与解锁 Gadget / `ConfigFile` 与 `[Menu]`/`[Slider]` Mods 选项 / `LanguageHandler`）
- 游戏本体程序集：`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine`、`UnityEngine.CoreModule`、`UnityEngine.PhysicsModule`、`Unity.Addressables`、`Unity.ResourceManager`、`Newtonsoft.Json`（csproj 仅编译期引用，`Private=false`，不随包分发）

## 目录

- `src/SeaStraw/`：源码与工程
  - `SeaStraw.csproj`：net472 工程（引用真实游戏程序集与 Nautilus）
  - `SeaStraw.cs`：插件入口（读取语言包、注册两个物品、逐类应用 Harmony 补丁）
  - `Config.cs`：Nautilus `ConfigFile`（`[Menu("SeaStraw")]`，3 个滑块）
  - `PluginInfo.cs`：GUID / 名称 / 版本常量
  - `Localization.cs`：`language/*.json` 注册（跳过 `English.json`）
  - `Items/SeaStrawPrefab.cs`：海吸管物品注册（克隆消毒水、改预制体、配方、解锁、装备槽）
  - `Items/RefillerChipPrefab.cs`：补水芯片物品注册（克隆地图室 HUD 芯片、配方、解锁、芯片槽）
  - `Items/Straw.cs`：海吸管组件（水量、补水、饮用、液位同步、碰撞切换）
  - `Items/StrawTool.cs`：手持工具逻辑（水下按住右键补水、离水右键饮用、动画名）
  - `Items/Refiller.cs`：玩家身上的补水芯片驱动组件（每帧检测芯片槽并缓慢补水）
  - `Items/RefillerChipPatches.cs`：`Player.Awake` 前缀挂载 `Refiller`
  - `Items/SeaStrawPatches.cs`：`Survival.Eat` 前缀与 `TooltipFactory.GetBarValue` 后缀
  - `language/Chinese (Simplified).json`、`language/English.json`：物品名/提示、菜单标题、三个选项标签与提示
- `work/`：`package.py`；`original/`（上游 DLL，不入库）、`decompiled/`（上游反编译，不入库）、`new_decompiled/`、`t1.txt` / `t2.txt`（新旧类型清单对比，不入库）、`out/`（打包暂存）

## 类型对比

`ilspycmd -l c` 旧/新对比（`work/t1.txt` / `work/t2.txt`）：

- 旧版独有：仅编译器 polyfill（`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Runtime.Versioning.RequiresPreviewFeaturesAttribute`、`System.Index/Range` 辅助类），均为上游用新版编译器/netstandard2.0 生成的特性类型，不是业务类型。
- 新版独有：`SeaStraw.Localization`（本地化辅助类）；另有 .NET Framework 编译器生成的 `Microsoft.CodeAnalysis.EmbeddedAttribute`、`System.Runtime.CompilerServices.RefSafetyRulesAttribute`。
- 业务类型一一对应：`SeaStraw.SeaStraw`、`SeaStraw.Config`、`SeaStraw.PluginInfo`、`SeaStraw.Items.SeaStrawPrefab`（含嵌套 `<>c`）、`SeaStraw.Items.RefillerChipPrefab`、`SeaStraw.Items.Straw`、`SeaStraw.Items.StrawTool`、`SeaStraw.Items.Refiller`、`SeaStraw.Items.SeaStrawPatches`、`SeaStraw.Items.RefillerChipPatches`。

## 构建与打包产物

- 构建：`DOTNET_ROOT=D:/TOOL/.NET DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build SeaStraw.csproj -c Release` → **0 个警告，0 个错误**（`src/SeaStraw/bin/Build/SeaStraw.dll`，15,872 字节）。
- 打包：`python work/package.py` → `release/海吸管_Nautilus_v1.0.0.zip`（9,498 字节），zip 内结构：
  - `SeaStraw/SeaStraw.dll`
  - `SeaStraw/language/Chinese (Simplified).json`
  - `SeaStraw/language/English.json`
  - `SeaStraw/LICENSE.txt`
