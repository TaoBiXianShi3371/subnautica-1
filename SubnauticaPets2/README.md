# 深海宠物（Subnautica Pets 2）

在基地里驯养《深海迷航》生物的宠物系统：扫描样本中的 DNA、解锁宠物控制台与宠物制造机、制作并管理自己的宠物。

> 来源：反编译自上游 `SubnauticaPets2` v2.13.0 成品 DLL（2023 年 BepInEx + Nautilus 版本），按真实游戏程序集（Assembly-CSharp + BepInEx 5.4.23 + Nautilus 1.0.0-pre.56）重新编译。上游已经是 BepInEx + Nautilus 插件，无框架移植。作者：DaftAppleGames；插件 GUID：`com.daftapplegames.subnauticapets2`。硬依赖：**Nautilus**（`com.snmodding.nautilus`）。

## 安装

将 zip 解压到 `BepInEx/plugins/`（插件目录名保持上游 `SubnauticaPets2_SN`）：

```
BepInEx/plugins/SubnauticaPets2_SN/
├── SubnauticaPets2.dll
├── Assets/
│   ├── subnauticapets2assetbundle            # 93 MB 原版资源包，未改动
│   ├── subnauticapets2assetbundle.manifest
│   └── SubnauticaPets2_SN.manifest
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json                          # 仅作翻译键表，不注册进 Nautilus English 行
└── LICENSE.txt
```

- 前置：**Nautilus**（BepInEx 5.4.23 插件目录 `BepInEx/plugins/Nautilus/`）。
- 运行期配置由 Nautilus `ConfigFile` 写在 `BepInEx/config/SubnauticaPets2/config.json`；本包**不携带任何 `Configurations/*.json`**。
- 存档数据由 Nautilus `SaveDataCache` 保存（`SaveData` 文件名 `SubnauticaPets`），记录每只宠物的 `PrefabId` / 名称 / 类型。

## 玩法与物品

### 物品与解锁链路

| TechType / ClassID | 中文名 | 类型 | 制作位置 | 解锁方式 |
|---|---|---|---|---|
| `PetConsole` | 宠物控制台 | 基地室内模块（`TechGroup.InteriorModules` / `TechCategory.InteriorModule`） | 栖息地建造器 → 室内模块 | 扫描 **3 个** `PetConsoleFragment`（每个 5 秒）→ 解锁蓝图 |
| `PetFabricator` | 宠物制造机 | 基地室内模块（`TechGroup.InteriorModules` / `TechCategory.InteriorModule`） | 栖息地建造器 → 室内模块 | 扫描 **3 个** `PetFabricatorFragment`（每个 5 秒）→ 解锁蓝图 |
| `PetConsoleFragment` | 宠物控制台碎片 | 可扫描碎片 | — | 10 个固定世界生成点；扫描后销毁（需 3 个解锁控制台） |
| `PetFabricatorFragment` | 宠物制造机碎片 | 可扫描碎片 | — | 9 个固定世界生成点；扫描后销毁（需 3 个解锁制造机） |
| `AlienRobotPet` | 外星机器人宠物 | 可驯养宠物（PetFabricator 制作） | 宠物制造机 | 制作即得（制造机需先解锁） |
| `BloodCrawlerPet` | 血爬虫宠物 | 可驯养宠物 | 宠物制造机 | 制作即得 |
| `CaveCrawlerPet` | 洞穴爬行蟹宠物 | 可驯养宠物 | 宠物制造机 | 制作即得 |
| `CrabSquidPet` | 蟹鱿宠物 | 可驯养宠物 | 宠物制造机 | 制作即得 |
| `CatPet` | 宠物猫 | 额外宠物（`EnableBonusPets` 开关） | 宠物制造机 | 制作即得 |
| `DogPet` | 宠物狗 | 额外宠物（`EnableBonusPets`） | 宠物制造机 | 制作即得 |
| `RabbitPet` | 宠物兔 | 额外宠物（`EnableBonusPets`） | 宠物制造机 | 制作即得 |
| `SealPet` | 宠物海豹 | 额外宠物（`EnableBonusPets`） | 宠物制造机 | 制作即得 |
| `WalrusPet` | 宠物海象 | 额外宠物（`EnableBonusPets`） | 宠物制造机 | 制作即得 |
| `FoxPet` | 宠物狐狸 | 额外宠物（`EnableBonusPets`） | 宠物制造机 | 制作即得 |
| `AlienRobotPetDna` | 外星机器人 DNA 样本 | 可拾取样本 | — | 开局即可见（`unlockAtStart`）；世界生成 + 固定生成点 |
| `BloodCrawlerPetDna` | 血爬虫 DNA 样本 | 可拾取样本 | — | 同上 |
| `CaveCrawlerPetDna` | 洞穴爬行蟹 DNA 样本 | 可拾取样本 | — | 同上 |
| `CrabSquidPetDna` | 蟹鱿 DNA 样本 | 可拾取样本 | — | 同上 |

