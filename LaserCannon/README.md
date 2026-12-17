# Laser Cannon（激光炮）

海蛾号升级模块：装上后驾驶时用快速槽键选中，按住左键从两侧鱼雷管发射激光，能烧敌人、砸碎矿块。
需要 **Nautilus**。

本版以上游 2.2 成品 DLL 为基线重建，重点修评论区反馈的**「模组时有时无：模块消失、蓝图也消失」**，
并按本仓库的约定重做了配置与语言；另外新增 **MK2 / MK3** 两条升级线。

## 安装

```
BepInEx/plugins/LaserCannon/
├── LaserCannon.dll
├── Assets/LaserCannon.png
├── language/                   # English / Chinese (Simplified) / German / Hungarian / French
└── LICENSE.txt
```

**中文自动生效**（游戏语言为简体中文时）。插件目录不再生成任何配置文件；可调项在 BepInEx 配置
`BepInEx/config/com.senna.lasercannon.cfg`，也可以在游戏内「选项 → 模组 → 激光炮模块选项」里改，两项同一份数据。

## 使用

1. 在**载具升级控制台**（海蛾号 / 月池）打开 **「激光」** 标签，里面有三张蓝图。
2. 制造后插进海蛾号的升级模块槽。
3. 驾驶海蛾号，用快速槽键选中激光炮，**按住左键**开火。

```
载具升级控制台
└── 激光                       ← 新标签页（图标：激光炮）
    ├── 激光炮                 ← 原版
    ├── 激光炮 MK2
    └── 激光炮 MK3
```

## 三个型号

| | 原版 | MK2 | MK3 |
|---|---|---|---|
| 每发伤害 | 625 | 812.5（+30%） | 1000（+60%） |
| 每发能耗 | 25 | 17.5（−30%） | 10（−60%） |
| 图标 | 橙黄（原版） | 青 | 洋红 |
| 光束颜色 | 选项统一配置（三个型号一致） | 同左 | 同左 |
| 配方 | 排斥炮 ×1、推进炮 ×1、动力电池 ×2、高级接线盒 ×2（上游原配方） | 激光炮 ×1、动力电池 ×2、磁铁矿 ×2、锂 ×2、钻石 ×2 | 激光炮 MK2 ×1、氧化铝晶体 ×2、盐酸 ×2、反应堆控制棒 ×2、铀矿石 ×2 |

三个型号共用同一套逻辑，只是数值不同（常量在 `LaserVariant.cs` 顶部的 `BaseDamage` 与各型号的
`DamageScale` / `EnergyScale`）；**光束颜色由选项统一配置**，三个型号一致。伤害**不再是选项**：原版固定 625，
两个升级按倍率放大。MK2/MK3 的图标是原版图按型号着色（青 / 洋红），由 `work/gen_icons.py` 生成，构图与分辨率不变。

## 「模块和蓝图时有时无」的排查结论

评论区那两条（"sometimes it just stops working… the module disappears, and the blueprint to make another too…
then reappear and then goes off again"）在代码里能对上三条链，任意一条都会表现成"模组没了"：

1. **蓝图解锁挂在一个早就分析过的物品上。** 预制体的解锁前置是 `BaseUpgradeConsole`（`SetAnalysisTechEntry`），
   而游戏**只在分析那一刻**查这张表。任何已经解锁升级控制台的存档（也就是全部老存档）都**永远不会**补发激光炮蓝图；
   制造器按解锁状态过滤条目，蓝图没了 → 整条配方从制造器里消失，看起来就是"模组消失"。
   日志里 `[EasyCraft] Craft LaserCannon` 就是玩家绕过蓝图直接造的实证。
2. **显示名称来自 `config.txt` 的语言段，而默认配置给 33 个语言都建了空段**，读取时只查"段存在"不查"值非空"。
   中文玩家拿到空名称 → 制造器标题退化成原始 ID（日志 `Missing language line: LaserCannon`），
   手改过配置的玩家则可能触发 `Config_Check` 失败 → **整个 config 被重建**（Nexus 上"切换语言后模组不加载"就是这条）。
3. **控制组件只在一个事件里创建。** `SeaMoth.OnUpgradeModuleChange(added=true)` 的后缀 `EnsureComponent` 负责创建
   `LaserCannonControl`，而 `moduleSlotID` 默认是 `0`（不是"未安装"的 -1），读档或换驾驶模式时如果这个事件没按预期触发，
   组件会停在"半初始化"状态：模块还在、蓝图也有，但按开火毫无反应——这就是"有时候就是没反应"。

修法：

