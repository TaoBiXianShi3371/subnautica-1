# FCS 系列 · 重构交接文档

> 给接手的 LLM / 开发者。源码已在本仓库 `FCS/src/`，本文只描述**现状、遗留问题与约束**，
> 不重复代码。所有路径相对仓库根。
>
> 一句话背景：FCS 是从旧版 **SMLHelper** 迁移到 **Nautilus** 的六个插件合集，已完成迁移与汉化，
> 但有几处当年为了"能跑/能发布"做了**临时处理（停用、隐藏、绕开）**，这些就是你要解决的。

---

## 1. 现状

### 1.1 六个插件与版本

| 插件 | 版本 | 职责 | 状态 |
|---|---|---|---|
| `FCS_AlterraHub` | 1.0.1.91 | 核心：PDA 商店、基地网络、电量体系、工作站、物流 | 可用（工作站体系被绕开，见 3.4） |
| `FCS_EnergySolutions` | 1.0.2.1 | AlterraGen、太阳能集群、电力储存、输电塔、充电器、JetStream | 可用（风力平台停用，见 3.1） |
| `FCS_HomeSolutions` | 1.1.1.96 | 27 件家具装饰、电梯、传送门、点唱机 | 可用（点唱机停用，见 3.2） |
| `FCS_LifeSupportSolutions` | 1.0.1.13 | 基地供氧、氧气罐、迷你医疗舱、药丸售货机 | 可用（氧气罐隐藏，见 3.3） |
| `FCS_ProductionSolutions` | 1.0.1.117 | 深钻井、自动合成器、水培、复制机、物质分析仪 | 可用 |
| `FCS_StorageSolutions` | 1.0.1.26 | C48 终端、服务器机架、数据磁盘、收发器、天线 | 可用 |

### 1.2 运行证据（最近一次启动日志）

```
[Info] Loading [FCS Alterra Hub (Nautilus Edition) 1.0.1.91]        ← 六个插件全部加载
[FCS] Harmony patches: 23 applied, 0 skipped (com.alterrahub.fcstudios)
[FCS] Alterra Hub started
[Error][FCS_HomeSolutions:ERROR] [FCS] JukeBox: no base manager, jukebox cannot start   ← 见 3.5
```

除点唱机那条，**FCS 自身零异常**。已实机验证：建造、商店购买、基地供电、储物网络、制造设备均正常。

### 1.3 已完成的工作（不要重做）

- SMLHelper → Nautilus 全量迁移，`SmlAssets` 兼容层自行接管 prefab 工厂。
- 中文本地化：外置 `language/Chinese (Simplified).json`（1100+ 条），源码内**无中文硬编码**。
- 玻璃材质自建（资源包自带的在现行渲染下变不透明黑板）。
- 光照钳制（旧 prefab 在当前渲染下过曝）。
- 世界美术字（FCSTUDIOS / PDA-34 / 门牌）用 OS 中文字体叠 TextMesh 覆盖。
- 载具停靠自动卸载物品。

---

## 2. 技术栈与构建

| 项 | 值 |
|---|---|
| 游戏 | Subnautica 当前正式版（`Game Version: 1.22.83031`） |
| 加载器 | BepInEx 5.4.23.5 |
| 模组框架 | Nautilus 1.0.0-pre.56 |
| 目标框架 | net472 |
| SDK | `DOTNET_ROOT=D:/TOOL/.NET` + `DOTNET_ROLL_FORWARD=Major` |

```bash
export DOTNET_ROOT="D:/TOOL/.NET"; export DOTNET_ROLL_FORWARD=Major
dotnet build src/FCS_AlterraHub/FCS_AlterraHub.csproj -c Release
# 产物 src/<项目>/bin/Build/<项目>.dll
python work/gen_fcs_language.py && python work/package_fcs.py
```

---

## 3. 未完成项（这是你的主要任务）

每一项都给出：**现象 → 代码位置 → 已知原因 → 要做的事 → 验收标准**。
标「设计决策」的项不是 bug，动手前先和用户确认要不要改回去。

### 3.1 风力涡轮机平台（WindSurfer）—— 整机停用

**现象**：建造菜单、商店、PDA 制造页里都没有这个设备。

**代码位置**
- `src/FCS_EnergySolutions/Configuration/Config.cs:71` → `IsWindSurferEnabled = false`
- 上游注释：`// Disabled on purpose: the wind surfer platform had too many bugs to ship.`
  `// Flipping this back to true restores its blueprint, kit and craft tab.`

