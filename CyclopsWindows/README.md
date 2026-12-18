# Cyclops Windows（独眼巨人号窗户）

在独眼巨人号的载具存储终端界面上新增一个按钮：点一下把所有储物柜翻到另一侧（露出挡在柜子后面的舷窗），再点一下翻回去。

> 来源：反编译自 Nexus 成品 `CyclopsWindows-1945-1-0-1-1779026999.zip` 内的
> `Plugins/CyclopsWindows/CyclopsWindows.dll` + `Assets/window_toggle_full_alt.png`，按真实游戏程序集重新编译。
> 作者 **EldritchCarMaker**；插件 GUID `EldritchCarMaker.CyclopsWindows`；程序集 `CyclopsWindows.dll`；版本 **1.0.1**。
> 依赖：**BepInEx 5.4.23.x** + **Harmony（0Harmony，BepInEx 自带）** + **Nautilus**（用 `Nautilus.Utility.ImageUtils` 加载按钮图标）。仅适用于 `Subnautica.exe`（初代《深海迷航》）。

## 安装

解压到 `BepInEx/plugins/`（目录名 `CyclopsWindows`）：

```
BepInEx/plugins/CyclopsWindows/
├── CyclopsWindows.dll
├── Assets/
│   └── window_toggle_full_alt.png
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：**BepInEx 5** + **Nautilus**（`com.snmodding.nautilus`）。上游压缩包把 DLL 包在 `Plugins/CyclopsWindows/` 下，本版按仓库约定拉平为 `CyclopsWindows/`（DLL 文件名不变）。

## 玩法与参数

- 独眼巨人号内、停靠终端那块触控屏（`CyclopsVehicleStorageTerminalManager` → `GUIScreen`）上会多出一个图标按钮（克隆自 `Seamoth/Modules` 的终端按钮，节点名 `WindowButton`，图标为 `Assets/window_toggle_full_alt.png`）。
  - 原按钮组件 `CyclopsVehicleStorageTerminalButton` 与根节点的 `Image` 被销毁，改挂 `WindowButton`（`IPointerClickHandler`），放在 `GUIScreen` 下并偏移：`+12.265 × right`、`-6.3 × up`、`-0.127 × forward`（世界空间位移）。
  - 子物体 `Image` 的 sprite 替换为 `window_toggle_full_alt.png` 生成的全尺寸 Sprite（pivot 0.5）。
- 点击按钮 → `SubRootMarker.FlipLockers()`：
  - 找到潜艇内全部 `CyclopsLocker`，对每个储物柜的挂载节点（`locker.transform.parent.parent`）整体绕 Z 轴转 **180°**，再沿该柜的 `right` 平移 **2.65**（第 2 个柜子为 **2.0**）、沿 `up` 平移 **1.0**；由于旋转后 `right` / `up` 反向，再点一次会沿原路翻回。
  - 每次点击都会播放 `event:/sub/cyclops/load_decoy` 音效（最大距离 20）。
- `CyclopsCullManager.Start` 前缀把终端 UI 的 `Canvas` 加入 `canvasesToExcludeFromCulling`，防止上下层剔除把新按钮隐藏（放在 `SubRoot.Awake` 后缀里克隆的按钮因此上下层都能看到）。
- **无可调项 / 无配置文件 / 无 Mods 选项 / 无快捷键 / 无解锁条件 / 无配方 / 无新增物品 ID**。行为固定。
- 语言文件仅按仓库约定附带（收录插件显示名），DLL 不读取也不向 Nautilus 注册；没有玩家可见文本需要汉化。`English.json` 仅作键表，不会注册进 Nautilus 的 English 行。

## 本次修复 / 清理

| 项目 | 现象 / 根因 | 改动 |
|---|---|---|
| 私有字段访问（编译失败） | 上游用 publicized `Assembly-CSharp` 直接访问 `CyclopsCullManager.canvasesToExcludeFromCulling`（真实程序集里是 `private`） | 改为缓存的 `AccessTools.FieldRefAccess<CyclopsCullManager, List<Canvas>>("canvasesToExcludeFromCulling")` |
| 补丁注册无异常隔离 | 上游 `Harmony.PatchAll()` 无 `try/catch`，任一补丁失败会中断 `Awake` | 按类逐个 `harmony.CreateClassProcessor(type).Patch()`，每类独立 `try/catch`，失败只记一条 Error |
| 启动日志 | 上游打印两条 `LogInfo`：`Patching EldritchCarMaker_CyclopsWindows` 与 `Patched successfully!` | 删除，只保留一行 `Cyclops Windows loaded.`（本模组无版本检测逻辑） |
| 空引用防护 | `SubRootPatches` 直接链式 `Find("GUIScreen").Find("Seamoth").Find("Modules")`、`GetChild(0)`；`CyclopsCullManagerPatches` 直接访问 `transform.parent` 与子组件；`WindowButton.OnPointerClick` 直接 `marker.FlipLockers()`；`FlipLockers` 直接假设存在 `CyclopsLocker` 及其三层父节点 | 所有链式查找、组件、父子节点、`Instantiate` 结果、`marker` 全部判空；`WindowButton` 在 `OnPointerClick` 中当 `marker` 为空时补查一次父级 |
| 图标重复加载与多余 Sprite | 上游每次 `SubRoot.Awake` 都从磁盘读 PNG、创建 `Texture2D` + 两个 `Sprite`（`LoadSpriteFromFile` 内部建一个，代码又 `Sprite.Create` 一个把前者丢弃）；文件缺失时 `LoadSpriteFromFile(...).texture` 直接 NRE | 改为静态缓存，只在首次需要时调用 `ImageUtils.LoadSpriteFromFile` 一次（默认 `TextureFormat` 25 即 BC7，与原版一致），直接复用返回的 Sprite；加载失败缓存标记，不再重复读盘 |
| 重复添加 Canvas | `canvasesToExcludeFromCulling` 无去重直接 `Add` | 先 `Contains` 再 `Add` |
| 版本号不一致 | 上游 DLL 的 `[BepInPlugin]` 写的是 `1.1.1`，而压缩包/上游版本为 `1.0.1`（`AssemblyVersion` 还是 `1.0.0.0`） | 按要求统一为 **1.0.1**：`[BepInPlugin]`、csproj `<Version>`、`AssemblyInfo`、`package.py` 四处同步 |

**没动的**：

- 补丁目标（`SubRoot.Awake` 后缀、`CyclopsCullManager.Start` 前缀）、补丁类与命名空间、类型清单。
- 按钮克隆来源 `Seamoth/Modules`、偏移数值、销毁 `CyclopsVehicleStorageTerminalButton` 与根 `Image`、节点名 `WindowButton`、图标文件名。
- `FlipLockers` 的旋转轴/角度、`2.65 / 2.0 / 1.0` 位移数值、第 2 个柜子判断；音效路径 `event:/sub/cyclops/load_decoy` 与距离 `20`。
- 插件 GUID `EldritchCarMaker.CyclopsWindows`、名称 `Cyclops Windows`、程序集名 `CyclopsWindows`、Harmony ID `EldritchCarMaker_CyclopsWindows`、Nautilus 依赖（仅补充了 `BepInDependency` 声明）。
- 无配置、无 Mods 选项页、无快捷键、无解锁/配方（上游本来就没有）。

## 与上游 1.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 私有字段访问 | publicized 程序集直写 `CyclopsCullManager.canvasesToExcludeFromCulling` | `AccessTools.FieldRefAccess` 缓存委托 |
| 补丁注册 | `Harmony.PatchAll()` 无保护 | 按补丁类逐个应用 + `try/catch` + 失败 Error 日志 |
| 依赖声明 | 仅引用 Nautilus，未声明 `BepInDependency` | 补上 `[BepInDependency("com.snmodding.nautilus")]`，保证 Nautilus 先加载 |
| 启动日志 | `Patching EldritchCarMaker_CyclopsWindows` + `Patched successfully!` | 一行 `Cyclops Windows loaded.` |
| 空引用防护 | 无 | 克隆链、子节点、`marker`、`FlipLockers` 层级全部判空 |
| 图标加载 | 每个 `SubRoot` 读盘一次并多建一个被丢弃的 Sprite；文件缺失 NRE | 静态缓存只加载一次；失败静默回退（ImageUtils 只记一次文件缺失），不再 NRE |
| Canvas 去重 | 直接 `Add` | `Contains` 后 `Add` |
| 版本号 | DLL 内 `1.1.1`（与压缩包 `1.0.1` 不一致） | 统一 `1.0.1` |
| 打包目录 | `Plugins/CyclopsWindows/` | zip 根目录 `CyclopsWindows/`（DLL 文件名不变） |
| 语言文件 | 无（DLL 无玩家可见文本） | 附带 `language/English.json` + `Chinese (Simplified).json`（仅收录插件显示名，DLL 与 Nautilus 均不加载） |

## 类型对比

`ilspycmd -l c` 旧 / 新对比：

- 只在旧版：全部是编译器生成的 polyfill 特性（`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Index/Range.*`、`System.Runtime.Versioning.*`），允许。
- 只在新版：无新增业务类型（仅 `Microsoft.CodeAnalysis.EmbeddedAttribute`、`System.Runtime.CompilerServices.RefSafetyRulesAttribute`）。
- 业务类型一一对应：`CyclopsWindows.QMod`、`CyclopsWindows.SubRootMarker`、`CyclopsWindows.SubRootPatches`、`CyclopsWindows.MonoBehaviours.WindowButton`、`CyclopsWindows.Patches.CyclopsCullManagerPatches`。

## 目录

- `src/CyclopsWindows/`
  - `QMod.cs`：BepInEx 入口（逐类应用补丁、单行加载日志）
  - `SubRootPatches.cs`：`SubRoot.Awake` 后缀，克隆终端按钮并换图标
  - `SubRootMarker.cs`：挂在潜艇根物体上，`FlipLockers()` 翻转储物柜并播放音效
  - `MonoBehaviours/WindowButton.cs`：按钮点击转发到 `SubRootMarker`
  - `Patches/CyclopsCullManagerPatches.cs`：`CyclopsCullManager.Start` 前缀，把终端 Canvas 加入剔除例外
  - `Properties/AssemblyInfo.cs`：程序集信息（保留上游 Guid `76bce5a6-6bb6-47ad-9f0e-73486c5c37b9`）
  - `language/`：`English.json`、`Chinese (Simplified).json`
  - `CyclopsWindows.csproj`
- `work/package.py`：打包脚本（DLL + `work/original/.../Assets` 原样复制 + language + LICENSE）；`original/`、`decompiled/`、`gamecls/` 不入库。

## 打包产物

`release/独眼巨人号窗户_Nautilus_v1.0.1.zip`（55,668 字节），解压后为 `CyclopsWindows/`（DLL + `Assets/window_toggle_full_alt.png` + `language/` + `LICENSE.txt`）。
DLL MD5：`659ad1281cd967461882462da2fd7b2a`；zip MD5：`511dc3cdbc4afd401076fd1dca101b4c`。
