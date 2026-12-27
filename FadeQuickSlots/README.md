# FadeQuickSlots（快捷栏淡出）

> 2.0.0 修复：原 `BepInPlugin` 版本字符串是非法单段 `2`，BepInEx 的 `System.Version` 解析失败会把插件整个跳过（无加载日志、无效果）；现改为合法 `2.0.0`。

快捷栏闲置后自动淡出，切换槽位或打开 PDA 时重新显示。纯客户端 HUD 效果，不改物品、不改存档、无按键、无配置项。

> 来源：反编译自 Nexus 成品 DLL **v2**（`FadeQuickSlots.dll`，包内 `BepInPlugin` 版本号仍写着 `1.0.0`，按上传包版本记作 2），按真实游戏程序集重新编译。作者 **austin**（插件 GUID `com.austin.fadeslots`）。
> 只依赖 **BepInEx 5.4.23.x** + **Harmony**（BepInEx 自带），不依赖 Nautilus，仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`，目录名 `FadeQuickSlots`：

```
BepInEx/plugins/FadeQuickSlots/
├── FadeQuickSlots.dll
└── LICENSE.txt
```

## 玩法与参数

给快捷栏根物体（`uGUI_QuickSlots` 所在 GameObject）加一个 `CanvasGroup`，用其 `alpha` 控制整体透明度：

| 行为 | 触发 | 效果 |
|---|---|---|
| 显示 / 保持 | 切换快捷栏槽位（`QuickSlots.NotifySelect` 后缀）、打开 PDA（每帧检测 `Player.main.GetPDA().isOpen`）、`uGUI_QuickSlots.Init`（进入关卡、切换载具 / 摄像无人机 / 过场后重新初始化） | 把计时器归零，`alpha` 在 0.5 秒内线性过渡到 `1` |
| 淡出 | 未打开 PDA，且距离上次活动超过 **3 秒**，且当前 `alpha > 0` | `alpha` 在 0.5 秒内线性过渡到 `0` |

- 闲置等待 `DisplayDuration = 3f` 秒，淡入 / 淡出时长 `FadeDuration = 0.5f` 秒，透明度范围 `0`–`1`。
- 打开 PDA 期间快捷栏保持完全可见，关闭 PDA 后再重新计 3 秒。
- 无配置文件、无 Mods 选项、无玩家可见文本，因此没有 `language/` 语言包（无需汉化），也不依赖 Nautilus。

## 与上游 v2 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **淡出时每帧重启协程（性能）** | `CheckFadeStatus()` 每帧看到 `alpha > 0` 且已超时就 `StopCoroutine` + 新 `StartCoroutine(FadeAlpha(0))`：整个 0.5 秒淡出期间每帧新建一个协程 / 迭代器（60 次/秒的 GC 分配），且进度按当前值重算 | 用静态 `fadeTarget` 记录目标透明度；已经朝同一目标淡入 / 淡出时直接返回，整段过渡只跑一个协程，结束后清空 `fadeCoroutine` |
| **刚淡出瞬间切槽被吞（bug）** | `ShowSlots()` 只在 `canvasGroup.alpha < 1f` 时才停协程并淡入。若淡出协程刚启动、还没把 `alpha` 从 1 拉下来（例如同一帧内先后触发），`ShowSlots()` 只重置计时器不动协程，进行中的淡出把快捷栏拉到不可见，3 秒内又不会再淡入 | `ShowSlots()` 统一走 `StartFade(1f)`：只要目标不是 1 就停掉淡出协程；`alpha` 已是 1 则无需重启，保证切槽必定可见 |
| **`SlotActivityMonitor` 重复挂载（泄漏 + 每帧空转）** | `uGUI_QuickSlots.Update` 每次目标变化都会调 `Init(target)`（包括进载具 / 摄像无人机 / 过场时传 `null`、出来再传回），后缀每次都无条件 `AddComponent<SlotActivityMonitor>()`；切换 N 次后同物体上挂着 N 个监视器，每帧调 N 次 `CheckFadeStatus` | 先 `GetComponent<SlotActivityMonitor>()` 判空，整个生命周期只挂一个 |
| **`PatchAll` 无保护** | `Awake` 直接 `new Harmony(...).PatchAll()`，任一补丁失败整个 `Awake` 抛异常 | `try/catch` 包裹并 `LogError`；失败时只记录错误，不影响游戏运行 |
| **协程 / 空引用保护** | `FadeAlpha` 直接读写静态 `canvasGroup`，`CheckFadeStatus` 先调 `IsPDAOpen()` 再判 `canvasGroup` | 协程内缓存并在每轮判空，`CheckFadeStatus` 先判 `canvasGroup` 提前返回；`IsPDAOpen` 判空写法化简 |
| **启动日志** | `"Fade Quick Slots Mod Loaded Successfully!"` | 一行 `"Fade Quick Slots loaded"`。上游没有版本检测 / 在线检查 / 刷屏日志，无需额外删除 |
| **版本号** | 包版本 2（DLL 内 `BepInPlugin` 写 `1.0.0`） | `BepInPlugin` / csproj 统一为 `2`，程序集 `AssemblyVersion` `2.0.0.0` |

**没动的**：

- 补丁目标与行为：`QuickSlots.NotifySelect` 后缀显示、`uGUI_QuickSlots.Init` 后缀建 `CanvasGroup` + 显示、每帧检测 PDA 与 3 秒闲置后淡出；2 个常量 `3f` / `0.5f` 与 `Mathf.Lerp` 线性过渡保持原值。
- `uGUI_QuickSlots.Init(null)` 时也会执行初始化并显示快捷栏（上游原样，图标此时已被游戏销毁，不影响画面）。
- 不新增配置项 / Mods 选项（上游没有配置；按"最小必要改动"不扩建），也不引入 Nautilus、语言文件、`Assets/`。
- 插件 GUID `com.austin.fadeslots`、命名空间 `SubnauticaFadeSlots`、类型名 `FadeSlotsPlugin` / `QuickSlots_Patch` / `SlotActivityMonitor` / `uGUI_QuickSlots_Patch` 全部保留。

## 目录

```
FadeQuickSlots/
├── README.md
├── src/FadeQuickSlots/          源码 + csproj（net472，引用真实游戏程序集）
└── work/
    ├── original/FadeQuickSlots.dll   上游原包（不入库）
    ├── decompiled/                   ilspycmd 反编译产物（不入库）
    ├── gamecls/                      游戏 uGUI_QuickSlots / QuickSlots 参考类（不入库）
    ├── t1.txt / t2.txt               新旧类型清单（不入库）
    └── package.py                    打包 DLL + LICENSE → release/快捷栏淡出_v2.zip
```

## 依赖

- BepInEx 5.4.23.x（x64，含 Harmony 2.x）
- 无其他软硬依赖
