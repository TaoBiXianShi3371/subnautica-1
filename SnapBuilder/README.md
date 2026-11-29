# SnapBuilder

**网格吸附建造**：所有可建造物都能对齐到网格；瞄准墙面或物品侧面时自动吸附到表面；建造距离可放大；
键位与参数可用 Configuration Manager 在游戏内调整。兼容 2025 补丁与各 Steam 分支，与 Decorations Mod 兼容。

> 本目录源码取自作者仓库 [toebeann/SnapBuilder](https://github.com/toebeann/SnapBuilder) 的 **v2.4** tag
> （csproj 版本 2.4.0，与发布的 DLL 同版本），按**真实游戏程序集**重新编译。只依赖 BepInEx + Harmony；
> 想在游戏内改键位再装 Configuration Manager。

## 安装

```
BepInEx/plugins/SnapBuilder/
├── Tobey.SnapBuilder.dll
└── LICENSE.txt
```

**关于上游的 `Tobey` 文件夹**：作者把所有自己的模组放在 `plugins/Tobey/<模组名>/` 下（他的个人组织习惯，
和加载无关——BepInEx 递归扫描 `plugins/`）。本版把它拉平到 `plugins/SnapBuilder/`，DLL 文件名保留
`Tobey.SnapBuilder.dll` 不变（`AssemblyName` 与 GUID 都没动，不影响任何引用）。

**从旧版升级**：删掉 `plugins/Tobey/SnapBuilder/` 整个目录，否则两个 DLL 同时存在会**重复加载同一插件**。

## 建造提示汉化

建造时左上角的按键提示来自 `[Localisation]` 段（作者设计成让玩家自己在 cfg 里改文案）。中文重构版把
11 条默认值全部改成中文：

| 配置项 | 显示 |
|---|---|
| ToggleSnapping | 吸附 |
| ToggleFineSnapping | 精细吸附 |
| ToggleRotation | 旋转 |
| ToggleFineRotation | 精细旋转 |
| PlaceItem | 放置物品 |
| HolsterItem | 收起物品 |
| DetailedCollider | 精细碰撞体 |
| OriginalCollider | 原始碰撞体 |
| ToggleExtendedBuildRange | 扩展建造距离 |
| AdjustBuildRange | 调整建造距离 |
| ResetBuildRange | 重置建造距离 |

已存在英文 cfg 的玩家不用手动改：启动时如果某项**仍等于旧的英文默认值**（说明没自定义过），会自动换成
中文；改过的保持原样。想改回英文或自定义文案，直接编辑
`BepInEx/config/Tobey.SnapBuilder.cfg` 的 `[Localisation]` 段即可。

按键名（`Q`、`B`、`Mouse4`、`左Ctrl`）来自游戏自己的 `GameInput.GetDisplayText`，游戏是中文就会显示中文。

## 修掉的 bug

### 1. 建造提示全部失效（日志里 30 条异常）

`ControlHint.GetDisplayText` 调用 `uGUI.GetDisplayTextForBinding(string)`——这个静态方法**在当前游戏版本
已不存在**（迁移到了 `GameInput.GetDisplayText`）。于是每次开始建造都抛：

```
MissingMethodException: string uGUI.GetDisplayTextForBinding(string)
  at Tobey.SnapBuilder.ControlHint.GetDisplayText(...)
  at Tobey.SnapBuilder.Patches.BuilderPatch.BeginHintsPrefix(...)
```

`BuilderPatch` 的方法都带 `[HarmonyWrapSafe]`，异常被吞掉，所以**建造本身还能用，但"吸附 (Q)"这类提示
一条都不显示**。同文件里的 `uGUI.FormatButton(button, true, ", ", false)` 也一样失效（现为
`GameInput.FormatButton(button, allBindingSets)`）。

已改为新 API。

### 2. 建造范围开关的快捷键按了没反应

`Toggle.IsEnabled` 是个**属性**，getter 里直接处理输入：

```csharp
case ToggleMode.Press:
    if (... Input.GetKeyDown(...)) enabled = !enabled;
```

而 `SnapBuilder.Update` 在**同一帧里读了它两次**（两个 `if` 块）。`GetKeyDown` 在这一整帧内都返回 true，
于是第一次读翻转、第二次读又翻回去——**净效果等于没按**。默认的 Press 模式快捷键（F5 ~ F8 那几个）
因此形同虚设。

已改为：每帧只处理一次输入（`Time.frameCount` 标记），同帧后续读取只返回缓存状态。

### 3. 关于"返回主菜单再读档，模组就被禁用"

在 2.4.0 的源码里**找不到必然触发的路径**。检查过的可疑点：

| 可疑点 | 结论 |
|---|---|
| `OnDisable` 里 `Harmony.UnpatchSelf()` | BepInEx 的插件挂在自己的常驻对象上，进出主菜单不会 disable 它；除非有别的东西手动禁用/销毁插件对象 |
| `Config.Cfg => SnapBuilder.Instance.Config` | 所有 `ConfigEntry` 都是静态字段初始化器，首次访问时用 `Instance`。若那一刻 `Instance` 为 null，静态构造抛异常且 **.NET 会永久缓存该失败**，之后整个 `Config` 类不可用（重启才好）。正常流程里 `Awake` 先设 `Instance`、`OnEnable` 才首次访问，所以只在异常时序下发生 |
| `ConstructablePatch.constructableDistances` | 有 `Awake` 添加 + `OnDestroy` 移除，且都带 `HarmonyWrapSafe`，管理是完整的 |

**结论**：作者的描述更像**旧版本或特定环境**（例如用某个插件管理器热重载插件、或 `Instance` 被意外置空的时序）
留下的印象，不是 2.4.0 的常规行为。你复现不出来是合理的。真遇到时最可能的表现是 `Config` 静态构造失败——
重启游戏即可恢复；本版没有为此改动逻辑（改了反而会改变配置读写时机）。

## 与上游 2.4.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **提示系统** | `uGUI.GetDisplayTextForBinding` / `uGUI.FormatButton`（已不存在） | `GameInput.GetDisplayText` / `GameInput.FormatButton` |
| **开关快捷键** | 同帧多次读取导致 Press 模式失效 | 每帧只处理一次输入 |
| **publicized 访问** | `Builder` 的 11 个私有静态成员、`PlaceTool.ghostModel`、`PlayerTool.usingPlayer` 直接访问（上游用 publicized 程序集编译） | `BuilderAccess` 缓存 `AccessTools` 委托；两个 `List<T>` 成员用普通反射（Harmony 的泛型重载对 `List<T>` 解析不到 ref 版本） |
| **私有方法的 nameof** | `nameof(Builder.CreateGhost)` 等 5 处 | 改为字符串（真实程序集里是私有方法，`nameof` 不可见） |
| **文件夹** | `plugins/Tobey/SnapBuilder/` | `plugins/SnapBuilder/` |
| **PluginInfo** | 由 `BepInEx.PluginInfoProps` NuGet 生成 | 手写常量 |

**没动的**：吸附/旋转/朝向计算、碰撞体缓存、建造距离逻辑、所有 Harmony 补丁目标。

## 目录

- `src/SnapBuilder/`：源码（来自作者仓库 v2.4）、csproj
- `work/`：`package.py`；`ghsrc/` 是源码快照，`original/` 是上游原包（都不入库）
