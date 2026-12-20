# 开发者菜单（Developer Menu）

在游戏主菜单（ESC 菜单）里加一个「开发者」按钮，打开游戏内置的开发者面板；并给它补上完整的**全物品生成页（带搜索过滤）**、
一份**更全的开发者命令页**和**画面调试页**。另外在控制台 `item` 命令上增加「按住修饰键只给材料」的快捷功能。
无 Nautilus 依赖、无物品、无解锁条件。

- 英文名：DeveloperMenu（显示名 Developer Menu）
- 版本：0.6.4（基于上游 0.6.2；0.6.3 修正切换键，0.6.4 补全开发者菜单汉化）
- 作者：Aedenthorn（插件 GUID `aedenthorn.DeveloperMenu`）
- 依赖：**BepInEx 5.4.23.x**（含 Harmony）。**不依赖 Nautilus**。

> 来源：反编译自上游 v0.6.2 成品 `DeveloperMenu.dll`（BepInEx + Harmony 版，非 QModManager/SMLHelper），
> 按真实游戏程序集（`Assembly-CSharp` + `BepInEx` + `0Harmony`）重新编译；0.6.3 修正了切换键在当前游戏里对不上的问题（见「修掉的 bug」第 6 节）；
> 0.6.4 补全开发者菜单（暂停菜单按钮 + 原版 Give / Teleport / Photo Tours / Graphics 页 + 本模组命令页 / 生成页）的全部界面汉化。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/DeveloperMenu/
├── DeveloperMenu.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

配置文件自动生成在 `BepInEx/config/aedenthorn.DeveloperMenu.cfg`（BepInEx 自带配置，也可以用
Configuration Manager 在游戏内修改）。旧版本留下的 cfg 直接沿用；本次删掉了已无作用的 `[General] IsDebug` 键
（旧 cfg 里残留该行无影响）。

## 玩法与操作

### 1. 开启开发者模式

1. 进入存档后按 `Esc` 打开暂停菜单；
2. **按住 `空格` 再按 `左Ctrl`**（默认 `ToggleModKeyCode = Space`、`ToggleKeyCode = LeftControl`），切换开发者模式；
3. 菜单左侧/右侧会出现「开发者」按钮，点开就是开发者面板；
4. 再按一次同样的组合键即可关闭开发者模式（按钮隐藏）。

开发者模式开关状态保存在 cfg 的 `DeveloperModeEnabled` 里：直接把它改成 `true`，进游戏打开 ESC 菜单就会自动显示按钮；
改回 `false` 会在菜单里自动隐藏。按键配置为 `KeyCode` 枚举名（默认 `ToggleKeyCode = LeftControl` / `ToggleModKeyCode = Space`），键位可在 cfg 里改。

**旧 cfg 迁移（0.6.2 → 0.6.3）**：0.6.2 的 `[Options] ToggleKey = MoveDown` / `ToggleModKey = MoveUp` 是旧的 `GameInput.Button` 枚举名，
而当前游戏里 `MoveDown` 绑定的是 `C` 键而不是左 Ctrl。0.6.3 改用新键名 `ToggleKeyCode` / `ToggleModKeyCode`（类型 `KeyCode`），
**旧键完全忽略**：已有 cfg 无需任何修改，加载后直接使用新的默认值 `LeftControl` / `Space`，按 `空格 + 左Ctrl` 即可触发。
旧 cfg 里的 `ToggleKey` / `ToggleModKey` 两行会被 BepInEx 当作未知键原样保留，不影响加载也不会报错，可手动删除。
如果旧 cfg 里曾把 `ToggleKey` / `ToggleModKey` 改成别的 `GameInput.Button` 值，该值同样不会迁移，
请在 `ToggleKeyCode` / `ToggleModKeyCode` 里填写 `KeyCode` 枚举名（如 `C`、`LeftControl`、`Space`、`F1`）。

### 2. 开发者面板（uGUI_DeveloperPanel）

开启后包含以下标签页：

