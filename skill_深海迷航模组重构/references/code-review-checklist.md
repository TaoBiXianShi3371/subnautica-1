# 重构后自查清单（低级错误）

下面每一条都来自 AlienRifle 2.7.0 的真实踩坑，共同点是**功能静默失效、日志里一条错都没有**，
或者报一条完全误导人的错。收尾前逐条过一遍，能省掉好几轮"用户实测 → 没效果 → 回读代码"。

## 1. 值类型与 null

- [ ] **`PrefabInfo` 是 `record struct`**。写 `if (Info != null) return;` 做"只初始化一次"→ **恒为 true**，
      `CreateInfo()` 一进去就返回，`Info` 全是 `default`。日志特征：每个 CustomPrefab 恰好 **3 条
      `must contain valid class ID`**（三个 Gadget 构造）**+ 1 条 `does not contain a class ID`**（`Register`），
      而且 prefab 工厂协程一次都不跑。
      → 值类型判"已初始化"一律看字段：`string.IsNullOrEmpty(Info.ClassID)`。
- [ ] 同理检查 `Vector3` / `Quaternion` / 自定义 `struct` 与 `null` 的比较。
- [ ] `UnityEngine.Object` 的 fake null：`?.` 对已销毁的 Object 不生效，用 `(object)x != null` 或显式 `if (x)`。

## 2. 注册与解锁时机

- [ ] **给已有物品新增 TechType，老存档永远看不到**：`SetUnlock` 只是把新 TechType 挂进 `AnalysisTech` 表，
      游戏**只在 `PDAScanner.Unlock → KnownTech.Add` 那一刻**查表；已扫描的遗物不会再触发。
      工作台 `uGUI_CraftingMenu.UpdateTree` 对 craft 节点过 `Filter(techType)`，**Expand 节点没有可见子节点就整个隐藏**
      ——表现为"新蓝图和它的标签页一起消失"。
      → `[HarmonyPatch(typeof(PDAScanner), "Deserialize")]` 后缀里补齐。**别用 `KnownTech.Initialize`**：
      它只在首帧跑一次，老存档的 `knownTech` 是之后 `KnownTech.Deserialize` 才恢复的，判断永远是"未解锁"。
      条件放宽成"上一级已解锁 **或** 前置已扫描"，因为老存档可能是 EasyCraft 绕过蓝图直接造出来的。
- [ ] Nautilus 的 `CraftingGadget.Register()` **自动** `AddCraftingNode`，别再手动加 → 否则工作台每次打开
      刷 `Prevented attempt to add node with duplicate id`。
- [ ] Nautilus prefab 工厂是**懒执行**的：没人造过的物品没有 `Building …` 日志是正常的，不要当成注册失败。
- [ ] 任何"蓝图挂在扫描某个原版物品上"的模组，老存档都要补解锁：`PDAScanner.Deserialize` 后缀里
      `PDAScanner.ContainsCompleteEntry(被扫描物)` → `KnownTech.Add(新 TechType, false)`。
      日志线索：`EasyCraft Craft <TechType>` 说明玩家根本没有蓝图。
- [ ] **一物多型号（原版 + MK2/MK3，共用同一 prefab 类）时，升级配方要吃下一级 TechType**：别在
      `PostPatch` 里回填 TechType 去喂配方——`Patch()` 走 `CoroutineHost.StartCoroutine`，执行时序不定。
      正确做法是**先把所有型号 `new` 出来**，立刻 `variant.TechType = prefab.Info.TechType`
      （`PrefabInfo.WithTechType` 构造时就 `EnumHandler.AddEntry`，TechType 当场有效），**全部建好再逐个 `Patch()`**。

## 3. 工作台 / 标签页

- [ ] 多层 tab：`AddTabNode(..., sprite, params stepsToTab)` 的 `stepsToTab` 是**父路径**，必须先加父 tab 再加子 tab
      （Nautilus 按调用顺序入列表，`TraverseTree` 逐级下钻）。
- [ ] 配方放到子级用 `WithStepsToFabricatorTab(外层 tab, 子 tab)`；只给一层就是"tab 里直接是蓝图"。
- [ ] tab 的 tooltip key = `<CraftTree 名>Menu_<tab id>`，图标 key = `<CraftTree 名>_<tab id>`（`SpriteManager.Group.Category`）。

## 4. 存档持久化

- [ ] **`EnergyMixin.storageRoot` 必须是根物体的直接子节点**。`ProtobufSerializer.GetParentId()` 只往上看**一层**
      且要求父物体带 `UniqueIdentifier`；埋深一层（如 `RifleMesh/Battery`）→ `ChildObjectIdentifier` 序列化时
      `Parent = null` → 加载时 `FindChildObject(null)` 失败 → 建一个临时 **"MISSING PARENT OBJECT"**，
      电池挂上去 **60 秒后连带销毁**。原版所有电池工具都直接挂根物体。
- [ ] 运行时新建的 `ChildObjectIdentifier` 必须 **pin 固定 `ClassId`**：`classId` 是 `[SerializeField]`、`Instantiate`
      会复制，但**首次访问才生成 GUID**，不 pin 就是每实例一个新值，存档永远匹配不上。`Id`（不序列化）每实例独立，不用管。
- [ ] **存档目录是临时副本**：加载 = 先把 slot 复制到 `TempSave/tmpXXXX` 再读；存档 = 写临时目录再按
      `lastWriteTime > lastSaveTime` 分三组上传（新写 / 待删 / 不动）。`Nautilus SaveUtils.GetCurrentSaveDataDir()`
      就是 `SaveLoadManager.GetTemporarySavePath()`，**指向副本**。要删 slot 里的正式文件只能在**存档期间**
      （`OnProtoSerialize`）写 `<相对路径>.deleted` 标记（`SaveLoadManager.GetDeleteMetaFileName`）。
