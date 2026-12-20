# Improved Grav Trap（强化重力陷阱）

《深海迷航》模组：新增可制造的 **强化重力陷阱（Enhanced Grav Trap）**。它克隆原版重力陷阱，但范围更大、引力更强、可吸引的物体更多，并且自带可自动拾取物品的储物空间（默认 6×6），还能在「全部 / 生物 / 资源 / 蛋」几组允许吸引类型之间切换。

> 来源：反编译自 Nexus 成品 `Enhanced Grav Trap 1.4.3` 压缩包内的 `ImprovedGravTrap.dll`，按真实游戏程序集（`Assembly-CSharp`、`Assembly-CSharp-firstpass`、BepInEx、Nautilus）重新编译。  
> 作者：Indigocoder（据插件命名空间 / 原包署名）；版本 **1.4.4**（上游 1.4.3 + 修复）；程序集 `ImprovedGravTrap.dll`；插件 GUID `Indigocoder.ImprovedGravTrap`。  
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖）。  
> 不兼容：`GravTrapStorage`（`[BepInIncompatibility("GravTrapStorage")]`）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── ImprovedGravTrap/
    ├── ImprovedGravTrap.dll
    ├── Assets/
    │   └── EnhancedGravTrap.png
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

前置：**Nautilus**（以及 BepInEx）。插件目录内没有任何 `Configurations/*.json`；配置文件由 BepInEx 生成在 `BepInEx/config/`：

- `BepInEx/config/Indigocoder.ImprovedGravTrap.cfg` —— BepInEx 配置项（与下文选项表一一对应）
- `BepInEx/config/ImprovedGravTrap.json` —— 允许吸引类型列表（首次读档自动生成，可手工编辑；丢失 / 为空 / 损坏时会自动重建）

## 玩法与参数

### 物品

| 项 | 值 |
|---|---|
| TechType / ClassID | `EnhancedGravSphere` |
| 名称 | 强化重力陷阱（英文 `Enhanced Grav Trap`） |
| 描述 | 比原版更好用的重力陷阱！（`It's a better grav trap!`） |
| 克隆模板 | 原版重力陷阱 `TechType.Gravsphere`（758） |
| 物品栏尺寸 | 2×2 |
| 装备槽 | 手部（`EquipmentType.Hand`） |
| 储物子物体 ClassID | `EnhancedGravTrapStorage`（默认 6×6=36 格） |
| 信标 | 默认 `PingType.Beacon`（信标），可在选项中改类型 |
| 外观 | 原版重力陷阱模型重着色为青色 `RGB(0.2157, 0.6980, 0.8314)` |
| 其他 | `LiveMixin.invincible = true`；`LargeWorldEntity.CellLevel.Global` |

### 解锁条件

- 通过 Nautilus `SetUnlock(TechType.Gravsphere, 1)` 挂在原版重力陷阱蓝图（`TechType.Gravsphere`）的分析条目上：**解锁原版重力陷阱蓝图后自动解锁强化重力陷阱**（原版蓝图通过扫描重力陷阱碎片 `GravSphereFragment` 获得）。
- 旧存档若已有原版重力陷阱蓝图，读档时通常会随 `KnownTech` 恢复触发分析条目；若未显示蓝图，可再扫描一次重力陷阱碎片，或用调试控制台 `item enhancedgravsphere` 直接获取物品。

### 制作位置与配方

- 制作站：**高级工作台 / 改造台**（`CraftTree.Type.Workbench`，PDA 分类 `TechGroup.Workbench` / `TechCategory.Workbench`），制作时间 5 秒，产出 1 个。
- 配方（与上游一致）：

| 材料 | 数量 |
|---|---|
| 重力陷阱（`Gravsphere`） | 1 |
| 聚苯胺（`Polyaniline`） | 2 |
| 高级接线套件（`AdvancedWiringKit`） | 1 |
| 电脑芯片（`ComputerChip`） | 1 |

### 操作方式

按键名为游戏内动作名（默认键位以玩家按键绑定为准）：