**已知原因**：`src/FCS_EnergySolutions/Mods/WindSurfer/Mono/WindSurferController.cs:47` 有
`//TODO Manager seems to be always null remove in future if not needed` ——
控制器拿不到 `BaseManager`，说明设备没有正确挂到基地（无 `SubRoot` 的设备需要
`BaseManager.Fallback`，见第 4 节）。

**要做的事**
1. 把 `IsWindSurferEnabled` 翻成 `true`，编译进游戏。
2. 复现问题：建造平台 → 观察日志里 `Manager` 是否为 null、设备是否供电。
3. 按第 4 节"无 SubRoot 设备"的规则挂 `BaseManager.Fallback`，修掉其余报错。
4. 修好后保留 `true`；修不好就把**具体报错写进注释**再翻回 `false`。

**验收**：建造风力平台 → 放置在海面 → 设备图标显示发电量 → 接入基地电网 → 日志无 NRE。

---

### 3.2 点唱机三件套（JukeBox / Speaker / SubWoofer）—— 隐藏

**现象**：建造菜单与商店里没有点唱机；旧存档里已经放下的点唱机是**黑屏、不可点击的半成品**，
并且每次加载报错（见 3.5）。

**代码位置**
- `src/FCS_HomeSolutions/Configuration/Config.cs:264` → `IsJukeBoxEnabled = false`
  注释：`// Disabled: the ported prefab never flips Constructable.constructed to true,`
  `// so a placed jukebox stays in its half-built (dark, unclickable) state.`
- 三个 Patcher 硬编码隐藏：`Mods/JukeBox/Buildable/JukeBoxPatcher.cs:26`、
  `JukeBoxSpeakerPatcher.cs:26`、`JukeBoxSubWooferPatcher.cs:27` → `HiddenFromBuildMenu => true`
- 注册仍在：`src/FCS_HomeSolutions/QPatch.cs:195` 附近（保留是为了旧存档能解析 TechType）

**已知原因**：`Constructable.constructed` 只有在**建造动画播放完毕**后才被置为 `true`。
SMLHelper → Nautilus 迁移后这个 prefab 的建造动画/端口（port）没有正确翻转，导致
`constructed` 永远是 `false`，设备停在"半成品"状态：模型是暗的、没有交互碰撞、脚本不启动。

**要做的事**
1. 打开 `IsJukeBoxEnabled = true` 与三个 `HiddenFromBuildMenu`（先只在本地调试）。
2. 建造一个点唱机，观察 `Constructable` 的 `constructed` 字段与 port 状态（可在 `Update` 里临时打日志）。
3. 对照其他能正常建造的 FCS 设备（例如 AlterraGen），比较 `Constructable` 的
   `model` / `port` / `baseModuleFace` 字段设置差异，补齐缺失的 port 绑定或动画事件。
4. 让 `constructed` 在建造动画结束时置真。**不要**用"直接把 `constructed` 设 true"绕过——
   那会让设备不参与基地重建/存档恢复。
5. 修好后把 `IsJukeBoxEnabled` 与三个 `HiddenFromBuildMenu` 一起改回。

**验收**：建造点唱机 → 动画结束 → 可点击 → 能放音乐、能调音量；存档重进后状态正确；日志无 `no base manager`。

---

### 3.3 基地氧气罐（Base Oxygen Tank）—— 隐藏，原因未记录

**现象**：建造菜单里没有"基地氧气罐"。

**代码位置**
- `src/FCS_LifeSupportSolutions/Mods/OxygenTank/Buildable/BaseOxygenTankPatch.cs:34` →
  `public override bool HiddenFromBuildMenu => true;`（**硬编码，没有开关**）
- 注册仍在 `src/FCS_LifeSupportSolutions/QPatch.cs:75`（保留 TechType 兼容旧存档）
- 商店变体已不再创建（`FCS_AlterraHub` 里搜不到它的 kit 注册）

**已知原因**：**没有留下任何注释**。可能是当时与"基地供氧单元"（同插件里另一个设备）功能重复，
也可能是 prefab 有问题。这是本文档里唯一"原因不明"的项。

**要做的事**
1. 先把 `HiddenFromBuildMenu` 临时改 `false`，建造一个，确认它到底能不能工作
   （有氧气接口、能连管道、能给基地供氧）。
2. 如果能工作 → 决定是否与"基地供氧单元"重复；重复就在注释里写清取舍，保持隐藏但理由明确。
3. 如果不能工作 → 修 prefab，或在注释里写清具体故障后保持隐藏。
4. 无论结论如何，**必须留注释**，不要留一个没有理由的 `=> true`。

