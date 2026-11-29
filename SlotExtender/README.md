# Slot Extender（槽位扩展）· Nautilus 重构版 v3.1.0

给玩家装备加 **2 个芯片槽**，给海蛾号 / 海虾号 / 独眼巨人号各加 **8 个升级模块槽**（模块槽 4 → 12，潜艇 6 → 14），
并为新增槽位补充快捷栏、快捷键与存档兼容。

> 本目录是**从成品 DLL 反编译后重写**的源码版本。上游 3.0 在原版游戏 + 当前 Nautilus 上完全无效，
> 原因见下方「为什么原版没有效果」。

---

## 为什么原版 3.0 完全没有效果

日志里唯一的线索就是这一行：

```
[Error : Unity Log] TypeLoadException: Could not resolve type with token 010000d7
  (from typeref, class/assembly Nautilus.Options.ModKeybindOption, Nautilus, Version=1.0.0.0)
  SlotExtender.SlotExtender.Awake ()
```

- 3.0 的 DLL 在 `Awake()` 里 new 了一个 `Nautilus.Options.ModKeybindOption`（用来做按键设置界面）。
- 当前 Nautilus（1.0.0-pre.56）**已经删掉了这个类型**：`Nautilus.Options` 下只剩
  `ModToggleOption / ModChoiceOption / ModSliderOption / ModButtonOption / ModColorOption`，
  键位选项改成了 `[Menu] + [Keybind]` 特性，而 `OptionsMenuBuilder.BuildModKeybindOption()`
  本身也只是打一条 warning（等于没实现）。
- `TypeLoadException` 发生在 **Awake 方法 JIT 时**，也就是整个插件的入口方法直接无法执行。
  所以后面所有 `Equipment.slotMapping` 扩展、`slotIDs` 注入、UI 克隆、Harmony 补丁**一条都没跑**——
  表现出来就是「进游戏毫无效果，R / T 也没反应」。
- 顺带一提，3.0 还踩了两个旧版 API：`SeaMoth.slotIDs` / `Exosuit.slotIDs` 在现版本是
  **protected 实例属性**（不再是静态属性），`SubRoot.hullReinforcement` 也变成了 private。

## 重构策略

1. **砍掉 Nautilus 依赖**：插件只用 BepInEx + Harmony + 游戏本体程序集，少一层版本耦合，
   也不会再被 Nautilus 的选项 API 变更拖死。
2. **配置全部改成代码常量**（`SlotConfig.cs`）：仓库约定插件目录只允许
   `DLL + language + LICENSE`，不带任何 `Configurations/*.json`。
3. **按键写死为上游默认值**（R / T / 6 7 8 9 0 / =），不再提供按键设置界面。
4. **重写槽位注入**：`get_slotIDs` 前缀返回加长数组，`Vehicle.LazyInitialize` 会据此
   自动建好快捷槽数组、索引表和模块 `Equipment`，比逐个补数组更稳。
5. **补上当前版本缺失的兼容点**：潜艇 6 槽硬编码 → 改成按 14 槽遍历；
   `GetStorageInSlot` 的 IL 替换依旧保留（让 4 个舱门能打开第 5-8 槽的储物模块）。

## 功能与按键

| 功能 | 说明 |
|---|---|
| 芯片槽 | 玩家装备 +2（Chip3 / Chip4） |
| 海蛾号 / 海虾号 | 模块槽 4 → 12，快捷栏同步扩展 |
| 海蛾号手臂槽 | 两个 `SeamothArmLeft / Right` 插槽（装备类型 100，供机械臂类模组使用），默认开启 |
| 独眼巨人号 | 升级控制台 6 → 14 槽，护盾 / 声呐 / 修理 / 诱饵 / 热能全部按新槽位结算 |
| 海蛾号储物 | 储物模块可放 1-8 槽；每个舱门只能对应「N 槽」或「N+4 槽」其中之一，两边互斥 |
| 快捷栏按键标记 | 屏幕底部快捷栏每个图标下方显示对应按键（1-9、0、/、=、O、P），原版本身没有这排标记 |
| 限制 | 鱼雷模块只能放 1-4 槽；海虾号储物模块最多 4 个 |