PDA 百科条目：`PetConsole`、`PetFabricator`、`PetDna`；地图室资源节点补丁会为 4 个 DNA TechType 显示 `Scanner_*` 文本与图标。

### 配方（`ModMode = Adventure`）

| 产物 | 配方 |
|---|---|
| `PetConsole` | Titanium ×3、ComputerChip ×1、CopperWire ×2、Glass ×1 |
| `PetFabricator` | Titanium ×5、ComputerChip ×1、CopperWire ×2、CrabSquidPetDna ×1、AlienRobotPetDna ×1、BloodCrawlerPetDna ×1、CaveCrawlerPetDna ×1 |
| `AlienRobotPet` | Gold ×1、CopperWire ×1、ComputerChip ×1、Titanium ×2、AlienRobotPetDna ×3 |
| `BloodCrawlerPet` | Gold ×1、AcidMushroom ×1、Salt ×1、BloodCrawlerPetDna ×3 |
| `CaveCrawlerPet` | Gold ×1、Sulphur ×1、Salt ×1、CaveCrawlerPetDna ×3 |
| `CrabSquidPet` | Gold ×1、JellyPlant ×1、Salt ×1、CrabSquidPetDna ×3 |
| `CatPet` / `DogPet` / `RabbitPet` / `SealPet` / `WalrusPet` / `FoxPet` | Gold ×1、Titanium ×1、Salt ×1（无 DNA 需求） |

### 配方（`ModMode = Creative`）

所有基地部件与宠物配方统一改为 **Titanium ×1**；玩家进入世界 3 秒后 `UnlockUtils.UnlockAllIfCreativeMode()` 解锁 `PetFabricator`、`PetConsole`、`PetFabricatorFragment`、`PetConsoleFragment` 蓝图、对应 PDA 百科条目，并执行 `PetDna` 百科故事目标。

### DNA 样本生成

每个 DNA 样本生成数量 `count = 1`，同时注册生物群系战利品表与固定生成簇（`CreateFixedSpawnClusters`，偏移表 5 个点：`(0,0,0)`、`(3,0,0)`、`(-1.5,0,2.6)`、`(-1.5,0,-2.6)`、`(0,0,4.5)`）：

| DNA | 群系数量 | 概率 | 固定生成簇（中心 × 数量） |
|---|---|---|---|
| `AlienRobotPetDna` | 21 | 0.05 | (292.63, -103.24, 414.9)×2、(-381.88, -122.79, 623.95)×3、(-503.13, -96.74, -56.38)×4、(16.01, -26.85, -243.06)×5 |
| `BloodCrawlerPetDna` | 19 | 0.08 | (78.52, -46.4, 389.12)×3、(-1599.49, -353.97, 79.63)×4、(-628.11, -109.64, -37.28)×2（从偏移 2 开始） |
| `CaveCrawlerPetDna` | 20 | 0.10 | (-394.39, -138.44, 666.46)×2、(-769.64, -222.83, -729.66)×3、(-1448.19, -346.24, 768.21)×4 |
| `CrabSquidPetDna` | 20 | 0.06 | (85.92, -33.9, 128.91)×2、(-27.72, -30.77, -418.56)×3、(396.7, -26.9, -175.9)×4、(380.36, -24.6, -209.09)×4 |

