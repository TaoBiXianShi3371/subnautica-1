# Subnautica Mods

个人《深海迷航》模组集合，按**系列并列**组织。每个系列独立维护源码、构建脚本与打包流程。

| 系列 | 说明 |
|---|---|
| [FCS](FCS/) | Alterra 科技生态大型合集，6 个插件 |
| [CyclopsNuclearReactor](CyclopsNuclearReactor/) | 独眼巨人号核反应堆 |
| [HabitatPlatform](HabitatPlatform/) | 基地平台，扩展建造空间 |
| [SlotExtender](SlotExtender/) | 芯片/升级模块槽位扩展 |
| [SubnauticaMap](SubnauticaMap/) | PDA 世界地图、迷雾、资源与信标图标 |
| [EasyCraft](EasyCraft/) | 直接用附近储物柜的材料合成，缺的自动先做 |
| [ECCLibrary](ECCLibrary/) | 自定义生物框架（库），示例生物可整体关闭 |
| [QuickSlotsPlus](QuickSlotsPlus/) | 玩家快捷栏扩展到 20 个，独立键位与标签 |
| [MoreChipSlots](MoreChipSlots/) | PDA 芯片槽扩到 8 个，可加身体 / 头 / 手套 / 脚槽位 |
| [RadialTabs](RadialTabs/) | 制作配方页从网格改为环形展示，每层缩小比例可调 |
| [DeExtinction](DeExtinction/) | 19 种灭绝生物（依赖 ECCLibrary），含简体中文语言包 |
| [SnapBuilder](SnapBuilder/) | 网格吸附建造，建造距离可调（不依赖 Nautilus） |
| [ResourceMonitor](ResourceMonitor/) | 室内资源监视器屏幕，汇总并取用基地储物柜物品 |
| [CustomizedStorage2](CustomizedStorage2/) | 背包 / 储物柜 / 载具储物尺寸可调 + 滚动界面（两个上游模组合并） |
| [AlienRifle](AlienRifle/) | 可用的外星遗物步枪，新增 MK2 / MK3 升级线，全电池兼容 |
| [CyclopsLaserCannon](CyclopsLaserCannon/) | 独眼巨人号激光炮模块，修复卡在炮塔视角退不出来 |
| [LaserCannon](LaserCannon/) | 海蛾号激光炮模块，修复模块与蓝图"时有时无" |
| [skill_深海迷航模组重构](skill_深海迷航模组重构/) | 重构方法论：10 步流程、踩坑手册、可直接复制的模板 |

> FCS / CyclopsNuclearReactor / HabitatPlatform / ECCLibrary / QuickSlotsPlus / MoreChipSlots / RadialTabs / DeExtinction / ResourceMonitor / CustomizedStorage2 / AlienRifle / CyclopsLaserCannon / LaserCannon 基于 **Nautilus**（1.0.0-pre.56）+ **BepInEx**（5.4.23.5），
> SlotExtender / SubnauticaMap / EasyCraft 只依赖 BepInEx + Harmony。全部完成简体中文本地化。

---

## FCS 系列

一套围绕「Alterra 科技生态」的大型模组合集，共 6 个插件，共享统一的 PDA 商店、全球基地网络与电量体系。

| 插件 | 内容 |
|---|---|
| **AlterraHub** | 核心框架，其余五个依赖它。制造工作站、提货站、无人机停机坪、矿石消耗机、赞助者雕像 |
| **ProductionSolutions** | 深钻井、自动合成器、水培采集器、复制机、物质分析仪 |
| **StorageSolutions** | C48 终端、落地/挂壁服务器机架、服务器、数据磁盘、收发器、天线 |
| **EnergySolutions** | AlterraGen、太阳能集群、电力储存、远程输电塔、通用充电器、JetStream T242 |
| **LifeSupportSolutions** | 基地供氧单元、基地氧气罐、迷你医疗舱、能量药丸售货机 |
| **HomeSolutions** | 27 件家具装饰，含量子传送门、量子载具平台、电梯、Peeper 酒吧 |

