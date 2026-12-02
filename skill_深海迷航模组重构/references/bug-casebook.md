# Bug 案例集（按系列）

每条：现象 → 根因 → 修法 → 教训。遇到相似现象先翻这里。

## SlotExtender（3.0 → 3.1.0）

- **现象**：装上完全没效果。
- **根因**：Nautilus pre.56 删除了 `Nautilus.Options.ModKeybindOption`，旧 DLL 在 `Awake` JIT 时抛
  `TypeLoadException` → 所有补丁/槽位注入一条都没跑。
- **修法**：去掉 Nautilus 依赖，只留 BepInEx + Harmony。
- **教训**：`TypeLoadException` 在 JIT 阶段就发生，补丁代码再对也没用；先查引用的类型还在不在。
- **现象 2**：R/T 无反应。**根因**：`uGUI_UserInput` 用 CanvasGroup 隐藏（GO 恒 active），
  `activeInHierarchy` 恒 true → `Update` 永远 return。**修法**：读 `CanvasGroup.interactable`。
- **现象 3**：日志 `RestoreEquipment ... SeamothModule7/8 no longer compatible`。**根因**：舱门互斥只
  校验了扩展槽，原版槽不检查，第 N 槽与 N+4 槽共用舱门。**修法**：对称判定。

## SubnauticaMap（1.5.12 → 1.5.13）

- **现象**：玩家察觉不到，日志里 `Controller.Update()` 每帧 NRE。
- **根因**：`LargeWorld.GetBiome()` 返回 **null**，原代码直接 `.ToUpper()`。
- **教训**：日志里"功能正常但有异常"的要修；踩坑：bundle `subnauticamap` 与源码目录 `SubnauticaMap/` 同名，
  Windows 大小写不敏感，`rm -rf` 把源码一起删了。

## EasyCraft（1.1.6 → 1.2.0）

- **现象**：无功能 bug，全是代码质量。
- **根因**：热路径反射（`Construct` 每帧 4 次）、三个 Prefix 无条件 `return false`（内部异常 → 原版合成永久卡死）、
  魔法数字（`2003=Cyclops`）、`Console.WriteLine` 刷屏、死代码。
- **修法**：1585 行手工重写；`Reflection` 静态缓存 + `Validate()`；补丁统一"失败 → `return true`"。
- **教训**：前缀无条件 `return false` 是定时炸弹。

## ECCLibrary（2.2.5 → 2.2.9，五轮）

- **现象 1**：选项页选项不生效 / 内容注册没跑。**根因**：`AddChoiceOption` 有泛型 + 非泛式重载，
  `nameof()` 不带参数类型 → `AmbiguousMatchException` 逃出 `PatchAll` → `Awake` 当场中断。
  **修法**：指定参数类型 + `PatchAll` try/catch + 配置注册移到补丁前。
- **现象 2**：`spawn ExampleCreature` 硬崩无日志。**根因**：反编译的 `((Creature)this).Start()` 重编译成
  `callvirt` → 自己调自己 → StackOverflow。**修法**：`base.Start()`；看 `Player.log` 才能定位。
- **现象 3**：tooltip 汉化不生效。**根因**：这个 Mono 上 Harmony `ref` 参数写回不可靠（第 5 个参数）。
  **修法**：`uGUI_Controls.AssignTooltip` Postfix 直接写 `MenuTooltip.key`。
- **现象 4**：关开关后旧存档实体。**修法**：注册占位 Tombstone prefab，下一帧 `UnregisterEntity` + Destroy。

## QuickSlotsPlus（3.2.0 → 3.2.2）

- **现象**：评论区"滚轮能到所有槽、快捷键只到 1~5"。
- **根因**：**结构性**——原版 `uGUI_QuickSlots.HandleInput` 键盘只遍历 `private static readonly Button[5]`，
  滚轮走 `SlotNext()` 按 `binding.Length`。6+ 全靠上游另加的 `InputHandler` 轮询 Nautilus Button。
- **修法**：`BindingState` 缓存 + 无绑定时默认 `KeyCode` 兜底 + 启动诊断日志（`[input] extended keys with a binding: ...`）。
- **我引入的回归**：在 `GameInputSystem.Initialize` 后缀里调 `GameInput.GetBinding` → NRE 逃出
  `PlatformInitAsync` → **卡在光敏警告页**。改为 `IsInitialized` 后每帧懒刷新 + try/catch。