DNA 样本的 `LargeWorldEntity` 调整/落地逻辑：`PetDna.Start()` 等待 `LargeWorldStreamer` 范围加载完成后，最多尝试 120 帧在 25 米范围内向下探测地面；失败则输出 `Debug.LogWarningFormat` 并销毁该样本。生成后按固定种子计算随机卧姿。完整群系 ID 列表见 `src/SubnauticaPets2/DaftAppleGames.SubnauticaPets.Pets/PetDnaPrefabs.cs`。

### 宠物行为与数值

- 基础生命值：`LiveMixinData.maxHealth = 50`，初始 `health = 50`（`PetPrefabConfigUtils.AddCustomPetComponents`）。
- 制作/生成：在宠物制造机完成宠物配方时，`GhostCrafterPatches` 拦截 `OnCraftingEnd`，重置制造器并在生成点生成宠物；默认名 `Test Subject <宠物列表数量+1>`，挂到基地 `Base` 下，朝玩家反方向做出生落位（`SimpleMovement.BeginSpawnSettlement`）。
- 状态机 `PetStateController`：`Idle`（待机 3–10 秒，10% 概率播放随机身体动画/叫声）→ `Wandering`（随机移动 2–10 米、偏转 30–140°）→ `MovingTo`（走到指定位置）；`Sleeping` 由昼夜标量触发（入睡 0.85±0.05、醒来 0.15±0.05）；`Dead` 进入 `KilledAction`，禁用 `SimpleMovement` 与碰撞体。
- 移动 `SimpleMovement`：默认 `moveSpeed = 0.8`、`rotateSpeed = 4`、到达容差 `0.05`；前方地面探测、边界/障碍绕行（0.25 秒冷却）、离地 0.5 秒回退到最近安全点（每 0.2 秒记录）、卡住检测（每 1 秒移动 <0.05 触发）、出生落位超时 6 秒。
- 交互 `PetHandTarget`：悬停显示「宠物 <名字>」与「呼唤 <名字>」；**左键**播放随机动画/叫声；**右键**让宠物走向玩家；死亡后显示遗体文本且不可交互。`Pet.OnKill()` 发出告别消息（`Alert_PetDeadFarewell` / `Alert_PetDeadGoodBoy`）、注销存档记录，10 秒后销毁。
- 控制台 `PetConsole`：需要基地供电（`PowerConsumer` + `PowerReceiver`），列出同基地宠物并按名称排序；可**重命名**（右侧按钮）、**杀死选中**（5 秒确认倒计时）、**全部杀死**（5 秒确认）、**同步/刷新列表**；选中行高亮，未建成或断电时显示对应屏幕。**右键（RightHand）**关闭控制台输入面板（`PetConsoleInput.OnButtonDown`）。
- 控制台指令：`killallpets`（`PetCommands.KillAllPetsCommand`）→ 屏幕提示「正在清除所有宠物！」并杀死全部宠物。
- 别处兼容：`BaseFoundationPiecePatches` 在 `BaseMoonpool(Clone)` 入口生成宠物阻挡碰撞体与 `MoonpoolPetCollisionFilter`（忽略非宠物碰撞，避免宠物掉入月池或被自定义载具卡住；可在选项禁用）；`PictureFramePatches` 禁用控制台预制体上的 `PictureFrame`；`GroundMotorPatches` 禁止把宠物当作移动平台；`UGuiMapRoomResourceNodePatches` 设置 DNA 资源节点文本。
- 未启用的遗留逻辑：`Pet.SetPetHappiness()` 定义存在但未被调用；`PetHappiness` 枚举与 `Happiness` 属性保留。

### Mods 选项

菜单位置：**选项 → Mods → 深海宠物**（Nautilus `ConfigFile`，`BepInEx/config/SubnauticaPets2/config.json`）：