| 标签页 | 来源 | 内容 |
|---|---|---|
| **命令** (`Commands`) | 本模组替换为 37 条命令按钮（按命令名排序） | 见下表 |
| **给予物品** (`Give`) | 游戏原版 | 游戏自带的 10 个快捷给予/生成按钮（Builder→建造枪 / Tank→标准氧气罐 / Fins→脚蹼 / Seamoth→海蛾号 / Exosuit→海虾号 / Cyclops→独眼巨人号 / Precursor Keys→先驱者钥匙 / Ion Crystal→离子晶体 / Mobile Vehicle Bay→载具建造舱 / Eggs→生物蛋） |
| **传送** (`Teleport`) | 游戏原版 | `goto`（79 个）/ `biome`（24 个）传送点，按钮显示中文译名，实际仍发送原英文地点名 |
| **拍照巡游** (`Photo Tours`) | 游戏原版 | 原版拍照巡游文件（29 个），按钮显示「播放 + 中文巡游名」，实际仍播放原文件 |
| **生成物品** (`Spawn`) | 本模组新增 | 列举 `TechType` 全部物品（除 `None` 外全部枚举名，按当前语言名称排序）的「item 物品名」按钮；顶部有**搜索框**（输入 ≥2 个字符时按按钮显示文字做不区分大小写的子串过滤，按当前显示语言匹配） |
| **画面** (`Graphics`) | 本模组调用游戏原版 `AddGraphicsTab` | 画面调试开关（隐藏遮罩/界面/手持模型、帧率、帧时间图表、泛光、抗锯齿、环境粒子、深度可视化、天气管理器、水体/水面、光柱、水滴效果、WBOIT 合成、云层/水粒子、垂直同步等），全部中文显示 |

**命令标签页的 37 个命令**（按钮显示中文，实际发送原命令）：

| 命令 | 中文标签 | 作用 |
|---|---|---|
| `explodeship` | 引爆极光号 | 触发极光号爆炸倒计时 |
| `kill` | 杀死玩家 | 杀死玩家 |
| `bobthebuilder` | 一键作弊套装 | 开启无消耗/快速建造/扫描/孵化/生长，解锁全部蓝图，给予建造器、焊接枪、刀、扫描仪 |
| `nocost` | 无视材料消耗 | 切换 `NoCost` 作弊（建造不耗材料） |
| `nodamage` | 无敌模式 | 切换玩家无伤 |
| `oxygen` | 无限氧气 | 切换 `NoOxygen` 作弊 |
| `fastbuild` | 快速建造 | 切换快速建造 |
| `fastscan` | 快速扫描 | 切换快速扫描 |
| `fasthatch` | 快速孵化 | 切换快速孵化 |
| `fastgrow` | 快速生长 | 切换快速生长 |
| `unlockdoors` | 解锁所有门 | 切换所有门解锁 |
| `precursorkeys` | 获得先驱者钥匙 | 给予 5 种先驱者钥匙 |
| `resetmotormode` | 重置先驱者步行模式 | 取消先驱者步行模式覆盖 |
| `pdalog all` | 解锁全部 PDA 日志 | 解锁全部 PDA 日志 |
| `ency all` | 解锁全部百科 | 解锁全部 PDA 百科 |
| `unlock all` | 解锁全部蓝图 | 解锁全部蓝图 |
| `infect 50` | 感染度设为 50 | 设置感染度 |
| `damagesub` | 损坏潜艇/基地 | 对当前 SubRoot 造成 400 伤害 |
| `day` | 切换到白天 | 时间切到白天 |
| `destroycyclops` | 摧毁独眼巨人号 | 摧毁独眼巨人号 |
| `filterfast` | 快速过滤（净水器） | 切换净水器快速过滤 |
| `flood` | 当前载具进水 50% | 进水比例设为 0.5 |
| `fly` | 飞行模式 | 切换飞行作弊 |
| `fog` | 切换水下雾效 | 开关 WaterscapeVolume（水下雾） |
| `fps` | 显示帧率 | 切换帧率计数器 |
| `freecam` | 自由视角 | 切换自由镜头 |
| `ghost` | 幽灵模式（穿墙） | 自由镜头穿墙模式 |
| `instagib` | 一击必杀 | 切换一击必杀 |
| `invisible` | 隐身模式 | 切换 `NoAggression` 与玩家可见性 |
| `night` | 切换到夜晚 | 时间切到夜晚 |
| `noenergy` | 无限能源 | 切换 `NoEnergy` 作弊 |
| `noshadows` | 关闭阴影 | 切换阴影开关 |
| `nosurvival` | 关闭生存需求 | 切换 `NoSurvival` 作弊（不饿不渴） |
| `nitrogen` | 氮气麻醉 | 切换氮麻醉 |
| `radiation` | 开关辐射 | 切换 `NoRadiation` 作弊 |
| `restorecyclops` | 修复独眼巨人号 | 恢复独眼巨人号外观/状态 |
| `schedule` | 查看剧情计划 | 在控制台输出已排期的剧情目标 |