- **性能**：`allowItems.json` 每次调用读文件，`FirstEmpty` 每槽调一次 → 按时间戳缓存。
- **中文错字**：`快捷栁` → `快捷栏`（18 处）。

## MoreChipSlots（1.0.0.0 → 1.0.1）

- **现象**：功能正常，无 bug。
- **改动（用户：只调 bug 和性能）**：删 `Player.Update` 空后缀（每帧）、两个空转的 PDA 后缀、
  静态构造里的 `GameObject.Find`、作者调试工具；`CreateAndPatchAll` 加 try/catch；日志降噪。
- **教训**：用户明确范围时严格只动这两类，死代码列清楚再删。已存在的 cfg 不覆盖默认值。

## RadialTabs（2.0.0.1 → 2.0.1）

- **现象**：评论区"圆环能不能大一点、图标别缩"——没有任何可调项。
- **根因**：`Config` 全是 `static` 属性 + Newtonsoft 序列化 → **静态成员被跳过** →
  `Config/RadialTabs.Config.json` 永远 `{}`，配置系统完全失效。
- **修法**：改 BepInEx `ConfigFile` + Mods 选项；新增 `IconSizeShrinkPercent`（1~50，默认 1）。
- **教训**：反编译看到 static 配置类，先 `cat` 文件是不是 `{}`。
- **publicized**：`uGUI_CraftingMenu.Node` 是私有嵌套类 → `object` + 反射 + `HarmonyPrepare` 保护。

## DeExtinction（2.3.0 → 2.3.2）

- **现象**：吞咽者利维坦抓取载具时动画错位、镜头不对着嘴、潜艇不能动。
- **根因**：`GrabVehicle` 先读 `_heldVehicle.collisionModel` 后赋值 `_heldVehicle` → 首次抓取必 NRE →
  方法后半段全跳过（`_heldVehicleType` 没赋值、释放没安排）→ `Rigidbody.isKinematic=true` 永久卡死。
  **不是 ECC 重构导致的**（ECC 的 `SetOnTouchCallbackDelayed` 只是把它包成 `TargetInvocationException`）。
- **修法**：开头先赋值，用传入的 `vehicle` 访问碰撞模型，`Rigidbody`/`voice` 判空。旧档用 `entreset`。
- **验证"鱼越玩越多"**：源码无无限繁殖（蛋单次孵化、蜻蜓有存档标记），日志 `GCCount` 稳定。
- **"???"开关**：`SnowThalassacean` 未完成（无蛋无生成点），`CollectCreatures` 误收 → 过滤掉。
- **路线**：作者 GitHub 源码（csproj 2.3.0 = DLL 版本），编译通过即证明与重构版 ECC 兼容。

## ResourceMonitor（1.0.0.0 → 1.0.1）

- **现象**：评论区与用户都"找不到建造蓝图"。
- **根因**：`EntryPoint.Awake` 顺序执行、无 try/catch，中途抛
  `MissingMethodException: CraftData/<GetPrefabForTechTypeAsync>d__26..ctor(TechType,int)` →
  两个屏幕的 `Register()` 都没跑到，`SETTINGS` 也没加载。
- **定位难点**：`ResourceMonitor.dll` 自己的 `TypeRef`/`MemberRef` 里**查不到**这个状态机，
  堆栈也只有 `Awake` 一帧——说明是 **JIT 内联链上解析到的旧签名引用**（编译时链接了旧程序集）。
  **重编译链接当前 `Assembly-CSharp` + Nautilus pre.56 后异常消失。**
- **同时修**：`SetPdaGroupCategory(13, 24)` 是杂项/室内房间（应为 12/26）、`logger` 从未赋值、
  `DontTrackList.txt` 实际在 `Assets/` 下、`Awake` 每步拆 try/catch、`SETTINGS` 兜底。
- **教训**：`Awake` 里顺序执行多个注册且无保护，是"功能全没了"的高发模式；
  枚举数字一律用枚举名；`MissingMethodException` 堆栈只有一帧时就是 JIT 链问题，重编译即可。

## SnapBuilder（2.4.0 → 2.4.2）

- **现象**：建造能用但左上角一条提示都不显示；日志 30 条 `MissingMethodException`。
- **根因**：`uGUI.GetDisplayTextForBinding` / `uGUI.FormatButton` 在当前游戏版本已移除（迁到 `GameInput`），
  `[HarmonyWrapSafe]` 把异常吞了。