| 界面标签（中文） | cfg 字段 | 类型 | 默认值 | 说明 | 重启生效 |
|---|---|---|---|---|---|
| 启用额外宠物 | `EnableBonusPets` | 开关 | `true` | 勾选后猫、海豹、狗、海象、狐狸、兔子加入宠物制造机可制作列表 | 需要 |
| 详细日志 | `DetailedLogging` | 开关 | `false` | 打开后把 `ModDebugLog.LogDebug` 写入 BepInEx 日志（输出到 `%LOCALAPPDATA%low\Unknown Worlds\Subnautica\Player.log`），实时生效 | 否 |
| 模组模式 | `ModMode` | 选项（`Adventure` 冒险 / `Creative` 创造） | `Adventure` | 冒险模式正常配方与扫描解锁；创造模式所有基地部件/宠物配方改为 Titanium ×1，并在进入世界 3 秒后解锁全部部件、宠物、碎片蓝图与百科 | 需要 |
| 禁用月池碰撞体 | `DisableMoonpoolCollider` | 开关 | `false` | 跳过高脚月池入口宠物阻挡碰撞体的生成 | 需要 |
| 制作人员 | `Credits` | 按钮 | — | 显示 `AboutCanvas.prefab`（版本号 `v2.13.0`） | 否 |

> 说明：上游 Nautilus 版本（1.0.0-pre.56）的 `OptionsMenuBuilder` 对 Toggle/Choice 不传入 tooltip，因此这些选项的悬浮提示由 Nautilus 自身决定是否显示；标签、菜单标题与选项值已在中文环境翻译。英文环境回退到英文标签。

## 与上游 2.13.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 框架 / 依赖 | BepInEx + Nautilus（`[BepInDependency("com.snmodding.nautilus")]` 硬依赖） | 相同；版本号保持 `2.13.0`，GUID 保持 `com.daftapplegames.subnauticapets2` |
| 反编译归一化 / publicized 访问 | 反编译产物含 `((T)(ref x))`、`Object.op_Implicit`、`_003F`；直接访问受保护成员 | 全部归一化为可编译 C#；`Pet.cs` 的保护成员 `SwimBehaviour.GoToInternal` / `CreatureAction.swimBehaviour` 改用公开 `SwimTo` 与 `GetComponent<SwimBehaviour>()`；`PetConsoleInput.Awake/Update` 改为 `protected override`；`PetFabricator` 的 `AccessTools.FieldRef`；`ModAudioUtils` 的 FMOD `out` 参数与私有 `evt` 反射；`PetFabricatorPrefab` 使用 `CraftTree.Type`；`PetDna` 显式 `UWE.Utils` 与 `System.Random` |
| 本地化 | `Localization/English.json` 等 5 种语言，随包以 `RegisterLocalizationFolder("Localization")` 全部注册（会把 `English.json` 注册进 Nautilus English 行） | 改为 `language/Chinese (Simplified).json` + `language/English.json`（键表，**不注册**）；新增 `Localization.cs`，英文文案在代码内注册到 English 行，非 English 语言文件逐个 `LanguageHandler.RegisterLocalization` 注册；新增 106 条键（90 条上游键 + 16 条菜单/选项/交互/HUD 键），中文全量翻译；C# 源码无中文字符串 |
| Mods 选项汉化 | 标签与菜单标题硬编码英文，无中文 | 菜单标题和 Choice 选项经 `AddHeading` / `AddChoiceOption` 前缀翻译；Toggle/Choice/Button 标签使用 `LabelLanguageId`；默认英文回退保持 |
| 日志 / 版本信息 | `Awake` 输出两条带 `PluginName`/`VersionString` 的 `LogInfo`；`UnlockUtils.UnlockTechType` 每次解锁都 `LogInfo`；142 处 `LogDebug` 受 `DetailedLogging` 控制 | 删除 `VersionString`、未使用的 `LatestSaveDataVersion` 字段和两条版本启动 `LogInfo`；启动只保留 1 条 `SubnauticaPets2 loaded.` + 1 条语言注册日志；`UnlockUtils` 降为 `LogDebug`；`ModDebugLog` 的 142 处调试日志保留在 `DetailedLogging`（默认关）之后；无游戏/模组版本检测逻辑 |
| 健壮性 | `AssetBundle.LoadAllAssets()`/`LoadAsset` 前不判空；`GhostCrafterPatches.OnCraftingEnd_Prefix` 不判 `PetFabricator`；`GroundMotorPatches` 不判 `go`；自定义宠物/DNA预制体缺失直接 NRE；`Harmony.PatchAll()` 无保护 | 增加 `ModAssetBundleUtils` 资源包/资源缺失判空与错误日志；`RegisterCustomPet` 与 `PetDnaPrefabs.RegisterAll` 缺失预制体时记录错误并返回；`OnCraftingEnd`、`IsValidPlatform` 空引用保护；`Harmony.PatchAll()` 包 `try/catch` |
| 重复加载 | `PetConsolePrefab` / `PetFabricatorPrefab` 注册时对同一弹窗贴图执行两次 `GetObjectFromAssetBundle` | 复用首次读取到的 Sprite，少一次资源包查询 |
| 魔法数字 | 配方/枚举大量强制转换整数（`(TechType)16`、`(TechGroup)12` 等） | 改为当前真实枚举名（`TechType.Titanium`、`TechGroup.InteriorModules`、`TechCategory.InteriorModule`、`LargeWorldEntity.CellLevel`、`Story.GoalType.Encyclopedia`、`GameInput.Button`、`HandReticle.IconType/TextType`、`QueryTriggerInteraction.Ignore` 等），数值逐一核对一致 |
| 配置目录 | 插件目录不带 `Configurations/*.json`；配置在 `BepInEx/config/SubnauticaPets2/config.json` | 相同 |
| 语言目录 | `Localization/`（含 `.meta` 与法/波/俄/西语文件） | `language/`（仅中文 + 英文键表），删除 `.meta` 与其它语言文件 |