| 动作 | 按钮 | 效果 |
|---|---|---|
| 手持时启用/关闭 | `LeftHand` | 切换触发范围开/关（激活 / 停用重力陷阱；储物已满时提示无法启动） |
| 手持时部署 | `RightHand` | 提示「部署重力陷阱」（原版 `DropTool` 丢下/放置逻辑） |
| 打开储物 | `AltTool` | 靠近陷阱（≤ 储物打开距离）且未手持时打开陷阱储物；在物品栏/快捷栏悬停陷阱时也可开关储物 |
| 模式切换 | `Deconstruct` | 手持或靠近时切换允许吸引的类型（全部 / 生物 / 资源 / 蛋）；在物品栏/快捷栏悬停陷阱时同样可用 `Deconstruct` 切换 |
| 滚轮切换 | 鼠标滚轮 | 仅当选项「使用滚轮切换类型」开启时，在物品栏/快捷栏悬停陷阱的提示中可用 |
| 批量存入 | `AltTool` | 手持陷阱并把准星对准有储物空间的容器 / 海蛾号储物模块 / 海虾号 / 逃生舱时，把陷阱储物里的物品转移到目标储物中 |

### 机制说明

- 强化陷阱的触发球半径使用选项「强化重力陷阱范围」；引力上限使用「引力强度」；稳定质量阈值使用「最大稳定质量」；每帧最多处理的吸引物数量使用「强化重力陷阱最大吸引物数」。
- 被吸引的物体按当前允许类型列表过滤：`TechType.EscapePod` 与 `TechType.Player` 永远不吸引；其余只吸引列表中的 TechType。
- 距离陷阱 ≤ 拾取距离的被吸引物体，若带有 `Pickupable` 且陷阱储物有空位，会被放入储物；可破坏资源（`BreakableResource`）会先被击碎成资源。
- 特殊目标处理（与上游一致）：`SinkingGroundChunk` / 名称含 `TreaderShale` 视为 `ShaleChunk`；`GasPod` 附加/解除 `grabbedByPropCannon` 并在释放时重置引爆时间；`Crash` 被吸引时触发 `AttackLastTarget()`；`JeweledDiskPiece` 被吸引时质量设为 1、关闭重力并附加 `WorldForces`。

### 允许类型列表（`BepInEx/config/ImprovedGravTrap.json`）

首次读档生成 4 组列表，TechType 以枚举名序列化（与上游格式兼容，可直接编辑增删条目）：

| 列表名 | 条目数 | 说明 |
|---|---|---|
| `All` | 124 | 原生全部可吸引物品 / 生物 / 资源 / 碎片 / 蛋（含 `SeaTreaderPoop`、`StalkerTooth`） |
| `Creatures` | 27 | 各类小型生物（`Crash` 也在内，含 `PrecursorDroid`） |
| `Resources` | 38 | 矿物、加工材料、`GasPod`、`JeweledDiskPiece`、`SeaTreaderPoop` 等 |
| `Eggs` | 34 | 各类蛋与未发现状态的蛋（上游数据里 `CrashEgg` / `CrashEggUndiscovered` 在末尾重复一次，已原样保留） |

### 配置项（Mods 选项页 + cfg 键）

BepInEx cfg 段名：`Improved Grav Trap`；下述选项都会出现在 Nautilus 的 Mods 选项页（中文语言包已翻译标题、标签与 tooltip）。键名 = Mods 选项 ID 的后半段。

| cfg 键 | 默认值 | cfg 允许范围 | 选项页滑块范围 / 步长 | 说明 |
|---|---|---|---|---|
| `Use scroll wheel to advance types` | `false` | 开/关 | 开关 | 开启后在物品提示中用滚轮切换允许类型（配合 `Deconstruct` 也可切换） |
| `Enhanced grav trap range` | `30` | 17–40 | 17–40，步长 1 | 强化陷阱触发范围（球碰撞体半径） |
| `Attraction force` | `20` | 15–30 | 15–30，步长 1 | 替换原版引力上限 15（`Mathf.Clamp` 最大值） |
| `Max mass stable` | `150` | 15–200 | 15–200，步长 1 | 替换原版「物体质量 > 15 时对陷阱施加反作用力」的阈值 |
| `Enhanced grav trap max objects` | `20` | 12–30 | 12–30，步长 1 | 强化陷阱每帧最多处理的吸引物数量（原版 12） |
| `Enhanced grav trap storage width` | `6` | 2–20 | 2–20，步长 1 | 陷阱储物宽度（格）；**需要重启游戏**（新建/重新生成的陷阱生效） |
| `Enhanced grav trap storage height` | `6` | 2–30 | 2–30，步长 1 | 陷阱储物高度（格）；**需要重启游戏** |
| `Storage open distance` | `4` | 3–12 | 2–6，步长 0.5 | 不手持时离陷阱多近可以按 `AltTool` 打开储物（滑块范围沿用上游 2–6，cfg 允许 3–12） |
| `Enhanced grav trap pickup distance` | `5` | 2–10 | 2–10，步长 1 | 被吸引物品距陷阱多近会被自动拾取进储物 |
| `The beacon type of the enhanced grav trap` | `Beacon` | `PingType` 枚举名 | 下拉选择 10 项 | 陷阱信标类型，可选：`Lifepod`、`Seamoth`、`Cyclops`、`Exosuit`、`Rocket`、`Beacon`、`Signal`、`MapRoomCamera`、`Sunbeam`、`ControlRoom`；**需要重启游戏** |

