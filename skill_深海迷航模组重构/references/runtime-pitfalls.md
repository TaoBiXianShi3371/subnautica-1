# 运行时陷阱（Unity / 游戏机制）

玩家反馈"卡住 / 没反应 / 硬崩 / 越玩越卡"时按这里查。

## 硬崩无日志

### `((Base)this).Method()` → StackOverflow

反编译把 `base.Start()` 写成 `((Creature)this).Start()`，能编译，但变成**虚调用** → 自己调自己 →
StackOverflow → **Unity 硬崩不写日志**。BepInEx 的 `LogOutput.log` 末尾停在崩溃前最后一行；
`Player.log` 会多几行（`Spawning 1 ExampleCreature` 之后戛然而止）。

**修**：全库搜 `((Base)this).` / `((Creature)this).` / `((Living)this).` → `base.Method()`。
用 IL 对照确认原版是 `call` 不是 `callvirt`。

### 游戏日志与 Unity 日志

排硬崩先看 `Player.log`（`AppData/LocalLow/Unknown Worlds/Subnautica/`），它比 BepInEx 多几行。

## 协程被异常打断

异常逃出协程 = **协程后续全部不执行**，而调用方不知道。已踩过的：

| 场景 | 表现 | 修法 |
|---|---|---|
| `GameInputSystem.Initialize` 后缀调 `GameInput.GetBinding` | 异常逃出 `PlatformUtils.PlatformInitAsync` → 平台初始化中断 → **卡在光敏警告页，BGM 照放** | 等 `GameInput.IsInitialized`，每帧懒刷新 |
| `LargeWorldEntity.Register` 早于 `IsWorldSettled()` | `CellManager.RegisterGlobalEntity` NRE → 工作站 `Start` 被打断 → 信标/门禁/存档字段全空，`Save()` 再 NRE | 协程等世界 settled 再注册 |

## 无 SubRoot 的设备（建在模组平台上）

- 必须挂 `BaseManager.Fallback` 单例：否则 `Manager.GetPowerState()` 每帧 NRE、矿石机弹"必须建在基础上"、`HasDepot()` 查不到。
- `HasEnoughPower()` 先判 `Habitat == null` 返回 true，否则 `OreConsumer.Update` 每帧抛异常，**计时器卡死在 45s**（动画/声音在独立 `InvokeRepeating` 里照跑，看起来像"在动但永远不出货"）。
- `GetBaseName()` 对 fallback 兜底，否则目的地下拉出现空名条目。

## Unity 语义

| 陷阱 | 说明 |
|---|---|
| 协程在 `SetActive(false)` 的对象上会被杀 | `uGUI_Equipment` 在 uGUI 初始化时 Awake 后立刻 `SetActive(false)`；改为 `OnEnable` 时惰性构建 |
| 面板开场动画把根缩放为 0 | 读到 `scale=(0,0,0)` 是瞬间值，改 2 帧后再设 `localScale` |
| `DontDestroyOnLoad` 只对根对象生效 | 非根对象上调用只打 warning |
| `Rigidbody.isKinematic = true` 后异常中断 | 载具永久不能动（DeExtinction Gulper） |
| 删除对象 vs 字典 key | `Dictionary<UnityObject, ...>` 的 key 销毁后 `Equals`/`GetHashCode` 行为不可靠，要 `OnDestroy` 时显式 `Remove` |
| `Player.main.GetCanItemBeUsed()` / `uGUI.isIntro` / `IntroLifepodDirector.IsActive` | 轮询热键前要判，和原版 `HandleInput` 对齐，否则 PDA 打开 / 序章时误触 |
| `AvatarInputHandler.main.IsEnabled() && Player.main.GetMode() == Player.Mode.Normal` | `QuickSlots.SlotKeyDown` 自带这个保护，驾驶载具时按玩家快捷键不会切槽 |
| **协程异步创建的资源，在 `OnDisable`/`OnEnable`（Unity 生命周期）里访问** | `Awake` 里 `StartCoroutine` 异步 `AddComponent`/加载资源，但 `OnDisable` 等回调可能在协程完成前触发 → 直接 `.Stop()`/`.SetActive()` 必 NRE。要么 Awake 同步创建，要么用前判空 |
| **挂在共享 `Event<T>` 上的 handler 抛异常** | `UWE.Event<T>.Trigger` 不捕获 handler 异常：一个 handler 抛 NRE 会中断迭代、**跳过后面所有 handler**（连累别的模组/别的载具），并沿调用链抛到 `Player.Update`。挂载点入口务必判空/防抛（尤其 `playerMotorModeChanged` 这类多模组共享事件） |

## 载具 / 无人机 / 停靠

| 陷阱 | 说明 |
|---|---|
| 真实停靠点 = `_spawnPoint` / `_paths.Last()` | `GetEntryPoint()` 是站外进近点，别拿来做锚点 |
| 停靠必须用工作站自带端口 `GetStationPort()` | 不能用 `GetOpenPort()` |
| 工作站自带停机坪不能作为送货目的地 | `FindHubDepot()` 命中 `IsStationPort(this)` 会 `ClearCurrentOrder()` + `PendAPurchase()` → 无人机无限进出 |
| 蓝点是静态 `Image` 不是 `Toggle.graphic` | `isOn` 与视觉不同步；要 `IPointerClickHandler` 点击行即选中 + Done 兜底第一行 |
| `HasRoomFor()` 要全局回退查 AHD | 否则端口挂 Fallback 时误报"仓库已满" |
| 海蛾号舱门互斥规则必须对称 | 第 N 槽与 N+4 槽共用舱门，只校验扩展槽 → 存档出现 `RestoreEquipment ... no longer compatible` |