**没动的**：

- `Assets/subnauticapets2assetbundle`（93 MB）及 manifest 原样保留，未改任何 prefab、贴图、模型、音频。
- 宠物 AI 与行为参数（`SimpleMovement`、`WanderAction`、`IdleAction`、`SleepAction`、`PetStateController`、`PetAnimator` 的数值与动画名）、健康值 50、`PetDna` 落地算法与 120 次探测/种子姿态。
- 所有 TechType ClassID、配方与数量、扫描次数（3）/扫描时间（5 秒）、控制台/制造机/碎片生成点坐标与朝向、宠物制造机自定义配方树、创造模式解锁清单、存档结构与字段名（`SaveData.Version` 字段保留）。
- 142 条 `ModDebugLog.LogDebug` 调试日志（默认 `DetailedLogging = false` 不输出）及 `ModLog` 级别实现。
- 未引用但保留的辅助类/方法（`ModOptionsEx`、`RecipePreset`、`CleanUpSerializer`、`ConstructableListener`、`FreezeOnSettle`、`AlignToFloorOnStart`、`RotateIcon`、`RotateModel`、`PetHappiness` 相关逻辑、`PetConsole._confirmButtonText` 等），以保证类型清单与上游业务类型一一对应。
- 未做游戏实机运行（按任务要求不部署到游戏目录），未验证实机日志。

## 目录

- `src/SubnauticaPets2/`：源码、csproj、`language/English.json`、`language/Chinese (Simplified).json`（**不含大资源包**）
  - 新增 `Localization.cs`、`DaftAppleGames.SubnauticaPets.Patches/OptionsLocalizationPatches.cs`
  - 归一化后的反编译源码按上游命名空间/目录保留
- `work/package.py`：打包脚本（从 `work/original/plugins/SubnauticaPets2_SN/Assets` 直接复制 93 MB bundle，不进入 `src/`）
- `work/original/`：上游原包解压（含 bundle，已 gitignore）
- `work/decompiled/`：反编译产物（已 gitignore）
- `work/t1.txt` / `work/t2.txt`：旧/新 DLL 类型清单
- `work/build*.log`：编译日志

## 构建与验证

- 构建：`DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build src/SubnauticaPets2/SubnauticaPets2.csproj -c Release` → **0 错误 0 警告**。
- 类型对比：旧 DLL 113 类 / 新 DLL 117 类；`comm` 差异仅为编译器生成闭包类/`EmbeddedAttribute`/`RefSafetyRulesAttribute` 与本版新增的 `Localization`、`AddHeading_Localize`、`AddChoiceOption_Localize`；业务类型一一对应。
- 发布包：`release/深海宠物_Nautilus_v2.13.0.zip`（22.86 MB，7 个文件）。
- 未部署到游戏目录，未实机运行；上线前需在游戏内确认加载日志、中文选项/交互文本与宠物生成流程。