隐藏配置项（不在 Mods 页面显示）：

| cfg 键 | 默认值 | 说明 |
|---|---|---|
| `First time using version 1.1.5?` | `true` | 首次使用的旧存档提醒标记；显示一次提醒后写回 `false` |

## 与上游 1.4.3 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 基线 | 成品 DLL（publicized 程序集编译） | 同程序集名 `ImprovedGravTrap`、同 GUID `Indigocoder.ImprovedGravTrap`、同版本 1.4.3、同 TechType `EnhancedGravSphere`、同储物 ClassID `EnhancedGravTrapStorage` |
| 真实程序集访问 | 直接访问 `Gravsphere.attractableList`、`AddAttractable`、`DeactivatePads`、`StorageContainer.open`、`OnClosePDA`、`PDA.onCloseCallback`、`QuickSlots.SetAnimationState`、`GasPod.detonated` / `grabbedByPropCannon` / `PrepareDetonationTime`、`TooltipFactory.WriteDescription` / `WriteAction` 等私有成员 | 全部改走 `GameAccess` 里缓存的 Harmony `FieldRefAccess` / `AccessTools.Method`；`UniqueIdentifier.classId` 改用公开属性 `ClassId`；`ItemsContainer._items` 改用公开 `GetItemTypes()` / `GetItems()`；`IsTechTypeAllowed` 改用 Nautilus `StorageHelperExtensions.GetAllowedTechTypes`；`HandReticle.textUse*` 改用公开 `SetTextRaw` |
| 版本检测 / 日志清理 | 存在 3 个未使用常量 `myGUID` / `pluginName` / `versionString`；加载日志带版本号；`SaveManager.SaveToJson` 里 `Console.WriteLine`；每次向容器转移物品都 `LogInfo("Target container = ...")` | 删除 3 个死常量；加载日志改为 `Improved Grav Trap loaded.`；删除 `Console.WriteLine` 与每次转移的 `LogInfo`；保留必要的加载、语言文件错误、COI 失败、补丁失败、配置损坏日志 |
| 旧存档提醒刷屏 | `CheckFirstUse` 协程每 2 秒调用一次 `ErrorMessage.AddError`，共 10 次（持续约 20 秒） | 改为只提示 **1 次** 并写入本地化文本，随后立即把 `FirstTime1_1_5` 置 `false` |
| 模式索引 bug | `techTypeListIndex` setter 用 `value % Count`，传入负值（滚轮回滚等）会得到 `-1`，后续 `AllowedTypes[-1]` 越界；两个调用点各自手写取模补丁 | setter 归一化为 `((value % count) + count) % count`；`HandleModeAdvancing` 与工具提示直接做加减交给 setter 处理，不再会越界 |
| 配置 / 列表健壮性 | `AllowedTypes` 为空或 `ImprovedGravTrap.json` 解析失败时：读档任务抛异常、`% 0` / 空引用；`GetCurrentListName` 直接下标访问 | 读列表加 `try/catch`，解析失败或空列表时重建默认数据；所有访问点判空；`GetCurrentListName` 提供 `All` 回退 |
| 空引用保护 | `ChildObjectIdentifier` 失败分支打印错误后仍对其 `gameObject` 调用 `EnsureComponent<PickupableStorage>`；`IngameMenu.main` / 储物组件 / `models` 子节点 / `Rigidbody` 等若干路径未判空 | COI 存在时才添加 `PickupableStorage`；补上上述判空，避免异常刷屏或打断逻辑 |
| 补丁保护 | `harmony.PatchAll()` 裸调；转译器找不到匹配指令时无保护 | `PatchAll` 包 `try/catch` 记录错误；两个转译器匹配失败时返回原指令序列，原版逻辑继续运行 |
| 性能 | `HandleStorageDeposition` 每帧用 LINQ 分配多个列表；`GetComponentsInChildren<StorageContainer>(true).Where(...).ToList()` + 二次 LINQ；每帧通过 `GetComponent` 找 `GravTrapObjectsType`；反射访问私有成员 | 改写为普通循环（仅在目标实体确实带有 `StorageContainer` 时才读取自身储物内容）；缓存 `GravTrapObjectsType`；私有成员访问器全部静态缓存（`FieldRefAccess` 相当于直接字段访问） |
| 汉化 | 仅英文硬编码文本与 Nautilus 英文选项 | 新增 `Localization.cs` 注册 `language/` 下的非 English 语言包；新增 `language/Chinese (Simplified).json` 与 `language/English.json`（键完全一致 52 条；`English.json` 不注册给 Nautilus）；物品名、Tooltip、信标名、储物名、手部提示、错误消息、旧存档提醒、Mods 选项标题 / 标签 / tooltip / 中文信标选项名全部中文化；C# 源码无中文字符串 |
| 选项页 | Nautilus `ToModToggleOption` / `ToModSliderOption` / `ToModChoiceOption` 自动生成，中文环境下菜单与选项为英文，信标下拉为枚举名 | `GravTrap_ModOptions` 重写 `BuildModOptions`，每次打开页面按当前语言重建（同仓库其它模组做法）；选项 ID、cfg 键、默认值、范围、步长、格式与上游一致；信标下拉改用 `ModChoiceOption<string>` 显示中文名称，选中后仍写回 `ConfigEntry<PingType>`（cfg 值仍是 `Beacon` 等枚举名） |
| 依赖声明 | 已声明 `[BepInDependency("com.snmodding.nautilus")]` 与 `[BepInIncompatibility("GravTrapStorage")]` | 保持不变 |