- **现象 2**：开关快捷键按了没反应。**根因**：`Toggle.IsEnabled` 属性 getter 里消费输入，
  `Update` 同帧读两次 → Press 模式翻转两次等于没按。
- **现象 3**：作者说"返回主菜单再读档就被禁用"。**结论**：2.4.0 源码无必然路径；最可疑的是
  `Config.Cfg => SnapBuilder.Instance.Config`（静态构造在 `Instance` 为 null 时失败会被永久缓存）。
- **路线教训**：反编译正则归一化从 128 错涨到 252，**止损**改找作者源码（tag v2.4），只剩 12 个错。

## CustomizedStorage2 ← AdvancedInventory（合并，1.0.3 + 2.0 → 2.0.0）

- **目的**：用户要"仓库里少一个模组、配置集中管理"，明确要求最小化改动。
- **可行性**：AdvancedInventory 只碰 UI 层（`uGUI_ItemsContainer.Init/OnResize/Uninit`、`Inventory.ExecuteItemAction`），
  CustomizedStorage2 只碰尺寸层（`Inventory.Awake`、`StorageContainer.*`、`Seamoth/Exosuit/BioReactor/Filtration`）。
  11 个补丁 1 处重叠（`OnResize`，都是 Postfix）→ 搬运即可。
- **做法**：AI 的 `Main` + 4 个补丁原样搬入，`using Plugin = CustomizedStorage2.Plugin;` 别名；删它的入口类 / 配置类 /
  `YeetKnife` 死代码；GUID 沿用 CS2；`MaxRows` + `EnableScrolling` 进同一 cfg；`Awake` 分步 try/catch；28 条汉化。
- **没动**：CS2 的 `OnResize` 硬编码位置表（只覆盖 9/10 行 × 8 列），写进 README 已知限制——合并 ≠ 重写。
- **教训**：`FieldRef(null)` 会抛，`reactor?._container` 换成 `StorageAccess.BioReactorContainer(reactor)` 后必须补 `reactor != null &&`。
- **2.0.1：合并版完全没生效**。`BaseBioReactorGetContainerPatch` 的目标是三参数特性
  `[HarmonyPatch(typeof(BaseBioReactor), "container", MethodType.Getter)]`，ILSpy 解不出 → 输出一个空
  `[HarmonyPatch(/* undecoded */)]` → `CreateAndPatchAll` 在它这里抛 → **11 个补丁一个没打上**。
  修：dnfile 读 blob 还原 getter 目标；`PatchAll` 改**逐个类 apply + 各自 try/catch**。
- **同时**：用户要"行数上限 +10、默认值 +2" → 尺寸滑块 1~12 改 1~22、默认全 +2、`MaxRows` 默认 8→10。
  **旧 cfg 里存着旧默认值，代码改默认值不覆盖它** → 备份后删除 `BepInEx/config/CustomizedStorage2/config.json`。

## AlienRifle（2.6.1 → 2.7.0，加 MK2 / MK3 升级线）

- **源码比 DLL 旧**：作者 GitHub（`AlienRifle3`，2024-01）没有 `config.json` / `SetUnlock` / `OnDisable`，DLL 是 2025-06
  编译的 → 仍以 DLL 为基线，GitHub 源码只当协程状态的"原文"参考。先对 **csproj 版本 vs BepInPlugin 版本 vs 编译时间**。
- **`PrefabInfo` 是 `record struct`**：写 `if (Info != null) return;` 做"只初始化一次"→ **恒为 true**，`CreateInfo()` 直接返回，
  三个 `Info` 全是 `default`。日志特征：紧跟插件日志出现 `Nautilus ... PrefabInfo { ClassID = , PrefabFileName = ,
  TechType = None }`，每个 CustomPrefab 恰好 **3 条 "must contain valid class ID"**（三个 Gadget 构造）**+ 1 条 "does not
  contain a class ID"**（`Register`），且 prefab 工厂协程一次都没跑。**值类型判"已初始化"一律看字段**
  （`string.IsNullOrEmpty(Info.ClassID)`），绝不和 null 比。