### 3. 生成物品页的搜索框

切到「生成物品」标签页时，模组会在面板里克隆一个 `TMP_InputField`（对象名 `SpawnTabInput`，位置 `(200, -50)`），
清空原有回调后监听输入：输入内容长度 <2 时显示全部按钮；≥2 时只保留按钮文本包含该串（不区分大小写）的条目。
每个条目点击发送 `item <TechType名>` 到控制台。页内按钮的显示名来自游戏自身的语言文件（`Language.main.Get(TechType名)`），
中文游戏自动显示中文物品名。

### 4. 按住修饰键「只给材料」

控制台 `item <TechType> [数量]`（包括生成页按钮和 Give 页按钮）执行时，**按住 `左Shift`（`KeyCode.LeftShift`）**，
会改为把该物品配方所需的全部材料各给一份（按配方数量 `Ingredient.amount`），而不是生成物品本身
（例如按住 Shift 在生成页点某个可建造物品，会直接给齐它的全部材料；没有配方的物品仍按原版正常生成）。

## 配置项（`BepInEx/config/aedenthorn.DeveloperMenu.cfg`）

无 Mods 选项页（本模组只依赖 BepInEx；可用 Configuration Manager 在游戏内编辑）。除切换键改名外，cfg 键与上游保持一致：

| 段 / 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|
| `[General] Enabled` | bool | `true` | 总开关。`false` 时所有补丁直接放行原版逻辑（开发者按钮与扩展页都不出现） |
| `[Options] DeveloperModeEnabled` | bool | `false` | 是否启用开发者模式（决定开发者按钮是否显示）。可用游戏内 `ToggleModKeyCode + ToggleKeyCode` 切换，也可直接编辑 cfg；运行中每帧同步 |
| `[Options] ToggleKeyCode` | `KeyCode` | `LeftControl`（左 Ctrl） | 触发切换时按下的键（0.6.3 新增键名，填 `KeyCode` 枚举名） |
| `[Options] ToggleModKeyCode` | `KeyCode` | `Space`（空格） | 触发切换时需按住的键（0.6.3 新增键名，填 `KeyCode` 枚举名） |
| `[Options] IngredientsModKey` | `KeyCode` | `LeftShift`（304） | 执行 `item` 命令时按住此键 = 只给配方材料 |
| `[Options] SpawnTabLabel` | string | `Spawn` | 生成页标签 / 翻译查找键（中文语言下显示「生成物品」；自定义成其他字符串则原样显示） |

旧 0.6.2 cfg 里的 `[Options] ToggleKey` / `ToggleModKey`（`GameInput.Button` 类型）已废弃并被忽略，保留在文件里无影响；
新键 `ToggleKeyCode` / `ToggleModKeyCode` 首次加载时自动生成默认值，无需手动编辑 cfg。

上游还有两个失效项：`[General] IsDebug`（默认 true，只控制调试日志）与从未初始化的 `range` 字段（没有对应 cfg 键）；
本版已移除（见「与上游的差异」）。

## 本地化

0.6.4 起开发者菜单界面文本 100% 覆盖（简体中文）：

- `language/Chinese (Simplified).json`（310 键，与 `English.json` 一一对应）：
  - 本模组：标签页「命令」「生成物品」「给予物品」「传送」「拍照巡游」「画面」、37 个命令按钮、暂停菜单「开发者」按钮、生成页搜索框占位提示；
  - 原版 Give 页 10 个按钮、Teleport 页 79 + 24 个地点名、Photo Tours 页 29 个「播放 + 巡游名」按钮；
  - 原版 Graphics 页全部开关/下拉标签（隐藏遮罩/界面/手持模型、帧率、帧时间图表、泛光、抗锯齿、环境粒子、深度可视化、天气管理器、水体、水面、光柱、水滴效果、WBOIT 合成、云层粒子、水粒子、垂直同步）及下拉项（关 / 60 赫兹 / 30 赫兹）；
  - 原版 Testing 页（当前版本未显示，预留）文案；
  - 游戏中文语言文件缺失的 86 个 `TechType` 枚举名（旧物品/蓝图/占位符）译文，保证生成页不再夹带英文枚举名；其余物品名仍由游戏中文语言提供。