**使用方式**：进入游戏后 PDA 自动解锁 → 在 PDA 商店用信用点购买设备 → 建造菜单中放置。矿石消耗机可将矿物兑换信用点。

**已知限制**：风力涡轮机平台、点唱机三件套因稳定性停用。
**遗留问题清单**：见 [FCS/HANDOVER.md](FCS/HANDOVER.md)（停用/隐藏项的现象、代码位置、原因与验收标准）。

---

## CyclopsNuclearReactor

为独眼巨人号添加**核反应堆**。建造在潜艇上，插入燃料棒即可持续供电，燃料耗尽后更换。

**使用方式**：靠近独眼巨人号 → 建造菜单 → 核反应堆 → 放入燃料棒。

---

## HabitatPlatform

在基地外围扩展**六边形平台**，提供额外的设备摆放空间，附带控制面板与水下舱门修复。

**使用方式**：建造菜单 → 基地平台 → 放置在基地外围 → 在平台上摆放设备。

---

## SlotExtender

给玩家装备加 2 个芯片槽，给海蛾号 / 海虾号 / 独眼巨人号各加 8 个升级模块槽，并补齐快捷栏、快捷键与存档兼容。

**使用方式**：进游戏即生效；坐下后 `T` 开升级面板、`R` 开海虾号储物，`6 7 8 9 0 / =` 切换第 6-12 号模块槽。

**说明**：上游 3.0 在当前 Nautilus 上会因 `Nautilus.Options.ModKeybindOption` 被删除而
在 `Awake` 阶段抛 `TypeLoadException`，全部功能失效；本目录是按成品 DLL 反编译后重写的版本。

---

## SubnauticaMap

在 PDA 的「标记」标签页里加一张可缩放的**世界地图**：地表层、蛇菇洞、熔岩层 I/II、失落之河之间切换，
带战争迷雾、资源 / 信标 / 扫描室 / 载具图标、鼠标处坐标、地图笔记和设置面板。

**使用方式**：`M` 开地图、`N` 开标记列表、`H` 隐藏标记、鼠标中键扫描资源；滚轮缩放，方向键平移，
`PgUp` / `PgDn` 切换地图。地图包放 `maps/<包名>/`，格式见该目录 README。

**说明**：本目录是按上游 1.5.12 成品 DLL 反编译整理的源码，并修复了 `Controller.Update()`
里每帧抛出的 `NullReferenceException`（`LargeWorld.GetBiome` 返回 null 未判空）。

---

## EasyCraft

让制造机、工作台和建造器**直接用附近储物柜里的材料**，缺的材料自动在附近制造机上先合成；
鼠标停在配方上时，材料提示显示储物柜里的数量。

**使用方式**：装上即生效。选项 → Mods → EasyCraft 可调自动合成开关、储物柜范围（关 / 同基地 / 100 米）、
多余材料放回背包还是柜子。

**说明**：本目录是按上游 1.1.6 成品 DLL 反编译后重写的版本，算法与原版一致；清理了每帧反射、
魔法数字和死代码，并给所有 Harmony 补丁加了失败就让原版接手的兜底。

---

## ECCLibrary

给其他模组用的**自定义生物框架**：几行代码注册一条会游、会逃、会攻击的鱼或利维坦，
自动补齐 AI 组件、可食用 / 可烹饪数据与 PDA 百科。本库自身不往游戏里加内容。

**使用方式**：作为前置放在 `plugins/` 下即可。选项 → Mods → ECCLibrary 里的
**Load example content** 控制是否注册上游自带的 4 个示例生物（含评论区的 "Earth shark"），
默认关闭；**Example shark can spawn** 控制示例鲨鱼是否真的刷出来。

**说明**：本目录是按上游 2.2.5 成品 DLL 反编译后重新编译的版本，public API 不变。
上游用 publicized 程序集编译，本版改用 Harmony `AccessTools.FieldRef` 访问游戏的私有字段。