| 按键 | 功能 |
|---|---|
| `T` | 座位上调出载具升级面板 |
| `R` | 座位上调出海虾号储物箱 |
| `1` `2` `3` `4` `5` | 原版快捷槽；海蛾号槽里是储物模块时直接打开**该槽位**的储物 |
| `6` `7` `8` `9` `0` `/` `=` | 第 6-12 号模块槽 |
| `O` `P` | 海蛾号左 / 右手臂槽 |

槽位布局默认为上游的**环形**（`SlotConfig.UseGridLayout = false`；改成 `true` 换成 4 行 × 3 列网格）。
快捷栏按键标记的垂直位置以图标尺寸推导（画布单位，随 CanvasScaler 自动缩放），再按屏幕底边实测像素做一次上移兜底，无需按分辨率写百分比。

## 安装

1. BepInEx 5.4.23.5（或更新）+ 本插件；
2. 把 `SlotExtender/` 整个文件夹解压到 `BepInEx/plugins/`；
3. **不需要** Nautilus，也不再生成 `config.txt`（旧的可以直接删掉）。

## 目录结构

```
SlotExtender/
├── src/SlotExtender/          # 插件源码（net472）
│   ├── Plugin.cs              # BepInEx 入口
│   ├── SlotConfig.cs          # 所有可调常量
│   ├── SlotHelper.cs          # 槽位表 + Equipment.slotMapping 扩展
│   ├── SlotLayouts.cs         # PDA 面板坐标（Grid / Circle）
│   ├── VehicleControl.cs      # 载具快捷键
│   ├── Localization.cs        # 外置 language/*.json 读取
│   ├── UI/SlotLabelOverlay.cs # 槽位上的按键标签
│   └── Patches/               # Harmony 补丁
└── work/
    ├── package.py             # 打包（DLL + language + LICENSE）
    ├── original/              # 上游 3.0 DLL 备份与反编译参考
    ├── decompiled/            # ilspy 反编译的 3.0 源码（不入库）
    └── game_src/              # 反编译的当前游戏类型（不入库）
```

## 构建

```bash
DOTNET_ROOT=D:/TOOL/.NET D:/TOOL/.NET/dotnet.exe build SlotExtender/src/SlotExtender -c Release
python SlotExtender/work/package.py
```

产物：`release/槽位扩展_Nautilus_v3.1.0.zip`、`release/SlotExtender_源码_v3.1.0.zip`。

## 存档 → 退回主菜单 的稳定性

上游有一条著名反馈：「保存后必须 ALT+F4，若用游戏菜单退回主菜单，模组失效、多余槽位消失」。
根因是上游用两个**静态标志** `Main.uGUI_PrefixComplete / uGUI_PostfixComplete` 保证 PDA 面板只克隆一次，
而这两个标志只在 `SaveUtils.RegisterOnQuitEvent`（退出到桌面）时重置。退回主菜单时 uGUI 随场景销毁、
再次加载时重建，新实例的 `uGUI_Equipment.Awake` 却因为标志仍为 true 被跳过 → 新面板里没有扩展槽位。

本重构版**不使用任何跨场景的 UI 标志**：

- 装备面板的克隆按实例幂等（每次 `Awake` 都对照当前实例实际存在的 `uGUI_EquipmentSlot.slot` 补缺）；
- 按键标签组件、载具热键控制器都是随对象创建的实例组件；
- `Equipment.slotMapping` 是静态只读字典，重复进入游戏只会跳过已有键；
- 唯一的静态运行时状态 `DevConsoleState.Active` 在 `sceneLoaded` 时清零。

因此「保存 → 退出到主菜单 → 继续游戏」后槽位应当照常存在。

## 已知限制

- 海蛾号手臂槽使用自定义装备类型 100：原版没有任何物品能放进去，装了机械臂类模组后才有内容；
  槽位本身与 O / P 热键始终存在。
- 独眼巨人号 HUD 只有 6 个升级图标位，装超过 6 种不同模块时 HUD 不会再多显示图标（功能本身正常）。
- 海蛾号储物互斥：第 N 槽与第 N+4 槽共用一个舱门，两边同时放储物模块会互相拒绝；
  旧存档若已有冲突（日志会出现 `Equipment.RestoreEquipment() warning ... no longer compatible`），
  物品仍会恢复，但建议把其中一边挪到别的槽位。
- 存档兼容：多出来的槽位随 `Equipment` 一起序列化，移除本插件后这些槽位里的物品会掉出来。
