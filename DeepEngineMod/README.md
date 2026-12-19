# Deep Engine Mod（深海引擎）

为《深海迷航》添加一台可建造的深海压力发电机「深海引擎 MK1」：放在水下后按深度持续发电，可为 15 米内的基地供电。
作者 AndreaDev3D。

> 来源：反编译自 Nexus 成品 `DeepEngineMod-603-1-0-0-1606392542.zip` 的 `DeepEngineMod.dll`（v1.0.0，QModManager + SMLHelper 旧框架），
> 按真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus`）重新编译为 **BepInEx + Nautilus** 插件。
> 插件 GUID：`com.andreadev3d.deepenginemod`；程序集：`DeepEngineMod.dll`；版本：`1.0.1`（上游 1.0.0 + 本地修复）。

## 安装

解压到 `BepInEx/plugins/`，目录结构：

```
BepInEx/plugins/DeepEngineMod/
├── DeepEngineMod.dll
├── Assets/
│   ├── deepengineasset
│   └── deepengineasset.manifest
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

前置：**BepInEx 5.4.23+**、**Nautilus**（`com.snmodding.nautilus`，硬依赖）。
插件目录里没有任何配置文件；可调项在 BepInEx 配置 `BepInEx/config/DeepEngineMod/config.json`，
也可以在游戏内 **选项 → 模组 → 深海引擎设置** 里修改（同一份配置，自动保存）。
上游包里的 `mod.json` / `config.json` 是 QModManager 产物，已移除（旧的 `config.json` 不再读取）。

## 玩法

- **物品**：`DeepEngine`（深海引擎 MK1 / Deep Engine MK1），PDA 蓝图位于 **外置模块**（`TechGroup.ExteriorModules`）→ **外置模块**（`TechCategory.ExteriorModule`）。
- **解锁条件**：先分析/拾取一次 **接线盒**（`WiringKit`，TechType 33）即可解锁蓝图（上游 `RequiredForUnlock = TechType.WiringKit`，
  走 `KnownTech` 分析表，不是扫描碎片）。
  老存档如果已经分析过接线盒，读档后补丁 `PDAScanner.Deserialize` 后缀会静默补解锁，不需要再捡一个接线盒。
- **制作 / 放置**：接触蓝图后使用 **建造器（Habitat Builder）** 在户外建造（`allowedOutside = true`、`allowedOnGround = true`；
  不能放在基地内 / 潜艇内 / 墙面 / 天花板）。配方产出 1 个：

  | 材料 | 数量 |
  |---|---|
  | 钛（`Titanium`） | 2 |
  | 润滑油（`Lubricant`） | 1 |
  | 接线盒（`WiringKit`） | 1 |

- **使用**：建造完成后，站在引擎前按激活按钮（预制体内的 `btnActivate`）开关引擎，建造完成时默认开启。
  引擎需要浸没在水下（世界坐标 `y <= 0`）才会发电；放到水面以上按深度公式输出为 0，悬停提示会提示重新放置。
- **发电公式**（`DeepEngineAction.SetEmittedRate`）：
  - 水面（`y >= 0`）：`0 w/sec`
  - 水下：`1 + (深度米数 / 1000) * (4 * PowerMultiplier)` w/sec，深度 = `-y`
  - 默认 `PowerMultiplier = 2` 时：100 m → 1.8 w/sec，500 m → 5 w/sec，1000 m → 9 w/sec
  - 每秒把电量写入 `PowerRelay`（内部 `PowerSource` 储电上限 = `MaxPowerAllowed` W）；`PowerRelay.maxOutboundDistance = 15`（最多给 15 米内基地供电）。
  - 引擎关闭或尚未建造完成（`Constructable.constructed == false`）时不发电；面板显示 `电力状态：不可用`。
- **界面**：引擎上有 4 个文本标签：状态（`lblStatus`）、电量（`lblBattery`）、发电速率（`lblEmission`）、深度（`lblDepth`）；
  每 2 秒刷新一次面板（电量每 1 秒也会刷新），光标悬停时显示当前电量/发电速率（水下）或错误提示（水面以上）。