- `language/English.json`：仅作为键表（值 = 英文原文），不注册进 Nautilus（本模组也不用 Nautilus）；
  运行时 `Localization` 只按 `Language.main.GetCurrentLanguage()` 读取对应语言文件（切换语言时自动重载），英文环境直接返回英文 key。
- C# 源码不含任何中文字符串。
- 实现方式：`Localization.Translate` 查表；`uGUI_TabbedControlsPanel.AddTab / AddButton / AddToggleOption / AddChoiceOption`
  四个 Harmony 前缀在实例为 `uGUI_DeveloperPanel` 时翻译 `label`（以及下拉 `items`），其余面板不受影响；
  暂停菜单在 `IngameMenu.ActivateDeveloperMode` 前缀里同步改写 `developerButton` 的 `TranslationLiveUpdate` 译文；
  生成页克隆输入框后改写 `placeholder`。
- 仍保持原文的部分：控制台输入的命令本身、地点/巡游文件标识（只显示中文别名）、游戏命令执行后的控制台输出提示
  （由游戏本体 `ErrorMessage`/`DevConsole` 生成，不属于开发者菜单界面）。

## 修掉的 bug / 清理

### 1. `ToggleKey` / `ToggleModKey` 配置项不生效
上游绑定了这两个 cfg 键，但 `IngameMenu.Update` 后缀里写死了 `(Button)17` / `(Button)18`：

```csharp
if (GameInput.GetButtonHeld((Button)17) && GameInput.GetButtonDown((Button)18))
```

本版改为读取 `toggleModKey.Value` / `toggleKey.Value`（上游默认值等价，改为具名枚举 `MoveUp` / `MoveDown`，不写死数字）。
> 0.6.3 又发现 `MoveDown` 在当前游戏绑定为 `C` 而非左 Ctrl，因此再把切换键改为 `KeyCode` 类型的新键 `ToggleModKeyCode` / `ToggleKeyCode`，
> 默认 `Space` / `LeftControl`，并改用旧版 `Input.GetKey` / `Input.GetKeyDown` 读取，详见第 6 节。

### 2. 按住 Shift 给材料时，无配方物品会被「吃掉」命令
上游 `OnConsoleCommand_item` 前缀在 `TechData.GetIngredients` 返回 `null` 时仍 `return false`，导致按住 Shift + 对无配方物品
（或 `item` 参数无法解析时部分路径）既不给材料、也不生成物品。本版在配方为 `null`/空时 `return true`，交回原版 `item` 命令正常生成；
并对 `n` / `n.data` / `n.data[0]` 做了完整判空与类型检查。

### 3. 补丁异常隔离与反射防护
- `Harmony.CreateAndPatchAll` 包进 `try/catch`，补丁失败记录 Error 后原版逻辑继续运行。
- `AddConsoleCommandButton` / `AddGraphicsTab` 反射失败时给出明确日志：命令页找不到方法则回退原版命令页，生成页则跳过，
  不再抛出 `NullReferenceException` 中断 `OnEnable`。
- 生成页排序在 `Language.main == null` 时回退到 `CompareOrdinal`。
- 搜索框创建前判空 `uGUI.main / userInput / inputField`，克隆体缺少 `TMP_InputField` 时销毁克隆体；
  过滤时跳过位于 `TMP_InputField` 内的按钮，避免误隐藏搜索框。
- 缓存反射得到的 `tabs` / `Tab.tab` / `Tab.pane` 字段与 `AddConsoleCommandButton` / `AddGraphicsTab` 方法（不再每次调用 `AccessTools.Field`）。

### 4. 版本检测与刷屏日志清理
上游没有版本检测逻辑；但 `IsDebug` 默认 `true`，`Dbgl()` 会在以下位置持续写日志：
- 启动 `Plugin awake`；
- 每次切换标签页 `SetVisibleTab`：`2 <translationKey>`；
- 每次切换开发者模式：`Activating` / `Deactivating`。

本版删除 `Dbgl` 与 `IsDebug` cfg 键，移除标签切换与启动调试输出；只保留两处必要日志：
启动一行 `Developer Menu loaded.`、手动切换开发者模式时一行 `Developer mode enabled./disabled.`。

### 5. 死代码清理
- 删除从未被引用的 `AedenthornUtils` 公共工具类（`CheckKeyDown/Up/Held`、`ShuffleList`、`GetAssetPath`、`EncodeToPNG` 等，
  本模组全程未调用）。
- 删除从未使用的私有 `Tab` 结构体（含 `container` / `tabButton` / `firstSelectable` 等旧版游戏字段）与未绑定过的 `range` 字段。

