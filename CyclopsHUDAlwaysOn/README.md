# Cyclops HUD Always ON（独眼巨人号 HUD 常亮）

让独眼巨人号的驾驶舱 HUD 在进入潜艇后**始终显示**，不必坐在驾驶位才看得到。

> 来源：反编译自 Nexus 成品 DLL **v1.0.0**（`Cyclops HUD Always On-1393-1-0-0-1698046647.zip`），按真实游戏程序集重新编译。作者 **VipereSolide**（插件内署名 Vip）。
> 插件 GUID `com.vs.subnautica.cyclopshudalwayson`；程序集 `CyclopsHUDAlwaysOn.dll`；版本 **1.0.0**。
> 依赖：**BepInEx 5.4.23.x** + **Harmony（0Harmony，BepInEx 自带）**。**不依赖 Nautilus**，也不需要其它模组。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`（目录名 `CyclopsHUDAlwaysOn`）：

```
BepInEx/plugins/CyclopsHUDAlwaysOn/
├── CyclopsHUDAlwaysOn.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

上游压缩包把 DLL 包在 `plugins/VipereSolide/CyclopsHUDAlwaysOn/` 下，本版按仓库约定拉平为 `plugins/CyclopsHUDAlwaysOn/`（DLL 文件名不变）。如装过旧版，请删除旧的 `plugins/VipereSolide/CyclopsHUDAlwaysOn/`，否则同一插件会被加载两次。

## 玩法与参数

原版 `CyclopsHelmHUDManager` 只在玩家坐到驾驶位时把 `hudActive` 置为 `true`，离开驾驶位（`StopPiloting`）立即置为 `false`，HUD 画布淡出。本模组两个后缀补丁改变了这一点：

| 补丁 | 原版行为 | 本模组（后缀） |
|---|---|---|
| `CyclopsHelmHUDManager.Start` | 仅初始化警告广播与引擎关闭提示文本 | `hudActive = true`；按 `motorMode.engineOn` 触发 `engineToggleAnimator` 的 `EngineOn` / `EngineOff`，让 HUD 上的引擎状态动画一开始就与实际状态一致 |
| `CyclopsHelmHUDManager.StopPiloting` | `hudActive = false`，隐藏 `hornObject` | `hudActive = true`，`hornObject.SetActive(true)`，离开驾驶位后 HUD 不隐藏 |

效果：只要玩家在独眼巨人号内（`Player.main.currentSub == subRoot && !subRoot.subDestroyed`），HUD 的船体耐久条、噪音条、电量百分比、当前深度 / 压溃深度、引擎关闭提示、火灾 / 生物攻击警告等就会保持显示（`Update` 把 `canvasGroup.alpha` 渐显到 1）。

- **无可调项 / 无配置项 / 无 cfg 文件 / 无按键 / 无物品 / 无解锁条件 / 无 Assets 或语言文本被游戏读取**。行为固定。
- 语言文件仅按仓库约定附带（收录插件显示名），DLL 不读取也不向 Nautilus 注册；没有任何玩家可见文本需要汉化。

## 修掉的 bug 与清理

| 项目 | 现象 / 根因 | 改动 |
|---|---|---|
| 私有字段访问（编译失败） | 上游用 publicized 程序集编译，直接写 `__instance.hudActive = true`；真实游戏程序集里 `CyclopsHelmHUDManager.hudActive` 是 `private bool`（CS0122） | 改为缓存的 `AccessTools.FieldRefAccess<CyclopsHelmHUDManager, bool>("hudActive")`，只创建一次委托，运行时无反射开销 |
| 补丁应用无异常隔离 | 上游 `Harmony.PatchAll()` 无 try/catch，任一补丁出错会在 `Awake` 抛出并中断插件加载 | 按类逐个 `CreateClassProcessor(type).Patch()`，每类独立 try/catch，失败只记一条 Error，不影响其它补丁和原版逻辑 |
| 启动日志 / 版本横幅 | 上游 `Awake` 打印两条 `LogInfo`：`Successfully loaded Cyclops HUD Always ON (Version 1.0.0)!` 与 `> Thank you very much for using my mod! - Vip` | 删除版本号与致谢横幅，仅保留一行 `Cyclops HUD Always On loaded.`；补丁失败时才打 Error |
| 空引用防护 | 两个后缀直接解引用 `motorMode`、`engineToggleAnimator`、`hornObject`；prefab 字段意外缺失时每次都会刷异常 | `__instance` 与各序列化字段判空后再访问；缺失时仍先设置 `hudActive = true`，其余跳过 |
| 死代码 | `public static ManualLogSource Log` 在 `Awake` 赋值后全 DLL 无任何引用；`Harmony` 也不需要存成静态字段 | 移除静态 `Log` 字段，`Harmony` 改为 `Awake` 局部变量 |