- **publicized 一把抓**（上游用 publicized 编译，真实程序集全报 CS0122/CS1061/CS0117）：`PlayerTool.energyMixin`
  / `PlayerTool.OnDestroy` 是 protected → `protected override` + `base.Awake()` 自己 GetComponent；`Player.main.armsController.animator`
  → `Player.main.playerAnimator`（public）；`PropulsionCannon.bannedTech` → `FieldInfo.GetValue(null)`；`Language.strings`
  → `FieldInfo`；`PDAScanner.Unlock` / `EntryData` → 字符串 + 嵌套类型 `PDAScanner.EntryData`；`SaveUtils` 是 Nautilus 的
  转发 → 直接 `SaveLoadManager.GetTemporarySavePath()`；`JsonUtility` 要引用 `UnityEngine.JSONSerializeModule`。
- **Nautilus `CraftingGadget.Register()` 自动 `AddCraftingNode`**：上游再手动加一次 → 工作台每次打开报
  `Prevented attempt to add node with duplicate id`。加 tab 后配方用 `WithStepsToFabricatorTab(外层 tab, 子 tab)` 做**三层**；
  `AddTabNode(..., sprite, params stepsToTab)` 的 `stepsToTab` 是父路径，**先加父 tab 再加子 tab**（按调用顺序入列表）。
  tab 的 tooltip key = `<CraftTree 名>Menu_<tab id>`，图标 key = `<CraftTree 名>_<tab id>`。
- **电池"重载后消失"的真根因（翻存档实锤）**：`scene-objects.bin` 里有枪、**没有** `PrecursorIonBattery`。上游把
  `EnergyMixin.storageRoot`（`ChildObjectIdentifier`）放在 `RifleMesh/Battery`，而 `ProtobufSerializer.GetParentId()`
  **只往上看一层父物体且要求它带 `UniqueIdentifier`**（`RifleMesh` 没有）→ 序列化 `Parent = null`；反序列化
  `ChildObjectIdentifier.ShouldMergeObject()=true` → `FindChildObject(null)` → 建 **"MISSING PARENT OBJECT"** 并把 `Id`
  赋给它 → 电池挂到临时物体上 60 秒后销毁。上游用一个旁路 `.dat` 文件硬撑着。**规则**：`storageRoot` 必须是
  **根物体的直接子节点**（原版工具都是这样）；`ChildObjectIdentifier.ClassId` 是 `[SerializeField]` 但**首次访问才生成
  GUID**，运行时新建的节点必须**显式 pin 一个固定 ClassId**，否则存档里的值永远匹配不上新实例；`Id` 不序列化、每实例独立。
  另：背包/世界里的物品 GO 多数时候是 **inactive** 的，`Awake` 不会跑，`batteryModels` 这类要在 prefab 工厂末尾显式
  `rifle.Awake()`（完整 override 版）让模板先就绪。
- **游戏存档目录的真相**：加载 = 先把 slot **复制到** `TempSave/tmpXXXX` 再从那里读；存档 = 写临时目录再按
  `lastWriteTime > lastSaveTime` 分三组上传（新写 / 待删 / 不动）。`Nautilus SaveUtils.GetCurrentSaveDataDir()` 就是
  `SaveLoadManager.GetTemporarySavePath()`——**指向临时副本**。要删 slot 里的正式文件只能在**存档期间**
  （`OnProtoSerialize`）写 `<相对路径>.deleted` 标记（`SaveLoadManager.GetDeleteMetaFileName`），别的时间写会被分到"不动"组。
- **给已有物品新增 TechType 时老存档永远看不到**：`SetUnlock` 只是把新 TechType 挂进 `AnalysisTech` 表，游戏**只在
  `PDAScanner.Unlock → KnownTech.Add` 的那一刻**查这张表；已扫描过的遗物不会再触发。工作台 `uGUI_CraftingMenu.UpdateTree`
  对 craft 节点过 `Filter(techType)`，**Expand 节点没有可见子节点就整个不显示**——表现为"新蓝图和它的标签页一起消失"，
  且日志**一条错都没有**。修：`[HarmonyPatch(typeof(PDAScanner), "Deserialize")]` 后缀里解锁（**别用 `KnownTech.Initialize`**——
  它只在首帧跑，存档里的 `knownTech` 是之后 `KnownTech.Deserialize` 才恢复的，时机太早；`PDAScanner.Deserialize` 在
  `Player.OnProtoDeserialize` 里排在 `KnownTech.Deserialize` 之后，两个状态都已就绪）。条件放宽为"遗物已扫描 或 上一级已解锁"，
  因为老存档可能是 EasyCraft 绕过蓝图直接造出来的、`knownTech` 里根本没上一级。