### 6. 默认切换组合「空格 + 左Ctrl」在当前游戏里没有反应（0.6.3）
**现象**：0.6.2 加载正常（日志 `Loading [DeveloperMenu 0.6.2]` → `Developer Menu loaded.`，无报错），
但在暂停菜单里按住空格再按左 Ctrl 没有任何反应。

**根因**：0.6.2 沿用了上游默认值 `ToggleKey = GameInput.Button.MoveDown`、`ToggleModKey = GameInput.Button.MoveUp`。
当前游戏的默认键盘绑定是（`Assembly-CSharp` 反编译 `GameInputSystem.cs`）：
- `MoveUp` → `<Keyboard>/space`（空格）；
- `MoveDown` → `<Keyboard>/c`（`C` 键），而**不是**旧版游戏的左 Ctrl。

所以 0.6.2 实际生效的组合是「按住空格 + 按 `C`」，用户按「空格 + 左Ctrl」自然无反应。

**改法**：
- 配置类型改为 `KeyCode`，改用新键名 `ToggleKeyCode`（默认 `KeyCode.LeftControl`）与 `ToggleModKeyCode`（默认 `KeyCode.Space`）；
  旧 cfg 的 `ToggleKey` / `ToggleModKey` 直接忽略（不改 cfg 也能拿到新默认值；且避免旧值 `MoveDown` 被当作非法 `KeyCode` 解析报错）。
- `IngameMenu.Update` 后缀的检测改为 `Input.GetKey(toggleModKey.Value) && Input.GetKeyDown(toggleKey.Value)`。
  当前游戏自身仍在大量使用旧版 `UnityEngine.Input`（例如 `DevConsole.Update` 的 `Input.GetKeyDown(KeyCode.BackQuote)`、
  `uGUI_InputGroup.Update` 的 `Input.GetKeyDown(KeyCode.Escape)`、`FPSInputModule.Update`、`FreecamController`），
  说明游戏启用了兼容旧版 Input；且 `Input.GetKey/GetKeyDown` 按真实渲染帧刷新，不受暂停菜单 `Time.timeScale = 0` 影响。
- 切换链路核对：`IngameMenu.Update()` 在暂停菜单打开期间每帧执行；`__instance.ActivateDeveloperMode()` 会进入本模组的
  `IngameMenu_ActivateDeveloperMode_Patch` 前缀，按 `developerModeEnabled` 写回私有字段 `developerMode` 并切换 `developerButton` 显隐；
  `PlatformUtils.GetDevToolsEnabled` 已被前缀固定为 `true`。原版 Update 里自带的「仅手柄（`IsPrimaryDeviceGamepad()`）」限制不影响本模组后缀，桌面键盘可正常触发。
- 仍可通过 cfg 自定义任意 `KeyCode`（例如把 `ToggleKeyCode` 改回 `C` 就恢复「空格 + C」）。

## 与上游 0.6.2 的差异

| 类别 | 上游 0.6.2 | 本版 |
|---|---|---|
| **配置绑定** | `ToggleKey` / `ToggleModKey` 绑定 `GameInput.Button` 但代码写死 17/18；另有未使用的 `range` 字段 | 改用 cfg 值；删除 `range`；0.6.3 起切换键改为 `KeyCode` 新键 `ToggleKeyCode` / `ToggleModKeyCode`（默认 `LeftControl` / `Space`，用旧版 `Input` 读取），旧的 `GameInput.Button` 键忽略（当前游戏 `MoveDown=C`，不再沿用） |
| **给材料逻辑** | 无配方物品返回 false 吞掉命令 | 无配方回退原版 `item` 命令；加强参数判空 |
| **日志** | `IsDebug` 默认开，`Plugin awake` / 每次标签切换 `2 <key>` / 每次切换 `Activating`、`Deactivating` | 删除 `Dbgl`/`IsDebug` 与标签切换日志；仅保留启动一行与手动切换一行 |
| **补丁健壮性** | `CreateAndPatchAll` 无保护；反射结果直接 `.Invoke`；`Language.main` 未判空；搜索框创建未判空 | `try/catch` 隔离；反射/空引用全部判空并记录错误；排序与输入框创建有回退 |
| **反射缓存** | `SetVisibleTab` 每次切换用 `AccessTools.Field` 查字段；`AddTabs` 每次用 `AccessTools.Method` | 字段与方法一次性缓存为静态字段 |
| **汉化** | 标签页 `Commands` / `Spawn` 与 37 个命令按钮均为英文；无语言文件 | 新增 `language/Chinese (Simplified).json` + `English.json`（仅键表）；`Localization` 按游戏当前语言懒加载；0.6.4 起覆盖暂停菜单「开发者」按钮、全部标签页、命令按钮、Give / Teleport / Photo Tours / Graphics 原版文案与 86 个缺失 `TechType` 名；按钮仍发送原命令/原地点名 |
| **死代码** | 内嵌未使用的 `AedenthornUtils` 类与私有 `Tab` 结构体 | 删除 |
| **生成页搜索过滤** | `GetComponentInChildren<TextMeshProUGUI>()`（不包含 inactive） | 改为 `true` 包含 inactive，并跳过输入框自身按钮；空值/小写比较用 `ToLowerInvariant` |

