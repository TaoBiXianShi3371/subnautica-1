# Cyclops Laser Cannon（独眼巨人号激光炮）

把独眼巨人号变成带先驱者科技的武装潜艇：把一个**激光炮模块**插进升级控制台，驾驶时就能从炮塔视角瞄准、
发射激光。需要 **Nautilus**。

本版以上游 2.4 成品 DLL 为基线重建，修了评论区反馈的**「卡在激光视角退不出来」**，并按本仓库的约定
重做了配置、语言和图标。

## 安装

```
BepInEx/plugins/CyclopsLaserCannonModule/
├── CyclopsLaserCannonModule.dll
├── Assets/                     # 3 张 png（模块图标、控制台图标、开火按钮）
├── language/                   # English / Chinese (Simplified) / German / Hungarian
└── LICENSE.txt
```

**中文自动生效**（游戏语言为简体中文时）。插件目录不再生成任何配置文件；可调项在 BepInEx 配置
`BepInEx/config/com.senna.cyclopslasercannon.cfg`，也可以在游戏内「选项 → 模组 → 独眼巨人号激光炮选项」里改，
两项是同一份数据。不改任何东西就是开箱即用。

## 使用

1. 在**独眼巨人号制造机**里制造激光炮模块（需先分析外星步枪）。
2. 插入升级控制台任意槽位。
3. 驾驶独眼巨人号时，右侧 HUD 会出现炮塔按钮；点击进入炮塔视角。
4. **左键**发射，**E / Esc** 退出炮塔视角。

## 修了什么

| # | 问题 | 根因 | 改了什么 |
|---|---|---|---|
| 1 | **卡在激光视角退不出来**（评论区反馈） | `OnPlayerModeChanged` 只记了 `isPiloting`，玩家在炮塔视角下直接离开驾驶位（按 E/F、离开潜艇、存档退出）时从不调用 `ExitCamera`，`MainCameraControl` 一直是禁用状态、`SNCameraRoot` 还挂在炮塔上 | 离开驾驶位 / 离开潜艇 / 组件销毁时强制退出相机；`Update` 里加一道每帧保险；`ExitCamera` 改成 public + 幂等 + 判空 |
| 2 | 制造器标题显示原始 ID「CyclopsLaserCannonModule」 | 游戏按 TechType 名查 `Language`，Nautilus 只登记英文行；上游把文本塞在 `config.txt` 里，从不进游戏的语言系统 | 外置 `language/*.json`，TechType 名与提示按 key 登记（`CyclopsLaserCannonModule` / `Tooltip_…`） |
| 3 | 中文玩家 UI 全空白（上游） | 默认 `config.txt` 给 33 个语言都建了**空段**，而检查只查段存在不查值 | 语言机制整个换掉：`English.json` 是 key 表，其余语言按 key 覆盖，缺的回退英文 |
| 4 | 老存档永远拿不到蓝图 | 蓝图挂在「分析外星步枪」上，游戏**只在扫描那一刻**查解锁表；早就扫过的存档不再触发（本机实测是靠 EasyCraft 绕过蓝图造出来的） | `PDAScanner.Deserialize` 后缀：已扫描过步枪的存档静默补解锁 |
| 5 | 退出游戏时 NRE | `OnDestroy` 里 `Player.main.playerModeChanged` 没判空 | 加判空；销毁相机前先 `ExitCamera` |
| 6 | 重复进入相机 | `EnterCamera` 不检查 `usingCamera` | 加防重入 |
| 7 | 不符合仓库约定 | 插件目录生成 `config.txt`；中文字符串写在 C# 源码里 | 设置改 BepInEx `ConfigFile`（`Settings.cs`）；文本全部进 `language/*.json`，源码零中文 |
| 8 | 约 1900 行死代码 | 作者 2.0 改用 Nautilus 后，旧 IMGUI 配置窗口（`Common.GUIHelper` 7 个类）、控制台命令框架、`config.txt` 解析器、10 个未引用的 Helper、零引用的 `CannonAudio` 全留在 DLL 里 | 不进源码树（类型清单已对比确认零引用）；音效走游戏内置 FMOD 事件 `event:/sub/seamoth/torpedo_fire` |
| 9 | 上游用 publicized 程序集编译 | `CannonControl` 直接访问 `camera_instance`、`Equipment.OnEquip`、`UWE.Event<T>.HandleFunction` 等 | 全部换成真实程序集的可见写法（`Event<T>.HandleFunction`、`Equipment.OnEquip`、`PDAScanner.EntryData` / `PDAEncyclopedia.EntryData` 区分） |
| 10 | `Utils.InstantiateDeactivated` 已从游戏移除 | API 变更 | 自写 `PrefabUtils.InstantiateDeactivated` |
| 11 | `required` 成员（Nautilus `CustomPrefab.Info`） | net472 缺 C# 11 特性 | `Polyfills.cs` + 构造函数补 `[SetsRequiredMembers]` |

**没动的**：激光/炮塔的建模与光束计算、伤害逻辑、炮塔视角旋转、升级控制台集成、`CyclopsExternalCams` 补丁、
`NautilusExpander` 的注册流程。

## 图标

三张图标沿用上游原版位图（`src/CyclopsLaserCannonModule/Assets/`）。试过一版矢量重绘，效果没达到要求，
已放弃，相关脚本与候选图一并删除。

## 重建方式

上游 GitHub 源码（`Senna7608/SennaSubnauticaMods`）是 **SMLHelper 时代**的版本，结构（`CannonGraphics` /
`CannonHandlers` / `CannonSetConfig`）与 2.4 的 Nautilus 版完全不同，所以**以成品 DLL 反编译为基线**：

1. `ilspycmd -p` 全量反编译（62 文件 / 5867 行）
2. `work/normalize.py` 归一化 ILSpy 的 `((T)(ref v))` / `_002Ector` / `op_Implicit` 模式（262 → 4 错误）
3. `work/fix_pass2..6.py` 逐轮修复嵌套类型、`Object` 歧义、`out` 参数、`required` 成员、已删 API
4. 编译中的文件搬进 `src/CyclopsLaserCannonModule/`，之后只改 `src/`；`work/decompiled/` 只是迁移产物
   （git-ignored，含被剔除的死代码）
5. 最终 **0 错误 0 警告**，DLL 62 KB（原 104 KB）

## 已知限制

- 「音效音量」选项上游就没有接线（解析后未使用），本版原样保留，暂时没有效果。
- 激光炮只在**驾驶**独眼巨人号时可用；离开驾驶位会自动退出炮塔视角（本版行为）。
- 上游的俄语翻译由第三方提供，不在本包内。

## 目录

- `src/CyclopsLaserCannonModule/`：全部源码、`Assets/`（三张图标）、`language/`、csproj
- `work/`：`normalize.py` + `fix_pass2..6.py`（迁移脚本，可重跑）、`package.py`、`original/`（原包，不入库）