- **Nautilus prefab 工厂是懒执行的**：日志里只有被实际请求过的 prefab 才有 `Building …`；没人造过的新物品**没有工厂日志是正常的**，
  不要当成注册失败。
- **"多个型号共用一个 bundle prefab"**：每个变体必须 `Instantiate` 自己一份再改 ClassId / 材质；普通 C# 类的字段
  （如 `variant`）**不会随 `Instantiate` 复制**，实例要用 `PrefabIdentifier.ClassId` 反查。
- **橙色乘 tint 变不成青色**（R 高 B 低，乘法只能压暗）：改色要 `SetColor("_Color", 目标色 * 原 _Color 最大通道)` 保亮度换色相，
  再设 `_GlowColor` / `_EmissionColor` 同色。图标同理：只替换"橙色像素"（`r>120 && r-b>=60`）的色相，灰 / 白 / 指示灯不动。
- **本机没有 PIL / System.Drawing（`Add-Type` 被拦）**：图标用 `zlib + struct` 直接读写 PNG（`work/gen_icons.py`，含 filter 0-4 反滤波）。

## LaserCannon（2.2 → 2.4.0，加 MK2 / MK3 升级线 + 上级标签「激光」）

- **升级配方吃下一级 TechType，但注册是异步的**：MK2 配方要 `原版.TechType`、MK3 要 `MK2.TechType`，而 `Patch()` 走
  `CoroutineHost.StartCoroutine`。若按"建一个 `Patch` 一个"的顺序，在 `GetRecipe()` 被调用的那一刻下一级 TechType 可能还是 `None`
  → 配方缺料。**先 `new` 出全部型号并立刻 `variant.TechType = prefab.Info.TechType`**（`PrefabInfo.WithTechType` 在构造时就
  `EnumHandler.AddEntry`，TechType 当场有效），再逐个 `Patch()`。
- **图标换色保渐变**：原版图标是"黄亮尖 → 红暗底"的渐变光束，若用 `lum = r/255`（AlienRifle 单色身体的写法）会把渐变压平。
  改用**感知亮度** `lum = 0.299R + 0.587G + 0.114B`，再**归一化到最亮暖色像素**（`k = lum/maxLum`），`目标色 × k` —— 亮尖映射到
  满色、暗底等比变暗，渐变与扫描线纹理都保留。
- 载具升级控制台的树是 `CraftTree.Type.SeamothUpgrades`（枚举值 6，不是 `Workbench`）；上级标签 key 仍是
  `<CraftTree 名>Menu_<tab id>`（`SeamothUpgradesMenu_Laser`）、图标 key `<CraftTree 名>_<tab id>`，通用规则不变。
- **CNR 的 `Missing language line: <程序集名>`**：`ModNameLocalizer` 按程序集名到 sibling 的 `language/` 里查署名 → 语言包放约定目录
  `language/` 并加一条 `"AlienRifle": "…"` 即消。

## CyclopsLaserCannon（2.4 → 2.5.0）

- **"卡在激光视角退不出来"（评论区）**：`OnPlayerModeChanged` 只记 `isPiloting` 标记，从不 `ExitCamera()`。玩家在炮塔视角下
  直接按 E/F 离开驾驶位、下船或退出 → `MainCameraControl.enabled` 一直是 false、`SNCameraRoot` 还挂在炮塔下。任何"进入某种
  相机 / 控制模式"的模组都要把**所有**退出路径列全：驾驶位变化、`currentSubChangedEvent`、`OnDestroy`、每帧保险；退出方法
  必须 public + 幂等 + 判空（原 private，重入会把 parent 设错）。
- **`InputHandlerStack` 语义**：`Update` 里 `HandleInput()` 返回 false 会自动 `Pop()`；`Pop()` 是 private、`Pop(GameObject)` 走
  Wrapper 比较会 mismatch → **不要手动出栈**，只恢复相机状态让栈自己清理。
- **制造器标题显示原始 ID `CyclopsLaserCannonModule`**：游戏按 TechType 名（= ClassID）查 `Language`，Nautilus `AddTechType`
  只登记 English 行 → 其他语言的 json 必须带 `"<ClassID>"` 和 `"Tooltip_<ClassID>"`（CNR 先报 `Missing language line: <ClassID>`）。
  传给 `CustomPrefab(classId, displayName, …)` 的名字必须是**英文原文**：Nautilus 不看当前语言，一律存成 English 行。
