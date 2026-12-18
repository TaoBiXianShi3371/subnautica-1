# Increased Chunk Drops（更多掉落物）

《深海迷航》模组：敲碎石灰岩、砂岩、页岩等可破坏资源块时，在原版掉落之外额外掉落指定数量的矿物 / 资源。

- 英文名：Increased Chunk Drops
- 版本：2.0.1.1（沿用上游版本号）
- 作者：MrPurple6411
- 程序集：`IncreasedChunkDrops.dll`
- 插件 GUID：`IncreasedChunkDrops`
- 依赖：**BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus`，要求 ≥ `1.0.0.47`，硬依赖）
- 不兼容：`com.ahk1221.smlhelper`（`[BepInIncompatibility("com.ahk1221.smlhelper")]`）
- 仅加载于 `Subnautica.exe`
- 来源：反编译自 Nexus 成品 `Increased Chunk Drops-1131-2-0-1-1-1763046016.zip` 内的
  `plugins/IncreasedChunkDrops/IncreasedChunkDrops.dll`（版本 2.0.1.1，已是 BepInEx + Nautilus 版），
  并对照作者仓库 `MrPurple6411/My-Subnautica-Mods` 的 `IncreasedChunkDrops` 源码确认行为，按真实游戏程序集重新编译。

## 安装

把压缩包里的 `IncreasedChunkDrops/` 目录解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── IncreasedChunkDrops/
    ├── IncreasedChunkDrops.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

前置：**BepInEx 5.4.23+** 与 **Nautilus**。插件目录内没有任何配置文件；
配置由 Nautilus `ConfigFile` 保存在 `BepInEx/config/IncreasedChunkDrops/config.json`。

## 玩法与参数

- 作用对象：所有走 `BreakableResource.BreakIntoResources()` 的可破坏资源块（石灰岩 LimestoneOutcrop、
  砂岩 SandstoneOutcrop、页岩 ShaleOutcrop、玄武岩 / 黑曜石矿块等；包含使用该组件的模组矿块，只要它们没被
  其它模组改写）。没有新增物品、蓝图或解锁条件。
- 触发时机：在 `BreakableResource.BreakIntoResources` 的后缀（`[HarmonyPostfix]`，`[HarmonyPriority(Priority.Last)]`）
  中原版掉落逻辑执行完后触发；`__runOriginal == false` 时不执行。
- 额外掉落数量：每次敲碎资源块，在 `[额外掉落数量下限, 额外掉落数量上限]` 闭区间内随机取一个整数 N
  （`Random.Range(min, max + 1)`），额外生成 N 个物品。
  - 默认 `ExtraCount = 0`、`ExtraCountMax = 0` → **默认不增加任何掉落**（与上游一致，需在 Mods 选项里调整）。
  - 例：下限 1、上限 3 → 每次额外掉 1~3 个。
- 额外掉落的物品：使用该资源块自己的原版掉落表与概率——对每个额外物品最多尝试 `numChances` 次原版
  `BreakableResource.ChooseRandomResource()`（内部调用 `PlayerEntropy.CheckChance` 公平随机）；全部未命中时
  回退到 `defaultPrefabReference`（原版保底掉落）。不会带入其它资源。
- 生成方式：生成点为矿块位置 + 其局部上方向 × `verticalSpawnOffset`（原版默认 0.2m）；
  经 Addressables 异步实例化（`ForceValid().InstantiateAsync`），完成后 `LargeWorldEntity.Register`、
  `SetActive(true)`，并设置刚体：`isKinematic = false`、`maxDepenetrationVelocity = 0.5`、`maxAngularVelocity = 1`、
  随机扭矩 `Vector3.right * Random.Range(6f, 12f)`、沿矿块局部上方施加 `0.2` 的力。
- 改动立即生效：每次资源块碎裂时读取当前配置值，无需重启游戏。
- 解锁条件：不适用（本模组只改变既有资源块的掉落数量，不新增 TechType / 配方 / 蓝图）。
- 性能：只在资源块被敲碎时执行，没有每帧钩子；额外物品全部异步加载，反射只为私有方法解析一次并缓存委托。

## 配置项（Mods 选项页 / cfg 文件）

选项页标题：`Increased Chunk Drop Settings`（中文「掉落物数量设置」）。
配置文件 `BepInEx/config/IncreasedChunkDrops/config.json`（Nautilus `ConfigFile`，JSON 键 = 字段名）。

| Mods 选项标签（中文） | 英文原文 / JSON 键 | 类型 | 范围 | 步长 | 默认值 | 说明 |
|---|---|---|---|---|---|---|
| 额外掉落数量下限 | `Extra items min` / `ExtraCount` | 整数滑块 | 0–100 | 1 | `0` | 额外掉落数量的最小值 |
| 额外掉落数量上限 | `Extra items Max` / `ExtraCountMax` | 整数滑块 | 0–100 | 1 | `0` | 额外掉落数量的最大值（闭区间） |

- 两个滑块都对应 Nautilus `[Slider(..., 0f, 100f, Step = 1f)]`，可在游戏内 **选项 → 模组 → 掉落物数量设置** 修改，
  也可直接编辑 `config.json`。
- 配置文件手工改成异常值时做了兜底：下限先夹到 `[0, 100]`，上限夹到 `[下限, 100]`；
  合法范围（下限 ≤ 上限，均在 0–100）内行为与上游完全一致。
- 中文标签由外部语言包 `language/Chinese (Simplified).json` 提供（菜单标题与两个滑块标签）；
  `English.json` 只作键表，不会注册进 Nautilus 的 English 行，不影响英文与其他语言回退。

## 修掉的 bug / 清理

| # | 问题 | 根因 | 修法 |
|---|---|---|---|
| 1 | 用真实游戏程序集无法编译：上游直接调用 `BreakableResource.ChooseRandomResource()` | 上游用 publicized 的 `Assembly-CSharp` 编译，该方法在真实游戏里是 `private` | 用 `AccessTools.Method(typeof(BreakableResource), "ChooseRandomResource")` 解析一次并缓存为 `Func<BreakableResource, AssetReferenceGameObject>` 委托；解析失败时只记一次警告并回退 `defaultPrefabReference`（不再中断） |
| 2 | 额外掉落物被向下 / 向外猛推，离原点越远越夸张 | 上游回调里 `rigidbody.AddForce(position * 0.2f)` 把**世界坐标**当力向量：水下 `y < 0` 时力向下，水平方向推力随距原点距离线性增大，可能把矿石推进地形或推得很远 | 改为沿矿块局部上方向 `up * 0.2f`（与游戏原版 `BreakableResource.SpawnResourceFromPrefab` 的 `up * 0.1f` 方向语义一致），保留上游的 0.2 力大小与 6–12 扭矩 |
| 3 | 手改 cfg 为负值或 `ExtraCount > ExtraCountMax` 时范围未校验 | 直接 `Random.Range(ExtraCount, ExtraCountMax + 1)`；Unity 对 `max <= min` 直接返回 min，负 `min` 会让循环跳过或行为不直观 | 计算前把下限夹到 `[0,100]`、上限夹到 `[下限,100]`；合法配置行为不变（`min=3,max=0` 仍等价于只掉 3 个） |
| 4 | 补丁注册无异常保护；`__instance` / 结果刚体判空不完整 | 上游 `Harmony.CreateAndPatchAll(...)` 未包 try/catch，且任一类补丁失败会拖累其它补丁；回调只判了结果 GameObject | 按 `[HarmonyPatch]` 类逐个 `CreateClassProcessor(type).Patch()` 并各自 try/catch，失败只记录错误、其它补丁继续生效；补 `__instance == null` 判空，异步回调用 `AsyncOperationStatus.Succeeded` 代替魔数 `(int)task.Status == 1` |
| 5 | Mods 选项页全是英文 | 上游 `[Menu]` / `[Slider]` 只有英文文案，无语言包 | 新增 `language/English.json` + `language/Chinese (Simplified).json` 和 `AddHeading` / `AddSliderOption` 前缀翻译（显式指定 11 参重载签名），按当前语言懒加载，未命中回退原文；C# 源码无中文 |
| 6 | 日志 / 版本检测清理 | 上游 2.0.1.1 本身没有版本检测、没有 `LogInfo`/`LogDebug`/`Debug.Log` 刷屏 | 未引入任何版本检测；只保留 1 行启动日志 `Increased Chunk Drops loaded.`、首次读取语言包时 1 行 `Loaded <语言> options text (N entries)`，以及异常时的 Warning/Error |

## 与上游的差异

| 类别 | 上游 2.0.1.1（成品 DLL） | 本版 |
|---|---|---|
| 框架 / 插件信息 | BepInEx + Nautilus；GUID `IncreasedChunkDrops`、名 `Increased Chunk Drops`、版本 `2.0.1.1`；`[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]`、`[BepInIncompatibility("com.ahk1221.smlhelper")]`、`[BepInProcess("Subnautica.exe")]` | 相同 |
| 配置类与文件 | Nautilus `ConfigFile` 子类 `IncreasedChunkDrops.Configuration.SMLConfig`，`[Menu("Increased Chunk Drop Settings")]`，字段 `ExtraCount` / `ExtraCountMax`（滑块 0–100 步长 1，默认 0 / 0） | 相同类名、字段、属性、范围、默认值与 Nautilus 配置路径；新增异常值 clamp 兜底 |
| 补丁目标 | `BreakableResource.BreakIntoResources` Postfix，`HarmonyPriority(0)`（`Priority.Last`），读取 `__runOriginal` | 相同目标、后缀、优先级与 `__runOriginal` 判定 |
| 私有方法调用 | 直接调用 publicized 的 private `ChooseRandomResource()` | `AccessTools` 缓存委托调用，失败一次性警告并回退默认掉落 |
| 额外掉落算法 | 随机区间 `Range(min, max+1)`；每件最多试 `numChances` 次 `ChooseRandomResource()`，否则 `defaultPrefabReference` | 相同算法与概率、回退逻辑；数值前做范围夹取 |
| 生成物理 | 扭矩 `Vector3.right * Random.Range(6f,12f)`；`AddForce(position * 0.2f)` | 扭矩相同；力改为 `up * 0.2f`（修复世界坐标当力向量的 bug） |
| 异步回调 | 内联匿名回调，`(int)task.Status == 1` | 静态方法 `OnResourceSpawned(task, up)`，`AsyncOperationStatus.Succeeded`，判空逻辑与上游一致 |
| Harmony 注册与日志 | `Harmony.CreateAndPatchAll` 无保护；除异常外无日志 | 逐类 patch + try/catch；1 行启动日志 + 1 行语言包加载日志，异常才 Warning/Error |
| 本地化 | 全英文硬编码选项 | `language/English.json` + `language/Chinese (Simplified).json` + `AddHeading` / `AddSliderOption` 前缀翻译 |

**没动的**：插件 GUID / 名称 / 版本号 2.0.1.1；程序集名 `IncreasedChunkDrops`；Nautilus 依赖声明与不兼容声明；
`SMLConfig` 菜单名、滑块标签英文原文、范围 0–100、步长 1、默认 0 / 0；配置文件路径与 JSON 键名；
`BreakableResource.BreakIntoResources` 目标与 `Priority.Last`；额外掉落的随机次数、掉落表选择、`defaultPrefabReference` 回退；
`verticalSpawnOffset`；`ForceValid().InstantiateAsync(position, Quaternion.identity, null)`；`LargeWorldEntity.Register` + `SetActive(true)`；
刚体 `isKinematic=false`、`maxDepenetrationVelocity=0.5`、`maxAngularVelocity=1`、扭矩 6–12（为什么：行为基线 = 上游 DLL，只修明确的 bug）。

**已知限制 / 说明**：
- 默认 0 / 0 与上游一致：全新安装不会增加掉落，需要玩家自行在 Mods 页把上限 / 下限调大。
- 额外掉落的概率沿用上游的 `numChances` 次重试逻辑（会多次调用 `PlayerEntropy.CheckChance`），为保持与上游 DLL 行为一致未改动。
- 与 Ramune 的自定义矿块（Custom Outcrops）等第三方矿块：本版与上游 2.0.1.1 DLL 一样对所有 `BreakableResource` 生效，未额外加兼容排除。

## 目录

- `src/IncreasedChunkDrops/`：源码与 csproj
  - `Main.cs`：插件入口（GUID / 版本 / Nautilus 注册 / 逐类 Harmony 打补丁）
  - `MyPluginInfo.cs`：GUID / 名称 / 版本常量
  - `Configuration/SMLConfig.cs`：Nautilus 配置类（两个滑块）
  - `Patches/BreakableResource_BreakIntoResources_Patch.cs`：掉落增加逻辑
  - `Patches/OptionsLocalization.cs`：Mods 选项标题 / 滑块标签翻译补丁
  - `Localization.cs`：读取 `language/<当前语言>.json`
  - `language/English.json`、`language/Chinese (Simplified).json`
  - `Properties/AssemblyInfo.cs`
- `work/package.py`：打包 `DLL + language + LICENSE.txt`，输出到 `release/更多掉落物_Nautilus_v2.0.1.1.zip`
- `work/original/`：上游原包解压（不入库）；`work/decompiled/`、`work/decompiled_new/`、`work/nautilus_src/`：反编译产物（不入库）；
  `work/t1.txt` / `work/t2.txt`：旧 / 新 DLL 类型清单对比（不入库）
