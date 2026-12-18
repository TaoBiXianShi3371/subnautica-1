# No Epilepsy Warning（去除癫痫警告）

跳过游戏启动时的**闪光 / 光敏性癫痫警告**（StartScreen 上的 `FlashingLightsDisclaimer`），同时省掉警告强制停留的 4 秒等待。不改 UI 布局、不加物品、无解锁条件。

> 来源：反编译自 Nexus 成品 DLL **v5.0.1**（`NoEpilepsyWarning.dll`），按真实游戏程序集重新编译。作者 **Ramune**（据插件 GUID / 命名空间）。
> 依赖 **BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于 Mods 配置页）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `NoEpilepsyWarning`（与上游一致）：

```
BepInEx/plugins/NoEpilepsyWarning/
├── NoEpilepsyWarning.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

## 玩法与参数

- 每次进入主菜单（`StartScreen.Awake`）时，前缀拦截 `StartScreen.TryToShowDisclaimer()` 并直接返回，**不调用** `FlashingLightsDisclaimer.TryToShow()`，警告面板不会显示。
- 因为警告面板未被激活（`IsShown()` 为 false），`StartScreen.HideDisclaimerAfterMinShowTimeReached()` 里的 4 秒强制停留也会跳过，进入游戏更快。
- 启动时把警告组件置为“已展示过”的状态（`isFirstRun = false`、`IsShownSafe = false`），与正常点掉警告后的游戏状态一致；如果场景里的警告对象意外处于激活状态，也会被立即隐藏。
- 无解锁条件、无物品、无按键、无资源文件。

### 选项（Mods 页：去除癫痫警告）

配置由 Nautilus 属性生成，保存在 `BepInEx/config/NoEpilepsyWarning/config.json`（字段名与上游完全一致，旧配置可直接复用）。
选项标签 / tooltip 已提供简体中文（`language/Chinese (Simplified).json`）。

| 界面标签（英 / 中） | JSON 字段 | 默认 | 说明 |
|---|---|---|---|
| `NoEpilepsyWarning` / `去除癫痫警告` | `[Menu]` 标题 | — | Mods 列表里的分类标题 |
| `Configuration:` 分隔行 / `配置：` 分隔行 | `DividerCfg` | `false` | 纯视觉分隔用的 Toggle（上游原样保留） |
| `Miscellaneous:` 分隔行 / `杂项：` 分隔行 | `DividerMisc` | `false` | 纯视觉分隔用的 Toggle（上游原样保留） |
| ` • Enable this mod` / ` • 启用本模组` | `EnableThisMod` | `true` | 关闭后下次启动不加载补丁（不卸载插件）；改完需重启游戏生效。tooltip：`Requires a restart to take effect, but allows you to disable the mod without uninstalling it` |

### 配置文件示例

```json
{
    "DividerCfg": "false",
    "DividerMisc": "false",
    "EnableThisMod": "true"
}
```

## 与上游 5.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **内嵌 RamuneLib 框架** | DLL 里打包了整份 RamuneLib（约 60 个类型）：反盗版检查 `Piracy`（递归扫描安装目录、哈希校验 `steam_api64.dll`、检查可疑文件名，并注册 14 个 `Piracy.Patches` 全局补丁，命中后在游戏里刷 HUD 警告/整蛊）、版本更新检查、`CompatUtils` 协程以及大量未使用的扩展/工具类 | 整个移除；只保留本模组真正用到的功能（配置 + 1 个警告补丁 + 选项本地化）。不再扫描安装目录、不再发送更新检查消息、不再注册反盗版全局补丁 |
| **版本检测与刷屏日志** | `Initializer.Initialize()` 启动时调用 `ModMessageSystem.SendGlobal("FindMyUpdates", "https://raw.githubusercontent.com/RamuneNeptune/SubnauticaMods/.../NoEpilepsyWarning/Version.json")` 请求在线版本；打 `Loading harmony patches for '...'` / `Loaded harmony patches for '...'`；Piracy 命中时刷 Warning 与 HUD 消息 | 全部版本检测/网络请求/日志移除。仅保留：正常加载一行 `NoEpilepsyWarning loaded`；配置停用时一行 Warning；补丁失败时一行 Error |
| **启动开销** | `Awake` 先跑 `Piracy.Exists()`（扫描安装目录 + SHA-256 所有 `steam_api64.dll` + 检查 22 个文件名）、再跑 `CompatUtils` 等 Chainloader 的协程，然后才打补丁 | 只读配置 + `harmony.PatchAll()` |
| **补丁异常隔离** | `harmony.PatchAll()` 无 try/catch，补丁失败整个插件 `Awake` 抛异常 | `try/catch` 包裹并记录 Error，失败时原版警告正常显示 |
| **警告状态残留（真 bug）** | 前缀直接 `return false`，不执行 `FlashingLightsDisclaimer.TryToShow()` 里的 `GameStarted()` 和 `IsShownSafe = false`，导致 `FlashingLightsDisclaimer.IsShownSafe` 在整个主菜单期间保持 `true`（`uGUI_NewsfeedPopup.ActivateButton` 会 `while (FlashingLightsDisclaimer.IsShownSafe) yield return null;` 一直等待，新闻弹窗的“Read More”按钮可能无法激活），`CanShow()` 也一直返回 `true` | 前缀在隐藏警告的同时调用缓存的委托设置 `isFirstRun = false` 与 `IsShownSafe = false`，并在警告对象意外激活时先 `SetActive(false)`；全部包 try/catch，即使状态清理失败也仍然返回 `false` 隐藏警告 |
| **`logger` 空引用** | `public static ManualLogSource logger => ((BaseUnityPlugin)Instance).Logger;`，`Instance` 从未赋值，访问即 NRE | `Awake` 里赋值 `Instance = this`，`logger` 判空 |
| **`BepInDependency`** | 反编译属性参数丢失；原 DLL 引用 Nautilus API 且含 `com.snmodding.nautilus` 字符串 | 恢复 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]` |
| **本地化** | 选项菜单、标签、tooltip 全英文 | 新增 `language/Chinese (Simplified).json` 与 `English.json`；`Localization` 懒加载当前语言文件，通过 `uGUI_TabbedControlsPanel.AddHeading / AddToggleOption / AddSliderOption` 前缀替换标签、`uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`；只替换语言文件里有的字符串，不影响其他模组；`English.json` 仅作键表，**不注册**进 Nautilus 的 English 行 |
| **死代码** | `RamuneLib.*` 全部类型本模组均未调用（除了 `Initializer.Initialize` 与 `Variables` 的初始化） | 随框架一起删除 |