- **PDA 百科**：首次放置引擎时（`DeepEngineAction.Awake` 调用 `PDAEncyclopedia.Add("DeepEngine", true)`）加入百科，
  条目 key 为 `DeepEngine`，路径 `Tech/Power`（`Tech` / `Power`），描述文案带当前最大功率数值。

## 参数与配置项

游戏内 Mods 页「深海引擎设置」= `BepInEx/config/DeepEngineMod/config.json`（Nautilus `ConfigFile`）：

| cfg 键 | 界面标签（中文） | 类型 / 范围 | 默认值 | 说明 |
|---|---|---|---|---|
| `MaxPowerAllowed` | 最大储电上限 | 整数滑块 500–750，步进 5 | **750** W | 每台引擎内置 `PowerSource.maxPower`（最大储电量）。上游特性默认 500，但发布包自带 `config.json` 为 750，本版沿用发布包实际值 750 |
| `PowerMultiplier` | 发电倍率 | 整数滑块 1–3 | **2** | 按深度计算发电速率的倍率（公式里的 `4 * PowerMultiplier`）。上游特性默认 1，发布包 `config.json` 为 2，本版沿用 2 |
| `MakesNoise` | 播放引擎噪音 | 开关（bool） | **false** | 开启后循环播放 `Assets/deepengineasset` 里的 `Engine_FX` 音频，`maxDistance = 15`、`spatialBlend = 1` |

- 已有 cfg 不会被新建默认值覆盖；如果从旧 QMod 版本升级并想保留自定义值，请把旧 `config.json` 的值手动抄到
  `BepInEx/config/DeepEngineMod/config.json`。
- 配置在引擎 `Start` 时读取（`PowerSource.maxPower`、`PowerMultiplier`、`MakesNoise`）；改配置后新建的引擎生效，已放置的引擎保持放置时的数值。
- 上游的 `LogEvent`（调试日志开关）已删除（上游未实际生效，只是日志噪音）；上游 `Constant.ModVersion = "0.0.1"` 为未使用常量，已删除。
- 建造参数（代码内常量，不可调）：放置距离 `placeDefaultDistance = 6`、`placeMinDistance = 0.5`、`placeMaxDistance = 15`，
  `rotationEnabled = true`、`forceUpright = true`，`surfaceType = VFXSurfaceTypes.metal`，碰撞盒 center `(-0.1, 1.2, 0)`、size `(3, 2.35, 2)`；
  `LargeWorldEntity.cellLevel = Global`，WorldEntityInfo 同步注册 `CellLevel.Global` + `EntitySlot.Type.Small` + `localScale = one` + `prefabZUp = false`。

## 修掉的 bug / 清理