**验收**：代码里该项有明确注释说明"为什么隐藏 / 隐藏的前提条件"；若恢复则能正常供氧。

---

### 3.4 AlterraHub 工作站与物流体系 —— 整体绕开（设计决策）

**现象**：新存档里没有 AlterraHub 工作站；没有指向工作站的 HUD 信标；建造菜单里没有
"提货站"与"无人机停机坪"；PDA 一进游戏就解锁，商店购买**直接进背包**。

**代码位置** —— 全部集中在 `src/FCS_AlterraHub/Compat/FcsVisualTuning.cs`

| 常量 | 当前值 | 作用 |
|---|---|---|
| `DisableStationBuilding` | `true` | 新存档不生成工作站；旧存档玩家远离后被移除 |
| `HideStationBeacon` | `true` | 隐藏指向工作站的 HUD/PDA 信标 |
| `HideLogisticsBlueprints` | `true` | 隐藏提货站（`AlterraHubDepotPatcher`）与无人机停机坪（`DronePortPadHubNewPatcher`）的蓝图 |

配套改动：
- 购买：`src/FCS_AlterraHub/Mods/FCSPDA/Mono/FCSPDAController.cs:662`
  `MakeAPurchase(cart, AlterraDronePortController depot = null, bool giveToPlayer = false)`，
  调用方传 `giveToPlayer: true`，于是物品直接进背包、不经物流。
- PDA 解锁：`src/FCS_AlterraHub/Configuration/Mod.cs:594-596`，`NotifyGamePlayLoaded` 里强制
  `GamePlaySettings.IsPDAUnlocked = true`。

**已知原因**：原版 FCS 的玩法链是「找残骸 → 修工作站 → 解锁 PDA → 在商店下单 → 无人机把货送到提货站」。
迁移后物流链有几处难修的交互问题（工作站自带停机坪不能作为送货目的地、提货站目的地下拉的蓝点
是静态 `Image` 导致选中状态错乱、`HasRoomFor()` 在端口挂 Fallback 时误报"仓库已满"），
当时的处理是**把整条链绕开，改成直接入包**。

**要做的事（先确认是否要做）**
这是**玩法反转**，不是 bug 修复。如果用户要恢复原设计：

1. `FcsVisualTuning` 三个开关改回 `false`。
2. 购买路径改回带 `depot` 的版本，恢复"选择目的地"的下拉与结算面板目的地行。
3. 恢复 PDA 解锁流程（去掉 `NotifyGamePlayLoaded` 里的强制解锁）。
4. 修物流链的三处交互问题（上面"已知原因"里列的三条，第 4 节有对应规则）。
5. 旧存档兼容：已经"直接入包"时期买过的东西不受影响；已经移除的工作站需要重新生成
   （`CoordinatedSpawnsInitialized.nautilus` 里的记录要清）。

**验收**：新存档能走完 残骸 → 工作站 → PDA → 下单 → 无人机送达 → 提货站取货。

**如果用户说不恢复**：把这一节的内容压缩成一段注释写在 `FcsVisualTuning` 对应常量上方，
说明"这是有意的设计简化，不是缺陷"，避免后来者误以为是 bug。

---

### 3.5 旧存档残留的点唱机实例报错

**现象**：每次加载存档，日志出现 1~2 条：

```
[Error][FCS_HomeSolutions:ERROR] [FCS] JukeBox: no base manager, jukebox cannot start
```

**代码位置**：`src/FCS_HomeSolutions/Mods/JukeBox/Mono/JukeBoxController.cs`（`Start` 里取
`BaseManager`，取不到就 `LogError` 并停止）。

**原因**：点唱机被隐藏后 prefab 仍注册（为了旧存档能解析），旧存档里已放置的实例照常反序列化、
`Start` 照常执行，但它所在基地的 `BaseManager` 可能因为 3.4 的 `DisableStationBuilding`
或加载顺序拿不到。

**要做的事**
1. 如果 3.2 修好、点唱机恢复 → 此问题自然消失。
2. 如果点唱机继续停用 → 把 `Start` 里的 `LogError` 改成 `LogDebug`，并让控制器静默退出
   （已放置的实例保持不可交互即可，不必每次加载都刷 Error）。同时给玩家一个一次性提示更佳。

**验收**：加载旧存档不再出现该 Error。

---

## 4. 已踩过的坑（改代码前必读，避免改坏）

这些是迁移过程中真实踩过的，按主题列出。**违反其中任何一条都会引入难查的回归。**

