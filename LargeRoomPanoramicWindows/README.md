# 大房间全景窗（Large Room Panoramic Windows）

在大房间（Large Room）同一面墙上连续放置原版「窗户」，相邻的窗户会自动拼成一整条全景窗；再放第三扇继续延伸，拆掉中间一扇则自动断开并恢复两侧原版框体。读档时对存档里已有的大房间基地同样生效。

> 来源：反编译自 Nexus 成品 `LargeRoomPanoramicWindows 4480 1.0.0`（包内 `PanoramicWindows/PanoramicWindows.dll` v1.0.0，BepInEx + Nautilus 版），
> 按真实游戏程序集（`Assembly-CSharp` / `Assembly-CSharp-firstpass` / `UnityEngine.*` / `BepInEx` / `0Harmony` / `Nautilus`）重新编译。
> 模组 GUID：`xsall.subnautica.panoramicwindows`；版本 **1.0.0**；程序集 `PanoramicWindows.dll`；作者未在包内署名（manifest 只有 pluginId `xsall.subnautica.panoramicwindows`）。
> 依赖：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`，硬依赖 `DependencyFlags.HardDependency`，与上游 DLL 特性一致）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/
└── PanoramicWindows/
    ├── PanoramicWindows.dll     (内置网格剖面数据 sections.bin)
    ├── language/
    │   ├── Chinese (Simplified).json
    │   └── English.json
    └── LICENSE.txt
```

- 前置：**BepInEx 5.4.x** + **Nautilus**（`com.snmodding.nautilus`）。
- 插件目录内没有任何 `Configurations/*.json`、`Config/*.json` 或 cfg；本模组**没有任何可调项**。
- 不注册新 TechType、新预制体、新配方、新蓝图，也不新建基地部件：只用原版大房间和原版窗户。
- 卸载：关闭游戏删掉 `PanoramicWindows/` 文件夹即可；下次读档时游戏重新生成的即为原版几何（模组不往存档写任何自定义数据）。

## 玩法与参数

| 项 | 值 |
|---|---|
| 新增物品 / TechType | **无**（不改 EnumHandler、不注册 `TechType` / `PrefabInfo` / 语言行） |
| 使用的原版部件 | 大房间：`TechType.BaseLargeRoom`（`Base.CellType.LargeRoom` / `LargeRoomRotated`，枚举值 17 / 18）；窗户：原版 **`TechType.BaseWindow`**（`Base.FaceType.Window` = 2） |
| 解锁条件 | 无（沿用原版大房间与窗户的蓝图解锁；模组不涉及解锁） |
| 制作位置 / 配方 | 无改动（沿用原版建造器 Habitat Builder 的大房间窗户配方与耗材） |
| 配置项（cfg / Mods 选项页） | **无**。`BaseUnityPlugin.Config` 未被使用，不生成 cfg，无 Mods 选项页 |
| 存档字段 | **无**（全部是运行时几何替换，拆窗/读档自动按当前摆放重算） |

### 触发与效果

- 依据：Harmony 在 `Base.RebuildGeometry` 上加前缀（恢复原版网格）和后缀（把基地排进队列），由 `Plugin.LateUpdate` 消费队列执行 `WindowState.Refresh`；Nautilus `WaitScreenHandler.RegisterLateLoadTask` 在加载界面末尾再全场景扫描一次已存在的 `Base`。只处理非幽灵（`!isGhost`）基地。
- 相邻判定（`Window.Connect`）：同一大房间、同一朝向（`Face.direction`）、`Face.cell` 在水平方向相差 1 格（`|dx|+|dz|=1, dy=0`）、两窗中心连线沿窗面 `Axis` 方向（`|dot(归一化偏移, Axis)| >= 0.995`），按偏移正负记为 `Low` / `High`。
- 单扇窗不替换（`mask == 0` 跳过）；两端相接（有 `Low` 或 `High` 邻居）才替换窗框/玻璃/内墙/外墙网格：
  - `mask = 1`：只接低位侧；`mask = 2`：只接高位侧；`mask = 3`：两侧都接。
  - 相接端顶点沿窗面局部 y 拉伸到两窗中心的中点（低端取 `low`、高端取 `high`）。
