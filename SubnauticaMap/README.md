# SubnauticaMap

给 PDA 的「标记」标签页加一张可缩放的世界地图：地表层、蛇菇洞、熔岩层 I/II、失落之河之间一键切换，
带战争迷雾、资源 / 信标 / 扫描室 / 载具图标、鼠标处坐标与坐标拾取、地图笔记，以及一个设置面板。

> 本目录是从上游 **1.5.12** 的成品 DLL 反编译整理出的可编译源码，并修复了一个隐藏的每帧异常。
> 上游基于 BepInEx + Harmony，**不依赖 Nautilus**，也不依赖 SMLHelper。

## 安装

1. 需要 BepInEx 5.4.23.x（Subnautica Pack）。
2. 把 `SubnauticaMap/` 整个目录解压到 `BepInEx/plugins/` 下，保持内部结构：

```
BepInEx/plugins/SubnauticaMap/
├── SubnauticaMap.dll
├── subnauticamap          # UnityFS 资源包（图标、材质、UI 预制体）
├── lang/                   # 6 种语言，含简体中文
├── maps/                   # 地图贴图与配置
│   ├── example/            # 官方示例：叠加层 / 替换地图 / 战争迷雾三种写法
│   └── Newbiome/           # 默认地图包（地表 / 蛇菇洞 / 熔岩层 I、II / 失落之河）
└── LICENSE.txt
```

`settings.json` 不随包分发：第一次修改设置时由游戏在插件目录里自动生成。

## 使用

进游戏后按 **M** 打开地图（或打开 PDA 切到「标记」标签页，点右上角的切换按钮在「地图 / 标记」之间切换）。

| 按键 | 功能 |
|---|---|
| `M` | 打开 / 关闭地图 |
| `N` | 打开 / 关闭标记列表 |
| `H` | 显示 / 隐藏所有标记图标 |
| 鼠标中键 | 对准地图位置扫描，列出附近资源 |
| 滚轮 | 缩放地图 |
| 方向键 / 手柄摇杆 | 平移地图 |
| `PgUp` / `PgDn` | 切换上一张 / 下一张地图 |

地图上的坐标会实时显示在左下角：`你 (x, z)  地图 (x, z)`。**按住右 Ctrl 点击地图**可新建一条笔记，
笔记会随存档一起保存（`map/` 目录与游戏存档目录各存一份）。

### 地图包格式

每个地图是一对文件，放在 `maps/<包名>/` 下：

```json
{
  "mapId": "default_biome",     // default_ 前缀表示按地形自动切换的目标
  "filepath": "biome.jpg",
  "name": "地表层"
}
```

`maps/example/` 里有三种扩展写法的示例：

- `*_overlay.json`：在底图上叠加一层半透明贴图
- `*_replace_map.json`：用自定义贴图替换整张地图
- `*_with_fog.json`：带独立战争迷雾的地图

坐标映射由 `Map` 类统一处理，贴图左上角为 (-2000, -2000)，右下角为 (2000, 2000)。

## 与上游 1.5.12 的差异

| 项 | 说明 |
|---|---|
| 每帧 `NullReferenceException` | **已修复**。上游在 `Controller.Update()` 里直接 `LargeWorld.GetBiome(...).ToUpper()`，而 `GetBiome` 在世界未挂载或坐标查不到 `BiomeProperties` 时返回 `null`，鼠标停在地图边缘就会每帧刷异常（日志里刷了几十条，但地图本身还能用，所以很难察觉） |
| 离开游戏世界后的异常 | `Update()` 现在会检查 `Player.main` / `uGUI_CameraDrone.main`，退回主菜单不再抛 NRE |
| 配置文件 | 上游的 `settings.json` 仍可用；未提供时代码默认值与上游一致（透明度 0.8、迷雾 0、扫描距离 100、M/N/H/鼠标中键） |
| 构建 | 源码可直接 `dotnet build`，运行时资源（bundle / 语言 / 地图）由 csproj 自动复制到输出目录 |

## 已知限制

- `maps/Newbiome/` 的贴图是上游随包提供的中文版地图，分辨率 2000×2000；
  想加新区域只需照 `example` 的格式放一对 `jpg + json`。
- 独眼巨人号 HUD 上的图标位不会随地图变化。
- 地图坐标与原版世界坐标的换算按 4000×4000 世界尺寸硬编码，大型地形改造模组会偏移。

## 目录

- `src/SubnauticaMap/`：源码、csproj 与运行时资源（`assets/`）
- `work/`：打包脚本 `package.py`、反编译参考与上游原包备份（不入库）