**没动的**：

- 补丁目标：`StartScreen.TryToShowDisclaimer`（私有实例方法）前缀返回 `false`，警告仍完全不显示。
- 配置字段名、默认值、`[Menu("NoEpilepsyWarning")]` 标题、`[Toggle]` 标签与 tooltip 原文、`Config` 类名（保持上游类型名与 cfg 兼容）。
- 插件 GUID `com.ramune.NoEpilepsyWarning`、版本号 `5.0.1`、`BepInProcess("Subnautica.exe")`、程序集名 `NoEpilepsyWarning`。
- 分隔行仍是可点击的 Toggle（上游原样，纯视觉元素）。
- 无资源 bundle / 无 Assets 目录（上游原包只有 DLL）。

## 未保留的上游内嵌库类型

新旧 DLL 类型对比（`ilspycmd -l c`）：业务类型 `Ramune.NoEpilepsyWarning.NoEpilepsyWarning`、`Ramune.NoEpilepsyWarning.Config`、`Ramune.NoEpilepsyWarning.Patches.StartScreenPatch` 一一对应；
新增的只有本地化辅助类（`Localization` 与 4 个 `*_Localize` 补丁类）。移除的是上游打包但本模组未使用的 `RamuneLib.*` 类型（约 60 个，含 `RamuneLib.Piracy.*` 反盗版补丁、`RamuneLib.Initializer` 版本检查/日志、各 `Extensions` 与 `Utils` 工具类）。

## 依赖

- BepInEx 5.4.23.x（x64）
- **Nautilus**（`com.snmodding.nautilus`，硬依赖，用于配置/Mods 选项页与语言 API）
- 游戏内运行库：`Newtonsoft.Json`（由游戏/BepInEx 提供，不随包分发）

## 目录

- `src/NoEpilepsyWarning/`：源码、csproj、`language/`
  - `NoEpilepsyWarning.cs`：插件入口（读取配置开关、应用 Harmony 补丁）
  - `Config.cs`：Nautilus `ConfigFile` 选项定义
  - `Patches/StartScreenPatch.cs`：拦截 `StartScreen.TryToShowDisclaimer`，跳过警告并复位警告状态
  - `Patches/OptionsLocalization.cs` + `Localization.cs`：选项标签/tooltip 汉化
- `work/`：`package.py`；`original/`（上游原包，不入库）、`decompiled/`（反编译参考，不入库）

## 打包产物

`release/去除癫痫警告_Nautilus_v5.0.1.zip`（6.4 KB），解压后为 `NoEpilepsyWarning/`（DLL + `language/` + `LICENSE.txt`）。