- 墙体/接缝（`RoomShell`）：只识别大房间墙面部件下的 `model/LargeRoomInteriorWall`、`model/LargeRoomExteriorWall`（大房间内部/外部墙体网格，按网格名 + 顶点数匹配烘焙数据）。
  - 接缝坐标（局部）：x = -5 / 0 / +5（容差 0.25），|z| > 4.5；`side = z>=0 ? 0 : 1`，接缝编号 `side*3 + x列`（0..5）。
  - 打开接缝后：删掉该处的分隔柱/外墙挡块三角面（`BuildShell` 用 `OpenTris` 替换 `ClosedTris`，原 `BaseSubmeshes` 保留）：内墙网格 1320 顶点 / 2 子网格，外墙网格 3220 顶点 / 1 子网格。
  - 碰撞：在墙根 `collision` 子节点下生成连续玻璃面桥接盒碰撞体 `PanoramicWindowBridge_<编号>`，尺寸 `(0.9, 2.8, 0.765)`，位置 `((列-1)*5, -0.05, ±6.0355)`，层与材质沿用被禁用的原柱碰撞体（原柱碰撞体在 `y≈0.1, |z|≈5.945`、`size.y>3`、`max(x,z)<2` 的 BoxCollider 被禁用，接缝处只生成一个桥接盒）。
  - 漏水点：把 `Flood_BaseLargeRoom/LeakPoints` 下名为 `WallLeakPoint` 且落在已打开接缝（`|z|>5`）的点从原位推到 `z = ±6.22`，避免全景窗处漏水。
- 只读、复用原有 `MeshRenderer` / 材质 / UV / 光照设置，替换的是 `MeshFilter.sharedMesh`；`Restore()` 在重建前/销毁时恢复原网格并销毁临时 `Mesh`、恢复被禁用的碰撞体、销毁桥接盒、复位漏水点。

### 固定常量（代码内，无配置入口）

| 项 | 数值 |
|---|---|
| 接缝列位置 / 容差 | `x = -5, 0, +5`（`RoundToInt(x/5)+1`，误差 `< 0.25` 才算接缝） |
| 接缝 z 门槛 | 窗口接缝判定 `|z| > 4.5`；漏水点需要 `|z| > 5` |
| 全景窗中心高度 | 网格包围盒中心 `y = -7.5`（取内玻璃 `LargeRoom_InteriorWindowSide01Glass*` 的包围盒 x/z） |
| 桥接碰撞盒 | `size (0.9, 2.8, 0.765)`，`localPosition ((列-1)*5, -0.05, ±6.0355)` |
| 漏水点新位置 | `z = ±6.22`（`y`、`x` 保持） |
| 相邻共线阈值 | `|dot| >= 0.995`（约 5.7°） |
| 烘焙网格数据 | `sections.bin`：`PNW2` 头；36 组窗网格剖面（12 个原版窗网格 × 3 种连接 mask）+ 2 个墙壳（`LargeRoomInteriorWall`、`LargeRoomExteriorWall`） |

## 与上游的差异（改了什么 / 没动什么 / 为什么）

| 类别 | 上游 1.0.0 | 本版 |
|---|---|---|
| 版本检测 / 刷屏日志 | 上游 DLL 里本来就没有版本检测或调试打印；只有 `BeforeRebuild` / `LateUpdate` 异常时的 `Logger.LogError(ex)` | **保留不动**（无版本检测可删、无刷屏日志可削减；只在补丁失败或刷新异常时记录） |
| 补丁失败保护 | `Awake` 直接 `AccessTools.Method(...)` 结果传给 `patches.Patch(...)`，没有 try/catch：方法找不到或 Harmony 抛错会中断 `Awake`，插件直接失效 | `AccessTools.Method` 判空 + 整个补丁建立过程包 `try/catch`；失败只记一条 `LogError`，`Scan` / 延迟加载任务照常注册。对应参考约定「补丁失败就让原版接手」 |
| 依赖特性 | 反编译丢失 `[BepInDependency]` 参数 | 还原为 `[BepInDependency("com.snmodding.nautilus", BepInDependency.DependencyFlags.HardDependency)]`（与上游 IL 特性 blob 的字符串和 flags=1 一致） |
| 本地化 | 无语言文件；Nautilus 加载界面的模组名与状态是英文原文 | 新增 `Localization.cs` + `language/Chinese (Simplified).json` + `language/English.json`（`English.json` 只作键表不注册，跳过 English 文件名）：注册 `"Large Room Panoramic Windows"` → 「大房间全景窗」、`"Checking base windows"` → 「正在检查基地窗户」，英文环境回退 key 本身；等待界面 `WaitScreenPatcher` 用 `Language.main.Get(modName/status)` 显示 |
| 反编译归一化 | — | 仅语法层面还原：`Face`/`FaceType`/`CellType` 加 `using` 别名指向 `Base.*`；`Object.op_Implicit(x)` → `x != null`；`(Vector3[])(object)new ...`、`((Component)x)` 之类强转去掉；`Face` 复用变量改为每轮 `new Face(...)`。语义逐一核对一致 |
| 几何算法 / 数值 | — | **未动**：接缝判定、窗网格拼接、墙壳三角面替换、碰撞桥、漏水点、所有常量、`sections.bin`（重新嵌入后的资源 MD5 `21db9cfa747659bab1025c5a45c186ef` 与反编译提取的完全一致） |
| 生命周期 / 调度 | `Awake` 里 `Sections.Load()`、创建 Harmony、注册晚加载任务并调用 `Scan()`；`LateUpdate` 处理 `pending` / `deferred` | **未动**（含 `Awake` 里那次 `Scan()`：一次性全场景查找，按性能清单「一次性开销不动」保留） |
| 打包结构 | 包内 `PanoramicWindows/{PanoramicWindows.dll, manifest.json, README.md}` | `PanoramicWindows/{PanoramicWindows.dll, language/*.json, LICENSE.txt}`（按仓库交付约定，无 `manifest.json`；网格数据仍在 DLL 内，不额外分发） |