**没动的**：

- 物品 ClassID / 名称 / 描述 / 贴图 / 2×2 尺寸 / 手部装备槽 / 克隆模板 `TechType.Gravsphere` / 外观颜色 / 无敌 / `Global` 单元格级别。
- 配方材料、数量、制作站 `CraftTree.Type.Workbench`、制作时间 5 秒、PDA 分类、解锁方式 `SetUnlock(TechType.Gravsphere, 1)`。
- `ApplyGravitation` 与 `OnTriggerEnter` 两个转译器的 IL 改写逻辑（含上游无条件 NOP 掉 `attractableList.Count < 12` 检查的行为、转译器匹配的常量 `Ldc_R4 15` / `Ldc_I4_S` 与 `attractableList` 字段名）。
- 全部玩法数值默认值、随机/特殊物体处理、`AllowedTypes` 初始数据（含 `Eggs` 末尾重复的 `CrashEgg` 两项）与 JSON 格式（`CustomEnumConverter`）。
- `Storage open distance` 的选项页滑块范围沿用上游 2–6（cfg 可写 3–12）；`GravTrapStorageLoaded` 死字段与 `Chainloader` 检查；`IndigocoderLib.PiracyDetector` / `Utilities.PatchIfExists` 两个上游从未调用的公共辅助类型（保留以维持类型清单一致；`PiracyDetector` 未调用，不会产生检测或日志）。
- 每个 PDA 关闭回调的注册方式（`EnhancedGravSphere.Start` 里往 `PDA.onCloseCallback` 追加关闭本地储物容器的委托）与 `StorageContainer` 打开/关闭流程，均沿用上游。

## 目录

- `src/ImprovedGravTrap/`：源码与工程
  - `ImprovedGravTrap.csproj`、`Properties/AssemblyInfo.cs`
  - `Main_Plugin.cs`、`EnhancedGravSphere.cs`、`GravTrap_ModOptions.cs`、`ImprovedTrap_Craftable.cs`、`SaveManager.cs`、`TechTypeList.cs`、`Extensions.cs`
  - `Localization.cs`、`GameAccess.cs`
  - `Monobehaviours/GravTrapObjectsType.cs`
  - `Patches/`：`GravTrap_Patches.cs`、`GUI_Patches.cs`、`ObjectType_Patches.cs`、`Pickupable_Patches.cs`、`StorageContainer_Patches.cs`
  - `IndigocoderLib/`：`ImageHelper.cs`、`PiracyDetector.cs`、`Utilities.cs`
  - `Assets/EnhancedGravTrap.png`、`language/English.json`、`language/Chinese (Simplified).json`
- `work/`：`package.py`；`original/` 为上游原包解压；`decompiled/` 为反编译产物；`t1.txt` / `t2.txt` 为旧/新类型清单（`work/` 下除 `package.py` 外均不入库）
