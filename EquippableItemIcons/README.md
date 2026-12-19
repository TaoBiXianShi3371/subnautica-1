# Equippable Item Icons（可装备物品图标 / 公共前置库）

给其它模组用的 **HUD 图标公共库**：模组作者通过它的 API 为「装备在身上的物品」（芯片 / 身体 / 头部 / 手套 / 脚部 / 手持等槽位）在快捷栏两侧注册 HUD 图标，并附带两套现成的图标行为基类——**按键激活型**（`ActivatedEquippableItem`）与**按住蓄力型**（`ChargableEquippableItem`）。本库自身不添加任何物品、蓝图、Prefab 或资源，单独安装不会改变游戏内容；它是 Series 1946-1955 一类芯片/服装模组的共享前置，**必须与依赖它的模组一起安装**。

- 来源：反编译自 Nexus 成品包 `EquippableItemIcons-1946-1-0-0-1733446006.zip` 中的 `EquippableItemIcons.dll`，按真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus`）重新编译。
- 作者：EldritchCarMaker（据插件 GUID `EldritchCarMaker.EquippableItemIcons`）。
- 程序集 / 插件名：`EquippableItemIcons.dll` / `Equippable Item Icons`；插件 GUID：`EldritchCarMaker.EquippableItemIcons`。
- 版本：**1.4.1**（DLL 内 `BepInPlugin` 声明的版本；Nexus 下载包标的是 1.0.0、`AssemblyVersion` 是 1.0.0.0。本库是前置库，依赖方可能用 `BepInDependency` 检查最低版本，因此保留实际声明的 **1.4.1**，不做降级）。
- 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，本版补上硬依赖声明；上游未声明，靠加载顺序碰运气）。
- 适用：初代《深海迷航》（`Subnautica.exe`）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/EquippableItemIcons/
├── EquippableItemIcons.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：BepInEx 5（x64）、Nautilus。本库本身没有 `Assets/`，也没有 `Configurations/*.json`。
配置文件由 Nautilus `ConfigFile` 在首次运行时生成到 `BepInEx/config/EquippableItemIcons/config.json`。

## 配置项（Mods 选项与 cfg）

本库的 `EquippableItemIcons.Config` 继承 Nautilus `ConfigFile`，通过 `OptionsPanelHandler.RegisterModOptions<Config>()` 注册进游戏 **Options → Mods** 页（分类名 `Equippable Item Icons`，中文界面显示「可装备物品图标」）。

| 配置（config.json 字段 / Mods 选项） | 类型 | 默认值 | 范围 | 说明 |
|---|---|---|---|---|
| `SoundsActive`（Mods 标签 `Sounds` / 中文「音效」） | bool（Mods 开关） | `true` | 开 / 关 | 本库自带的激活、关闭、失败、蓄力开始/释放/无法蓄力音效是否播放。注意其它模组可能自行播放音效，本开关管不到 |
| `iconSizeScale`（仅 config.json） | float | `1.0` | 无限制（建议 `> 0`） | HUD 图标容器的 `localScale`（等比缩放）。上游未给它加 `[Slider]`，Mods 页不显示，只能直接改 `BepInEx/config/EquippableItemIcons/config.json` |

- `SoundsActive` 在 Mods 页上的 hover 提示原文为 `Toggles whether sounds are played through this mod. Be aware, other mods may still play sounds on their on accord, this can not change those`。Nautilus 1.0.0-pre.56 的 `OptionsMenuBuilder.BuildModToggleOption` 调用 `ModToggleOption.Create(id, label, value)` 时没有把 `[Toggle]` 的 `Tooltip` 传进去，所以游戏里实际不会显示该提示（这是 Nautilus 自动菜单的行为，本版未改 Nautilus，也未改选项定义）；语言文件仍保留该条译文备用。
- 两个字段都从 `BepInEx/config/EquippableItemIcons/config.json` 读取，示例：

```json
{
  "SoundsActive": true,
  "iconSizeScale": 1.0
}
```

## 公共 API

命名空间与签名保持与上游 DLL 完全一致（二进制兼容，旧依赖模组无需重编译）。下面 `= ...` 为字段默认值。

### `UtilityStuffs.Utility`

| 成员 | 说明 |
|---|---|
| `bool EquipmentHasItem(TechType techtype, EquipmentType equipmentType = EquipmentType.Chip, Equipment = null equipment)` | 检查玩家当前 `Equipment`（`equipment == null` 时用 `Inventory.main.equipment`）指定槽位类型里是否有该 `TechType`。`equipmentType` 默认 `(EquipmentType)7` 即 `Chip` |
| `FMODAsset GetFmodAsset(string audioPath)` | `new FMODAsset { path = audioPath }` 的工厂，用于给下面两个类的音效字段赋值 |

### `EquippableItemIcons.API.HudItemIcon`（图标基类，`public class`）

构造：`HudItemIcon(string name, Sprite sprite, TechType itemTechType)`

| 字段 / 成员 | 默认值 | 说明 |
|---|---|---|
| `bool ShouldMakeIcon` | `true` | `false` 时不自动创建 HUD 图标容器（模组可自建图标或只借事件） |
| `string name` / `Sprite sprite` / `TechType techType` | 构造参数 | 图标名（容器/物体名）、前景图标 Sprite、主物品 TechType |
| `GameObject container` / `itemIconObject` / `uGUI_ItemIcon itemIcon` | `null` | 运行后生成的容器与图标对象引用 |
| `bool AutomaticSetup` | `true` | `true`：由本库每帧驱动 `Update()` 并按装备变化刷新图标；`false`：不自动更新（需自行维护 `iconActive` 等） |
| `bool AutoIconFade` | `true` | 是否让子类在 `Update()` 里调用 `UpdateFill()` 刷新填充效果 |
| `bool equipped` / `List<TechType> equippedTechTypes` | `false` / 空列表 | 当前是否已装备、已装备到的 TechType 列表 |
| `EquipmentType equipmentType` | `EquipmentType.Chip`（7） | 主 `techType` 所在装备槽类型 |
| `bool iconActive` | `false` | 图标是否应该显示（每帧由 `Update()` 计算，或由 `IsIconActive` 决定） |
| `bool InvertIcon` | `true` | 创建/刷新时把容器旋转 `(0, 180, 180)`（上游硬编码翻转） |
| `bool fadeBackground` | `true` | 子类 `UpdateFill` 时是否同时给背景材质写 `_FillValue` |
| `ToggleEvent OnEquip` / `OnUnEquip` / `OnEquipChange` | `null` | 装备状态变化 / 已装备的 TechType 数量变化回调 |
| `AllowedEvent IsIconActive` / `IsEquipped` | `null` | 自定义图标可见性 / 自定义是否视为已装备 |
| `Sprite backgroundSprite` | `null` | 背景图（为 `null` 时背景对象仍会创建但禁用） |
| `Type targetQuickslotType` | `typeof(QuickSlots)` | 图标只在该类（或其子类）快捷栏目标激活时显示，如载具快捷栏可设 `SeaMoth` / `Exosuit` / `SubRoot` 对应类型 |
| `List<TechType> SecondaryTechTypes` | 空列表 | **已标记 `[Obsolete]`**：同槽位类型下额外的 TechType（旧 API） |
| `Dictionary<TechType, EquipmentType> itemTechTypes` | 空字典 | 多 TechType 各自不同装备槽（如芯片 + 手持） |
| `List<TechType> GetEquippedTypes()` | — | 汇总当前已装备的主/副/多槽 TechType 列表 |
| `internal virtual void Update()` / `UpdateEquipped()` / `internal void makeIcon()` | — | 内部生命周期（非公开 API） |

图标 HUD 行为：`Registries.UpdatePositions()` 每 5 帧（`HudItemIconManager.Update`）重新布局一次，激活的图标按注册顺序左右交替排列在快捷栏两侧——第一个在快捷栏右侧 `x = quickSlots.GetPosition(icons.Length).x + 10`，之后间距 80 像素（`80 * (num / 2)`），左侧 `x = quickSlots.GetPosition(0).x - 80 - 80 * ((num - 1) / 2)`，所有图标 `y` 固定 `50`；容器的 `localScale` 取 `Config.iconSizeScale`。快捷栏目标类型与 `targetQuickslotType` 不匹配时容器隐藏。

### `EquippableItemIcons.API.ActivatedEquippableItem : HudItemIcon`（按键激活型）

构造：`ActivatedEquippableItem(string name, Sprite sprite, TechType itemTechType)`

| 字段 / 成员 | 默认值 | 说明 |
|---|---|---|
| `enum ActivationType { Toggle, OnceOff, Held }` | `activationType = Toggle`（0） | `Toggle`：按一下开/关；`OnceOff`：一次性触发并扣 `DrainRate` 电量/充能；`Held`：按住生效，松开失效 |
| `bool active` | `false` | 当前是否激活（`Toggle` / `Held` 用） |
| `ToggleEvent Activate` / `Deactivate` | `null` | 激活 / 关闭回调 |
| `DetailedEvent DetailedActivate` | `null` | 带当前 `equippedTechTypes` 的激活回调（优先于 `Activate`） |
| `AllowedEvent CanActivate` / `DetailedAllowedEvent DetailedCanActivate` | `null` | 自定义能否激活；`DetailedCanActivate(equippedTechTypes)` 优先于 `CanActivate()`，都未设时用 `CanActivateDefault()` |
| `FMODAsset ActivateSound` | `event:/sub/cyclops/install_mod` | 激活音效 |
| `FMODAsset DeactivateSound` | `event:/tools/battery_die` | 关闭音效 |
| `FMODAsset ActivateFailSound` | `event:/tools/transfuser/fail` | 条件不满足时的失败音效（仅在 `CanActivateDefault()` 为真时播） |
| `bool playSounds` | `true` | 单个图标是否播放自己的音效（还需 `Config.SoundsActive`） |
| `float MaxCharge` / `MinCharge` | `100` / `0` | 充能上限 / 下限 |
| `float ChargeRate` / `DrainRate` | `20` / `5` | 每秒充能 / 每秒消耗（`OnceOff` 每次激活固定扣 `DrainRate`） |
| `float RechargeDelay` | `0` | `OnceOff` 激活后延迟多少秒开始回充 |
| `float charge` | `0` | 当前充能值 |
| `float MaxIconFill` / `MinIconFill` | `50` / `-50` | 图标填充 `_FillValue` 的映射区间（`Mathf.Lerp(Min, Max, charge/MaxCharge)`，线性用 `100 / (MaxCharge / charge) / 100`） |
| `KeyCode activateKey` | `KeyCode.None` | 触发按键（依赖模组自行赋值） |
| `bool OnKeyDown` | `true` | `true` 用 `Input.GetKeyDown`（按下触发），`false` 用 `Input.GetKeyUp`（松开触发）；仅 `Toggle`/`OnceOff` 生效 |
| `public virtual bool CanActivateDefault()` | — | `Player.main != null`、未驾驶（`!isPiloting`）、`Player.Mode == Normal`、PDA 未打开，且 `!Cursor.visible` 时返回 `true` |

逻辑：`Toggle` 激活时 `active = true`，每帧按 `DrainRate` 掉电，降到 0 自动 `HandleDeactivation()`；未激活时按 `ChargeRate` 回充到 `MaxCharge`。`OnceOff` 在 `charge < DrainRate` 时按失败音效并返回，否则触发回调、`charge -= DrainRate`、`TimeCharge = Time.time + RechargeDelay`，之后延迟结束按 `ChargeRate` 回充。`Held` 按住且允许条件成立时激活，松开或条件不成立时关闭。`AutoIconFade` 时每帧 `UpdateFill()` 写入前景（及开启 `fadeBackground` 时的背景）材质的 `_FillValue`。

### `EquippableItemIcons.API.ChargableEquippableItem : HudItemIcon`（按住蓄力型）

构造：`ChargableEquippableItem(string name, Sprite sprite, TechType itemTechType)`

| 字段 / 成员 | 默认值 | 说明 |
|---|---|---|
| `const float SoundCooldown` | `3f` | 「无法蓄力」提示音冷却秒数 |
| `float timeNextSound` | `0` | 下次可播放提示音/释放后的时间戳 |
| `bool charging` | `false` | 上游遗留字段，逻辑中未读写（保留以兼容） |
| `ToggleEvent StartCharging` / `ReleasedCharging` | `null` | 开始蓄力（`charge == MinCharge` 时按下）/ 释放蓄力回调 |
| `DetailedEvent DetailedActivate` | `null` | 上游遗留字段，逻辑中从未被调用（保留以兼容旧依赖模组） |
| `AllowedEvent CanActivate` / `DetailedAllowedEvent DetailedCanActivate` | `null` | 自定义能否蓄力；默认 `CanActivateDefault()` |
| `FMODAsset ChargingStartSound` | `event:/sub/cyclops/install_mod` | 蓄力开始音效字段（保留；上游逻辑未播放它） |
| `FMODAsset ChargingReleasedSound` | `event:/tools/battery_die` | 释放蓄力音效 |
| `FMODAsset CantChargeSound` | `event:/tools/transfuser/fail` | 按键但条件不允许时的失败音效（受 `SoundCooldown` 节流） |
| `bool playSounds` | `true` | 单个图标是否播放自己的音效（还需 `Config.SoundsActive`） |
| `float MaxCharge` / `MinCharge` | `100` / `0` | 蓄力上限 / 下限 |
| `float ChargeRate` | `20` | 每秒蓄力速度 |
| `float MinChargeRequiredToTrigger` | `0` | 松开时必须达到的最小 `charge`，否则本次蓄力作废并重置回 `MinCharge` |
| `float charge` | `0` | 当前蓄力值 |
| `bool AutoReleaseOnMaxCharge` | `false` | 蓄满时自动触发一次释放 |
| `float MaxIconFill` / `MinIconFill` | `50` / `-50` | 与 `ActivatedEquippableItem` 相同的 `_FillValue` 映射 |
| `KeyCode activateKey` | `KeyCode.None` | 蓄力按键（依赖模组自行赋值） |
| `public bool CanActivateDefault()` | — | `Player.main != null`、未驾驶、`Player.Mode == Normal`、PDA 未打开（**不检查** `Cursor.visible`，与上游一致） |

逻辑：按住 `activateKey` 且允许条件成立时每帧 `charge += ChargeRate * deltaTime` 直到 `MaxCharge`（首次从 `MinCharge` 开始触发 `StartCharging`；蓄满且开启 `AutoReleaseOnMaxCharge` 立即释放）；按住但条件不满足时按 3 秒冷却播 `CantChargeSound`；松开且 `charge != MinCharge && charge >= MinChargeRequiredToTrigger` 时调用 `ReleasedCharging`、`charge = MinCharge`、重新开始 3 秒提示音冷却并存档释放音效；否则把 `charge` 重置回 `MinCharge`。

### `EquippableItemIcons.API.Registries`

| 成员 | 说明 |
|---|---|
| `public static void RegisterHudItemIcon(HudItemIcon icon)` | 注册图标：加入内部列表（重复实例被忽略）、尝试创建 HUD 图标容器并立刻调用 `UpdatePositions()`。可在插件启动早期调用（UI 未就绪时自动延后创建） |
| `public static void UpdatePositions()` | 重新计算 `iconActive` 图标列表、必要时重建被场景销毁的容器、刷新静音/类型可见性与位置。`uGUI.main` / 快捷栏尚未就绪时启动等待协程；协程等待期间重复调用直接返回 |

### 其它类型

- `EquippableItemIcons.QMod : BaseUnityPlugin`：`Awake` 里用 Harmony ID `EldritchCarMaker_EquippableItemIcons` 对自身程序集执行 `PatchAll`（带 `try/catch`），并补了 `[BepInDependency("com.snmodding.nautilus")]`。`internal static Config config`、`internal static ManualLogSource Logger` 保留。
- `EquippableItemIcons.Config : ConfigFile`：见上面配置表。
- `EquippableItemIcons.HudItemIconManager : MonoBehaviour`（`internal`）：挂在 `Player` 上的运行期管理器；`Player.Start` 后挂载，订阅 `Inventory.main.equipment.onEquip / onUnequip`，每帧驱动各图标 `Update()`，每 5 帧调用 `Registries.UpdatePositions()`。
- `EquippableItemIcons.Patches.PlayerPatches`（`internal`）：`Player.Start` 后缀补丁；`Inventory.main` / `equipment` 尚未就绪时用 `UWE.CoroutineHost` 等待再订阅并刷新装备状态。

## 本次修复 / 清理

> 行为基线是上游 DLL；公开类型、公开字段/方法签名与默认值全部保持不变（`ilspycmd -l c` 类型清单一一对应，差异只有新增的内部辅助类与协程类编号）。

1. **真实程序集编译：publicized 私有成员改为 `AccessTools`**（`GameAccess.cs`）
   - `uGUI_QuickSlots.icons`、`uGUI_QuickSlots.target`、`private Vector2 GetPosition(int)`：`private`；
   - `uGUI_ItemIcon.foreground` / `.background` / `CreateBackground()`：`protected`；
   - `Player.mode`：`private`（改为 `FieldRef<Player, Player.Mode>`，与 `(int)mode == 0` 等价于 `Player.Mode.Normal`）。
   这些成员上游是用 publicized `Assembly-CSharp` 直接访问的，真实程序集下无法编译；运行期访问级别与 Unity 的 Mono 一致，行为不变。

2. **移除刷屏 / 无意义日志与版本式启动日志**
   - 删除 `QMod.Awake` 的 `"Patching EldritchCarMaker_EquippableItemIcons"`、`"Patched Successfully!"` 两条每次启动都打的 Info；只保留一条 `Equippable Item Icons loaded.`。
   - 删除 `Registries.RegisterHudItemIcon` 的 `"Recieved HudItemIcon: ..."`（含拼写错误）、`"... has a null container..."` Info。
   - 删除 `Registries.UpdatePositions` 轮询里的 `"Icon <name> has a null container, remaking it..."` Info：上游只要图标 `ShouldMakeIcon = false` 或 UI 未就绪，就会**每 5 帧**刷一条，是日志噪音源。现在重建失败/跳过时不再打印；重复注册改为一条 `LogWarning("Blocked duplicate HudItemIcon: ...")`。
   - 上游 `uGUI.main` 的 getter 在 `_main == null` 时会调用 `UnityEngine.Debug.LogError("uGUI was accessed before it could be loaded")`；`makeIcon`、三次轮询检查和等待协程的 `WaitUntil` 每帧都在调它，UI 加载前会持续刷 Error。现在统一走 `GameAccess.MainUI`（直接读 `_main` 字段）避免误报（游戏自己的 `uGUI.main` 公共 API 不受影响）。
   - 新增选项本地化读取时的单条 `Loaded <language> options text (N entries)` Info（首次打开 Mods 页时一次）。

3. **崩溃与健壮性修复**
   - `HudItemIcon.makeIcon()` 原先直接 `uGUI.main.quickSlots`：如果依赖模组在插件 `Awake` / 世界未加载时调用 `RegisterHudItemIcon`，会先刷 `uGUI was accessed before it could be loaded` 再 `NullReferenceException`，且图标永远不会补建。现在 UI/快捷栏未就绪时直接返回，由 `Registries.UpdatePositions()` + `WaitForQuickSlots()` 在快捷栏可用后自动补建。
   - `Registries.UpdatePositions()` 原先在 `foreach (HudItemIcon in hudItemIcons)` 里 `hudItemIcons.Remove(...)`，只要列表里出现空元素就抛 `InvalidOperationException`（集合被修改）；改为按下标前向遍历并安全移除，同时保留原有激活图标的顺序（左右交替位置不变）。
   - `WaitForQuickSlots()` 的三个 `WaitUntil` 原先直接解引用 `uGUI.main.quickSlots`，场景切换/销毁瞬间可能 NRE 并让 `CoroutineActive` 永久卡在 `true`（之后图标永不刷新位置）；现在每个条件都判空，UI 消失时继续等待而非抛异常。
   - `ActivatedEquippableItem` / `ChargableEquippableItem`：`Utils.PlayFMODAsset(sound, Player.main.transform, 20f)` 前补 `Player.main != null`；`PDA` 判空（`CanActivateDefault`）；`MaxCharge <= 0` 时避免 `0/0` 产生 NaN 填充值。
   - `HudItemIconManager.OnEquipmentChanged`：每个图标的 `UpdateEquipped()` 单独 `try/catch` 并记录警告——作为共享前置库，一个依赖模组的回调抛异常不再中断后续图标的装备刷新，也不会把异常抛进游戏的 `Equipment.onEquip/onUnequip` 事件链。空图标元素跳过。
   - `Registries.RegisterHudItemIcon(null)` 直接返回（上游会在 `icon.name` 处 NRE）。
   - `QMod.Awake` 的 `Harmony.PatchAll` 外包 `try/catch`（补丁失败不会拖垮整个插件）；添加 `[BepInDependency("com.snmodding.nautilus")]` 硬依赖声明，保证 Nautilus 先于本库加载（否则 `Config` / `OptionsPanelHandler` 会在 Nautilus 初始化前被静态字段访问）。
   - `PlayerPatches.WaitForEquipment` 等待结束后再检查 `Inventory.main` / `equipment` / `HudItemIconManager.main` 再订阅，避免等待期间对象销毁导致的 NRE。

4. **蓄力释放被 3 秒冷却吞掉的 bug（`ChargableEquippableItem.Update`）**
   上游代码：

   ```csharp
   else if (charge != MinCharge && charge >= MinChargeRequiredToTrigger && Time.time >= timeNextSound)
   {
       HandleDeactivation();
   }
   else
   {
       charge = 0f;
   }
   ```

   `HandleDeactivation()` 会把 `timeNextSound = Time.time + 3f`（`SoundCooldown`）并负责触发 `ReleasedCharging`。但释放分支本身又要求 `Time.time >= timeNextSound`，于是上一次释放后的 3 秒内再次按住并松开：不触发 `ReleasedCharging`、不播释放音效，`charge` 被静默清零，依赖模组收不到释放事件（例如充能效果直接丢失）。`timeNextSound` 的本意只应节流「无法蓄力」提示音（`CantChargeSound`）。

   本版：释放条件改为只看 `charge != MinCharge && charge >= MinChargeRequiredToTrigger`；未达到阈值而取消时 `charge = MinCharge`（上游硬写 `0f`，当模组把 `MinCharge` 设为非 0 时会把充能重置到下限之外）；`HandleDeactivation` 仍更新 `timeNextSound` 供提示音冷却使用。

5. **性能优化（不改变手感）**
   - `HudItemIconManager.Update` 每 5 帧触发的 `UpdatePositions()` 原先会对**所有**图标容器 `SetActive(false)`，再把激活图标 `SetActive(true)`——即使状态完全没变，也每 5 帧触发一轮 `OnDisable/OnEnable` 与 UI 重建。现在通过 `SetContainerActive` 只在 `activeSelf` 与目标状态不同时才调用 `SetActive`，最终显示状态与上游完全一致；注册列表为空时也不再空转布局。
   - `ActivatedEquippableItem.Update`（Toggle/OnceOff）原先**每帧**都调用 `CanActivate` / `DetailedCanActivate` / `CanActivateDefault`，即使没有按键输入；现在只在对应按键事件（`GetKeyDown`/`GetKeyUp`）发生时求值。
   - `ChargableEquippableItem.Update` 原先也每帧调用 `CanActivate` / `DetailedCanActivate` / `CanActivateDefault`；现在只在按住 `activateKey` 时求值。
   - 内部热路径访问私有字段改用缓存的 `Harmony.AccessTools.FieldRef` / `MethodInfo`（每帧 `UpdateFill` 的前景/背景材质写入不再反射查找）；`uGUI_QuickSlots.GetPosition` 每 5 帧最多 2 次，缓存 `MethodInfo` 调用。

6. **简体中文本地化与 Mods 选项汉化**
   - 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（3 条：Mods 分类标题、`Sounds` 选项标签、选项提示原文），两侧 key 完全一致，`English.json` **不注册**进 Nautilus 的 English 行（本库也没有任何 Nautilus 语言注册调用，不会覆盖其它模组的中文 TechType 名）。
   - 新增 `Patches/OptionsLocalization.cs`：与仓库其它模组一致，在 `uGUI_TabbedControlsPanel.AddHeading / AddToggleOption / AddSliderOption` 前缀里 `Localization.Translate(ref label)`，在 `uGUI_Controls.AssignTooltip` 后缀里改 `MenuTooltip.key`；只翻译语言文件里存在的字符串，不影响其它模组的选项。字典懒加载（首次翻译时读当前语言的 json），查不到回退英文原文；C# 源码无中文字符串。

## 与上游的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 编译依赖 | 使用 publicized `Assembly-CSharp` 访问私有/保护成员 | 真实程序集 + `AccessTools` 缓存访问器（`GameAccess`），对外 API 不变 |
| 插件依赖声明 | 只有 `[BepInPlugin]`，无 Nautilus 依赖声明 | 增加 `[BepInDependency("com.snmodding.nautilus")]` 硬依赖 |
| 启动/热路径日志 | 启动 2 条 Info；注册/轮询多条 Info（空容器每 5 帧刷屏）；未加载 UI 时 `uGUI.main` 持续刷 LogError | 仅保留启动 1 条 `Equippable Item Icons loaded.`、重复图标 1 条 Warning、语言读取 1 条 Info；不再触发 `uGUI.main` 报错 |
| 注册时机 | 要求 `uGUI.main.quickSlots` 已存在，否则 NRE 且不补建 | 未就绪时延后，由等待协程自动补建 |
| `WaitForQuickSlots` | 直接解引用当前 UI，切换场景可能 NRE 永久卡死 `CoroutineActive` | 全程判空，继续等待 |
| 列表清理 | `foreach` 中 `Remove` 潜在 `InvalidOperationException` | 安全下标遍历 |
| 蓄力释放 | 释放后 3 秒内的下一次释放被 `timeNextSound` 条件吞掉、`charge` 清 0 | 释放只由蓄力值阈值决定；取消时重置回 `MinCharge` |
| 每帧回调轮询 | 无按键时也每帧求值 `CanActivate` / `DetailedCanActivate` / `CanActivateDefault` | 仅按键事件 / 按住按键时求值 |
| 图标显隐刷新 | 每 5 帧 `SetActive(false)` → 再 `SetActive(true)` 全部容器 | 仅在状态变化时 `SetActive` |
| 共享事件健壮性 | 单个图标回调异常会中断其余图标并传回游戏 `Equipment` 事件 | 每个图标独立 `try/catch` + Warning |
| 本地化 | 无语言文件、Mods 选项只有英文 | 新增中英语言包 + 选项标题/标签/提示汉化（Mods 页显示中文） |
| 版本 | `BepInPlugin` = 1.4.1（Nexus 包标 1.0.0，`AssemblyVersion` 1.0.0.0） | 保留 `BepInPlugin` 1.4.1（前置库兼容依赖方版本检查）；包名按本版版本号 `v1.4.1` |

**没动的（及原因）**
- 图标布局算法：x 方向左右交替 80 像素间距、y 固定 `50f`（上游先算了 `position2.y / position.y` 又被常量 50 覆盖）、`InvertIcon` 旋转 `(0, 180, 180)`、`iconSizeScale` 直接作用于容器 `localScale`——属于上游既定观感，原样保留。
- `iconSizeScale` 未暴露到 Mods 页（上游 `Config` 没给它 `[Slider]`，默认 `MemberProcessing = Explicit` 只生成带特性的 `SoundsActive`）；不擅自新增选项，README 说明可手改 JSON。
- `ChargableEquippableItem.charging`、`DetailedActivate`、`ChargingStartSound` 等上游未使用/未播放的公开字段保留不动（前置库必须保持二进制兼容，删除字段会让旧依赖模组 `MissingFieldException`）。
- `ActivatedEquippableItem` 的 `CanActivateDefault` 检查 `Cursor.visible`、`ChargableEquippableItem` 的不检查——保持各自原语义。
- `UpdatePositions` 仍是每 5 帧（约 12 Hz）刷新位置，以兼容快捷栏动态变化；只优化了无谓的 `SetActive` 切换。
- `HudItemIconManager.Awake` 的单例去重语义（旧实例优先、`Destroy(this)`）与 `Player.Start` 每次重挂组件的行为保持不变。
- 上游 `HudItemIcon.SetProgress(0f, (FillMethod)3)` / `1f, (FillMethod)3` 改为等价的 `FillMethod.Vertical` 枚举名（值仍为 3）。
- 未改动游戏 / Nautilus 本身，例如 Nautilus `OptionsMenuBuilder` 没有把 `[Toggle]` 的 Tooltip 传进 `ModToggleOption.Create` 的现状。

## 目录

```
EquippableItemIcons/
├── README.md
├── src/EquippableItemIcons/
│   ├── EquippableItemIcons.csproj     # net472，引用真实游戏程序集 / BepInEx / Harmony / Nautilus
│   ├── QMod.cs                        # 插件入口（Harmony PatchAll + Nautilus 配置注册）
│   ├── Config.cs                      # Nautilus ConfigFile（SoundsActive / iconSizeScale）
│   ├── HudItemIconManager.cs          # Player 上的图标管理器
│   ├── GameAccess.cs                  # publicized 成员 → AccessTools 访问器（新增）
│   ├── Localization.cs                # 选项文本懒加载（新增）
│   ├── API/
│   │   ├── HudItemIcon.cs
│   │   ├── ActivatedEquippableItem.cs
│   │   ├── ChargableEquippableItem.cs
│   │   └── Registries.cs
│   ├── Patches/
│   │   ├── PlayerPatches.cs
│   │   └── OptionsLocalization.cs     # Mods 选项汉化补丁（新增）
│   ├── Utility/
│   │   └── Utility.cs                 # namespace UtilityStuffs
│   └── language/
│       ├── Chinese (Simplified).json
│       └── English.json
└── work/
    ├── original/                      # 上游原包解压（不入库）
    ├── decompiled/                    # ilspycmd 反编译产物（不入库）
    ├── package.py                     # 打包到 release/可装备物品图标_Nautilus_v1.4.1.zip
    └── out/                           # 打包暂存
```
