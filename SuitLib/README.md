# SuitLib（潜水服库 / 前置库）

给其它模组用的**潜水服 / 手套外观公共库**：让模组作者在不自建模型的前提下，把自定义的潜水服、潜水手套注册成「原版模型 + 替换贴图」，自动处理玩家换装时的模型显隐、贴图替换/恢复、防热/防辐射判定与净水服（Stillsuit）的产水参数。本库自身不添加物品、配方或资源，单独安装不会改变游戏内容；它是服装类模组（如 ArmorSuit、强化净水服等）的共享前置。

- 来源：反编译自 Nexus 成品包 `SuitLib 2.1.0 1381 2.1.0 2026-11-17T04-13Z tCsYGJCb6.zip` 中的 `SuitLib.dll`，参照作者 GitHub 源码（`Indigocoder1/Indigocoder_SubnauticaMods` → `SuitLib/`）核对逻辑，按真实游戏程序集（`Assembly-CSharp`、`Assembly-CSharp-firstpass`、`UnityEngine`、`BepInEx`、`0Harmony`、`Nautilus`）重新编译。
- 作者：Indigocoder。
- 程序集 / 插件名：`SuitLib.dll` / `SuitLib`；插件 GUID：`Indigocoder.SuitLib`。
- 版本：**2.1.0**（`BepInPlugin` 声明的版本；保持上游版本号）。
- 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖 `BepInDependency`）。目标是初代《深海迷航》（`Subnautica.exe`）。
- 本库没有可见 UI 文本、Mods 选项或语言文件；没有 `Assets/`、没有 `Configurations/*.json`、没有独立 cfg。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/SuitLib/
├── SuitLib.dll
├── LICENSE.txt
├── Json Files/       # 空目录：可放入额外的 JSON 服装/手套定义
└── Json Textures/    # 空目录：JSON 引用的贴图文件
```

前置：BepInEx 5（x64）、Nautilus。`Json Files/` 与 `Json Textures/` 会在首次启动时自动创建，成品包内已保留空目录。注意不含上游包里的 `SuitLib.pdb`。

## 公共 API 概览（namespaces / 签名与上游 2.1.0 一致）

### `SuitLib.API.ModdedSuitsManager`

| 成员 | 说明 |
|---|---|
| `enum VanillaModel { None=0, Dive=1, Radiation=2, Reinforced=3, WaterFiltration=4 }` | 借用的原版服装模型 |
| `[Flags] enum Modifications { None=0, Reinforced=1, Filtration=2 }` | 服装附加属性：防热（`Reinforced`）与过滤（`Filtration`，预留标志） |
| `class StillsuitValues(float stillsuitDeltaTimeReduction, float stillsuitWaterIncreaseMultiplier)` | 净水服参数：`readonly float stillsuitDeltaTimeReduction`（替换原版 `1800f` 的时间除数）、`float stillsuitWaterIncreaseMultiplier`（替换原版 `100f` 的倍率） |
| `static Dictionary<VanillaModel, TechType> suitModelTechTypes` | 模型 → 身体槽 TechType：`None→0`、`Dive→0`、`Radiation→519`（`RadiationSuit`）、`Reinforced→522`（`ReinforcedDiveSuit`）、`WaterFiltration→808`（`WaterFiltrationSuit`）。可修改，JSON 服装按此表取 TechType |
| `static Dictionary<VanillaModel, TechType> gloveModelTechTypes` | 模型 → 手套槽 TechType：`None→0`、`Dive→0`、`Radiation→521`（`RadiationGloves`）、`Reinforced→529`（`ReinforcedGloves`）；无 `WaterFiltration` 手套 |
| `static event Action<TechType> onSuitEquippedChanged` | 玩家身体槽装备变化后触发（传当前身体槽 TechType） |
| `static event Action<TechType> onGlovesEquippedChanged` | 玩家手套槽装备变化后触发（传当前手套槽 TechType） |
| `AddModdedSuit(ModdedSuit)` / `AddModdedSuits(List<ModdedSuit>)` | 注册自定义服装 |
| `AddModdedGloves(ModdedGloves)` / `AddModdedGloves(List<ModdedGloves>)` | 注册自定义手套 |
| 内部列表 `ModdedSuitsList` / `ModdedGlovesList` | 与上游字段名一致（`internal`，反射兼容） |

### `SuitLib.API.ModdedSuit`

构造：

- `ModdedSuit(Dictionary<string, Texture2D> suitReplacementTexturePropertyPairs, Dictionary<string, Texture2D> armReplacementTexturePropertyPairs, VanillaModel vanillaModel, TechType itemTechType, float tempValue = 15f)`
- `ModdedSuit(..., Modifications modifications, StillsuitValues stillsuitValues = null, float tempValue = 15f)`
- `ModdedSuit(ModdedSuit copyFrom)`

公开字段：`suitReplacementTexturePropertyPairs`（身体材质贴图）、`armsReplacementTexturePropertyPairs`（手臂材质贴图）、`vanillaModel`、`itemTechType`、`modifications`、`stillsuitValues`、`tempValue`（防热附加温度，默认 `15f`）、`jsonSuit`（JSON 载入标记）。

### `SuitLib.API.ModdedGloves`

构造：

- `ModdedGloves(Dictionary<string, Texture2D> replacementTexturePropertyPairs, VanillaModel vanillaModel, TechType itemTechType, float tempValue = 6f)`
- `ModdedGloves(..., Modifications modifications, StillsuitValues stillsuitValues = null, float tempValue = 6f)`
- `ModdedGloves(ModdedGloves copyFrom)`

公开字段：`replacementTexturePropertyPairs`、`vanillaModel`、`itemTechType`、`modifications`、`stillsuitValues`、`tempValue`（防热附加温度，默认 `6f`）、`jsonGloves`。

### `SuitLib.API.MaterialIndexManager`

材质槽索引重映射（默认：身体 `{0}` 适用 Dive / Radiation / Reinforced / WaterFiltration；手臂 `{1}` 适用这四种；手套 `{0}` 适用 Dive / Radiation / Reinforced）：

- `SetBodyTextureIndexRemap(VanillaModel model, int[] newIndices)`
- `SetArmTextureIndexRemap(VanillaModel model, int[] newIndices)`
- `SetGloveTextureIndexRemap(VanillaModel model, int[] newIndices)`

### `SuitLib.API.CacheHoldManager`（延迟原版贴图缓存）

`SuitLib` 第一次在 `Player.Start` 前缓存原版贴图；其它模组可登记「缓存锁」，等异步任务/条件完成后才开始读取原版贴图。

- `RegisterCacheHold(Func<IEnumerator> waitTask)`：缓存前先运行该协程并等它结束
- `RegisterCacheHold(Func<bool> waitTask)`：每帧轮询直到返回 `true`
- `RegisterCacheHold(object owner)` / `FreeCacheHold(object owner)`：按对象持有/释放（同一对象只算一个锁）
- 锁会在缓存初始化完成或返回主菜单时清空

### `SuitLib.API.TextureCacheManager`

- `RequestTextureCacheReset()`：重新初始化缓存（`Player.main` 为空时报错忽略）
- `ForceTextureCacheReset()`：忽略并清空当前所有锁，停止正在等待的初始化并立即重新缓存原版贴图（会打断其它模组的协程锁）

### `SuitLib.PrefabComponentAssigner`

- `EnsureStillsuitConfigured(ref GameObject prefab)`：给自定义 prefab 确保挂上 `Stillsuit` 并填入原版净水服的水瓶 prefab（`Main.WaterPrefab`；本库尚未异步加载完成时不会用 `null` 覆盖已有值）
- `[Obsolete] EnsureDeathrunComponent(ref GameObject prefab)`：空实现（上游注释：等 Deathrun API 发布后实现）

### 其它公开类型

- `SuitLib.TextureManagement.SceneLoadManager.OnSceneLoaded(Scene scene, LoadSceneMode loadMode)`：已注册到 `SceneManager.sceneLoaded` 的场景回调（返回主菜单时清空缓存锁）。
- `SuitLib.PluginInfo`：`PLUGIN_GUID = "Indigocoder.SuitLib"`、`PLUGIN_NAME = "SuitLib"`、`PLUGIN_VERSION = "2.1.0"`（见差异表）。

## 可调项与数值

本库没有 cfg 文件 / Mods 选项，所有可调项都是 API 字段或常量：

| 项 | 位置 | 默认值 | 说明 |
|---|---|---|---|
| 身体防热附加温度 | `ModdedSuit.tempValue` | `15f` | 生效条件：穿着该服装且 `modifications` 含 `Reinforced`；替换 `Player.UpdateReinforcedSuit` 中的 `15f` |
| 手套防热附加温度 | `ModdedGloves.tempValue` | `6f` | 同上，替换 `6f` |
| 净水服时间除数 | `StillsuitValues.stillsuitDeltaTimeReduction` | 未设置时为原版 `1800f` | 替换 `Stillsuit.IEquippable.UpdateEquipped` 中的 `1800f`；多件穿戴时取平均值，平均为 0 用原版值 |
| 净水服水量倍率 | `StillsuitValues.stillsuitWaterIncreaseMultiplier` | 未设置时为原版 `100f` | 替换同上方法中的 `100f`；多件取平均，为 0 用原版值 |
| 身体贴图材质槽 | `MaterialIndexManager.ModelBodyTexIndices` | 四种模型均 `{0}` | 可 `SetBodyTextureIndexRemap` 修改 |
| 手臂贴图材质槽 | `MaterialIndexManager.ModelArmTexIndices` | 四种模型均 `{1}` | 可 `SetArmTextureIndexRemap` 修改 |
| 手套贴图材质槽 | `MaterialIndexManager.ModelGloveTexIndices` | Dive / Radiation / Reinforced 均 `{0}` | 可 `SetGloveTextureIndexRemap` 修改 |
| 贴图加载格式 | `Main.AddModdedSuits/AddModdedGloves` | `TextureFormat.BC7`（25） | Nautilus `ImageUtils.LoadTextureFromFile` |
| 模型 → TechType | `ModdedSuitsManager.suitModelTechTypes` / `gloveModelTechTypes` | 见上表 | 可修改（JSON 定义依赖） |

## ModMessage 协议（Nautilus `ModMessageSystem`）

本库注册 inbox 地址 **`SuitLibrary`**（`ModInbox("SuitLibrary", acceptsGlobalMessages: false, acceptingAllMessages: true)`），并立即 `ReadAnyHeldMessages()`。实际代码监听的主题：

| subject | 参数 | 作用 |
|---|---|---|
| `RequestCacheHold` | 1 个参数：`Func<IEnumerator>` / `Func<bool>` / 任意 `object` | 对应 `CacheHoldManager.RegisterCacheHold` 三个重载；参数数量不是 1 或为 null 时忽略 |
| `FreeCacheHold` | 1 个参数：`object` | 对应 `CacheHoldManager.FreeCacheHold`；参数数量不是 1 或为 null 时忽略 |
| `RequestCacheReset` | 无（忽略多余参数） | 调用 `TextureCacheManager.RequestTextureCacheReset()` |
| `ForceCacheReset` | 无（忽略多余参数） | 调用 `TextureCacheManager.ForceTextureCacheReset()` |

> 注：上游 GitHub README 把前两个主题写成 `RegisterCacheHold` / `FreeCacheHold`、后两个写成 `RequestTextureCacheReset` / `ForceTextureCacheReset`，但 2.1.0 成品 DLL 实际注册的是上表四个字符串；本版以 DLL 行为为准保留。

## JSON 服装 / 手套（热加载）

把 `*.json` 放进插件目录的 `Json Files/`，贴图（PNG 等）放进 `Json Textures/`，启动时自动加载：

**服装 JSON**（字段名与 `JsonSuit` 一致）：

```json
[
  {
    "suitFileNamePairs": { "_MainTex": "MySuitBody.png", "_SpecTex": "MySuitBodySpec.png" },
    "armFileNamePairs": { "_MainTex": "MySuitArms.png" },
    "vanillaModel": 3,
    "modifications": 1,
    "stillsuitValues": null
  }
]
```

**手套 JSON**（字段名与 `JsonGloves` 一致）：

```json
[
  {
    "gloveTexturePairs": { "_MainTex": "MyGloves.png" },
    "vanillaModel": 3,
    "modifications": 1,
    "stillsuitValues": null
  }
]
```

- `vanillaModel`：`0` None、`1` Dive（默认潜水服，TechType 0）、`2` Radiation（辐射服）、`3` Reinforced（强化潜水服）、`4` WaterFiltration（净水服，仅服装）。
- `modifications`：`0` 无、`1` Reinforced、`2` Filtration、`3` 两者（Flags）。
- `stillsuitValues`：可选，`{ "stillsuitDeltaTimeReduction": 1800, "stillsuitWaterIncreaseMultiplier": 100 }`。
- 任一文件名（`suitFileNamePairs` / `gloveTexturePairs` 的值）包含 `example`（不区分大小写）时跳过该条，用于跳过示例 JSON。
- JSON 服装复用原版模型与对应 TechType（Dive 映射到 `0`），因此换装判定会按「当前身体/手套槽 TechType 是否等于某个已注册条目」匹配。

## 本次修复 / 清理

1. **JSON 示例条目会中断后续所有加载（修 bug）**
   - 现象：`Json Files/` 里只要有一条带 `example` 文件名的示例服装/手套，后面的 JSON 服装/手套全部不加载。
   - 根因：`Main.AddModdedSuits` / `AddModdedGloves` 检测到示例数据后用了 `break`（跳出外层 `foreach`）而不是 `continue`。
   - 改法：改为 `continue`，只跳过当前条目；手套警告文案由 "suit" 更正为 "gloves"。
2. **JSON 解析失败报错误导 / 异常中断（修 bug）**
   - 根因：`JsonLoader.LoadJson` 吞掉解析异常返回 `null`，`LoadJsons` 的 `AddRange(null)` 再抛 `ArgumentNullException`，日志只显示空对象错误；单条异常还会挡住后续文件。
   - 改法：`LoadJson` 不再吞异常；`LoadJsons` 在 `try/catch` 中逐文件加载，空结果跳过并打印真实错误信息；缺少目录直接返回空列表。
3. **净水服水量倍率字段永远不生效（修 bug）**
   - 现象：`StillsuitValues.stillsuitWaterIncreaseMultiplier` 无论填什么都对净水服产水没有影响。
   - 根因：`Stillsuit_Patches.GetDeltaMultiplier` 两处循环都误读了 `stillsuitDeltaTimeReduction`。
   - 改法：`GetDeltaMultiplier` 改读 `stillsuitWaterIncreaseMultiplier`（默认仍为 `100f`）；`GetDeltaTimeReduction` 保持 `stillsuitDeltaTimeReduction`（默认 `1800f`）。
4. **协程缓存锁从未真正执行（修 bug）**
   - 现象：`RegisterCacheHold(Func<IEnumerator>)` 注册的协程不会运行，只是空等。
   - 根因：`CacheHoldManager.WaitForHoldsAsync` 写成了 `yield return task;`（返回 `Func` 委托对象本身），没有调用 `task()`。
   - 改法：调用 `task()` 并 `yield return` 返回的 `IEnumerator`；遍历前对异步/同步任务列表做快照，避免等待期间登记或释放锁导致集合修改异常。
5. **存在任意 JSON 服装时原版贴图永不恢复 / 手套判定看了服装列表（修 bug）**
   - 根因：`PlayerTextureManager.UpdateSuitTextures` 与 `UpdateGloveTextures` 里只要列表里有任意 `jsonSuit == true` 就把 `wearingModded*` 强制设为 `true`（手套函数还遍历的是 `ModdedSuitsList`），导致脱下改装服装后不恢复原版贴图、残留改装贴图。
   - 改法：改为按当前实际穿戴的槽位 TechType 是否匹配已注册的 `ModdedSuit` / `ModdedGloves` 判定；无匹配时恢复原版缓存贴图。
6. **贴图缓存运行状态句柄错误（修 bug）**
   - 现象：无缓存锁、协程同步完成时 `_textureHoldCoroutine` 被赋成已结束的句柄；之后 `RequestTextureCacheReset` / 再次 `Player.Start` 被误报 "already being initialized" 而什么都不做；`ForceTextureCacheReset` 停止协程后句柄也不清空，导致后续重置失效。
   - 改法：增加 `_textureHoldRunning` 状态位；同步完成时不保留句柄；`CancelAsyncTextureSetup` 停止协程并清空句柄与状态；返回主菜单时一并取消；已有初始化进行中时不再提前覆盖当前纹理信息。
7. **健壮性 / 防崩（小改）**
   - JSON 加载用 `TryGetValue` 校验 `vanillaModel`（未知/无手套映射的模型只警告跳过，不再 `KeyNotFoundException` 中断加载）。
   - 模型对象、Renderer、材质索引越界、空贴图字典等在激活着色/替换/恢复路径上增加空值保护（如水过滤模型手套不存在时不再 NRE）。
   - `PrefabComponentAssigner.EnsureStillsuitConfigured` 在 `Main.WaterPrefab` 尚未加载完成时不再把已有 `waterPrefab` 覆盖为 `null`。
   - `Player_Patches.Start` 前缀改为 `bool` 并始终 `return true`，补丁内部异常只记日志不阻断 `Player.Start`；EquipmentChanged / 防热判定后缀与 `SceneLoadManager` 事件回调加 `try/catch`。
   - Harmony 打补丁由无保护的 `PatchAll()` 改为分别对 `Player_Patches` / `Stillsuit_Patches` 做 `try/catch`；Transpiler 匹配失败时直接返回原指令，不再抛异常中断打补丁。
8. **日志清理**
   - 原 DLL 没有版本检测、内嵌反盗版或每帧刷屏日志；仅有 3 条 `LogInfo`。本版把 `Finished loading suit Jsons` / `Finished loading gloves Jsons` 合并为一条 `Loaded N JSON suit(s) and M JSON glove(s).`，保留启动完成一条 `SuitLib 2.1.0 loaded.` 以及必要的警告/错误日志。
9. **无可见文本，不需要汉化**
   - 本库不向 UI 输出任何文字，没有 Mods 选项，因此没有 `language/` 语言文件（源码中也没有中文字符串）。

## 与上游 2.1.0 的差异

| 类别 | 上游 2.1.0 | 本版 |
|---|---|---|
| GUID / 程序集 / 命名空间 / 公共 API | `Indigocoder.SuitLib` / `SuitLib.dll` / 见上 | 完全一致（类型清单对比仅编译器生成的迭代器序号 `d__7`→`d__8` 不同） |
| `SuitLib.PluginInfo` 常量 | 模板残留：`"SuitLib"` / `""` / `"1.0.0.0"` | 修正为 `"Indigocoder.SuitLib"` / `"SuitLib"` / `"2.1.0"`（成员名与类型不变） |
| 程序集版本 | `AssemblyVersion` / `FileVersion` `1.0.0.0` | `2.1.0.0`（`BepInPlugin` 版本仍为 `2.1.0`） |
| 依赖声明 | `[BepInDependency("com.snmodding.nautilus")]`（HardDependency） | 一致 |
| 净水服水量倍率 | 误用 `stillsuitDeltaTimeReduction` | 改用 `stillsuitWaterIncreaseMultiplier` |
| 异步缓存锁 | 只 `yield return` 委托，不执行协程 | 调用并等待协程；列表快照 |
| JSON 示例跳过 | `break` 中断整个列表 | `continue` 只跳过当前条目 |
| JSON 服装贴图判定 | 任意 JSON 服装存在即强制视为穿着改装服 | 按当前穿戴匹配判定，正确恢复原版贴图 |
| 缓存状态句柄 | 同步完成/强制重置后句柄残留 | 状态位 + 正确清理，可重复 `RequestTextureCacheReset` |
| 贴图加载/更新健壮性 | 多处直接索引与无空值检查 | 空值/越界保护，不因异常中断 |
| 日志 | 启动 3 条 Info | 启动 2 条 Info（加载完成一条 + JSON 汇总一条） |

**没动的**：模型节点路径（`body/player_view/male_geo/...`）、默认材质索引、模型→TechType 映射、默认温度/净水服数值、JSON 字段与格式、ModMessage inbox 地址与主题字符串、`EnsureDeathrunComponent` 的 `[Obsolete]` 占位、事件名与触发时机。原因是依赖模组（如 ArmorSuit、MoreModifiedItems 的 SuitLib 兼容层）按这些名称/数值交互，改动会破坏行为或反射兼容。

## 目录

```
SuitLib/
├── README.md
├── src/SuitLib/
│   ├── SuitLib.csproj
│   ├── Main.cs                         # 插件入口、Harmony 逐类打补丁、JSON 加载、ModInbox
│   ├── PluginInfo.cs
│   ├── PrefabComponentAssigner.cs      # EnsureStillsuitConfigured / EnsureDeathrunComponent
│   ├── Properties/AssemblyInfo.cs
│   ├── API/                            # 公共 API：ModdedSuit/Gloves/Manager、缓存锁、材质索引等
│   ├── API/JSON/                       # 内部 JSON 模型与加载器
│   ├── Patches/                        # Player 与 Stillsuit 的 Harmony 补丁/Transpiler
│   └── TextureManagement/              # 原版贴图缓存、换装刷新、场景切换管理
└── work/
    ├── package.py                      # 打包脚本（DLL + LICENSE + 空 JSON 目录）
    ├── original/                       # 上游原包解压（不入库）
    └── decompiled/                     # 上游反编译对照（不入库）
```