---

## QuickSlotsPlus

把玩家快捷栏从 5 个扩展到最多 **20 个**，每个槽位独立键位（默认 `6 7 8 9 0 - =`），
图标上可显示快捷键标签，`allowItems.json` 可把指定物品固定到指定槽位。

**使用方式**：装上即生效。选项 → Mods → QuickSlots+ 调槽位数量、标签显示与位置。

**说明**：本目录是按上游 3.2.0 成品 DLL 反编译后重新编译的版本。评论区反馈的
"滚轮能到所有槽、快捷键只到 5" 是原版 `quickSlotButtons` 固定 5 项导致的结构性问题；
本版给 6+ 号键加了无绑定时的默认键兜底与启动诊断日志，并修了 `allowItems.json`
每次调用都读文件的问题。与 SlotExtender 同装时驾驶载具的标签可能重叠，需实测。

---

## MoreChipSlots

把 PDA 的芯片槽从 2 个扩到最多 **8 个**，可额外增加 1 个身体 / 头部 / 手套 / 脚部槽位。

**使用方式**：装上即生效，默认开启 8 芯片槽 + 四个额外槽位（上游默认全关）。选项 → Mods → 更多装备槽可调。
与 SlotExtender 同装时本模组排在前面即可。

**说明**：本目录是按上游 1.0.0.0 成品 DLL 反编译后重新编译的版本。上游功能逻辑无 bug，
本版只删了 `Player.Update` 上的空补丁、两个空转的 PDA 补丁、启动时的全场景扫描和一堆
调试用死代码，并给 `PatchAll` 加了保护、选项菜单加了汉化。

---

## RadialTabs

把制作界面的配方页从原版网格改成**环形**展示：第一层围成外圈，子配方在里一圈展开，带飞入动画。

**使用方式**：装上即生效。选项 → Mods → 环形制作页可调首层 / 最小图标大小、**每层缩小比例（1~50，默认 1）**、
动画速度。缩小比例越大深层图标缩得越快，装了很多模组时调到 20~30 能放下更多配方。

**说明**：本目录是按上游 2.0.0.1 成品 DLL 反编译后重新编译的版本。上游配置系统因 `static` 属性
不被 Newtonsoft 序列化而**完全失效**（配置文件永远是 `{}`），本版改为 BepInEx cfg + Mods 选项页；
私有嵌套类 `Node` 改为反射访问，并删了 8 个从未被引用的公共库类。

---

## DeExtinction

给 4546B 加回 **19 种灭绝生物**（11 种小型可食用鱼、7 种大型生物、1 种利维坦），各有完整行为、生态区偏好与 PDA 百科。**依赖 [ECCLibrary](ECCLibrary/)。**

**使用方式**：装上即生效。选项 → Mods → De-Extinction 生物生成 里可按生物开关生成，并调整**蛋生成速率**（新增，0~300%，默认 100%）。

**说明**：源码取自作者仓库（csproj 版本 2.3.0，与发布的 DLL 同版本），按真实程序集重新编译。
修复了**吞咽者利维坦抓取载具**的 NRE（原版每次抓取必崩且让潜艇永久无法移动，与 ECC 重构无关）；
补了完整**简体中文语言包**（146 条）；新增蛋生成速率选项并汉化选项界面。

---

## SnapBuilder

**网格吸附建造**：所有可建造物对齐网格，瞄准墙面自动吸附，建造距离可放大，键位可用 Configuration Manager 调。

**使用方式**：装上即生效（不需要 Nautilus）。建造时屏幕会显示当前按键提示。

**说明**：源码取自作者仓库 v2.4。修了两个 bug：①`uGUI.GetDisplayTextForBinding` 在新版游戏已移除，
导致建造提示全部失效（日志里 30 条 `MissingMethodException`）；②`Toggle.IsEnabled` 同一帧被读两次，
Press 模式的开关快捷键翻转两次等于没按。另外把 `plugins/Tobey/SnapBuilder/` 拉平到 `plugins/SnapBuilder/`。