### 建造 / 蓝图
- 隐藏 Buildable 的正确做法：`Spawnable.HiddenFromBuildMenu` → `Patch()` 里跳过
  `WithPdaGroupCategory` / `SetBuildable(true)` / 蓝图注册。真正入建造菜单的是 `CraftDataHandler.AddBuildable`。
- 蓝图无条件解锁：`unlockAtStart = !HiddenFromBuildMenu`；旧档靠 `FcsBlueprints.RequestRefresh()` + `KnownTech.Deserialize` postfix 补齐。
- `CrafterLogic.IsCraftRecipeUnlocked()` 对 Nautilus 自定义 TechType **恒 false** → 商店条目要用
  `GetRegisteredKits().ContainsKey(TechType)` 兜底，否则只显示 3 个 `ForcedUnlock` 商品。
- `Constructable.constructed` 只有建造动画播完才 `true`；port 未翻转时设备呈"半成品"（黑屏不可交互）——3.2 就是这个。

### 电力 / 基地
- **无 `SubRoot` 的设备**（建在模组平台等）必须挂 `BaseManager.Fallback` 单例：否则
  `Manager.GetPowerState()` 每帧 NRE、矿石机弹"必须建立在基础上"、`HasDepot()` 查不到。
- `HasEnoughPower()` 先判 `Habitat == null` 返回 true，否则 `OreConsumer.Update` 每帧抛异常，
  计时器卡死在 45s（动画/声音在独立 `InvokeRepeating` 里照跑）。
- 新版无公开 `CraftData.GetItemSize`；反射失败给 `Vector2int(0,0)` → `HasRoomFor` 恒 false。
  游戏的 `Vector2int` 是 UWE 自定义类型，**没有 `.one`**，只能 `new Vector2int(1,1)`。
- `LargeWorldEntity.Register` 若在 `LargeWorldStreamer.IsWorldSettled()` 前调用，会在
  `CellManager.RegisterGlobalEntity` NRE 并**中断调用方协程**（工作站 `Start` 被打断 →
  信标/门禁/存档字段全空，`Save()` 再 NRE）。用协程等世界 settled 再注册。

### 无人机 / 提货站（3.4 恢复时会用到）
- 真实停靠点 = `_spawnPoint` / `_paths.Last()`；`GetEntryPoint()` 是站外进近点，别拿来做锚点。
- 停靠必须用工作站自带端口 `GetStationPort()`，不能用 `GetOpenPort()`。
- **工作站自带停机坪不能作为送货目的地**：`FindHubDepot()` 命中 `IsStationPort(this)` 会
  `ClearCurrentOrder()` + `PendAPurchase()` → 无人机无限进出。目的地列表要过滤
  `AlterraFabricatorStationController` 父级。
- `AlterraHubDepotItemPrefab` 的蓝点是**静态 `Image`**，不是 `Toggle.graphic`，`isOn` 与视觉不同步 →
  `DoneBTN` 读到全 false → 购买弹"请选择目的地"。必须 `IPointerClickHandler` 点击行即选中 + Done 兜底第一行。
- `AlterraDronePortController.HasRoomFor()` 要全局回退查 AHD，否则端口挂 Fallback、提货站挂基地 manager 时误报"仓库已满"。
- `AlterraHubDepotItemController.Initialize` 必须容忍 `Manager == null`，且只要求 `IsInitialized && IsConstructed`。

### 语言 / UI
- `SmlAssets` prefab 工厂统一 `FcsLocalization.LocalizeChildText()`（uGUI Text / TextMesh / TMP 反射、trim、忽略大小写）；
  富文本 tooltip 用 `LocalizeEmbedded()` 做子串替换；动态弹窗 `Initialize` 时再跑一次。
- `AlterraHubAuxPatcher.GetLanguage()` 不要依赖 `Language.main.Get`（插件后注册的中文不生效），
  先查 `FcsLocalization.Translate("Chinese (Simplified)", key)` 再回退。
- 原版 tooltip 描述汉化：key = `"Tooltip_" + ClassID`。
- Nautilus 青色署名由 `TooltipPatcher.WriteModNameFromAssembly` 直写程序集名，已用 Harmony 前缀拦截查外置词典；
  **必须在 sb 已含译名时跳过**，否则蓝图描述出现两条署名。
- 改写英文文案的铁律：正则必须吃掉原句末尾标点，否则查不到词条静默回退英文。

