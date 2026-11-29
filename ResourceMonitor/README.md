# Resource Monitor

可建造的**室内资源监视器**：放一个屏幕在基地或独眼巨人号里，它会汇总所有已连接储物柜里的物品数量，
并允许直接从屏幕上取用。两个尺寸：**Resource Monitor Screen Large / Small**。

> 本目录是从上游 **1.0.0.0** 成品 DLL 反编译后重新编译的版本。依赖 **Nautilus**，
> 另需同目录的 `OdinSerializer.dll`（作者用来存 `Settings.json`，未改动）。

## 安装

```
BepInEx/plugins/ResourceMonitor/
├── ResourceMonitor.dll
├── OdinSerializer.dll      # 序列化依赖，必须和主 DLL 放一起
├── Settings.json
└── Assets/                 # 资源包 resources、图标、DontTrackList.txt、Settings.json
```

## 为什么找不到建造蓝图（上游的真 bug）

日志里只有一条错误，但它足以让整个模组失效：

```
[Error : Unity Log] MissingMethodException:
  void CraftData/<GetPrefabForTechTypeAsync>d__26..ctor(TechType,int)
  at ResourceMonitor.EntryPoint.Awake ()
  at UnityEngine.GameObject:AddComponent(Type)
```

上游的 `Awake` 是**顺序执行、没有 try/catch**：

```csharp
harmony.PatchAll();
LoadDontTrackList();
LoadAssets();
new ResourceMonitorScreenLarge()).Register();   // ← 在这一步前后炸掉
new ResourceMonitorScreenSmall()).Register();   // ← 没执行
SETTINGS = ...;                                 // ← 没执行（保持 null）
```

`Awake` 一旦抛异常，**两个屏幕的 `Register()` 都不会跑**，建造菜单里自然什么都没有。
评论区反馈的"找不到蓝图"就是这个。

**为什么抛 `MissingMethodException`**：上游 DLL 引用了**旧版游戏/Nautilus 的成员签名**
（这里是一个协程状态机的构造函数）。`ResourceMonitor.dll` 自己的 IL 里查不到直接引用
（`TypeRef`/`MemberRef` 里都没有），说明它是在 JIT 内联链上被解析到的——属于编译时链接了旧程序集。
**按当前 `Assembly-CSharp` + Nautilus pre.56 重新编译后，所有引用都指向现存成员，这条异常消失。**

## 修掉的其他问题

| # | 问题 | 说明 |
|---|---|---|
| 1 | **蓝图分类写错** | `SetPdaGroupCategory((TechGroup)13, (TechCategory)24)`。当前枚举 `InteriorModules = 12`、`Miscellaneous = 13`；`InteriorModule = 26`、`InteriorRoom = 24`。所以蓝图会落在**杂项 → 室内房间**下。已改为枚举名 `TechGroup.InteriorModules, TechCategory.InteriorModule` |
| 2 | **`logger` 从未赋值** | `EntryPoint.logger` 声明了但 `Awake` 里没 `logger = base.Logger`，任何日志调用都会 NRE。已补 |
| 3 | **`DontTrackList.txt` 路径错** | 代码读 `plugins/ResourceMonitor/DontTrackList.txt`，实际文件在 `Assets/` 下 → 不追踪列表从未生效（日志里那句 `Did not find the dont track list`） |
| 4 | **`Awake` 无容错** | 每一步拆成独立 `try/catch` 并记日志；`Settings.json` 读取失败时退回默认 `SettingsData`；`AssetBundle.LoadFromFile` 返回 null 时不再 NRE |
| 5 | **`MyPluginInfo` 空值** | 反编译产物里 `PLUGIN_NAME` / `PLUGIN_VERSION` 是空字符串，已补 |

**没动的**：屏幕的渲染逻辑、储物柜追踪、分页与动画、`SettingsData` 结构、`OdinSerializer` 的使用方式。

## 汉化

蓝图名与 tooltip 通过 `LanguageHandler.SetLanguageLine` 注册到 `Chinese (Simplified)` 行（不依赖
`Language.main` 是否就绪）：

| Class ID | 中文名 |
|---|---|
| `ResourceMonitorBuildableLarge` | 资源监视器屏幕（大） |
| `ResourceMonitorBuildableSmall` | 资源监视器屏幕（小） |

tooltip 用 `Tooltip_<ClassID>` 键。模组的配置在 `Settings.json`（OdinSerializer 序列化），
没有 Mods 选项页，因此不需要选项汉化。

## 与上游 1.0.0.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **注册流程** | `Awake` 顺序执行、无保护，一处失败全部失效 | 每步 `try/catch` + 日志；`SETTINGS` 有兜底 |
| **旧 API 引用** | 链接了旧版程序集，运行时 `MissingMethodException` | 按当前 `Assembly-CSharp` / Nautilus pre.56 重编译 |
| **蓝图分类** | `(TechGroup)13, (TechCategory)24`（杂项 / 室内房间） | `InteriorModules / InteriorModule` |
| **日志** | `logger` 为 null，只有 `Console.WriteLine` | `logger = base.Logger` |
| **不追踪列表** | 路径指向不存在的文件 | 指向 `Assets/DontTrackList.txt` |
| **中文** | 无 | 蓝图名 + tooltip |

## 已知限制（上游自己标注的）

作者在描述里写明 **Cyclops 相关问题已知**。独眼巨人号里屏幕的连接范围与基地不同，
如果屏幕在潜艇里读不到某些柜子，属于上游未完成的部分，本版没有改动其逻辑。

## 目录

- `src/ResourceMonitor/`：源码、csproj、`assets/`、`RequiredMembersPolyfill.cs`
  （Nautilus pre.56 用了 C# 11 的 `required` 成员，net472 需要这两个 shim 才能派生 `CustomPrefab`）
- `work/`：`package.py`；`original/` 是上游原包与备份（不入库）