---

## skill_深海迷航模组重构

把上面 12 个系列重构过程中踩过的坑汇总成的一份 **skill**，和模组目录并列放在仓库根下。
`SKILL.md` 是入口（核心原则 + 10 步工作流 + 已定规则），`references/` 按主题拆成 11 份参考
（反编译归一化、publicized 访问映射、Harmony 陷阱、游戏 API 变更、运行时陷阱、性能反模式、
汉化三套方案、配置与 Mods 选项、交付规范、Bug 案例集），`templates/` 是可直接复制的
csproj / 打包脚本 / 反射访问器 / 汉化补丁 / README 骨架。

**不含任何账号、令牌、代理地址**——远程仓库与本地代理在 skill 里只放占位，由使用者自行补充。

---

## ResourceMonitor

可建造的**室内资源监视器**（大 / 小两尺寸）：汇总基地或独眼巨人号里所有储物柜的物品数量，并可直接取用。

**使用方式**：建造菜单 → 室内模块 → 资源监视器屏幕。需要同目录的 `OdinSerializer.dll`。

**说明**：上游 `Awake` 里因引用旧版程序集成员抛 `MissingMethodException`，导致两个屏幕都没注册——
这就是评论区「找不到蓝图」的原因。本版按当前程序集重编译并给 `Awake` 每步加容错；另外修正了
**写错的蓝图分类**（原本落在杂项里）、`logger` 未赋值、`DontTrackList.txt` 路径，并补了中文名与提示。

---

## CustomizedStorage2

**自定义储物 2**：把背包、储物柜、载具储物、生物反应器、海水过滤机的尺寸改成想要的，再用滚动界面翻看超出的部分。
由上游 **Customized Storage 2**（尺寸）与 **Advanced Inventory 2**（滚动）**合并**成一个模组。

**使用方式**：装上即生效。选项 → Mods → 自定义储物 2 调各容器列数 / 行数、最多可见行数、是否启用滚动。
**装过 AdvancedInventory 的必须删掉旧目录**，否则滚动会被加载两遍。旧 cfg 不用动。

**说明**：两个模组职责天然分层（UI 显示层 vs 尺寸数据层），11 个补丁只有 1 处重叠且都是 Postfix。
合并采用**最小化改动**：AdvancedInventory 的代码原样搬入（用 `using` 别名指向合并后的插件类），
只整合了插件入口、配置类、选项面板三处；GUID 沿用 CustomizedStorage2，旧配置直接读取。另补了 28 条中文选项、
`Awake` 分步容错、`EnableScrolling` 开关，删了从未注册的 `YeetKnife` 死代码。

---

## AlienRifle

把 QEP 玻璃柜里的**外星遗物步枪**变成可用武器：右键蓄力发射反射光束，`F` 切换瞄准（持枪时准星旁提示按 F）。
扫描那把步枪解锁，工作台制造。本版新增 **MK2 / MK3** 两条升级线（蓄力 −30% / −60%、耗能 −30% / −60%、
伤害 +30% / +60%），分别以离子青、蓝晶洋红配色和原版的橙色区分；三种型号都接受电池 / 离子电池 /
动力电池 / 离子动力电池。

**使用方式**：工作台 → 「枪械」标签页 → 三张蓝图（原版 / MK2 / MK3）。装过旧版直接覆盖，旧 `config.json` 会自动导入到 BepInEx cfg。

**说明**：以上游 2.6.1 成品 DLL 为行为基线（作者 GitHub 上的源码比 DLL 旧，只作协程写法的参考）。修了工作台
每次打开都报的 `duplicate id` 错误（上游手动加了两次节点）、prefab 注册时的 persistent parent 错误、
退出游戏时的 NRE；**电池持久化改为只走游戏原版机制**——上游同时跑了文件存档和对象树两套，且
`batteryModels` 只在 `Awake` 里设置，实体"先反序列化再激活"时会 NRE 并中断整棵对象树的恢复，
这是「重载后电池不见」最可能的根因。