**没动的**：

- 两个补丁目标（`CyclopsHelmHUDManager.Start`、`CyclopsHelmHUDManager.StopPiloting`）、补丁类型（Postfix）与全部行为逻辑（含 `EngineOn` / `EngineOff` 触发器名与 `hornObject` 保持激活）。
- 插件 GUID `com.vs.subnautica.cyclopshudalwayson`、名称 `Cyclops HUD Always ON`、版本 `1.0.0`、程序集名 `CyclopsHUDAlwaysOn`。
- 无配置、无 Mods 选项页、无快捷键、无资源包（上游原包只有单个 DLL）。

## 与上游 1.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 私有 `hudActive` 访问 | publicized 程序集直写字段 | `AccessTools.FieldRefAccess`（委托缓存） |
| 补丁注册 | `Harmony.PatchAll()` 无 try/catch | 按补丁类逐个应用 + try/catch + 失败 Error 日志 |
| 启动日志 | 两行含版本号与致谢的 `LogInfo` | 一行 `Cyclops HUD Always On loaded.`，去掉版本号与作者留言 |
| 空引用防护 | 无 | 对 `__instance`、`motorMode`、`engineToggleAnimator`、`hornObject` 判空 |
| 死代码 | 未使用的 `public static ManualLogSource Log` | 删除 |
| 安装目录 | `plugins/VipereSolide/CyclopsHUDAlwaysOn/`（外层还有 `Cyclops HUD Always On/` 压缩包壳） | 拉平为 `plugins/CyclopsHUDAlwaysOn/` |
| 语言文件 | 无（DLL 无文本） | 附带 `language/English.json` + `Chinese (Simplified).json`（仅收录插件显示名，DLL 与 Nautilus 均不加载；`English.json` 不注册进 Nautilus English 行） |
| 第三方依赖 | BepInEx + Harmony | 不变（未新增 Nautilus 依赖） |

**没动的**：补丁目标、触发器名、HUD 常亮的全部逻辑；GUID / 名称 / 版本号；无配置页与配置项（上游本身没有）。

## 类型对比

`ilspycmd -l c` 旧 / 新对比：

- 只在旧版：无。
- 只在新版：`Microsoft.CodeAnalysis.EmbeddedAttribute`、`System.Runtime.CompilerServices.RefSafetyRulesAttribute`（C# 编译器 polyfill，允许）。
- 业务类型一一对应：`VS.Subnautica.CyclopsHUDAlwaysOn.CyclopsHUDAlwaysOnPlugin`、`VS.Subnautica.CyclopsHUDAlwaysOn.Patches.CyclopsHelmHUDManagerPatcher`。

## 目录

- `src/CyclopsHUDAlwaysOn/`
  - `CyclopsHUDAlwaysOnPlugin.cs`：插件入口（逐类应用补丁、单行加载日志）
  - `Patches/CyclopsHelmHUDManagerPatcher.cs`：`Start` / `StopPiloting` 后缀补丁与 `hudActive` 字段访问
  - `Properties/AssemblyInfo.cs`：程序集信息（保留上游 Guid 与版本 1.0.0.0）
  - `language/`：`English.json`、`Chinese (Simplified).json`
  - `CyclopsHUDAlwaysOn.csproj`
- `work/package.py`：打包脚本；`original/`（上游原包）、`decompiled/`（上游反编译）、`new_decompiled/`、`gamecls/`（游戏类参考）均不入库。

## 打包产物

`release/独眼巨人号HUD常亮_v1.0.0.zip`（4,560 字节），解压后为 `CyclopsHUDAlwaysOn/`（DLL + `language/` + `LICENSE.txt`）。DLL MD5：`91b38cf4b5e4ec159a3a2170800414fa`。