- **选项页标签恒为英文**：插件 Awake 时 `Language.main` 还是 null、Nautilus 的语言行要等游戏加载语言后才生效，构造函数里
  `Translate` 拿到的是 key；`OptionItem.Label` 只读 → 重写 `BuildModOptions`，每次画 Mods 页时 `RemoveItem` + `AddItem`
  按当前语言和当前配置值重建。
- **上游 `config.txt` 语言段**（33 个语言建空段、只查段存在不查值 → 中文 UI 全空白；非英文译文硬编码在 C# 里）：整套换掉——
  设置进 BepInEx `ConfigFile`（`Settings.cs`），文本进 `language/*.json`，`Common.ConfigurationParser` 整个目录和
  `CannonConfig.cs` 不进源码树。
- **csproj 编译 `work/decompiled/**`，而 `**/decompiled/` 在 .gitignore 里**：本机能编、克隆下来编不了（`**/work/original/`
  同理，Assets 也不在里面）。迁移完成后**编译中的文件和素材必须搬进 `src/`**，用 `git status --short --ignored` 核对。
- **图标重绘不走 PIL**：SVG 源 + 无头 Edge 渲染：`msedge --headless=new --default-background-color=00000000
  --window-size=W,H --screenshot=out.png file.html`（`--user-data-dir` 指到临时目录，body `background:transparent`），
  输出 RGBA PNG、边缘抗锯齿；同一管线还能给预览页截图自查。制造器槽位本身画蓝圆 → 图标要**透明底**（上游自带蓝底所以
  又平又暗）；驾驶舱全息按钮是整张面板（渐变 + 点阵 + 亮边）一起画，颜色对齐旁边原版按钮（偏浅偏透的青蓝，饱和了就突兀）。
- **inline `python -c` 里 import PIL 被沙箱拦**（本机本来就没装）：读图用 ViewImage，像素级读写用 `zlib + struct`
  （见 AlienRifle），被拦的命令不要换写法硬试同一条。

- **图标**：矢量重绘（SVG 源 + 无头 Edge 渲染透明 PNG）做得出来，也出了"盖在用户截图上"的对照页，
  但用户最终选择**沿用上游原版位图**。做对的一件事是**先预览再替换**——没有任何文件被误换，删管线即可收场。
  教训：对"画风"的判断是用户的，不是"边缘更干净"就更对。
- **编译期错误链**（262 → 0，分波顺序 + 四类非归一化错误 + ILSpy 丢 `CraftTree.Type` / `HandleFunction`
  外层限定）见 `decompile-normalization.md` §15。

## SeamothArms ← ModdedArmsHelper（合并 + 新增电钻 MK2）

- **采矿伤害与"打生物"伤害是两条独立路径**：采矿走 `SeamothDrillable.OnDrill`（用自身 `drillDamage` 默认 10f），
  打生物走 `InternalDrillArmHandler.OnHit` 里的 `LiveMixin.TakeDamage(customDrillDamageToLiveMixin=4f)`。只给 MK2 翻倍
  其中一条 → 采矿速度"和原版一样"。修：两条都写死，MK2 在 modding request 里 `AddComponent` 后直接设
  `handler.miningDamage=20f; creatureDamage=8f; energyCost=0.25f`，handler 用公开字段（不用"临时改共享字段再还原"）。
- **手臂模型的染色位置分两个对象**：`ModifyGameObjectAsync(PrefabClone)` 只影响**掉落物品**的模型；玩家真正看到的、
  装上海蛾号的手臂是 `ArmsCacheManager.ProcessNewArmAsync` 里从 `ArmsTemplateCache[DrillArm]` 克隆的 `clonedArm`，要染它
  必须在 `SetUpArmAsync` 里染。染色用 `new Material(shared)` + `renderer.materials = tinted` setter（光 `renderer.materials`
  getter 改色不一定持久）。
- **装上船的颜色还是被盖掉**：`SeamothArmManager.UpdateArmRenderers` 会把手臂 `ArmModel` 渲染器注册进 `SubName`（载具换色），
  `SubName.DeserializeColors` 用载具配色覆盖自定义色 → handler 里 `LateUpdate` 每帧 `ReapplyTint`（只 `SetColor`，**不 new Material** 以免泄漏）。