没动且说明的事项：

- `sections.bin`（709,796 字节，>0.5 MB）保留在 `src/PanoramicWindows/`：它不是运行时外置资源，而是编译时必须以逻辑名 `sections.bin` 嵌入 DLL 的必需源数据（成品 zip 里没有独立文件）；否则克隆仓库后无法编译出带数据的 DLL。运行时资源全部在 DLL 内部，`package.py` 只复制构建输出。
- 无游戏内实测日志（该模组未安装到游戏目录，也没有历史 `LogOutput.log` 记录），所以没有「日志证据」类 bug 可修；未凭猜测改动任何几何/判定逻辑。
- 模组不写存档、不接管原版大房间窗户或墙体的原版预制体，纯运行时替换 `MeshFilter.sharedMesh` 与碰撞体。

## 目录

```
LargeRoomPanoramicWindows/
├── README.md
├── src/PanoramicWindows/            可编译源码
│   ├── PanoramicWindows.csproj
│   ├── Plugin.cs                    BepInPlugin / Harmony 补丁 / LateUpdate 队列 / 晚加载扫描
│   ├── Sections.cs                  嵌入资源 sections.bin 解析 + BuildWindow/BuildShell
│   ├── RoomShell.cs                 大房间墙壳识别、接缝编号
│   ├── Window.cs                    窗户识别、相邻连接
│   ├── WindowState.cs               网格/碰撞桥/漏水点替换与 Restore
│   ├── Localization.cs              语言包注册（跳过 English）
│   ├── sections.bin                 烘焙网格剖面（嵌入资源，编译必需）
│   └── language/{English.json, Chinese (Simplified).json}
└── work/
    ├── original/PanoramicWindows/   解压后的上游包（DLL + manifest + README，未入库）
    ├── decompiled/                  反编译参考产物（未入库）
    ├── package.py                   打包脚本（DLL + language + LICENSE → release/）
    └── t1.txt / t2.txt              新旧 DLL 类型清单对比
```

## 构建与验证

- 构建：`DOTNET_ROOT="D:/TOOL/.NET" D:/TOOL/.NET/dotnet.exe build src/PanoramicWindows/PanoramicWindows.csproj -c Release` → **0 错误 0 警告**。
- 类型对比（`ilspycmd -l c` 旧/新）：旧版 8 个业务类型（`Plugin`、`RoomShell`、`Sections` + `Sections.ShellData`、`Window`、`WindowState` + `WindowState.LeakShift` + `WindowState.MeshChange`）在新版一一对应；旧版独有 **0**；新版独有：新增辅助类 `PanoramicWindows.Localization` 与编译器自动生成的 `Microsoft.CodeAnalysis.EmbeddedAttribute`、`System.Runtime.CompilerServices.RefSafetyRulesAttribute`（编译器 polyfill）。
- 嵌入资源：新版 DLL 重新反编译提取的 `sections.bin` 与源文件及上游提取结果 MD5 一致（`21db9cfa747659bab1025c5a45c186ef`，709,796 字节）。
- 产物：`release/大房间全景窗_Nautilus_v1.0.0.zip`（4 个文件，244,988 字节 / 239.2 KB：`PanoramicWindows/PanoramicWindows.dll` 729,600 字节 + 2 个语言 json + `LICENSE.txt`）。
- 本次**未部署到游戏目录**、未做游戏内实测。
