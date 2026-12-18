# Creature Healthbars（生物血条）

生物受到伤害时在头顶显示一条跟随视角的圆角血条（可带名称与生命数值），几秒后淡出。纯 UI 模组，不新增物品、不改存档。

> 来源：反编译自 Nexus 成品 DLL **v2.2.0**（`Creature_Healthbars.dll`），按真实游戏程序集重新编译。作者 **Ungeziefi**（命名空间 / 插件 GUID）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，`BepInDependency` 硬依赖，用于配置 / Mods 选项页 / 自定义按键 / 语言 API）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。
> 插件 GUID：`Ungeziefi.Creature_Healthbars`；程序集名：`Creature_Healthbars`。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `Creature_Healthbars`（与上游一致）：

```
BepInEx/plugins/Creature_Healthbars/
├── Creature_Healthbars.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

需要前置：**Nautilus**。无 Assets / bundle，无 `Configurations/` 目录。

## 玩法与参数

- **触发**：`LiveMixin.TakeDamage` 的后缀。仅当：功能开启、`originalDamage > 0`、受击前生物仍存活（`health > 0`）、受击对象是 `Creature` 时判定。
  - 「仅显示玩家造成的伤害」（`OnlyShowForPlayerDamage`，默认开）开启时，只有 `dealer == null` 的伤害才显示血条（例如小刀近战 `Knife` 调用 `TakeDamage(damage, position, damageType)` 不传 dealer）；带 `dealer` 的伤害（环境 / 碰撞 / 载具等）不显示。关闭后任何伤害都显示。
  - `AttachAndSuck` 生物（吸血虫等）：吸附中（`attached`）或脱离后 4 秒内（`timeDetached + 4 < Time.time`）不显示。
  - 掠食者判定：生物身上有 `AggressiveWhenSeeTarget` 组件即视为掠食者；`CreatureFilter` 可按「所有生物 / 仅掠食者 / 仅非掠食者」筛选。
- **显示对象**：世界空间 Canvas 挂在生物根物体下，`FaceCamera` 每帧 `LateUpdate` 让血条朝向 `MainCamera.camera`；生物存活期间跟随移动。
- **血条尺寸**：`size = max(MinimumSize, (碰撞体 bounds 的 x + y + z) × SizeMultiplier)`；宽 `width = 4 × size`，高 `height = width / BarRatio`；高度位置 `y = bounds.y + bounds.y × HeightPadding`。无 `Collider` 的生物回退为 `Bounds(0, 1)`（只在 Debug 日志级别记录，不刷屏）。
- **贴图**：首次受击时按 `SpriteWidth × SpriteHeight` 程序化生成 RGBA32 圆角矩形贴图（白底带 Alpha 抗锯齿，`CornerRoundness` 控制圆角半径 = `min(w,h) × roundness`，上限为短边的一半），`Image.Type.Sliced` + `Mask` 裁切；不依赖任何外部图片资源。
- **颜色**：背景 `BackgroundColor`（默认 `(0.5, 0, 0, 0.5)` 半透明暗红，由 `Mask.showMaskGraphic = true` 绘制）；生命部分 `HealthColor`（默认 `(1, 0.1, 0.1, 0.85)` 亮红），宽度随受击后的生命比例从左向右收缩（`sizeDelta.x = width × 10 × clamp01(health / maxHealth)`）；文字 `TextColor`（默认白色）。每次受击会同步最新颜色配置。
- **文字**：`TextMeshProUGUI` 居中、不换行，字号 `max(3, height × 6)`；`ShowName` 开启时加入生物本地化名称（`CraftData.GetTechType` → `Language.main.Get(TechType 名)`，无 TechType 时回退「未知生物 / Unknown」）；`ShowHealthNumbers` 开启时加入 `RoundToInt(health)/RoundToInt(maxHealth)`；两者同时开启用 `": "` 连接（如 `潜行者: 45/100`）。两项都关闭时隐藏文字对象，不残留旧文本。
- **持续时间与淡出**：每次受击刷新计时器为 `DisplayDuration` 秒（默认 5 秒，1–15 秒步进 1）；剩余时间 < 1 秒时通过 `CanvasGroup.alpha` 线性淡出；归零后销毁血条并移除记录。计时器在 `Player.Update` 后缀更新（无计时条目时直接返回，零每帧分配）。
- **调试功能：冻结生物开关**（默认关闭）：在 Mods 选项里打开 `EnableFreezeCreaturesToggle` 后按下按键（默认键盘 `\` 反斜杠，可在游戏「选项 → Mod Input（模组输入）」的「生物血条（调试）」分类里改键）切换冻结状态：遍历所有激活的 `Creature`，把 `Rigidbody.isKinematic` 设为冻结状态并在冻结时清零速度；HUD 提示「生物已冻结 / 生物已解冻」。解冻时把 `isKinematic` 设回 `false`（不记录原始状态，上游原样保留）。
- 所有配置为运行时读取：大多数显示参数在下一次受击 / 新建血条时生效；贴图宽高与圆角在改动后会自动重建 Sprite 并同步到已有血条。`EnableFeature` 关闭后不再触发新血条，计时器与已有血条暂停更新。

### 选项（Mods 页：生物血条）

由 Nautilus 属性生成，保存在 **`BepInEx/config/Creature_Healthbars/config.json`**（字段名与上游完全一致，旧配置可直接复用）。
界面标签、下拉选项文本、滑块 tooltip、高级颜色选择器的红/绿/蓝/不透明度滑块及按键标签均由 `language/Chinese (Simplified).json` 汉化（英文环境请删掉/忽略中文包即可回退英文）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 范围 / 步进 | 说明 |
|---|---|---|---|---|
| `Creature Healthbars` / `生物血条` | `[Menu]` 标题 | — | — | Mods 页分类标题 |
| `Enable feature` / `启用功能` | `EnableFeature` | `true` | bool | 总开关 |
| `Only show for player damage` / `仅显示玩家造成的伤害` | `OnlyShowForPlayerDamage` | `true` | bool | 开启时只对 `dealer == null` 的伤害显示 |
| `Creature filter` / `生物筛选` | `CreatureFilter` | `AllCreatures`（所有生物） | 枚举：`AllCreatures` / `OnlyPredators` / `OnlyNonPredators` | 显示哪类生物的血条 |
| `Display duration` / `显示时长` | `DisplayDuration` | `5` 秒 | 1–15，步进 1，格式 `{0:0.0}s` | 受击后血条保留时间 |
| `Show health numbers` / `显示生命数值` | `ShowHealthNumbers` | `true` | bool | 显示 `当前/最大` 生命 |
| `Show name` / `显示名称` | `ShowName` | `false` | bool | 显示生物名称 |
| `Size multiplier` / `尺寸倍率` | `SizeMultiplier` | `0.5` | 0.5–2.0，步进 0.1 | 血条整体尺寸倍率 |
| `Minimum size` / `最小尺寸` | `MinimumSize` | `2` | 0.5–3.0，步进 0.1 | 小型生物的最小尺寸下限 |
| `Bar ratio` / `血条宽高比` | `BarRatio` | `8` | 4–16，步进 1 | 宽高比，越大越宽越细（代码另有 0.01 下限防除零） |
| `Height padding` / `高度偏移` | `HeightPadding` | `0` | -1.0–1.0，步进 0.1 | 血条高于生物顶部的高度，按生物高度百分比 |
| `<color=#FFAC09FF>Sprite</color> …` / `贴图 …` | `SpriteDivider` | `false` | bool | 纯视觉分隔行（可点，原样保留） |
| `Sprite width` / `贴图宽度` | `SpriteWidth` | `512` px | 64–512，步进 64 | 程序化贴图宽度 |
| `Sprite height` / `贴图高度` | `SpriteHeight` | `128` px | 16–128，步进 16 | 程序化贴图高度 |
| `Corner roundness` / `圆角程度` | `CornerRoundness` | `0.25` | 0–0.5，步进 0.025 | 圆角半径占短边比例 |
| `<color=#FFAC09FF>Health color</color> …` / `生命值颜色 …` | `HealthColorDivider` | `false` | bool | 纯视觉分隔行 |
| `Preview`（高级颜色选择器）/ `预览` | `HealthColor` | `(1, 0.1, 0.1, 0.85)` | RGBA 各分量 0–1 | 生命部分颜色；`Advanced = true` 展开 `Red/Green/Blue/Alpha`（红/绿/蓝/不透明度）4 个滑块，另有色轮下拉 |
| `<color=#FFAC09FF>Background color</color> …` / `背景颜色 …` | `BackgroundColorDivider` | `false` | bool | 纯视觉分隔行 |
| `Preview` / `预览` | `BackgroundColor` | `(0.5, 0, 0, 0.5)` | RGBA 各分量 0–1 | 背景颜色（受 `Mask` 裁切显示） |
| `<color=#FFAC09FF>Text color</color> …` / `文字颜色 …` | `TextColorDivider` | `false` | bool | 纯视觉分隔行 |
| `Preview` / `预览` | `TextColor` | `(1, 1, 1, 1)` 白 | RGBA 各分量 0–1 | 文字颜色 |
| `<color=#FFAC09FF>Debug</color> …` / `调试 …` | `DebugDivider` | `false` | bool | 纯视觉分隔行 |
| `Enable freeze creatures toggle` / `启用冻结生物开关` | `EnableFreezeCreaturesToggle` | `false` | bool | 启用 `\` 冻结/解冻生物调试开关（需同时开启总开关） |

> 颜色字段在 cfg 中以 Nautilus 的 `ColorConverter` 存为 `{"R":…,"G":…,"B":…,"A":…}`；`HeightPadding` 允许负值（血条下移盖在生物身上）。

### 按键与语言条目

- Mod Input 分类：`Creature Healthbars (Debug)` / `生物血条（调试）`；按键显示名：`OptionFreezeCreaturesToggleButton`（英文 `Toggle frozen creatures` / 中文 `冻结/解冻生物`）。默认键位 `GameInputHandler.Paths.Keyboard.Backslash`（`\`），注册时 `AvoidConflicts()`。
- 语言文件位于插件目录 `language/`：
  - `Chinese (Simplified).json`：47 个键（标题、全部选项标签 / tooltip / 下拉选项、贴图与颜色分隔行、颜色选择器滑块名称与 tooltip、按键标签、分类标题、冻结提示、`Unknown`）。
  - `English.json`：仅作键表（与中文包 47 个键一一对应），**不注册**进 Nautilus 的 English 行；英文环境直接显示代码里的英文原文。
- 选项标签 / 下拉选项通过 `uGUI_TabbedControlsPanel.AddHeading / AddToggleOption / AddSliderOption / AddChoiceOption / AddColorOption` 前缀替换；tooltip 通过 `uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`。只替换语言文件里存在的字符串；读文件失败或非中文语言时回退原文，不影响其他模组。

## 与上游 2.2.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **版本检测 / 刷屏日志** | 反编译确认 DLL 内**没有**版本/更新检查、网络请求或大量调试打印；仅在 `Awake` 打一行 `Plugin Ungeziefi.Creature_Healthbars is loaded!`，以及 `GetCreatureBounds` 每次找不到 Collider 时打 `LogWarning`（且 `ShowHealthBar` 里 `GetBarDimensions` 与 `CalculateHealthBarPosition` 各调一次 → 每次受击刷 **2 条** Warning） | 保留一行加载日志 `Creature Healthbars 2.2.0 loaded`；无 Collider 的日志降为 `LogDebug`（默认 Info 级别不写入日志），且一次受击只计算一次 bounds |
| **每帧堆分配** | `Player.Update` 后缀每帧 `new List<string>(timers.Keys)`，即使没有任何血条也在分配 | `timers.Count == 0` 直接返回；复用静态 `activeBars` 列表，无血条时零分配、有血条时也不新建列表 |
| **文本残留 / 字号颜色不同步** | `ShowName` 与 `ShowHealthNumbers` 都关闭时旧文字仍留在场上；已存在文字只更新 `text`，`fontSize` / `color` 不随配置更新；背景/生命颜色只在首次创建血条时读取 | 每次受击更新文本、字号、颜色；两项都关时隐藏文字对象（再开时恢复）；每次受击同步背景与生命部分颜色；`healthPercent` 做 `Clamp01` |
| **贴图配置不生效** | `roundedSprite` 一旦生成永不重建：修改 `SpriteWidth` / `SpriteHeight` / `CornerRoundness` 后本次游戏内不会生效 | `EnsureSprite()` 比对已生成贴图参数，变化时重建 Sprite 并把新 Sprite 同步到所有已有血条，再销毁旧 Sprite / Texture |
| **FaceCamera 空引用 / 相机缓存** | `Start()` 直接 `MainCamera.camera.transform`：相机尚未就绪时 NRE；相机重建后缓存失效、血条永久朝错方向 | 去掉 `Start`，在 `LateUpdate` 懒解析；相机为 null / 已销毁时重新获取；位置重合时跳过 `LookRotation` 防零向量报错 |
| **空值 / 除零保护** | `ShowHealthBar` 内重新 `GetComponent<LiveMixin>()` 不判空；`BarRatio` 直接做除数；`Language.main` 未判空；`GetCreatureId` 多次读取 `UniqueIdentifier.Id` | 直接把 `TakeDamage` 的 `__instance`（即该 `LiveMixin`）传入；`BarRatio` 下限 `0.01`；`Language.main` 判空；`UniqueIdentifier.Id` 只读一次并缓存到局部变量 |
| **私有成员访问（无 publicized 编译）** | 上游用 publicized 程序集直接访问 `AttachAndSuck.timeDetached`（真实程序集里是 `private float`） | 用 `AccessTools.FieldRefAccess<AttachAndSuck, float>("timeDetached")` 静态委托读取，编译通过且热路径零反射 |
| **补丁异常隔离** | `Harmony.CreateAndPatchAll` 无 `try/catch`，任一环节异常整个 `Awake` 抛出 | 按键注册 + 语言行注册 + `CreateAndPatchAll` 全部包在 `try/catch`，失败只记一条 `LogError`；本地化文件读取异常内部吞掉并回退英文，不影响选项页与游戏 |
| **缺失的 `BepInDependency` 参数** | 反编译属性参数丢失（IL 中实际是 `com.snmodding.nautilus`, flags 0 = HardDependency） | 恢复 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` |
| **本地化（新增）** | 菜单、标签、下拉选项、tooltip、颜色滑块、按键标签、冻结提示全英文；`Unknown` 硬编码英文 | 新增 `language/Chinese (Simplified).json` + `English.json`（仅键表，不注册），新增 `Localization`（按当前语言懒加载并缓存，C# 源码 0 中文字符串）与 `Patches/OptionsLocalization.cs`（6 个本地化 Harmony 补丁）；按键中文行通过 `LanguageHandler.SetLanguageLine(..., "Chinese (Simplified)")` 注册；`Creatures frozen/unfrozen` 与 `Unknown` 走语言文件 |
| **`OnDestroy` / 生命周期** | 无（血条随生物销毁，计时器到期自动清理） | 未改（保持上游行为） |

