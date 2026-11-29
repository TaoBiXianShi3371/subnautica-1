# More Chip Slots

把 PDA 的芯片槽从原版 **2 个**扩到最多 **8 个**，并可额外增加 1 个身体 / 头部 / 手套 / 脚部槽位。
无新机制、无新 UI，只是在装备页多出几个槽。

> 本目录是从上游 **1.0.0.0** 的成品 DLL 反编译后重新编译的源码。依赖 **Nautilus**。
> 上游说明要求**先启用本模组再启用 Slot Extender**——BepInEx 按依赖与加载顺序处理，两者同装时
> 本模组排在前面即可（当前仓库里两者已协同正常）。

## 安装

需要 BepInEx 5.4.23.x 与 Nautilus。把 `MoreChipSlots/` 目录解压到 `BepInEx/plugins/` 下：

```
BepInEx/plugins/MoreChipSlots/
├── MoreChipSlots.dll
├── Assets/          # 槽位提示图标（13 张）
└── language/        # 选项菜单翻译
```

## 选项

**选项 → Mods → 更多装备槽**（上游叫 "TooManySlots"），中文界面下显示中文：

| 选项 | 默认 | 说明 |
|---|---|---|
| 4 个芯片槽 | 关 | +2 |
| 6 个芯片槽 | 关 | +4 |
| **8 个芯片槽** | **开** | +6 |
| **额外身体槽 / 脚部槽 / 手套槽 / 头部槽** | **开** | 各 +1 |

三个芯片槽选项互斥，开一个会自动关另外两个。**上游默认全部关闭**，本版默认开启 8 芯片槽和四个
额外槽位。配置文件在 `BepInEx/config/MoreChipSlots.cfg`，**升级前已有的配置保留原值**，
只有全新安装才用新默认值。

## 与上游 1.0.0.0 的差异

上游功能逻辑没有 bug，与 Slot Extender 协同正常（日志无异常）。本版只动了性能与死代码：

| 类别 | 上游 | 本版 |
|---|---|---|
| **每帧开销** | `Player.Update` 上挂了一个**空的** Harmony 后缀 | 删除 |
| **无效补丁** | `uGUI_PDA.OpenTab / OnClosePDA` 两个后缀调 `ChipTabVisibility.SetVisible`，但它的集合**从没被 Register 过**——纯空转 | 删除 |
| **启动全场景扫描** | `ModInfo` 静态构造里 `GameObject.Find("Chip9")`，结果 `TestObject` 无人引用 | 删除 |
| **健壮性** | `CreateAndPatchAll` 无 try/catch，一个补丁失败炸全插件 | 包进 try/catch；配置注册移到打补丁之前，补丁失败设置页仍可用 |
| **日志噪音** | 每次进游戏 `Defining slot` ×10 + `already exists` ×10 警告——Awake 和 Postfix 做了同一件事 | 降到 Debug，错误路径保留 Error |
| **死代码** | `TestUIPosition`（作者调 UI 位置的调试工具）、`KeyCodeUtils`、`GetSlots` 扩展、`SetSlotPosition` 空方法、`adjustIcon/iconX/iconY` | 删除 |
| 反编译产物 | `ImageUtils` 类名冲突（`RamuneLib.Utils` vs `Nautilus.Utility`）、`BepInDependency` 丢参数、`((BaseUnityPlugin)this).Logger` | 归一化 |
| 选项菜单 | 英文 | 外置 `language/<语言>.json`，Harmony 前缀在选项面板构建时替换；只替换本模组的字符串 |

**没动的**：`AssignSlotIcon` 里 10 次 `GameObject.Find`（只在进游戏时执行一次，改了风险大于收益）；
所有槽位克隆与 `Equipment.slotMapping` 注册逻辑（与 Slot Extender 协同的核心，实测正常）。

## 目录

- `src/MoreChipSlots/`：源码、csproj、`assets/`（图标）、`language/`
- `work/`：`package.py`；`original/` 是上游原包与备份（不入库）
