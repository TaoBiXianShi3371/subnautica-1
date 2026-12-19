# 海蛾号气囊（Seamoth Air Bladder）

为《深海迷航》增加一个海蛾号升级模块「海蛾号气囊（Seamoth Air Bladder）」：装进海蛾号的升级模块槽后，按对应的快捷槽（Selectable 模块按键）即可在水下向海蛾号充气，获得额外浮力快速上浮；再次按下放气。气量有限，用完后自动放气，浮在水面附近/停靠月池时自动回充，并在海蛾号 HUD 模块图标上显示剩余气量圆环。

> 来源：反编译自上游 `Seamoth Air Bladder-2977-1-1-1-1770154346.zip` 内的 `SeamothAirBladder/SeamothAirBladder.dll`（v1.1.1），按当前真实游戏程序集（`Assembly-CSharp` / `Assembly-CSharp-firstpass` / `UnityEngine.*` / `BepInEx` / `0Harmony` / `Nautilus`）重新编译。
> 作者 **visolar6**；插件 GUID `com.visolar6.seamothairbladder`；程序集 `SeamothAirBladder.dll`；版本 **1.1.1**（保持上游版本号）。
> 依赖：**BepInEx 5.4.23.x**、**Nautilus**（`com.snmodding.nautilus`，硬依赖；本版已显式声明 `[BepInDependency(..., HardDependency)]`）。

## 安装

前置：BepInEx 5.4.x + Nautilus（游戏目录 `BepInEx/plugins/Nautilus/`）。

解压 `release/海蛾号气囊_Nautilus_v1.1.1.zip` 到 `BepInEx/plugins/`，目录为 `BepInEx/plugins/SeamothAirBladder/`（与上游包内目录名一致）：