**没动的**：

- 触发条件与判定顺序：`OnlyShowForPlayerDamage` 语义（`dealer != null` 跳过）、`AttachAndSuck` 吸附中 / 脱离 4 秒内跳过、掠食者判定 `AggressiveWhenSeeTarget`、`originalDamage <= 0` 与受击前存活检查、`CreatureFilter` 三档语义。
- 几何与外观公式：`BaseWidth = 4`、`WorldToUIScale = 10`、`size = max(MinimumSize, (x+y+z)×SizeMultiplier)`、`height = width / BarRatio`、`y = bounds.y + bounds.y×HeightPadding`、文字字号 `max(3, height×6)`、圆角贴图生成算法与 `Sprite.Create` 参数、`Canvas.localScale = 0.01`。
- 配置：`[Menu("Creature Healthbars")]`、所有字段名 / 默认值 / 滑块范围与步进 / 格式 / `Choice` 选项文本 / `ColorPicker` 三个「Preview」与 `Advanced = true`；cfg 路径与 JSON 结构保持与上游一致。分隔行仍是可点击 Toggle（纯视觉，上游原样）。
- 冻结调试语义：`isKinematic` 切换、冻结时清零速度、不记录原状态、需同时开启 `EnableFeature` 与 `EnableFreezeCreaturesToggle`。
- `PluginInfo` 静态类：上游遗留的死代码（常量与 `Main` 不一致，无引用），保留以维持业务类型清单一一对应。
- 插件 GUID / 程序集名 / 版本号 `2.2.0` / `Config` 类名与命名空间。
- 无资源 bundle / 无 `Assets` 目录（上游包只有单个 DLL）。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖：配置 / Mods 选项 / 按键注册 / 语言）
- 游戏内运行库：`Newtonsoft.Json`、`Unity.TextMeshPro`、`Unity.InputSystem`、`UnityEngine.*`（均由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/Creature_Healthbars/`：源码 + csproj + `language/`
  - `Main.cs`：插件入口（注册按键与中文按键行、`Harmony.CreateAndPatchAll`，try/catch）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义（`CreatureFilterOption.cs` 枚举）
  - `CreatureHealthbars.cs`：血条生成、位置、文字、贴图、计时淡出、`LiveMixin.TakeDamage` 与 `Player.Update` 补丁
  - `FaceCamera.cs`：血条朝向相机
  - `Debug.cs`：冻结生物调试开关（`Player.Update` 后缀）
  - `Localization.cs`：按语言懒加载 `language/*.json`
  - `Patches/OptionsLocalization.cs`：6 个 Nautilus 选项页 / tooltip / 下拉项本地化补丁
  - `language/Chinese (Simplified).json`、`language/English.json`
  - `PluginInfo.cs`：上游遗留常量类（未引用，原样保留）
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（反编译参考，不入库）

## 打包产物

`release/生物血条_Nautilus_v2.2.0.zip`（14,479 字节），解压后为 `Creature_Healthbars/`：`Creature_Healthbars.dll` + `language/Chinese (Simplified).json` + `language/English.json` + `LICENSE.txt`。
