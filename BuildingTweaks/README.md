# Building Tweaks（建造微调）

《深海迷航》建造辅助模组（2.0.1.2 修复：汉化 Vehicle Framework 兼容性警告；HUD 模式提示补充切换按键；补齐 Mods 选项页两个开关）：放宽建造位置/朝向限制，支持把建筑贴附到生物 / 载具 / 可拾取物 / 逃生舱等目标上（贴附到目标），无视空间与拆除限制强制建造/拆除（完全覆盖），并用小键盘自由摆放建造预览。

- 中文名：建造微调
- 英文名：Building Tweaks
- 版本：2.0.1.2（在 2.0.1.1 基础上修复）
- 作者：MrPurple6411（上游仓库 `MrPurple6411/My-Subnautica-Mods`）
- 程序集：`BuildingTweaks.dll`
- 插件 GUID：`BuildingTweaks`
- 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，要求 ≥ `1.0.0.47`，硬依赖）
- 不兼容：`com.ahk1221.smlhelper`（`[BepInIncompatibility("com.ahk1221.smlhelper")]`）
- 仅加载于 `Subnautica.exe`
- 来源：反编译自 Nexus 成品 `Building Tweaks-1121-2-0-1-1-1763045463.zip` 内的
  `plugins/BuildingTweaks/BuildingTweaks.dll`（版本 2.0.1.1，已是 BepInEx + Nautilus 版），
  并对照作者仓库同名目录源码确认行为，按真实游戏程序集重新编译。

## 安装

把压缩包里的 `BuildingTweaks/` 目录解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── BuildingTweaks/
    ├── BuildingTweaks.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json     # 仅作键表，不注册进 Nautilus（避免覆盖其它模组的中文 TechType 名）
    └── LICENSE.txt