```
BepInEx/plugins/SeamothAirBladder/
├── SeamothAirBladder.dll
├── Assets/
│   ├── Audio/
│   │   ├── sfx_tool_airbladder_equip_fillair_01.wav   (239,916 B，回充音效)
│   │   ├── sfx_tool_airbladder_unequip_01.wav         (80,684 B，上游附带，代码未引用)
│   │   └── sfx_tool_airbladder_use_01.wav             (1,336,888 B，充气音效)
│   └── Sprite/
│       └── seamothairbladder.png                      (11,048 B，物品/HUD 图标)
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

- 插件目录内**没有** `Configurations/*.json`；运行期配置在 `BepInEx/config/SeamothAirBladder/config.json`，气量存档状态在 `BepInEx/config/SeamothAirBladder/seamothairbladder.json`（均由 Nautilus/本模组运行时生成）。
- 上游的 `Localizations.xml` 已不再使用/不打包（改为 `language/*.json`，见下方差异表）。
- 若旧版曾装在其它目录，请先删除旧目录，避免同一插件加载两次。

## 玩法与参数

- **物品**：
  - 物品 ID / ClassID：`SeamothAirBladderModule`（`TechType` 由 Nautilus `EnumHandler.AddEntry<TechType>` 动态分配）。
  - 显示名：`Seamoth air bladder` / 简体中文 `海蛾号气囊`
  - 描述：`A module that increases the Seamoth's buoyancy, allowing it to ascend quickly.` / `一个增加海蛾号浮力的模块，使其能够快速上浮。`
  - 图标：`Assets/Sprite/seamothairbladder.png`，运行时 `Texture2D` + `ImageConversion.LoadImage` 读成 `Sprite`（ARGB32、Bilinear、Clamp，PPI 100），并强制把 sprite 名设为 `seamothairbladder`（HUD 进度条按此名找槽位）。
  - 背包尺寸：1×1（`WithSizeInInventory(new Vector2int(1, 1))`）。
  - 预制体：`CloneTemplate(Info, TechType.SeamothTorpedoModule)`，克隆原版**海蛾号鱼雷模块**的外观与拾取/模块组件。
  - 安装槽：**海蛾号模块槽** `EquipmentType.SeamothModule`（值 13），快捷槽类型 `QuickSlotType.Selectable`（值 3），能量消耗 `0`。
  - 唯一性：同一载具只能装 1 个。Harmony 前缀挂在 `Equipment.AddItem`：若 `Equipment.owner` 上有 `Vehicle`，取 `Equipment.GetSlots(EquipmentType.VehicleModule)`（`IsCompatible(VehicleModule, SeamothModule/ExosuitModule)` 为真，即包含海蛾号/海虾号模块槽），发现已有同款模块时弹出 `Air bladder system already installed` / `气囊系统已安装` 并拒绝放入；正在移动/换槽的同一 `InventoryItem`（已在目标槽位表里但还没写入）不会误判。
- **解锁条件**：
  - `SetUnlock(TechType.WiringKit, 1)` + `WithCompoundTechsForUnlock({ TechType.Silicone, TechType.Bladderfish })`：`WiringKit`（接线盒，33）解锁触发的 AnalysisTech 表 + 复合前置需要 `Silicone`（硅橡胶，17）与 `Bladderfish`（膀胱鱼，2515）都已解锁（Nautilus `KnownTechHandler.SetCompoundUnlock`）。即实际进度相当于「已有接线盒/硅橡胶蓝图并解锁膀胱鱼」后蓝图出现。
  - PDA 蓝图分类：`TechGroup.VehicleUpgrades`（6）→ `TechCategory.VehicleUpgrades`（11），排在 `SeamothSonarModule`（海蛾号声呐模块，2110）之后。
- **制作位置与配方**：
  - 制作台：**载具升级控制台**（月池内）`CraftTree.Type.SeamothUpgrades`（6）→ 标签页 `SeamothModules`；制作时间 **2.5 秒**，产出 1 个：

    | 材料 | TechType | 数量 |
    |---|---|---|
    | 接线盒（Wiring Kit） | `WiringKit`（33） | 1 |
    | 硅橡胶（Silicone Rubber） | `Silicone`（17） | 4 |
    | 膀胱鱼（Bladderfish） | `Bladderfish`（2515） | 4 |

- **使用方式与数值**（`SeamothAirBladderBehavior` 内常量）：
  - 装载后，海蛾号驾驶 HUD 的对应快捷槽会出现该模块；按下该快捷槽（`Selectable`）：
    - 当前**未充气**且在海面以下（`transform.position.y < 0`）且 `AirRemaining > 0` → `Inflate()`：`IsInflated = true`，播放充气音效。
    - 当前**已充气** → `Deflate()`：`IsInflated = false`，充气音效 0.5 秒淡出。
    - 已经充气时再按不会重复充气；在水面上/气量 0 时按不会生效（且不再写日志）。
  - 气量参数：

    | 常量/属性 | 数值 | 说明 |
    |---|---|---|
    | `AirCapacity` | 100 | 气量上限 |
    | `AirDischargeRate` | 10 /秒 | 充气期间消耗速度 → 满气可持续上浮 **10 秒** |
    | `AirRechargeRate` | 40 /秒 | 水面附近自动回充速度 → 0→满 约 **2.5 秒** |
    | 初始 `AirRemaining` | 100 | 新载具满气；有存档状态时按 `PrefabIdentifier.Id` 恢复 |
    | `RechargeSurfaceLevel` | -0.5 m | `transform.position.y >= -0.5` 时自动回充 |
    | 回充音效冷却 | 2 秒 | 每帧检测：上一帧低于 -0.5、本帧不低于 -0.5 且有损耗时播放一次，`Time.time - lastRechargeSoundTime >= 2` |
    | `Constants.SurfaceLevel` | 0 m | `y >= 0` 视为到水面：强制 `Deflate()` |

  - 充气期间的物理（每帧 `Update`）：
    1. 若 `y >= 0`（露出水面）：若 `Rigidbody.velocity.y > 0`，施加向下 `AddForce(Vector3.down * (velocity.y * mass * 0.8f), ForceMode.Acceleration)` 把上冲压住，然后 `Deflate()`。
    2. 否则扣气 `AirRemaining -= 10 * Time.deltaTime`，到 0 时钳到 0 并 `Deflate()`。
    3. 剩余气量 > 0 时对 `Rigidbody` 施加向上浮力：`AddForce(Vector3.up * clamp(BuoyancyForce, 1000, 5000), ForceMode.Force)`。
  - 停靠/月池：`SeaMoth.OnDockedChanged(docked = true)` 后缀 → 若 `AirRemaining < AirCapacity`，立即回满并延迟 1 秒播放回充音效。
  - 卸载保护：每帧检查海蛾号槽位绑定里是否还有该模块（无分配遍历）；连续 10 帧没有则 `Destroy(this)`（模块被移除/换掉时自动清理）。
  - 状态持久化：`IngameMenu.SaveGameAsync` 前缀 + 组件 `OnDestroy` 时把每辆海蛾号的 `AirRemaining` 按 `PrefabIdentifier.Id` 写入 `BepInEx/config/SeamothAirBladder/seamothairbladder.json`；载具 `Awake` 时按键恢复。
  - HUD 气量条：在海蛾号 HUD 的 `ScreenCanvas/HUD/Content/QuickSlots` 子节点中找 `QuickSlot Icon*` 且 `Foreground` 的 `uGUI_Icon.sprite.name` 含 `seamothairbladder`、且槽位带 `uGUI_ItemIcon` 的节点；在槽位下创建 `AirBladderBar_BG` → `AirBladderBar`，复制原版 `Resources.FindObjectsOfTypeAll<Material>()` 里的 `UI/IconBar` 材质并设置半径 37 / 宽 8 / 圆心偏移等参数（67×67），每帧把 `_Value` 设为 `clamp01(AirRemaining / 100)`。开始驾驶海蛾号时（`SeaMoth.OnPilotModeBegin` 后缀）启动协程最多重试 20 次 × 0.1 秒定位槽位；结束驾驶（`OnPilotModeEnd` 后缀）隐藏；模块增删（`OnModuleAdded/OnModuleRemoved`）时刷新位置。
  - 音效：`sfx_tool_airbladder_use_01.wav`（充气，`AudioSource` 音量 0.3，3D `spatialBlend=1`）；`sfx_tool_airbladder_equip_fillair_01.wav`（回充，`PlayOneShot`，`AudioSource` 音量 0.15）；`sfx_tool_airbladder_unequip_01.wav` 上游包附带但代码从未加载，原样随包保留。
- **配置项**（Nautilus `[Menu]`/`[Slider]` 属性式 `ConfigFile`，保存在 `BepInEx/config/SeamothAirBladder/config.json`，键名 = 字段名）：

  | Mods 页标签（英 / 中） | cfg 键 | 类型 | 默认值 | 范围 / 步长 | 说明 |
  |---|---|---|---|---|---|
  | `Buoyancy Force` / `浮力` | `BuoyancyForce` | `float` | `3500` | 滑块 `2000`–`5000`，步长 `10` | 气囊充气时每帧施加的向上力（`ForceMode.Force`）。数值越高上浮越快。tooltip：`Adjusts the upward force applied when the Seamoth air bladder is activated. Higher values result in faster ascents.` / `调整海蛾号气囊激活时施加的向上力。数值越高，上浮速度越快。` |

  - 代码里实际生效的钳制范围是 `Constants.MinBuoyancyForce = 1000` 到 `Constants.MaxBuoyancyForce = 5000`；滑块下限是 2000，手动改 `config.json` 到 1000–2000 之间仍然有效（上游原样保留）。
  - Mods 页里拖动滑块立即写入配置并立刻生效（每帧读 `Plugin.Options.BuoyancyForce`）；手动改 `config.json` 需重启游戏。
  - 菜单标题为 `Seamoth Air Bladder`（Nautilus 属性式菜单标题直接取 `[Menu]` 名，不经语言表；标签与 tooltip 已汉化）。

## 本次修复 / 清理

### 1. 性能：每帧 `TechType[]` 分配（`SeamothAirBladderBehavior.HasAirBladderModule`）

- 现象：每辆装过气囊模块的海蛾号，无论是否驾驶/是否充气，每个 `Update` 都调用一次 `HasAirBladderModule()`。
- 根因：上游写法 `TechType[] slotBinding = cachedVehicle.GetSlotBinding();`，而游戏 `Vehicle.GetSlotBinding()` 每次 `new TechType[slotIDs.Length]` 并逐槽查 `modules.GetTechTypeInSlot(...)`，即每帧每车一次托管数组分配。
- 改法：改为 `int slotCount = cachedVehicle.GetSlotCount(); for (i...) if (cachedVehicle.GetSlotBinding(i) == airBladderTechType) return true;`，走 `Vehicle.GetSlotBinding(int slotID)`，零分配、逻辑等价。

### 2. 泄漏：行为组件销毁后 HUD 进度条残留（`SeamothAirBladderBar.DestroyBar`）

- 现象/根因：`AirBladderBar_BG` 挂在 `ScreenCanvas/HUD/.../QuickSlot Icon` 下（不属于海蛾号物体）。上游 `SeamothAirBladderBehavior.OnDestroy()` 只保存气量，不清理 `barRoot`；载具被摧毁（例如压深炸毁）或模块移除 10 帧后组件销毁时，HUD 上会留下孤儿环形进度条。
- 改法：`SeamothAirBladderBar` 新增 `DestroyBar()`（`Object.Destroy(barRoot)` 并清空引用/槽位记录），在 `SeamothAirBladderBehavior.OnDestroy()` 末尾调用。模块正常移除时 `OnModuleRemoved` 仍会先 `RefreshBarPosition()` → `HideBar()`，行为不变。

### 3. 泄漏：重复 `AddComponent<SeamothAirBladderAudio>()`（`SeamothAirBladderBehavior.Awake`）

- 现象/根因：上游每次 `Awake` 都 `gameObject.AddComponent<SeamothAirBladderAudio>()`。模块移除后 behavior 在 10 帧后销毁，但 `SeamothAirBladderAudio` 及其 2 个 `AudioSource` 留在载具上；再次装入模块 → 新 behavior `Awake` 又加一个音频组件，并重新从磁盘读取/解码约 1.6 MB 的 WAV，反复装卸会不断叠加。
- 改法：`Awake` 先 `GetComponent<SeamothAirBladderAudio>()`，为空才 `AddComponent`；已存在则复用（clip 已加载）。

### 4. 日志清理（移除刷屏与无意义日志）

- `Plugin.Start()`：上游 4 条 `LogInfo`（`Patching hooks...`、`Patching localization...`、`Patching seamoth air bladder module...`、`Initialized!`）合并为 1 条 `Seamoth Air Bladder loaded.`。
- `SeamothAirBladderStateManager`：删除 3 条 `LogInfo`（`Restoring saved air for vehicle ...`、`No saved air state for vehicle ..., starting with full air.`、`Saving Seamoth air bladder states for N vehicle(s)...`），状态读写逻辑不变。
- `LanguagesHandler`：旧 XML 加载的逐条警告（`Key ... does not reference any key in game.`、`No matching localization package...` 等）随 XML 机制一并删除；新实现只在语言文件读取失败时 `LogWarning`。
- `SeamothAirBladderBar`：删除正常流程的 warning（`Could not find slot on initial creation...`、`Could not find air bladder module slot`、`QuickSlots not found`）——海蛾号生成时 HUD 槽位往往还没建好，之后由 `OnPilotModeBegin` 的重试协程定位，这些属于正常路径噪音。保留 `UI/IconBar material not found!`（真实缺失）与 20 次重试失败警告。
- `SeamothAirBladderBehavior`：删除玩家正常操作路径的 warning（`Cannot inflate ... already inflated / no air remaining / not below surface`、`Cannot deflate ... already deflated`）；`HandleInflation` 里 `Seamoth Rigidbody not found` 原本在 Rigidbody 缺失时每帧刷一次，改为只警告一次。
- 版本检测：上游 DLL 本身**没有**游戏/模组版本检测或大量调试日志逻辑，本次无需删除此类代码。
- 保留的必要日志：资源文件/贴图/音频加载失败、模块注册与 Harmony 异常、`Error while using seamoth air bladder module`、音频空引用、bar 重试 20 次失败、一次性 Rigidbody 缺失警告。

### 5. 本地化：`Localizations.xml` → `language/*.json`

- 上游用自写 `XmlSerializer`（`LanguagesHandler` + `LocalizationPackage(s)` / `Text`）读取 `Localizations.xml` 的 12 种语言，并在 `Start()` 里全部 `LanguageHandler.SetLanguageLine(key, value, lang)`；其中 `LanguagesHandler.LanguagePatch()` 从未被调用（死代码，且 `Language.main.Get(key) != null` 的判断本身可疑），本次删除。
- 本版按仓库约定：
  - `language/Chinese (Simplified).json` 由 Nautilus `LanguageHandler.RegisterLocalization` 注册（中文物品名/描述、唯一安装提示、Mods 选项标签与 tooltip 共 5 条，与上游 XML 的简体中文完全一致）。
  - `language/English.json` 仅作键表，**不注册**进 Nautilus 的 English 行（避免覆盖 TechType 语言行）；英文物品名/描述由 `PrefabInfo.WithTechType(..., "Seamoth air bladder", "A module that ...", "English", ...)` 写入 English 行，运行时直接查表的 key（`SeamothAirBladderModule_MaxOneInstalled`、选项 label/tooltip）由 `LanguagesHandler.GlobalPatch()` 用 `SetLanguageLine(..., "English")` 提供。
  - 上游 XML 里的法/西/德/意/葡/俄/日/韩/繁中/波兰/荷兰语不再打包（每语言仅 5 条），非中/英语言回退英文。
- `LocalizationPackage.cs` / `LocalizationPackages.cs` / `Text.cs` 三个 XML DTO 随旧机制删除。

### 6. 健壮性

- `Plugin.Start()` 的 `_harmony.PatchAll()` 与模组注册分别包 `try/catch` 并 `LogError`，单个失败不会阻断另一段逻辑或拖垮插件。
- 增补 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` 与 `[BepInProcess("Subnautica.exe")]`（上游只有 `[BepInPlugin]`），保证 Nautilus 先于本插件加载（`Plugin.Awake` 静态初始化即调用 `OptionsPanelHandler.RegisterModOptions<Options>()`）。
- 反编译归一化：清理 `((T)(ref x))` / `(Object)(object)` / 枚举数字字面量（`(TechType)33`→`TechType.WiringKit` 等，逐一对照游戏枚举核对：33=WiringKit、17=Silicone、2515=Bladderfish、2109=SeamothTorpedoModule、2110=SeamothSonarModule、`TechGroup.VehicleUpgrades`=6、`TechCategory.VehicleUpgrades`=11、`EquipmentType.SeamothModule`=13、`QuickSlotType.Selectable`=3、`CraftTree.Type.SeamothUpgrades`=6、`EquipmentType.VehicleModule`=9、`ForceMode.Acceleration`=1），逻辑等价；手工重写两个协程与 `FadeOutAndStop` 为 `yield` 迭代器（状态机类名编号变化，行为一致）。

## 与上游的差异

| 类别 | 上游 1.1.1 | 本版 1.1.1 |
|---|---|---|
| 编译 | 引用程序集不可考（同版本 Nautilus） | 按当前真实游戏程序集重编；net472；`SeamothAirBladder.dll` 30,720 B（上游 32,768 B） |
| 依赖声明 | 仅 `[BepInPlugin]` | 加 `[BepInDependency("com.snmodding.nautilus", HardDependency)]`、`[BepInProcess("Subnautica.exe")]` |
| 本地化 | `Localizations.xml`（12 语言）+ 自写 XML 反序列化 | `language/English.json` + `language/Chinese (Simplified).json`；非 English 注册进 Nautilus，English 只作键表；XML 与 3 个 DTO 类删除；其他 11 种上游语言丢弃（回退英文） |
| 日志 | 启动 4 条 Info、状态恢复/保存 Info、HUD 初始化 warning、操作失败 warning | 仅保留 1 条启动 Info + 真实错误/异常 warning；去掉刷屏 |
| 性能 | `HasAirBladderModule()` 每帧 `GetSlotBinding()` 分配数组 | 改用 `GetSlotCount()` + `GetSlotBinding(i)`，零分配 |
| 内存/对象生命周期 | `OnDestroy` 不清理 HUD bar；每次 `Awake` 叠加 `SeamothAirBladderAudio` | `DestroyBar()` 清理 HUD bar；复用已有 `SeamothAirBladderAudio` |
| 异常保护 | `PatchAll` / 注册无 try/catch | 分开 try/catch 并记录 |
| 死代码 | `LanguagesHandler.LanguagePatch()`、XML DTO | 随 XML 机制删除 |
| 配置/物品/配方/解锁/数值/UI/音效/存档 | — | 全部与上游一致（见上文）；配置目录 `BepInEx/config/SeamothAirBladder/config.json`、状态文件 `.../seamothairbladder.json` 与上游相同 |
| 版本号 | 1.1.1 | 1.1.1（按要求保持上游版本号，未 +1） |

**没动的（及原因）**：
- 物理手感公式（含露出水面时的 `AddForce(Vector3.down * (velocity.y * mass * 0.8f), ForceMode.Acceleration)`——带 `mass` 的加速度阻尼看起来可疑，但属于上游调好的水面刹车手感，改动会改变行为，未动）。
- 每辆海蛾号 `Awake` 时解码两段 WAV 的一次性开销（未加跨载具音频缓存，避免缓存 `AudioClip` 生命周期风险；改为复用音频组件后重复装卸不再重复解码）。
- 气量状态写入全局 `BepInEx/config/SeamothAirBladder/seamothairbladder.json`（非存档目录、跨存档共享按 `PrefabIdentifier.Id` 索引）——上游设计，未改。
- `Assets/Audio/sfx_tool_airbladder_unequip_01.wav` 未被代码引用，仍按上游原样随包附带。
- 选项滑块 `Min = 2000` 与代码钳制下限 `1000` 不一致（上游原样保留）。
- 菜单标题 `Seamoth Air Bladder` 未汉化（Nautilus 属性式菜单不支持在 `[Menu]` 名上走语言表；标签/ tooltip 已汉化）。
- HUD 圆环的位置/尺寸/颜色/材质参数与每帧 `_Value` 写入方式。

## 目录

```
SeamothAirBladder/
├── README.md
├── src/SeamothAirBladder/          # 源码 + csproj + language/*.json（入库）
│   ├── Plugin.cs, Constants.cs, Options.cs
│   ├── Config/SeamothAirBladderStateConfig.cs
│   ├── Items/SeamothAirBladderModule.cs
│   ├── Mono/SeamothAirBladderBehavior.cs, SeamothAirBladderAudio.cs, SeamothAirBladderStateManager.cs
│   ├── Patches/Equipment_AddItem.cs, IngameMenu_SaveGameAsync.cs, SeaMoth_OnDockedChanged.cs, SeaMoth_OnPilotModeBegin.cs, SeaMoth_OnPilotModeEnd.cs
│   ├── UI/SeamothAirBladderBar.cs
│   ├── Utilities/AudioHandler.cs, LanguagesHandler.cs, ResourceHandler.cs, VehicleHandler.cs
│   └── language/English.json, Chinese (Simplified).json
└── work/                           # 不入库
    ├── original/                   # 上游 zip 解压（含 wav/png，gitignored；打包从这里取 Assets）
    ├── decompiled/                 # 反编译参考（gitignored）
    ├── package.py                  # 打包脚本（DLL + work/original 的 Assets + language + LICENSE）
    ├── t1.txt / t2.txt             # 旧/新类型清单
    └── out/                        # 暂存与中间 zip（gitignored）
```

- 构建：`DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build SeamothAirBladder/src/SeamothAirBladder/SeamothAirBladder.csproj -c Release` → 0 错误 0 警告。
- 类型对比（`ilspycmd -l c`）：`comm -23 t1 t2` 仅剩 `Utilities.LocalizationHandler.{LocalizationPackage,LocalizationPackages,Text}`（被 JSON 本地化替换删除）、旧 `LanguagesHandler` 的 LINQ 闭包类（`<>c`、`<>c__DisplayClass2_0`）与两个协程状态机旧编号（`<PlayRechargeSoundWithDelay>d__40`、`<RetryRefreshBarPosition>d__36`）；`comm -13 t1 t2` 仅两个协程状态机新编号（`d__42`、`d__38`）。其余业务类型一一对应。
- 产物：`release/海蛾号气囊_Nautilus_v1.1.1.zip`（8 文件，1,548,519 B ≈ 1512 KB，MD5 `8f2a3d72a8b4c04b524a6fee39757064`；内含 `SeamothAirBladder/SeamothAirBladder.dll` MD5 `1b320262b37390771c955e969c1a5679`）。
- 未安装到游戏目录、未实机验证（按任务要求不部署）；HUD 进度条依赖游戏内 `UI/IconBar` 材质与 `QuickSlot Icon` 命名，实机请留意日志中 `UI/IconBar material not found!` / `Failed to position bar after 20 attempts` 是否出现。