| # | 问题 | 改了什么 |
|---|---|---|
| 1 | 老存档永远没有蓝图 | `PDAScanner.Deserialize` 后缀：已解锁升级控制台的存档静默补解锁（幂等，每次读档自愈） |
| 2 | 名称为空 / 原始 ID | 外置 `language/*.json`（英 / 简中 / 德 / 匈 / 法），英文兜底；TechType 名与 tooltip 按 key 登记 |
| 3 | 切换语言后模组失效、配置被重建 | 删掉 `config.txt` 整套机制，设置改 BepInEx `ConfigFile`；语言切换交给 Nautilus |
| 4 | 光束颜色选 Lime green / Purple 实际是绿色 | 上游用**翻译后的显示名**去查内部颜色名（`Array.IndexOf` 失败回落 1=绿）；现在配置存内部名，界面显示译文 |
| 5 | 模块装上后偶尔毫无反应 | `moduleSlotID` 默认 -1；`OnEnable`（含每次上车）按 `Vehicle.GetSlotBinding` 重扫槽位；`-1` 才视为未安装 |
| 6 | 退出游戏 / 载具销毁时报 NRE | `OnDestroy` 里 `thisSeamoth`、`playerMain` 判空；光束异步加载失败时 `LateUpdate`/`OnConfigChanged` 不再解引用 null |
| 7 | 约 1000 行死代码 | 旧 IMGUI 选项窗口（7 个类）、控制台命令框架、`config.txt` 解析器、8 个零引用 helper 不进源码树（类型清单已对比确认） |
| 8 | 上游用 publicized 程序集编译 | 换成真实程序集的可见写法（`QuickSlots.OnToggle`、`Event<T>.HandleFunction`、`GameInput.Button`、`HandReticle.TextType`、`CraftData.BackgroundType`、`CraftTree.Type`） |
| 9 | `Utils.InstantiateDeactivated` 已从游戏移除 | 自写 `PrefabUtils.InstantiateDeactivated` |
| 10 | `required` 成员（Nautilus `CustomPrefab.Info`） | `Polyfills.cs` + 构造函数补 `[SetsRequiredMembers]` |
| 11 | 开火节奏是"每帧结算 + 全局相位闪烁" | 上游在 `isRepeat` 期间**每帧**结算伤害，而 `isRepeat` 由 `Mathf.Repeat(Time.time, 0.4f)` 的相位决定 → 轻点一下能吃到好几帧伤害、连点更是无限缩短攻击间隔；光束只在 0.3/0.4 的相位里亮，点快了就是一闪。现在：**每次点击 = 1 发**（`ShotInterval` 0.5s、`BeamDuration` 0.6s，伤害与能量各结算一次），按住按同一节奏连发，光束可见期内只跟随准星、不重复命中 |
| 12 | 伤害滑块让基础数值漂移 | 删除 `Damage` 选项与 `Settings.Damage`；基础伤害固定 `LaserVariant.BaseDamage = 625`、基础能耗固定 `BaseEnergy = 25`，MK2/MK3 按 `DamageScale` / `EnergyScale` 放大。旧 cfg 里的 `Damage = 50` 已不再读取，可手动删掉 |

**没动的**：激光命中判定、伤害/力反馈、光束渲染、音效、升级控制台集成、`NautilusExpander` 注册流程。

## 重建方式

上游 GitHub 源码是 SMLHelper 时代的版本，与 2.2 的 Nautilus 版结构不同，所以**以成品 DLL 反编译为基线**：

1. `ilspycmd -p` 全量反编译（58 文件）
2. `work/normalize.py` 归一化 ILSpy 的 `((T)(ref v))` / `op_Implicit` / `_002Ector` 模式（只剩 4 条错）
3. `work/fix_pass2.py`：先按引用砍掉 8 个零引用 helper（错误 126 → 4），再补 ILSpy 丢掉的嵌套类型限定
4. `work/fix_pass3.py`：接入 `Settings`/`Localization`、重写选项页、加固 `LaserCannonControl`
5. 编译中的文件搬进 `src/LaserCannon/`（`work/decompiled` 在 `.gitignore` 里，不能当源码根），之后只改 `src/`；最终 **0 错误 0 警告**，DLL 55 KB（原 91 KB）

## 已知限制

- 节奏：每发间隔 0.8s、光束可见 0.6s（两发之间留 0.2s 空档，避免按住时像持续光束）；常量在
  `LaserCannonControl.cs` 顶部（`ShotInterval` / `BeamDuration`）。每发能耗见上表。
- MK2/MK3 的图标是原版图着色（青 / 洋红），生成脚本 `work/gen_icons.py`；重跑即重生成，不动原图。
- 同时插多个型号时只有最强的一个生效（海蛾号只挂一个激光炮组件）。
- 音效沿用原版 FMOD 事件（`event:/tools/gravcannon/fire`）；本版没有改动。
- 只支持**海蛾号**（模块槽 `SeamothModule`）；独眼巨人号请用 Cyclops Laser Cannon。
- 上游的俄语翻译由第三方提供，不在本包内。

## 目录

- `src/LaserCannon/`：源码（含 `NautilusExpander/`、`Common/`）、`Assets/`、`language/`、csproj
- `work/`：`normalize.py` + `fix_pass2/3.py`（迁移脚本）、`update_language.py`、`package.py`、`original/`（原包，不入库）
