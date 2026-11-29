# Radial Tabs

把制作界面（制造机 / 工作台 / 建造器的配方页）从原版的**网格**换成**环形**展示：第一层配方围成
外圈，点开一个后它的子配方在里一圈展开，像齿轮一样。图标带飞入动画。

> 本目录是从上游 **2.0.0.1** 的成品 DLL 反编译后重新编译的源码。依赖 **Nautilus**（用于 Mods 选项页）。

## 安装

需要 BepInEx 5.4.23.x 与 Nautilus。把 `RadialTabs/` 目录解压到 `BepInEx/plugins/` 下：

```
BepInEx/plugins/RadialTabs/
├── RadialTabs.dll
└── language/           # 选项菜单翻译
```

## 选项

**选项 → Mods → 环形制作页**（中文界面下显示中文）：

| 选项 | 范围 | 默认 | 说明 |
|---|---|---|---|
| 首层图标大小 | 64~256 | 100 | 最外层图标的尺寸 |
| 最小图标大小 | 0~200 | 40 | 图标最小缩到这个尺寸 |
| **每层缩小比例 (%)** | **1~50** | **1** | **往里每层图标缩小的百分比**。数值越大深层图标缩得越快，能装下更多模组的配方 |
| 动画速度倍数 | 0.1~10 | 1.5 | 打开标签时图标飞入位置的速度 |

配置文件在 `BepInEx/config/com.mrpurple6411.RadialTabs.cfg`，另有一些细调参数只在文件里：
`IconSizeReductionDelta`（每层固定减少的像素，默认 12）、`MaxRootIconCount`（外圈超过几个开始缩，默认 10）、
`IconForegroundSizeMult`、`IconSizeReductionMult`、`AnimationFadeDistanceMult`、`AnimationFadePower`。

### 关于评论区的"圆环能不能大一点、图标别缩"

每往里一层的图标尺寸 = `max((上一层 × (1 − 缩小比例) − 固定减少) × 倍数, 最小尺寸)`。
上游写死"固定减少 12 像素"，没有任何可调项（原因见下一节）。装了很多模组后外圈塞满、深层配方挤在一起，
玩家想按自己的模组数量调缩放速度也无从下手。**每层缩小比例**就是给这个用的：默认 1% 几乎不改变上游
的手感（100 → 87 → 74 → 61 → 48 → 40），调到 20~30 就能让五六层以上的配方也放得开。

## 与上游 2.0.0.1 的差异

上游的环形布局算法本身没有问题，但有一个**真 bug** 和一批死代码：

| 类别 | 上游 | 本版 |
|---|---|---|
| **配置系统失效** | `Config` 的所有参数都是 `static` 属性，用 Newtonsoft 序列化——而 Newtonsoft **默认跳过静态成员**。结果 `Config/RadialTabs.Config.json` 永远是 `{}`，玩家改了不生效，程序也读不回来 | 改为 BepInEx `ConfigFile`，自动读写 cfg；常用项暴露到 Mods 选项页 |
| **新参数** | 无 | `IconSizeShrinkPercent`（1~50，默认 1） |
| **私有类型** | `uGUI_CraftingMenu.Node` 是私有嵌套类、`interactable` 是私有字段，上游用 publicized 程序集直接访问 | 补丁参数改 `object`，`NodeAccess` 缓存 `FieldInfo` 反射访问；只在打开 / 点击制作页时执行，不进每帧 |
| **布局变化保护** | 无 | `HarmonyPrepare` 检查私有成员是否都在，不在就整个补丁集不加载，保留原版网格 |
| **依赖** | 声明了 Nautilus 软依赖但程序集根本没引用 | 改为硬依赖（选项页需要） |
| **死代码** | `Common` 库里 8 个从未被引用的类（`Extensions`、`QuickLogger`、`MathUtil`、`NumberFormatter`、`ShaderColorPropertyAnimation`、`AnimationFuncs`、`ConfigUtil`、`JsonUtil`） | 删除 |
| 反编译产物 | `((Vector2)(ref v))`、`op_Implicit`、`BepInDependency` 丢参数 | 归一化 |

**没动的**：`RadialCell` 的几何算法、`IconMovingAnimation` 的动画、`Updater`（动画驱动的每帧事件）。

## 目录

- `src/RadialTabs/`：源码、csproj、`language/`
- `work/`：`package.py`；`original/` 是上游原包与备份（不入库）