---

## CyclopsLaserCannon

把独眼巨人号变成武装潜艇：**激光炮模块**插进升级控制台，驾驶时点右侧炮塔按钮进入炮塔视角
（左键开火、E/Esc 退出），用先驱者科技轰碎资源与生物。

**使用方式**：独眼巨人号制造机制造模块（需先分析外星步枪）→ 插入升级控制台 → 驾驶时点炮塔按钮。
中文自动生效（外置 `language/*.json`）；只打敌对目标 / 伤害 / 音效音量在 BepInEx 配置或游戏内「选项 → 模组」里调。

**说明**：以上游 2.4 成品 DLL 为基线重建（作者 GitHub 上是 SMLHelper 旧版，结构完全不同），0 错误 0 警告。
修了评论区反馈的**「卡在激光视角退不出来」**——玩家在炮塔视角下直接离开驾驶位或潜艇时，上游从不调用
`ExitCamera`，相机控制一直是禁用的；现在这三个路径都会强制退出，外加每帧保险。另外修了制造器标题
显示原始 ID、老存档拿不到蓝图（早扫过步枪的存档读档时补解锁）、退出游戏 NRE，砍掉约 1900 行零引用死代码
（旧 IMGUI 配置窗口 + 控制台命令框架 + config.txt 解析器）。图标沿用上游原版。

## LaserCannon

海蛾号升级模块：装上后用快速槽键选中、按住左键从两侧鱼雷管发射激光，能烧敌人、砸碎矿块。

**使用方式**：载具升级控制台 →「激光」标签 → 原版 / MK2 / MK3 → 插进海蛾号模块槽 → 驾驶时选中并按住左键。
中文自动生效（外置 `language/*.json`）；只打敌对目标、原版模块的光束颜色在 BepInEx 配置或游戏内「选项 → 模组」里调
（伤害不再作为选项，原版固定 50）。

**说明**：以上游 2.2 成品 DLL 为基线重建，0 错误 0 警告。修了评论区反馈的**「模块和蓝图时有时无」**：
蓝图解锁挂在早就分析过的 `BaseUpgradeConsole` 上（老存档永不补发，配方整条从制造器消失）→ 读档自愈补解锁；
显示名称取自 `config.txt` 的空语言段（制造器标题退化成原始 ID）→ 外置语言包 + BepInEx 配置；
控制组件只在模块变更事件里创建且槽位默认 0 → 改为默认 -1 并在 `OnEnable` 重扫槽位。
另外修了光束颜色选项回落成绿色、退出游戏 NRE、异步光束 null，砍掉约 1000 行零引用死代码。

本版新增 **MK2 / MK3** 两条升级线（伤害 +30% / +60%，能耗 −30% / −60%，图标青 / 洋红），三个型号收进
载具升级控制台的新标签「激光」下；开火改为单发模型（点一下 = 一整发光束，按住按固定节奏连发，间隔 0.8s / 光束 0.6s），
光束颜色由选项统一配置。

---

## 目录约定

```
仓库根/
├── LICENSE                     全局许可（MIT）
├── README.md                   本文件
├── <系列名>/                   一个系列一个目录
│   ├── README.md               该系列的介绍与使用说明
│   ├── src/                    系列内插件，一插件一目录
│   └── work/                   构建、本地化、打包脚本
└── out/                        打包输出（不入库）
```

**新增系列**：在仓库根建 `系列名/`，按 `src/` + `work/` 组织，并写一份 `README.md`。

## 构建设置

各系列构建方式不同，详见各目录下的 `README.md`。

## 许可

MIT，见 [LICENSE](LICENSE)。各系列内若另有许可声明，以该系列为准。
