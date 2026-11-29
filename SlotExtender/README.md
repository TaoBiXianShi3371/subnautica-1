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
| 海蛾号 / 海虾号 | 模块槽 4 → 12，快捷栏同步扩展到 12 格 |
| 独眼巨人号 | 升级控制台 6 → 14 槽，护盾 / 声呐 / 修理 / 诱饵 / 热能全部按新槽位结算 |
| 海蛾号储物 | 储物模块可放 1-8 槽，第 5-8 槽通过 4 个舱门访问（`SeamothStorageOffset = 4`） |
| 限制 | 鱼雷模块只能放 1-4 槽；海虾号储物模块最多 4 个 |

| 按键 | 功能 |
|---|---|
| `T` | 座位上调出载具升级面板 |
| `R` | 座位上调出海虾号储物箱 |
| `1` `2` `3` `4` `5` | 原版快捷槽（海蛾号储物模块在其中时等同开舱门） |
| `6` `7` `8` `9` `0` `/` `=` | 第 6-12 号模块槽 |

槽位布局为 4 行 × 3 列网格（`SlotConfig.UseGridLayout`，改成 `false` 即换回上游的环形布局）。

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

## 已知限制

- 海蛾号「机械臂」槽（`SeamothArmSlots`）默认关闭：原版没有这种装备类型，只有装了机械臂模组才需要，
  打开后会把两个臂槽追加到槽位表末尾。
- 独眼巨人号 HUD 只有 6 个升级图标位，装超过 6 种不同模块时 HUD 不会再多显示图标（功能本身正常）。
- 存档兼容：多出来的槽位随 `Equipment` 一起序列化，移除本插件后这些槽位里的物品会掉出来。