| # | 问题 | 根因 | 修法 |
|---|---|---|---|
| 1 | 框架过时，当前游戏无法加载（QModManager + SMLHelper） | 上游入口是 `[QModCore] QPatch.Patch()`、`mod.json`、SMLHelper `Buildable` / `ConfigFile` / `LanguageHandler` | 移植为 BepInEx `BaseUnityPlugin`（`[BepInPlugin]` + `[BepInDependency("com.snmodding.nautilus")]`），预制品改用 Nautilus `CustomPrefab` + `ScanningGadget` / `CraftDataHandler` / `PDAHandler` / `WorldEntityDatabaseHandler`，配置改用 `Nautilus.Json.ConfigFile` + `Nautilus.Options.Attributes`，语言用 Nautilus `LanguageHandler` |
| 2 | 建造时 `Start()` 直接调 `CraftData.GetPrefabForTechType((TechType)1517, true)`，当前游戏已无此同步 API | 游戏改为异步 PrefabDatabase；同步调用缺失会抛 `MissingMethodException` / 返回 null 导致后续 `PowerFX` 为 null | 新增 `SetupPowerRelay` 协程，用 `CraftData.GetPrefabForTechTypeAsync(TechType.SolarPanel, true)` 取太阳能板 `PowerRelay.powerFX.vfxPrefab` 并缓存到 `Helper.PowerFXVfxPrefab`；取不到时 `PowerRelay.powerFX` 置 null（不接特效但不崩）。同时把 `PowerRelay` 的创建延后到特效取回之后，避免 `PowerFX.SetTarget` 在 `vfxPrefab == null` 时抛异常 |
| 3 | 悬停提示 `HandReticle.SetInteractText(string,string,bool,bool,Hand)` 在当前游戏已移除 | 当前 API 是 `SetText(TextType, string, bool)` | 改用 `HandReticle.main.SetText(HandReticle.TextType.Hand, ...)` 与 `HandSubscript`；图标仍为 `IconType.Info`（1.25x）/ `IconType.HandDeny`（1x），文案走本地化 |
| 4 | 每个引擎的 `DeepEngineAction.Update()` 是空方法，每帧空转 | 上游遗留空方法 | 删除（Unity 不再每帧调度该空方法） |
| 5 | 调试日志刷屏 / 噪音 | `Helper.LogEvent` 无视 `LogEvent` 开关，直接用 `Console.WriteLine` 打带装饰点与 `[DeepDrillMod]` 前缀的日志；每个引擎 `DeepEngineAnim.Start`、`DeepEngineAction.Start` 各打一次，发电异常时每秒再打；`DeepEngineConfig.OnChange` 每次改配置都 `Logger.Log("Config value was changed!")` + 值并重读配置 | 删除 `Helper.LogEvent` 及其全部调用、删除 `[OnChange]` 重读与日志、删除 `LogEvent` 调试开关和未使用的 `Constant.ModVersion`/`ModName`、`Helper.GetImage("./QMods/...")` 死代码。启动仅保留一行 `Deep Engine Mod loaded.`；发电异常改为 BepInEx `LogWarning` 且只记一次 |
| 6 | 预制品工厂每次都先激活实例再 `AddComponent`，可能提前触发 `Awake/Start`（百科条目 / 协程/动画），且不兼容 Nautilus 缓存模板 | 实例化自 `deepengineasset` 的 prefab 默认处于激活状态 | `GetGameObject` 中实例化后立即 `SetActive(false)` 再挂组件；渲染器收集改为 `GetComponentsInChildren<Renderer>(true)`，材质/发光着色器与 `SkyApplier` 逻辑不变；同时给缺失的 bundle / prefab / 标签 / 音频 / PowerFX 加判空，避免空引用 |
| 7 | 悬停/面板文案为硬编码英文 | 上游直接拼英文字符串 | 所有运行时代码设置的面板、悬停、百科、物品名/描述、Mods 选项标签/提示走 `Localization.Translate` / Nautilus 语言行；新增 `language/English.json` 与 `language/Chinese (Simplified).json`。`English.json` 只作键表，不注册给 Nautilus；C# 源码中无中文字符串 |
| 8 | 老存档没有蓝图 | 蓝图解锁挂在接线盒的分析表（`SetAnalysisTechEntry(WiringKit, DeepEngine)`），老存档已分析过接线盒时不会重新触发分析事件 | 新增 `PDAScannerDeserialize_LegacyUnlock`（`PDAScanner.Deserialize` 后缀）：读档时若 `KnownTech.analyzedTech`（反射读取）已包含 `WiringKit` 且尚未解锁 `DeepEngine`，调用 `KnownTech.Add(DeepEngine, false)` 静默补解锁；失败只记警告不影响读档 |

## 与上游 1.0.0 的差异