**没动的**：

- 玩法核心：`PlatformUtils.GetDevToolsEnabled` 前缀、`IngameMenu.ActivateDeveloperMode` 前缀、`IngameMenu.Update` 后缀的组合键切换与开关状态同步
  （0.6.3 仅把按键来源从 `GameInput.Button` 换成 `KeyCode` + 旧版 `Input`，见第 6 节）、
  `uGUI_DeveloperPanel.AddTabs` 追加生成页 + 调用 `AddGraphicsTab`、`AddCommandsTab` 的前缀替换（37 条命令清单与排序）、
  `SetVisibleTab` 创建搜索框的位置 `(200, -50)`、过滤阈值 <2 字符、生成页列举全部 `TechType`（除 `None`）。
- `CommandData` 类名与字段、`BepInExPlugin` 类名、原有 7 个嵌套 Harmony 补丁类名（0.6.4 新增 4 个标签/控件翻译补丁）、插件 GUID / 显示名 / 版本号、程序集名 `DeveloperMenu`。
- 生成页/命令页每次打开开发者面板都会重新构建按钮（游戏 `OnEnable -> AddTabs` 机制，一次性开销，未改）。
- 没有配置文件 `Configurations/*.json`、无资源 bundle、无图标。

## 类型对比（旧 0.6.2 vs 本版）

`ilspycmd -l c` 对比：
- 相对上游 0.6.2 原 DLL：业务类型 `DeveloperMenu.BepInExPlugin`、`DeveloperMenu.CommandData`、全部 7 个嵌套补丁类一一对应。
  - 仅旧版有：`AedenthornUtils`（死代码，已删除并在上文说明）。
  - 仅新版有：`DeveloperMenu.Localization`（语言文件读取辅助类）、编译器生成的闭包类与 `RefSafetyRules`/`Embedded` 特性（polyfill）。
- 相对上一重建版（0.6.3）：业务类型（`BepInExPlugin`、`CommandData`、`Localization`、原有 7 个嵌套补丁类）全部保留；
  新增 4 个辅助补丁类：`uGUI_TabbedControlsPanel_AddTab_Patch`、`uGUI_TabbedControlsPanel_AddButton_Patch`、
  `uGUI_TabbedControlsPanel_AddToggleOption_Patch`、`uGUI_TabbedControlsPanel_AddChoiceOption_Patch`（均嵌套在 `BepInExPlugin` 内）。

## 目录

- `src/DeveloperMenu/`：源码与 csproj
  - `BepInExPlugin.cs`：插件入口、配置、11 个 Harmony 补丁（7 个原有 + 4 个开发者面板文本翻译补丁）
  - `CommandData.cs`：命令按钮数据
  - `Localization.cs`：`language/<语言>.json` 懒加载与翻译（找不到回退英文 key）
  - `language/Chinese (Simplified).json`、`language/English.json`
- `work/`：`package.py`；`original/` 是上游原包（不入库）、`decompiled/` 反编译参考、`gamecls/` 反编译的游戏类（后两者不入库）

## 构建与打包

```bash
DOTNET_ROOT="D:/TOOL/.NET" DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build DeveloperMenu/src/DeveloperMenu/DeveloperMenu.csproj -c Release
python DeveloperMenu/work/package.py
```

产物：`release/开发者菜单_v0.6.4.zip`（约 17.6 KB，17,653 字节），解压后为 `DeveloperMenu/`（DLL + `language/` + `LICENSE.txt`）。
旧版 `release/开发者菜单_v0.6.3.zip` 与 `release/032 开发者菜单_v0.6.2.zip` 保留未动。
