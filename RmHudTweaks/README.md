# Rm_HudTweaks（HUD 微调）

清理 / 精简《深海迷航》准星与交互提示 HUD 的模组：隐藏目标名称、附加文本、按键图标、工具操作与信息、默认准星、潜水镜、交互图标，并可调整准星大小；另为**独眼巨人号（Cyclops）**驾驶舱增加可配置准星（始终显示 / 仅悬停控制按钮时显示、图标编号、速度按钮停留时间）。不改物品、无解锁条件、无键位。

> 来源：反编译自 Nexus 成品 DLL（`Rm_HudTweaks/Rm_HudTweaks.dll`，文件版本 **2.1.0**，插件 GUID `com.remodor.rm_hudtweaks`），按真实游戏程序集（BepInEx 5.4.23 + Nautilus 1.0.0-pre.56 对应的游戏版本）重新编译。
> 作者：**remodor**；程序集名 `Rm_HudTweaks`；版本 **2.1.0**；依赖 **BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于配置 / Mods 选项页）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── Rm_HudTweaks/
    ├── Rm_HudTweaks.dll
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json     # 仅作键表，不注册进 Nautilus（避免覆盖其它模组的中文文本）
    └── LICENSE.txt
```

上游原包只有 `Rm_HudTweaks/Rm_HudTweaks.dll` 一个文件（无语言包、无资源、无 README）。配置由 Nautilus `ConfigFile` 保存在 `BepInEx/config/Rm_HudTweaks/config.json`，旧版配置（同名字段、同默认值）可直接复用。

## 玩法与参数

开启即生效；全部为客户端 HUD 显示调整，不改变伤害 / 生成 / 存档数据。

- **名称 / 附加文本**：拦截 `HandReticle.SetText`。`TextType.Hand`（准星旁的目标名，如指向大眼鱼时的 `Peeper`）按「隐藏名称」「隐藏按键图标」清空文本 / 把按键参数改为 `GameInput.Button.None`；两个都开时直接跳过原文的 `SetText` 调用。`TextType.HandSubscript`（第二行附加文本，如建造器的“拆除”、对准储物柜的“空”）在「隐藏附加文本 2」开启时跳过。
- **工具操作 / 工具信息**：`HandReticle.LateUpdate` 前缀把 `textUse` / `textUseSubscript` 清空（同样影响海蛾号与海虾号的提示文本），LateUpdate 稍后统一绘制。
- **准星缩放**：`HandReticle.LateUpdate` 前缀把 `desiredIconScale` 乘以倍率（游戏 `UpdateScale` 会把结果限制在 0~2 并平滑插值）。
- **隐藏准星**：`LateUpdate` 中若最终仍请求默认准星（`IconType.Default`），改为 `IconType.None`。
- **隐藏交互图标**：`HandReticle.SetIcon` 前缀把所有交互图标请求（手 / 扫描 / 信息 / 钻探 / 交互等）替换为默认准星；再按「隐藏准星」决定显示默认准星还是什么都不显示。
- **隐藏潜水镜**：`Player.SetScubaMaskActive` 前缀强制 `state = false`，入水时不再激活潜水镜（游戏内部走 `DelayedOff`，若当前正戴着则 1 秒后淡出）。
- **独眼巨人号准星**：`Player.EnterPilotingMode` 后缀在「始终显示」时打开准星标志；`Player.ExitPilotingMode` 后缀清除。7 个控制按钮（诱饵 / 引擎 / 外部摄像头 / 灭火 / 护盾 / 静默 / 声呐）的 `OnMouseEnter` 后缀在「仅悬停时」且玩家处于 `Player.Mode.Piloting` 时打开准星，`OnMouseExit` 后缀关闭；`CyclopsMotorModeButton.OnMouseOver`（速度按钮）没有配对退出事件，因此记录 `Time.realtimeSinceStartup` 并在「速度准星停留时间」内保持准星，超时自动关闭。独眼巨人号准星会覆盖「隐藏准星」设置。

### 选项（选项 → Mods → HUD 微调设置）

| 界面标签（英 / 中） | JSON 字段 | 类型 / 范围 | 默认 | 说明 |
|---|---|---|---|---|
| `Hide Names` / 隐藏名称 | `HideNames` | 开关 | 开 | 隐藏准星旁的目标名称文本 |
| `Hide Text 2` / 隐藏附加文本 2 | `HideText2` | 开关 | 开 | 隐藏 `HandSubscript` 附加文本（“拆除” / “空”等） |
| `Hide Input Icon` / 隐藏按键图标 | `HideInputIcon` | 开关 | 开 | 隐藏交互按键图标（如打开储物柜时的按键提示） |
| `Hide Tool Controls` / 隐藏工具操作提示 | `HideToolControlsText` | 开关 | 开 | 隐藏手持工具的操作提示（含海蛾号 / 海虾号） |
| `Hide Tool Info` / 隐藏工具信息 | `HideToolInfo` | 开关 | 开 | 隐藏工具信息（如电池电量，含海蛾号 / 海虾号） |
| `Crosshair Scale` / 准星缩放 | `CrosshairScale` | 滑块 `0.01` ~ `2.00`，步进 `0.01`，格式 `{0:F2}` | `1.00` | 准星图标缩放倍率 |
| `Hide Crosshair` / 隐藏准星 | `HideCrosshair` | 开关 | 开 | 隐藏默认准星；不影响其它模组的交互图标逻辑（它们会按「隐藏交互图标」改写） |
| `Hide Scuba Mask` / 隐藏潜水镜 | `HideScubaMask` | 开关 | 关 | 入水时隐藏潜水镜（默认关，上游原样） |
| `Hide Interact Icons` / 隐藏交互图标 | `HideInteractIcons` | 开关 | 开 | 把所有交互图标请求替换为默认准星（再受「隐藏准星」影响） |
| `Cyclops Crosshair` / 独眼巨人号准星 | `CyclopsCrosshair` | 选项 `Hidden`（隐藏）/ `Always`（始终显示）/ `OnlyOnHover`（仅悬停时） | `OnlyOnHover` | 驾驶独眼巨人号时的准星模式，覆盖「隐藏准星」 |
| `    Crosshair Icon` / 准星图标 | `CyclopsCrosshairIcon` | 滑块 `1` ~ `10`（整数，步进 1） | `1` | 独眼巨人号准星使用的 `HandReticle.IconType` 编号（1=默认、2=手、3=拒绝、4=扫描、5=进度、6=信息、7=钻探、8=收存、9=重命名、10=交互） |
| `    Speed Linger Time` / 速度准星停留时间 | `CyclopsSpeedLingerTime` | 滑块 `0.1` ~ `3.0` 秒，步进 `0.1`，格式 `{0:F1}` | `0.5` | 悬停独眼巨人号速度按钮后准星停留时间（秒） |

- 选项标签、tooltip 与 `Hidden / Always / OnlyOnHover` 三个选项值均提供简体中文（`language/Chinese (Simplified).json`）；`English.json` 仅作键表，**不注册**进 Nautilus 的 English 行。
- 配置文件示例（`BepInEx/config/Rm_HudTweaks/config.json`）：

```json
{
  "HideNames": true,
  "HideText2": true,
  "HideInputIcon": true,
  "HideToolControlsText": true,
  "HideToolInfo": true,
  "CrosshairScale": 1.0,
  "HideCrosshair": true,
  "HideScubaMask": false,
  "HideInteractIcons": true,
  "CyclopsCrosshair": "OnlyOnHover",
  "CyclopsCrosshairIcon": 1,
  "CyclopsSpeedLingerTime": 0.5
}
```

## 修掉的 bug / 健壮性改动

### 1. 补丁加载失败会拖垮整个插件

上游 `Plugin.Awake`：

```csharp
Logger = ((BaseUnityPlugin)this).Logger;
Config.RegisterConfig();
Harmony.CreateAndPatchAll(Assembly, "com.remodor.rm_hudtweaks");
```

`CreateAndPatchAll` 无异常保护，任一目标方法缺失都会让 `Awake` 抛出、后续加载中断。本版包 `try/catch`：失败时只记一条 Error，其余补丁不受影响；成功时记一条 `Rm_HudTweaks loaded`。

### 2. 速度按钮停留结束后准星多显示 1 帧

上游 `HandReticlePatches.LateUpdate_Prefix` 里停留超时关闭 `ShowCyclopsCrosshair` 后走的是 `else if (Config.HideCrosshair_ ...)`，超时那一帧跳过「隐藏准星」，会闪出 1 帧默认准星：

```csharp
CyclopsLastSpeedHover = 0f;
ShowCyclopsCrosshair = false;
// 上游：else if -> 超时当帧不隐藏；本版改为独立的 if
if (Config.HideCrosshair_ && DesiredIconTypeRef(__instance) == HandReticle.IconType.Default)
```

改成独立 `if`：停留生效期间仍提前 `return`（行为不变），超时当帧立即按「隐藏准星」处理。

### 3. 悬停回调直接解引用 `Player.main`

上游 8 个独眼巨人号按钮补丁直接写 `Player.main.mode`；`Player.main` 在场景切换 / 退出时可能为 null。本版改为 `Player.main != null && Player.main.GetMode() == Player.Mode.Piloting`（`GetMode()` 是游戏公开方法，`mode` 字段当前为 private，原版是通过 publicized 程序集直接访问的）。

### 4. 私有字段访问与枚举名

- `HandReticle.textUse / textUseSubscript / desiredIconScale / desiredIconType` 在当前游戏是 **private**：上游靠 publicized 程序集直接读写；本版用 `AccessTools.FieldRefAccess<HandReticle, T>(...)` 编译委托访问（`LateUpdate` 每帧执行，不能用慢反射）。
- 反编译产物里的魔法数字 `(Button)44`、`(int)type != 0`、`(int)Player.main.mode == 1`、`(IconType)1` 等改为具名枚举（已按当前 `Assembly-CSharp` 核对：`GameInput.Button.None == 44`、`TextType.Hand == 0`、`TextType.HandSubscript == 1`、`Player.Mode.Piloting == 1`、`IconType.None == 0`、`IconType.Default == 1`），行为一致。

### 5. 汉化

- 新增 `language/Chinese (Simplified).json` 与 `English.json`（28 个 key，键表一一对应）。
- `Localization` 懒加载当前语言文件（`Awake` 时 `Language.main` 未就绪）；通过 `uGUI_TabbedControlsPanel.AddHeading / AddToggleOption / AddSliderOption / AddChoiceOption` 前缀替换 label，`uGUI_Choice.SetOptions` 前缀替换选项值，`uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`。只替换语言文件里存在的字符串，不影响其它模组。
- 注：当前 Nautilus 的 `OptionsMenuBuilder.BuildModToggleOption` 调用 `ModToggleOption.Create(id, label, value)` 时不传 tooltip（Nautilus 自身行为），因此开关项的 tooltip 不会显示；翻译仍保留在语言文件中，滑块的 tooltip 与选项的 tooltip 正常显示。

## 与上游 2.1.0 的差异

| 类别 | 上游 2.1.0 | 本版 |
|---|---|---|
| **版本检测 / 反盗版 / 刷屏日志** | 无（该版本 DLL 只有 11 个业务类型，未内嵌 RamuneLib，也没有联网 / 版本检查 / 日志输出） | 无。仅新增 1 条加载 Info 与失败时的 1 条 Error（最小必要日志） |
| **补丁异常隔离** | `Harmony.CreateAndPatchAll` 无 try/catch | 包 try/catch，失败只记 Error |
| **BepInDependency** | 反编译丢参数；DLL 中存在 `com.snmodding.nautilus` 引用 | 恢复 `[BepInDependency("com.snmodding.nautilus", DependencyFlags.HardDependency)]` |
| **BepInProcess** | 未声明 | 增加 `[BepInProcess("Subnautica.exe")]` |
| **publicized 成员访问** | 直接读写 `HandReticle` 私有字段、`Player.mode` 私有字段 | 改为 `AccessTools.FieldRefAccess` 与公开的 `Player.GetMode()`，可在真实程序集下编译 |
| **准星停留超时** | `else if`，超时当帧闪 1 帧默认准星 | 独立 `if`，超时当帧即隐藏 |
| **`Player.main` 空引用** | 按钮补丁直接解引用 | 增加 `Player.main != null` 判空 |
| **配置项** | Nautilus `ConfigFile` 属性生成，无中文 | 字段名 / 默认值 / 范围 / 步进完全不变（旧 `config.json` 可直接用）；新增中文语言文件与选项本地化补丁 |
| **类型清单** | 11 个业务类型 + 编译器 polyfill（`RequiredMember`、`Index/Range` 等） | 11 个业务类型一一对应；新增 `Localization` 与 6 个本地化补丁类；polyfill 不再需要（old/new 对比只多这些类） |
| **插件 GUID / 程序集名 / 版本** | `com.remodor.rm_hudtweaks` / `Rm_HudTweaks` / `2.1.0` | 不变 |

**没动的**：

- 全部配置字段名、默认值、属性字符串（`[Menu("Hud Tweak Settings")]`、12 个选项的 label / tooltip / 范围 / 步进 / 格式）与上游逐字一致（反编译 `Config.cs` 新旧 diff 为空）。
- 补丁目标与方法：`HandReticle.SetText / LateUpdate / SetIcon`、`Player.EnterPilotingMode / ExitPilotingMode / SetScubaMaskActive`、8 个独眼巨人号按钮类（7 个 Enter/Exit + 速度按钮 `OnMouseOver`）。
- 上游默认行为（如默认隐藏准星、交互图标与名称）原样保留；`HideScubaMask` 仍默认关。
- 未加任何新功能、键位、物品或额外补丁目标；无资源 bundle（上游也没有）。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于 `Nautilus.Json.ConfigFile` / `OptionsPanelHandler`）
- 游戏内运行库：`Newtonsoft.Json`（由游戏 / BepInEx 提供，不随包分发）

## 目录

- `src/Rm_HudTweaks/`：源码、csproj、`language/`
  - `Plugin.cs` / `PluginInfo.cs`：插件入口（注册配置、应用补丁）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义与静态访问属性
  - `CyclopsCrosshair.cs`：准星模式枚举
  - `HandReticlePatches.cs` / `PlayerPatches.cs` / `Cyclops*Patches.cs`：HUD 与独眼巨人号准星补丁
  - `Localization.cs` + `Patches/OptionsLocalization.cs`：选项页简体中文
- `work/`：`package.py`；`original/` 上游原包（不入库）、`decompiled/` 反编译参考（不入库）

## 打包产物

`release/HUD微调_Nautilus_v2.1.0.zip`（10,590 字节），解压后为 `Rm_HudTweaks/`（DLL + `language/` + `LICENSE.txt`）。