## 输入 / 热键

| 陷阱 | 说明 |
|---|---|
| `IHandTarget.OnHandClick` 会被其他组件消费 | 交互类功能在 `OnHandHover` 里同时检测 `Input.GetMouseButtonDown(0)`；大体积设备用 `Collider.ClosestPoint` 判距离 |
| **属性 getter 里消费输入，同帧读多次 = 翻转多次** | SnapBuilder `Toggle.IsEnabled`：`GetKeyDown` 整帧为 true，`Update` 同帧读两次 → Press 模式按了没反应。每帧只处理一次（`Time.frameCount` 标记） |
| `CartDropDownHandler.AddItem` 在 `LoadFromSave`（`Player.Awake`）期被调用 | `Inventory.main` 可能为 null，必须判空 |
| `GameInput.GetBinding` 等静态 API | 只能在 `GameInput.IsInitialized` 之后 |

## 存档 / 注册

| 陷阱 | 说明 |
|---|---|
| 关掉示例生物开关后旧存档实体 | prefab 未注册会反序列化失败 → 关闭时注册**占位 prefab**（Tombstone），`Start` 后下一帧 `UnregisterEntity` + `Destroy`，存档再保存即移除 |
| 协调生成点记录在存档目录 `CoordinatedSpawnsInitialized.nautilus` | 删掉不重生；改注册参数对旧档无效，需 `ApplyStationPlacement()` 自愈 |
| 世界工作站由 CoordinatedSpawns 一次性生成并持久化 | 改注册参数对旧档无效 |
| `Equipment.RestoreEquipment ... no longer compatible with slot` | 存档里槽位冲突，物品不丢，挪走一边即可 |
| 老存档看不到新增蓝图 | 仅 `KnownTech.Contains(蓝图)` 可能对老档为 false。用 `PDAScanner.Deserialize` 后缀补解锁（它在 `KnownTech.Deserialize` 之后），判定放宽为**三重**：`PDAScanner.ContainsCompleteEntry(碎片)` 或 `KnownTech.Contains(蓝图)` 或 `KnownTech.Contains(载具)` |

## 视觉

| 陷阱 | 说明 |
|---|---|
| 资源包自带 `in_game_glass` / `glass_glass` / `mesh_glass` | 新版渲染成不透明黑板。玻璃一律自建材质（`MarmosetUBER`，浅蓝 `(.64,.81,.90)`、`_Mode 3` + `_ALPHABLEND_ON`、queue 3000） |
| `GetIngameObjects()` 恒 null | `_glass` 常只是标记物，网格在子级 → `GetComponentsInChildren<Renderer>(true)` |
| **绝不改第三方模组 prefab** | 剥掉 HabitatPlatform 的 `rocketship_platform*` 会让甲板一起消失 |
| 贴图美术字 | 由 `FcsWorldSigns` 用 OS 中文字体叠 `TextMesh` 覆盖 |
| **运行时给 `SpriteManager.Get` 精灵染色走不通** | 图集精灵 `isReadable=false`，且 `Sprite.rect` 是打包前坐标、`Sprite.textureRect` 对紧密打包返回 `(0,0,0,0)`，**没有可靠 API 拿图集内真实位置**。要做变色图标就 **build 期生成 PNG**（`ImageUtils.LoadSpriteFromFile` 读 `Assets/xxx.png`）。 |
| **载具手臂/部件装上后被 `SubName` 改色** | `UpdateArmRenderers` 把部件渲染器注册进 `SubName`（载具换色系统），`DeserializeColors` 用载具配色覆盖自定义色。要保自定义色，在部件 handler 的 `LateUpdate` 里持续重刷（只 `SetColor`，**不 new Material**，避免每帧泄漏）。 |
| **`HandReticle` 进度环/图标不显示** | `HandReticle.LateUpdate` 每帧渲染完把 `progress`/`desiredIconType`/文本**重置为默认**。准星、进度环要在 `Update()` 里设置（先于 HandReticle.LateUpdate），别在自己的 `LateUpdate` 里设。`SetProgress(x)` 由 `UpdateProgress` 统一填 `fillAmount` + 百分比文本，无需手动设 `progressText`/`progressImage`。 |

## 动态语言运行时（DLR）

游戏 Mono 缺 DLR。`FcsLegacy.Invoke` 返回 `dynamic`，**绝不能**直接塞 `List<Vector2int>.Add`
（`RuntimeBinderException`，让购买完全无反应）。用 `InvokeRaw` + `is T` 判断 + 兜底。
随插件分发 `Microsoft.CSharp.dll` + `System.Dynamic.dll`。

## 日志刷屏

| 来源 | 处理 |
|---|---|
| `Controller.Update()` 每帧 NRE（`GetBiome` 返回 null） | 判空 |
| `PingInstance.origin == null` | 前缀 `GetPosition` 回退 `transform.position` |
| `ItemsContainer.isAllowedToAdd` 推消息 | 不要在轮询里推玩家可见消息 |
| 每次进游戏 10 行 Info + 10 行 Warning（Awake 和 Postfix 重复注册） | 降 Debug，错误路径保留 Error |