### 视觉
- 资源包自带 `in_game_glass` / `glass_glass` / `mesh_glass` 在新版渲染成**不透明黑板**。
  玻璃一律走 `CreateFallbackGlass()`：`MarmosetUBER`（次 Standard / Unlit）、
  浅蓝 `(0.64,0.81,0.90)`、alpha=`GlassAlpha`、`_Glossiness`=`GlassGloss`、`_Fresnel 0.9`、
  `_Mode 3` + `_ALPHABLEND_ON`、queue 3000。
- `GetIngameObjects()` 恒 null，`_glass` 常只是标记物，网格在子级 → 必须 `GetComponentsInChildren<Renderer>(true)`。
- **绝不改第三方模组的 prefab**（剥掉 HabitatPlatform 的 `rocketship_platform*` 会让外壳/甲板一起消失）。
- 量子传送门压暗用 `PortalGlowDimmer`（挂 `Rings`，按距离缩放粒子发射率 / Light / 加法材质色）。

### Harmony / 运行时
- 前缀抛异常 = 原方法被跳过。凡 `Survival` / `Player` 前缀都要判空 + 懒创建
  （`PlayerAdrenaline` 只在虚弱时创建，曾导致药丸无法消耗）。
- `FcsLegacy.Invoke` 返回 `dynamic`，**绝不能**直接塞 `List<Vector2int>.Add`（`RuntimeBinderException`）。
- `IHandTarget.OnHandClick` 会被其他组件消费，交互类功能要在 `OnHandHover` 里同时检测
  `Input.GetMouseButtonDown(0)`；大体积设备用 `Collider.ClosestPoint` 判距离。
- `ItemsContainer.isAllowedToAdd` **每帧轮询**，内部绝不能无条件推玩家可见消息（会刷屏）。
- `QuickLogger.Debug/Info(msg, showOnScreen:true)` 会推 HUD 且**不进日志文件**。

---

## 5. 硬约束（不要违反）

1. **插件目录只能有** `DLL + Assets + language + LICENSE(+运行库)`，**禁止任何 `Configurations/*.json`**。
   可调项是代码内常量（`FcsVisualTuning` / 各 `Configuration/Config.cs`），`ConfigFile` 是纯内存 shim。
2. **C# 源码不允许中文字符串**。玩家可见文本一律英文 key，经 `language/Chinese (Simplified).json` 解析。
3. `English.json` 是 identity 键表，**绝不能注册进 Nautilus 的 English 行**
   （第二次 `RegisterFolder` 会把中文 TechType 名覆盖回 ClassID）。
4. 交付保持 MIT 许可，公开发布须保留 `LICENSE.txt`。
5. 修改任何 prefab 前先确认它不是第三方模组的内容（见第 4 节最后一条）。

---

## 6. 验证方法

1. 编译：`dotnet build src/<项目>/...csproj -c Release`，0 错误。
2. 部署：DLL 覆盖到 `BepInEx/plugins/<项目>/`，MD5 与产物一致。
3. 进游戏，看日志（`BepInEx/LogOutput.log`）：
   - 六个插件都应有 `Loading [FCS ...]`
   - `[FCS] Harmony patches: N applied, 0 skipped`
   - **不允许出现** `[FCS_*:ERROR]`（当前仅点唱机一条，见 3.5）
4. 逐项验收：建造 → 放置 → 交互 → 存档重进 → 状态保持。
5. 旧存档回归：加载一个已有 FCS 设备的存档，确认没有 `RestoreEquipment ... no longer compatible`
   以及 `no base manager` 之类的报错。

---

## 7. 建议的处理顺序

1. **3.5**（最低成本，消掉日志噪音）
2. **3.3**（只需查明原因并写注释，不改逻辑）
3. **3.1**（单设备，问题已定位到 `Manager == null`）
4. **3.2**（涉及 prefab 建造动画，工作量最大）
5. **3.4**（设计反转，**先和用户确认要不要做**）

---

## 8. 已知但不需要修（上游遗留 / 游戏机制）

| 项 | 说明 |
|---|---|
| PDA「载具方案」页为空 | 该分类从未有商品，属设计遗留入口，删掉会破坏旧档 TechType |
| 远处基地设备不加载 | 游戏本身的流式加载机制，模组无法改变 |
| `BaseManager.cs:1345` TODO | 多物品需求时储物柜只查一次，极端情况会少算，不影响正常游玩 |
| `FCSElevatorController.cs:107` TODO | `UpdatePosition` 改成协程属于性能优化，当前不卡 |
| `AlterraGenPatcher.cs:113` `//Disabled due to unity Error` | 是一行 `Resources.UnloadAsset` 的注释，当前无害 |