- **图标问号 → 空白（连踩四轮）**：碎片 TechType 无制造器 sprite（问号）→ 换模块 TechType 后，想运行时染色：
  `Sprite.rect` 是打包前坐标、`Sprite.textureRect` 对**紧密打包(tight-packed)**精灵返回 (0,0,0,0)、`isReadable=false` →
  **没有可靠 API 拿图集内位置**，运行时染色走不通。最终：**build 期生成 PNG** 图标（下载 wikia 参考图加 `&format=original`
  才返回真 PNG，默认 webp；Python zlib+struct 改色 + 5x7 点阵 "MK2" 角标），`ImageUtils.LoadSpriteFromFile` 加载。

## ScannerModule（senna，2.4 重构，海蛾号 + 海虾号车载扫描）

- **海蛾号扫描进度环不显示（海虾号正常）**：准星（含进度环）在 `ScannerModuleSeamoth.LateUpdate`→`OnHover` 里设置，
  而游戏 `HandReticle.LateUpdate` 每帧**渲染完就把 `progress`/`desiredIconType`/文本重置为默认**。海蛾号在自家
  `LateUpdate` 里设值抢不过它，进度环永远没被渲染；海虾号在 `Update` 里设（先于 HandReticle.LateUpdate）所以正常。
  修：把海蛾号准星/进度设置挪到 `Update`（`UpdateReticle`：`PDAScanner.UpdateTarget` + `SetIcon(Progress)` +
  `SetProgressColor` + `SetProgress`），`LateUpdate` 只留 FX/音效/状态重置。`SetProgress(x)` 由 `HandReticle.UpdateProgress`
  统一填 `progressImage.fillAmount` + 百分比文本，**不用手动设 progressText/fillAmount**。
- **两个载具一起失灵（改完反而"炸了"）**：海蛾号 `scanSound`/`scanBeam` 在 `InitializeScannerAsync` 协程里**异步**创建
  （等 `CraftData.GetPrefabForTechTypeAsync` + Addressables 纹理），而 `OnDisable()`（既是手动调用又是 Unity 生命周期回调）
  直接 `scanSound.Stop()`。游戏加载/机动模式切换触发 `OnPlayerMotorModeChanged`→`OnDisable` 时 scanSound 还是 null → NRE。
  **连锁关键**：`playerMotorModeChanged.Trigger`（UWE `Event<T>`）不捕获 handler 异常，NRE 一路抛到 `Player.Update`，
  同一次事件里排在后面的**海虾号 handler 被跳过** → 海虾号 `isActive` 永远 false → 两车一起挂。修：所有异步依赖判空
  （scanSound/scanBeam/HandReticle.main），且挂在共享 Event 上的 handler 入口务必防抛。这个 null 坑是原作者埋的竞态。
- **AutoScan/Active 汉化**：`HandReticle.SetText(type, text, translate)` 第三参 `translate=false` 是死英文；改 `true` 走
  `Language.main.Get(key)`（缺失时返回 key 本身，不抛、仅 debug 下告警）。中文进外置 `language/Chinese (Simplified).json`
  （`AutoScan`→自动扫描、`Active`→已激活、`ScannerModule`→扫描模块），`Localization.cs` 注册非 English 的 json。

## MoreModifiedItems（alexhero / Indigocoder，2.0.5.1，潜水装备终极升级）

无 GitHub 同版本源码（只有 2023 旧版 fork），纯反编译归一化。结构：5 核心物品在改造台（Workbench）新增
TankMenu/FinsMenu/BodyMenu 三个 tab，ScubaManifold 在制造器 Personal/Equipment；DeathrunRemade 与
WarpStabilizationSuit 是**软依赖**（Chainloader/反射，装了才注册对应档位）。

- **ILSpy 把 `out` 反成 `ref`（CS1620 批量）**：`CraftData.GetBuilderIndex(X, ref a, ref b, ref c)`、
  `TechTypeExtensions.FromString(s, ref t, bool)`、`EnumHandler.TryGetValue<T>(s, ref t)`、
  `GameObject.TryGetComponent<T>(ref c)` —— 这些签名全是 `out`。归一化时按行判断（含这些方法名就把 `ref `→`out `），
  别全局替换（Harmony postfix 的 `ref __result` 是真 ref）。