- [ ] `JsonUtility.FromJson<T>` 的 `T` 必须标 `[Serializable]`，否则**静默返回全默认值**。
- [ ] `Instantiate` **不复制**非 Unity 序列化字段：普通 C# 类字段、没有 `[SerializeField]` 的私有字段都不跟过去。
      需要在实例间传递的配置，用 `PrefabIdentifier.ClassId` 反查或 Unity 可序列化字段。
- [ ] 派生类重写 `Save` / `Initialize` 时，**基类可能提前 return**（如"未初始化 / 未建成"就不建 `SavedData`），
      派生部分必须判空，否则一个未建成的机架就能中断整个存档循环。

## 5. publicized 成员（真实程序集编译时）

- [ ] `PlayerTool.energyMixin` / `PlayerTool.OnDestroy` 是 **protected** → `protected override` + `base.Awake()`
      自己 `GetComponent`；工厂里改用 `EnergyMixin` 的 public 字段（`allowBatteryReplacement` / `defaultBattery` / `storageRoot`）。
- [ ] `Player.main.armsController.animator` → 用 public 的 `Player.main.playerAnimator`。
- [ ] `Language.strings` / `PropulsionCannon.bannedTech` → `AccessTools.Field(...).GetValue(...)`。
- [ ] `PDAScanner.Unlock`（非 public）→ `[HarmonyPatch(typeof(PDAScanner), "Unlock")]`，参数类型写嵌套类 `PDAScanner.EntryData`。
- [ ] `SaveUtils` 是 Nautilus 的转发 → 直接 `SaveLoadManager.GetTemporarySavePath()`；`JsonUtility` 要引用
      `UnityEngine.JSONSerializeModule`；`TextMeshProUGUI` 要引用 `Unity.TextMeshPro`。

## 6. 本地化

- [ ] `English.json` 只当键表，**不注册**进 Nautilus；英文名/tooltip 由 `PrefabInfo.WithTechType` 写入 English 行。
- [ ] 直接经 `Language.main.Get` / `HandReticle.SetText(translate:true)` 用的 key，**English 行也要有一条**
      （`LanguageHandler.SetLanguageLine(key, english, "English")`），否则英文玩家看到的是 key 本身。
- [ ] 语言包放 `language/`，程序集名（如 `AlienRifle`）也加一条，CNR 的蓝图署名汉化靠它。
- [ ] 制造器标题 / PDA 按 **TechType 名 = ClassID** 查 `Language`，Nautilus 只登记 English 行 → 每个语言 json 都要带
      `"<ClassID>"` 与 `"Tooltip_<ClassID>"`，否则标题是原始 ID（CNR 的 `Missing language line: <ClassID>` 是前兆）。
      传给 `CustomPrefab(classId, name, …)` 的必须是英文原文。
- [ ] 插件 Awake 时语言行还不可用：`ModOptions` 的条目别在构造函数里翻译（拿到的是 key）；`OptionItem.Label` 只读 →
      重写 `BuildModOptions`，每次构建时 `RemoveItem` + `AddItem` 重建。

## 7. Unity 生命周期

- [ ] 背包/储物柜里的物品 GO 多数时候是 **inactive** 的，`Awake` / `Start` 不会跑。需要提前就绪的状态
      （`batteryModels`、`compatibleBatteries`）在 prefab 工厂末尾**显式调完整 `Awake()`**。
- [ ] `OnDestroy` / `OnDisable` 访问 `Player.main`、`Player.main.armsController` 要判空（退出游戏时已销毁），
      且 `mainAnim == null` 时不要把手臂动画控制器写成 null。
- [ ] `HandReticle` 每帧 `LateUpdate` 渲染 `textHand` 后**清空**它 → 提示要在 `Update` 里每帧重设；
      渐隐直接改 `HandReticle.main.compTextHand.alpha`（TMP 顶点透明度，`UpdateText` 不动它）。
- [ ] 每帧 `Update` 里访问 `Player.main.IsInBase()` 等：背包里的物品也会跑，先判 `usingPlayer == null && charge <= 0 && heat <= 0` 早退。
- [ ] 进入某种相机 / 控制模式的模组：退出路径要列全（玩家模式变化、载具变化、`OnDestroy`、每帧保险），
      退出方法 public + 幂等 + 判空。

## 8. 打包 / 交付

- [ ] 插件目录只放 `DLL + Assets + language + LICENSE(+运行库)`，不放 `Configurations/*.json`；
      旧版遗留的 `config.json` 一次性导入 cfg 后删除。
- [ ] `**/decompiled/`、`**/work/original/` 在 .gitignore 里：csproj 编译 / 复制的任何文件都必须在 `src/` 下，
      否则克隆后编不了。`git status --short --ignored` 核对。
- [ ] `English.json` / 语言 key 数量一致（脚本比对 `missing_in_zh` / `missing_in_en` 必须为空）。
- [ ] 源码里 **0 个中文字符串**（`grep -rnP "[\x{4e00}-\x{9fff}]" src --include=*.cs`；rg 默认跳过被 ignore 的目录，要显式指定 `src/`）。
- [ ] 图标：矢量源 + 无头 Edge 渲染成透明 PNG；先给用户对照预览页（盖在用户截图上 + 原尺寸并排），**选定后再替换**。
- [ ] `release/` 只放成品 zip，符号 `MD5` 与游戏目录一致。