| 类别 | 上游 1.0.0（成品 DLL / QMod） | 本版 |
|---|---|---|
| 加载框架 | QModManager + SMLHelper V2（`mod.json` + `[QModCore]`/`[QModPatch]`） | BepInEx 5.4.23 `BaseUnityPlugin` + Nautilus `CustomPrefab`；GUID `com.andreadev3d.deepenginemod` |
| 依赖 | QModManager / SMLHelper | Nautilus（`com.snmodding.nautilus`，硬依赖） |
| 插件目录 | `mod.json`、`config.json`、`Assets/`、DLL | DLL + `Assets/` + `language/` + `LICENSE.txt`（无 `mod.json`、无插件目录配置） |
| 配置 | SMLHelper `ConfigFile` 读插件目录 `config.json`（包内 750 / 2 / false / true）；标签默认 500 / 1 / false / true | Nautilus `ConfigFile` 存 `BepInEx/config/DeepEngineMod/config.json`；默认 **750 / 2 / false**；移除 `LogEvent`；范围（500–750 步进 5；1–3；bool）不变 |
| 解锁前置 | `RequiredForUnlock = WiringKit(33)` | 相同（`SetUnlock(TechType.WiringKit, 1)`）；新增老存档补解锁补丁 |
| 配方 | 钛 ×2、润滑油 ×1、接线盒 ×1，`craftAmount = 1` | 相同（枚举名 `Titanium` / `Lubricant` / `WiringKit`） |
| PDA 分类 | `(TechGroup)10` / `(TechCategory)18`（外置模块 / 外置模块），`Buildable` 加入建造菜单 | `TechGroup.ExteriorModules` / `TechCategory.ExteriorModule` + `SetBuildable(true)`，等价 |
| 预制体 | `deepengineasset` 的 `DeepEngine.prefab`；`TechTag`、`PrefabIdentifier("DeepEngine")`、`LargeWorldEntity(Global)`、`BoxCollider`、MarmosetUBER 发光着色器、`SkyApplier(Auto)`、`Constructable` 参数、`DeepEngineAnim`、`DeepEngineAction` | 资源文件与各项参数原样保留；仅模板实例化后先失活再挂组件、判空加固 |
| 发电逻辑 | 公式、15m 供电、1s/2s 协程、`CurrentEmitRate`、开关按钮、音频参数 | 原样保留；`GetPrefabForTechType` → 异步版本并缓存模板；异常只记一次 |
| 悬停文本 | `HandReticle.SetInteractText` 硬编码英文 | `HandReticle.SetText` + 本地化（中文/英文） |
| 百科 | 条目 key `DeepEngine`、路径 `Tech/Power`、`unlocked=false`；`Awake` 中 `PDAEncyclopedia.Add("DeepEngine", true)`；`Ency_DeepEngine` / `EncyDesc_DeepEngine` | 相同；描述中的最大功率数值在加载时按配置格式化；新增中文百科文案 |
| 日志 | `Console.WriteLine("[DeepDrillMod] ...")` 多个 + QMod `Logger` 启动/配置变更日志 | 删除全部调试/配置日志，只保留一行加载日志与语言注册日志；错误经 BepInEx `ManualLogSource` |
| 本地化 | 只有代码内英文 + `LanguageHandler.SetLanguageLine` 两条英文百科 | `language/English.json`（键表）+ `language/Chinese (Simplified).json`（物品、百科、选项、面板、悬停提示全中文），英文回退正确 |

**没动的**：`deepengineasset` / `deepengineasset.manifest` 资源本体；物品 ClassID/TechType `DeepEngine`、显示名 `Deep Engine MK1`、描述与百科路径；
解锁前置 `WiringKit`；配方数值；`Constructable` 各项放置标志与数值；碰撞盒；`LargeWorldEntity.CellLevel.Global`；
`WorldEntityInfo` 的 `localScale = Vector3.one`、`prefabZUp = false`、`slotType = Small`；`Shader`（MarmosetUBER + MARMO_EMISSION + `_EnableGlow`/`_Illum`/`_GlowColor`）；
`PowerSource`/`PowerFX`/`PowerRelay` 的参数（`maxOutboundDistance = 15`、`attachPoint = transform`）；发电公式；`Engine_FX` / `Drilling` 资源名；
`PDAEncyclopedia.Add("DeepEngine", true)` 的时机；默认物品栏尺寸 1×1。

## 目录

- `src/DeepEngineMod/`：源码（`QPatch.cs`、`Constant.cs`、`Helper.cs`、`Localization.cs`、`BO/`、`Patch/`、`Polyfills.cs`）、`assets/`（原 `Assets/` 的 bundle 与 manifest）、`language/`、`DeepEngineMod.csproj`
- `work/package.py`：打包 `DeepEngineMod.dll + Assets + language + LICENSE.txt` 为 `DeepEngineMod/` 结构的 zip，复制到 `release/深海引擎_Nautilus_v1.0.1.zip`
- `work/original/`：上游原包解压（不入库）；`work/decompiled/`：反编译产物（不入库）；`work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单对比（不入库）