- **publicized 私有字段（CS1061）**：`UnderwaterMotor.currentPlayerSpeedMultipler` 是 private，且**游戏原名就拼错了
  （Multipler 不是 Multiplier）**。原作者 publicized 编译直接 `ldfld`。重构时改
  `AccessTools.FieldRefAccess<UnderwaterMotor, float>("currentPlayerSpeedMultipler")(__instance)`。
  不要图省事换成 public 的 `playerSpeedModifier`——那是平滑目标值，语义不同。
- **`[BepInDependency(/*Could not decode attribute arguments.*/)]`**：两个软依赖 GUID 在 DLL 元数据里，
  `strings` 抓不到，用 `ilspycmd -il -t <Plugin类型> <dll>` 看 `.custom ... BepInDependency/DependencyFlags = (...)` 的 hex：
  `01 00 <len> <ASCII GUID> <flags 4字节小端>`，`02 00 00 00` = SoftDependency。
  本例解出 `com.github.tinyhoot.DeathrunRemade` 和 `Indigocoder.WarpStabilizationSuit`。
- **其余 ILSpy 产物**：`(Type)N`→`CraftTree.Type.X`（Fabricator=1, Workbench=3）；`((BaseUnityPlugin)this).Logger`
  →`Logger`（CS1540 无法经基类引用访问 protected）；`Object.op_Implicit(X)`→`X != null`（CS0571 运算符不能显式调）；
  `(Object)(object)X`→`X`（Unity null 检查）；`CollectionExtensions.Do((IEnumerable<T>)L,(Action<T>)delegate(T t){...})`
  →`foreach`；`object` 与 `UnityEngine.Object` 同名歧义（CS0104）时用 `UnityEngine.Object` 限定。
- **汉化 key**：物品名=`ClassID`、tooltip=`Tooltip_<ClassID>`；**tab 名 key = `<CraftTreeType>Menu_<tabId>`**
  （如 `WorkbenchMenu_TankMenu`，见 Nautilus `TabNode` 的 `Id = Scheme.ToString()+"Menu_"+Name`）。
- **进度/效果实现**（改之前必读）：所有"升级品"通过 `EquipmentPatcher` 拦 `Equipment.GetTechTypeInSlot`，
  把新 TechType 的返回值映射回基础 TechType（`OverrideMap`），让游戏沿用基础品的速度/换色逻辑；
  ScubaManifold 靠 `PlayerPatcher` 把身上所有 `Oxygen` 注册进 `OxygenManager`；
  潜水服自动回水靠 `StillsuitPatcher` 前缀改 `Stillsuit.UpdateEquipped`（`ESSBehaviour` 当标记）；
  充能脚蹼靠 `UnderwaterMotor.AlterMaxSpeed` 后缀 + `UpdateSwimCharge.FixedUpdate` transpiler。

## FCS 系列（6 插件）

- 隐藏 Buildable：`Spawnable.HiddenFromBuildMenu` → `Patch()` 跳过 `WithPdaGroupCategory` / `SetBuildable(true)`。
- `HasRoomFor` 恒 false：`CraftData.GetItemSize` 反射失败给 `Vector2int(0,0)`。
- 无 `SubRoot` 设备：挂 `BaseManager.Fallback`，`HasEnoughPower` 先判 `Habitat == null`。
- 工作站 `Start` 被打断：`LargeWorldEntity.Register` 早于 `IsWorldSettled()`。
- 无人机无限进出：工作站自带停机坪不能作为送货目的地。
- 购买无反应：`FcsLegacy.Invoke` 返回 `dynamic` 塞 `List<Vector2int>.Add`。
- 卡在光敏警告页：`GameInput.Initialize` 后缀里调静态 API。
- **存档 NRE（FCS_StorageSolutions）**：`DSSRackBase.Save` 对未初始化 / 未建成的机架**提前 `return`**
  （不创建 `SavedData`），而派生类 Floor / Wall `ServerRackController.Save` 在 `base.Save` 之后**无条件**读
  `SavedData` / `_colorManager` → NRE，并**中断整个 DSS 存档循环**（栈：`DSSAntennaController.OnProtoSerialize
  → Mod.Save → DSSFloorServerRackController.Save`）。规则：派生类重写 `Save` / `Initialize` 时，基类可能
  早退并把字段留空，派生部分必须判空。