```

前置：**BepInEx 5.4.x** 与 **Nautilus**。插件目录内没有任何配置文件；
配置由 Nautilus `ConfigFile` 保存在 `BepInEx/config/BuildingTweaks/config.json`。

## 玩法与参数

本模组不新增物品、蓝图、配方或 TechType，**没有解锁条件**；只修改既有建造/拆除/放置/死亡救援逻辑。
以下数值全部是代码内固定常量，没有额外的 Mods 滑块。

### 1. 放置限制放宽（始终生效）

- `Builder.UpdateAllowed` 前缀：把 `allowedOnConstructables`、`allowedInBase`、`allowedInSub`、`allowedOutside` 全部置为 `true`；
  若物品允许墙面（`SurfaceType.Wall`）但未允许天花板（`SurfaceType.Ceiling`），自动把 `Ceiling` 加进允许列表，
  使墙挂物品可以贴在天花板上。
- `Builder.ValidateOutdoor` 后缀：恒返回 `true`，户外放置不再拒绝运动学刚体、非基地 `SubRoot`、可拾取物、会销毁的生物等目标。
- `Builder.GetSurfaceType` 后缀：当命中面不在 `allowedSurfaceTypes` 里时，在 Ground / Ceiling / Wall 之间回退到允许的朝向；
  三者都不允许时在 HUD 显示 `Unknown Wall Situation`（中文「未知的墙面情况」）。
- `Builder.SetPlaceOnSurface` 前缀：按命中面与 `allowedSurfaceTypes` 翻转 `prefab` 与 `ghostModel` 的 Y 缩放
  （例如仅允许天花板/地面的物品贴到倒置表面时保持正向），必要时把 `forceUpright` 置为 `true`。
- `Builder.UpdateAllowed` 后缀：**非基地部件**（排除 10 个基地部件：`BaseHatch`、`BaseWindow`、`BaseReinforcement`、
  `BaseLadder`、`BaseFiltrationMachine`、`BaseBulkhead`、`BaseBioReactor`、`BaseNuclearReactor`、`BaseWaterPark`、
  `BaseUpgradeConsole`，以及 TechType 名以它们结尾的模组变体）在以下情况重新用 `Builder.CheckAsSubModule` 判定是否可放置：
  `AttachToTarget` 开启，或已瞄准目标且手持 prefab 不含 `ConstructableBase`。`FullOverride` 开启时直接强制 `true`。
- `GrowingPlant.SetScale` 后缀：生长进度 ≈ 1 且花盆 `localScale.y < 0`（倒置花盆）时，把植物模型 Y 缩放翻转为负，
  让倒置种植的植物朝下生长，并同步更新 `VFXPassYboundsToMat` / `VFXScaleWaving` 的波浪缩放。

### 2. 贴附到目标（AttachToTarget，默认关闭，热键 `T`）

- 手持建造枪（手持 `TechType.Builder`，或载具当前槽位物品为 `BuilderModule`）时按 **T** 切换；
  HUD 常驻显示 `Attach as target override = True/False`（中文「贴附到目标覆盖 = ...」）。
- 开启后效果：
  - `Builder.CheckSpace`（5 参重载）直接返回可放置；`Builder.GetObstacles` 清空障碍列表。
  - 普通可建造物放置（`Builder.TryPlace` 转译器第 2 处 `SetParent`）：把新物体挂到最终目标节点下——
    优先 `Pickupable` → `Creature` → `SubRoot`（挂到 `modulesRoot`）→ `Vehicle`（挂到 `modulesRoot`）→ `EscapePod`；
    与新物体、最终目标两侧所有碰撞体互相 `Physics.IgnoreCollision`。
    若物体名含 `Transmitter` 且目标不在 `Base` 内，把 `LargeWorldEntity.cellLevel` / `initialCellLevel` 设为 `Global(100)`
    并注册到 `LargeWorldStreamer.cellManager`；新加 `LargeWorldEntity` 的普通物体默认 `Medium(1)`。
    放置完成后 `AttachToTarget` 自动复位为 `false`（一次性；基地部件分支不复位，收枪时复位）。
  - 基地部件放置（`Builder.TryPlace` 转译器第 1 处 `SetBaseParent`）：带 `BaseGhost` 且尚无目标 Base 时，
    把 `ConstructableBase` 挂到目标根节点下，同时把目标 `LargeWorldEntity` 设为 `Global` 并忽略与新部件碰撞体的碰撞。
  - `BaseGhost.Finish` 转译器：新建 Base 预制体时记录其父节点，`Finish` 结束时重新挂回该父节点，让贴附在移动目标上的基地跟随。
  - `Base.BuildAccessoryGeometry` 前缀（`Priority.Last`）：非 ghost 基地若挂在 `Pickupable` / `Creature` /
    `SubRoot.modulesRoot` / `Vehicle.modulesRoot` 下，把子节点所有 `BaseFoundationPiece.maxPillarHeight` 设为 `0`，
    避免地基支柱向下拉伸穿透。
  - `Base.Start` / `Constructable.Start` 后缀：挂在 `Vehicle` / `Creature` / `SubRoot` 下的基地或可建造物若带 `Rigidbody`，
    把 `collisionDetectionMode` 设为 `ContinuousSpeculative`，减少移动目标上的穿透。
  - `Base.Start` / `Base.Update`：读档加载的基地 `waitingForWorld` 为真时重建几何（`Start` 重建一次，
    `Update` 清除标记后再重建一次）。
- **冻结微调**：`AttachToTarget` 开启、已瞄准目标（`placementTarget != null`）、当前可放置，且按住左键
  （`GameInput.Button.LeftHand`）超过 **1 秒** 时，`Builder_Update_Patches.Freeze = true`，`Time.timeScale = 0`（世界冻结）。
  放置成功或退出建造模式时解除冻结并恢复 `timeScale = 1`（上游放置成功不复位的 bug 已修，见下文）。

### 3. 自由摆放（小键盘，始终可用）

建造预览时按 **小键盘 /**（`KeyCode.KeypadDivide`，267）切换 `UpdatePlacement`：

- 关闭后每帧跳过 `SetDefaultPlaceTransform` 与 `ConstructableBase.UpdateGhostModel`，改用小键盘移动预览（速度 `deltaTime × 10`）：
  - 小键盘 **8 / 2**：沿水平瞄准方向前 / 后
  - 小键盘 **- / +**：下 / 上
  - 小键盘 **4 / 6**：左 / 右
- 预览朝向跟随 ghost 的 forward/up（`forceUpright` 时只取水平朝向 + `Vector3.up`）；`rotationEnabled` 时叠加 `Builder.additiveRotation`。
- 放置成功后恢复默认摆放；退出建造模式（`Builder.End` 且 `prefab != null`）也会恢复。

### 4. 完全覆盖（FullOverride，默认关闭，热键 `G`）

- 手持建造枪时按 **G** 切换；HUD 常驻显示 `Full Override = True/False`（中文「完全覆盖 = ...」）。
- 开启后：`Builder.CheckSpace` 跳过、`Builder.GetObstacles` 清空、`Builder.UpdateAllowed` 强制 `true`（无视任何放置条件）；
  若当前处于不可放置状态，立刻把 ghost 模型与 ghost 结构材质改为可放置颜色（绿）。
- `Constructable.DeconstructionAllowed` / `BaseDeconstructable.DeconstructionAllowed` 前缀直接返回 `true`：
  允许拆除原本受限制的部件。**注意**：这会绕过原版拆除保护，请自行承担风险。

### 5. 禁止拆除保护（始终生效）

`Builder.CanDestroyObject` 后缀：目标在 `Creature` / `BaseGhost` / `Constructable` / `EscapePod` 下，
或实体根名称包含 `override` / `aurora` / `crashedship` / `starship`（不区分大小写）时，返回 `false`（不可拆除/销毁）。

### 6. 死亡与卡位救援（始终生效）

`Player.Update` 后缀每帧执行：

- 在 `BaseRoot` 内且垂直速度 `< -20`：传送到当前基地的 `RespawnPoint` 出生点。
- 在逃生舱（`currentEscapePod != null`）且垂直速度 `< -20`：传送到 `escapePod.playerSpawn` 的位置与朝向。
- 在水族箱（`currentWaterPark != null` 且其父级存在 `Creature`）时：把玩家拉回水族箱中心；按 **退出键**
  （`GameInput.Button.Exit`）时在玩家周围 **3 米**（LayerMask `1`，`QueryTriggerInteraction.UseGlobal`）搜索
  `isForWaterPark` 的 `UseableDiveHatch`，触发进入过场（`StartCinematicMode`）、自定义目标事件（`enterCustomGoalText`）
  与 `Inventory.SecureItems`；未按退出键时 HUD 常驻显示
  `Press <退出键绑定> to exit waterpark if you cant reach the exit.`（中文「按 <键> 离开水族箱（如果无法到达出口）」）。
- `Player.ResetPlayerOnDeath` 后缀：若 `lastValidSub` 非空且 `CheckSubValid` 为真，启动协程等待
  `playerController.inputEnabled` 恢复为 `true`（原版重生流程结束）后，把玩家传送到 `lastValidSub` 的
  `RespawnPoint` 并 `SetCurrentSub(lastValidSub, false)`。

### 7. 电力（兼容补丁）

`PowerConsumer.IsPowered` 前缀：`baseComp` 为空且 `powerRelay` 非空时直接返回 `powerRelay.IsPowered()`，否则走原版。
当前游戏原版实现与它等价，保留补丁以维持上游补丁集合（不改变行为）。

## 配置项（Mods 选项页 / cfg 文件）

选项页标题：`BuildingTweaks`（中文「建造微调」）。
配置文件 `BepInEx/config/BuildingTweaks/config.json`（Nautilus `ConfigFile`，JSON 键 = 字段名）。

| Mods 选项标签（中文） | 英文原文 / JSON 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| 贴附到目标 | `AttachToTarget` / `AttachToTarget` | 开关 | `false` | 贴附到目标开关（手持建造枪时用热键切换） |
| 完全覆盖 | `FullOverride` / `FullOverride` | 开关 | `false` | 完全覆盖开关（手持建造枪时用热键切换） |
| （仅 cfg / JSON） | `Attach to Target Toggle Key` / `AttachToTargetToggle` | KeyCode | `T`（116） | 贴附到目标切换键（JSON 里写 KeyCode 枚举名，如 `"T"`） |
| （仅 cfg / JSON） | `Full Override Toggle Key` / `FullOverrideToggle` | KeyCode | `G`（103） | 完全覆盖切换键 |

- 两个开关字段与两个键位字段都在同一份 `config.json` 中；键位默认 `T` / `G`，可在 JSON 里改成任意 `KeyCode` 名。
- **Mods 选项页只显示两个开关**：当前 Nautilus（1.0.0-pre.56）已移除 `ModKeybindOption`，
  `OptionsMenuBuilder` 对 `[Keybind]` 字段只会记录一条 `Failed to add ModKeybindOption ...` 警告，不再生成键位选项；
  键位只能编辑 `config.json`。两个 Keybind 标签的翻译仍保留在语言文件里。
- **开关行为与上游一致**：未手持建造枪时 `ClearMsgs` 每帧把 `AttachToTarget` / `FullOverride` 复位为 `false`，
  所以两个开关实际是"手持建造枪期间的临时状态"；在 Mods 页打开后若不手持建造枪会立刻被复位。键位改动重启/重载配置后生效。
- 中文选项标签与 HUD 提示由外部语言包 `language/Chinese (Simplified).json` 提供（`AddHeading` / `AddToggleOption` 前缀翻译 +
  代码内 `Localization.Translate/Format`）；`English.json` 只作键表，不注册进 Nautilus 的 English 行。

## 修掉的 bug / 清理

| # | 问题 | 根因 | 修法 |
|---|---|---|---|
| 1 | 放置成功后世界可能永久停在 `timeScale = 0`（冻结微调后放置），自由摆放关闭后下一件预览也不恢复 | `Builder_Update_Patches.Postfix(bool __result)` 被标成 `[HarmonyPrefix]`；Harmony 前缀里非 `ref` 的 `__result` 恒为默认值 `false`，`Freeze` / `UpdatePlacement` 的复位分支是死代码 | 改为 `[HarmonyPostfix]`（重命名 `TryPlace_Postfix`），放置成功（`__result == true`）后正常解除冻结并恢复默认摆放 |
| 2 | 水族箱脱困逻辑几乎永远不执行 | `EnsurePositioning` 在 `currentEscapePod == null \|\| velocity.y >= -20f` 时直接 `return`，把后面的 `WaterPark` 救援分支挡在门外 | 把逃生舱传送改成独立 `if`，水族箱检查独立执行 |
| 3 | 水族箱脱困时永远找不到出口舱门 | `Physics.OverlapSphereNonAlloc(..., new Collider[0], ...)` 传入长度为 0 的数组，返回 0 | 改用复用的 `Collider[32]` 缓冲并按返回的 `count` 遍历；`enterCinematicController` / `GoalManager.main` / `Inventory.main` 判空 |
| 4 | 每帧分配：`Builder.UpdateAllowed` 后缀每次 new `List<TechType>` + LINQ `Any` + 每项 `AsString().EndsWith()` | 每帧在建造预览时执行 | 改为静态 `TechType[]` + 预计算后缀 `string[]` + 普通循环（每帧零分配） |
| 5 | 每次调用分配：`Builder.CanDestroyObject` 后缀每次 new `List<string>` + `ToLower().Contains` | 瞄准时反复执行 | 改为静态 `string[]` + `IndexOf(..., OrdinalIgnoreCase)` |
| 6 | `Builder.TryPlace.SetParent` 内层循环每次重算子碰撞体数组 | `finalTarget.GetComponentsInChildren<Collider>(true)` 写在双层循环内 | 提到外层只取一次 |
| 7 | `Player.Update` 后缀每帧反射 + 字符串分配：`ClearMsgs` 每帧 4 次 `ProcessMSG`/`GetExistingMessage`；HUD 文本每帧插值；`ErrorMessage` 私有 `_Message` 通过 `MethodInfo.Invoke` 访问 | 上游用 publicized 程序集直接访问私有嵌套类 | `ClearMsgs` 在未显示消息且开关均为 `false` 时早退；HUD 文本按 bool 缓存；`_Message` 字段改用 Harmony `FieldRef` + 缓存 `messages` 列表；`ErrorMessage.main` 判空 |
| 8 | 异常时每帧刷日志 | `Player_Update_Patch` 每帧 catch 都 `LogError` | 改为 `Main.LogErrorOnce`（同上下文只记一次）；各前缀/热路径补丁加 try/catch，失败回退原版（`return true`） |
| 9 | 用真实游戏程序集无法编译 | 上游用 publicized `Assembly-CSharp` 直接访问私有成员（Builder/Base/GrowingPlant/PowerConsumer/LargeWorldEntity/DevConsole/Player/UseableDiveHatch/ErrorMessage） | 集中到 `GameAccess`，用 `AccessTools.FieldRef` / `StaticFieldRefAccess` / `FieldInfo` / `MethodInfo` / `MethodDelegate` 访问；私有方法补丁用字符串名 |
| 10 | 单个补丁失败会拖垮整个插件 | `Harmony.CreateAndPatchAll(...)` 未包 try/catch | 逐类 `CreateClassProcessor(type).Patch()` + 各自 try/catch，失败只记错误并跳过 |
| 11 | 版本检测与刷屏日志清理 | 上游 2.0.1.1 本身没有版本检测、没有 `LogInfo`/`LogDebug` 刷屏；仅 `Player_Update_Patch` 有一行调试 `Debug.Log("OnCustomGoalEvent(...)")` | 不引入任何版本检测；删除该 `Debug.Log`；只保留 1 行启动日志 `Building Tweaks loaded.`、首次读取语言包 1 行 `Loaded <语言> language text (N entries)`，以及错误/警告（且同类错误只记一次） |
| 12 | 语义/归一化清理 | `Utils.GetEntityRoot` 与全局 `Utils` 歧义、枚举魔数（`(TechType)5501`、`(CellLevel)100`、`(CollisionDetectionMode)3`、`(KeyCode)267`、`(Button)4` 等）、`FromString` 的 `ref` 被反成 `out`、协程状态机 | 显式 `UWE.Utils`、改成语义枚举名（`TechType.BaseHatch`、`LargeWorldEntity.CellLevel.Global`、`CollisionDetectionMode.ContinuousSpeculative`、`KeyCode.KeypadDivide`、`GameInput.Button.LeftHand` 等）、`out` 修正、`WaitThenMovePlayer` 还原为 `while` 协程 |

## 与上游的差异

| 类别 | 上游 2.0.1.1（成品 DLL） | 本版 |
|---|---|---|
| 框架 / 插件信息 | BepInEx + Nautilus；GUID `BuildingTweaks`、名 `Building Tweaks`、版本 `2.0.1.1`；`[BepInDependency("com.snmodding.nautilus", "1.0.0.47")]`、`[BepInIncompatibility("com.ahk1221.smlhelper")]`、`[BepInProcess("Subnautica.exe")]` | 相同 |
| 配置类与文件 | Nautilus `ConfigFile` 子类 `BuildingTweaks.Configuration.SMLConfig`，`[Menu("BuildingTweaks")]`，字段 `AttachToTarget` / `FullOverride` / `AttachToTargetToggle(T)` / `FullOverrideToggle(G)` | 相同类名、字段、默认值、配置路径与 JSON 键 |
| 补丁集合 | 18 个业务补丁类（含 `PowerConsumer_IsPowered_Patch`、`Builder_ValidateOutdoor_Patch` 等） | 全部保留，类型清单一一对应；新增 `GameAccess`、`Localization`、`AddHeading_Localize`、`AddToggleOption_Localize` |
| 放置限制放宽 | 直接改 publicized 字段 + 各补丁 | 行为相同，字段访问改为 `AccessTools` |
| 贴附到目标 | `TryPlace` / `BaseGhost.Finish` 转译器、基地支柱、Rigidbody 碰撞检测、Base 几何重建 | 转译器模式与当前游戏 IL 一致，逻辑相同；`initialCellLevel` 私有字段用 FieldRef |
| 放置成功复位 | `[HarmonyPrefix]` 读取非 ref `__result`（恒 false，死代码） | 改为 `[HarmonyPostfix]`，真正复位 `Freeze` / `UpdatePlacement` |
| 水族箱脱困 | 逃生舱检查提前 `return` 挡住水族箱逻辑；`OverlapSphereNonAlloc` 用空数组 | 改为独立 `if` + 复用 `Collider[32]` 缓冲；判空；删除调试 `Debug.Log` |
| 性能 | 每帧 `List`/LINQ/字符串插值/`MethodInfo.Invoke`；`ClearMsgs` 每帧 4 次查找 | 静态数组 + 循环、缓存 HUD 文本、FieldRef、`ClearMsgs` 早退、子碰撞体数组外提 |
| 异常与日志 | `CreateAndPatchAll` 无保护；异常每帧 `LogError`；无启动日志 | 逐类 patch + try/catch；`LogErrorOnce`；启动 1 行 + 语言包加载 1 行 |
| 本地化 | 全英文硬编码选项与 HUD | `language/English.json` + `language/Chinese (Simplified).json` + `AddHeading` / `AddToggleOption` 前缀翻译 + HUD 文本 `Localization.Format`；C# 源码无中文 |

**没动的**：插件 GUID / 名称 / 版本号 2.0.1.1；程序集名 `BuildingTweaks`；Nautilus 依赖与不兼容声明；
`SMLConfig` 类名、菜单名、四个字段名与默认值（`AttachToTarget=false`、`FullOverride=false`、`AttachToTargetToggle=T`、`FullOverrideToggle=G`）；
10 个基地部件黑名单及后缀匹配规则；所有数值常量（自由摆放速度 `10f`、冻结阈值 `1f` 秒、坠落速度阈值 `-20f`、水族箱搜索半径 `3f`、
层掩码 `1`、`maxPillarHeight = 0f`、`CellLevel.Global/Medium`、`Physics.IgnoreCollision` 对象集合）；
所有补丁目标方法、前后缀类型、优先级（`Base.BuildAccessoryGeometry` 为 `Priority.Last`）；`PowerConsumer_IsPowered_Patch`（当前游戏等价、保留）；
Mods 页开关在未手持建造枪时被复位的行为；没有修改任何第三方模组的 prefab。

**已知限制 / 说明**：
- 当前 Nautilus 不再显示 `[Keybind]` 选项，两个热键只能在 `BepInEx/config/BuildingTweaks/config.json` 里改。
- `AttachToTarget` / `FullOverride` 在未手持建造枪时每帧被复位为 `false`（上游行为），Mods 页开关不会持久保持开启；
  实际使用请手持建造枪按 `T` / `G`。
- `FullOverride` 会绕过拆除限制，误拆基地/重要物件无法恢复。
- 水族箱救援沿用上游条件（`currentWaterPark` 的父级存在 `Creature`），只在该异常场景触发。
- 本次未部署到游戏目录、未做实机验证；已完成真实程序集编译（0 错误 0 警告）、类型清单对比与离线 API/补丁目标解析验证。

## 目录

- `src/BuildingTweaks/`：源码与 csproj
  - `Main.cs`：插件入口（GUID / 版本 / Nautilus 配置注册 / 逐类 Harmony 打补丁 / 启动日志）
  - `MyPluginInfo.cs`：GUID / 名称 / 版本常量
  - `Configuration/SMLConfig.cs`：Nautilus 配置类（2 个开关 + 2 个 KeyCode）
  - `GameAccess.cs`：publicized 私有成员的 AccessTools 访问器集合
  - `Localization.cs`：读取 `language/<当前语言>.json`，提供 `Translate` / `Format`
  - `Patches/`：18 个业务补丁类 + `OptionsLocalization.cs`（Mods 选项标题/开关标签翻译）
  - `language/English.json`、`language/Chinese (Simplified).json`
  - `Properties/AssemblyInfo.cs`
- `work/package.py`：打包 `DLL + language + LICENSE.txt`，输出到 `release/建造微调_Nautilus_v2.0.1.1.zip`
- `work/original/`：上游原包解压（不入库）；`work/decompiled/`、`work/ghsrc/`：反编译/上游参考（不入库）；
  `work/t1.txt` / `work/t2.txt`：旧 / 新 DLL 类型清单对比（不入库）
