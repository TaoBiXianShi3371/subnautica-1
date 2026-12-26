# Quick Slots Plus

把玩家快捷栏从原版 5 个扩展到最多 **20 个**，每个槽位独立键位（默认 `6 7 8 9 0 - =`），
槽位上可显示快捷键标签，并支持 `allowItems.json` 把指定物品固定到指定槽位。

> 当前版本：**3.2.3**（2026-12-26 重新打包：补 `mod.json` / `screenshots/`，并带上 Mods 选项页的中文标题）。
> 本目录是从上游 **3.2.0** 的成品 DLL 反编译后重新编译的源码。依赖 **Nautilus**（1.0.0-pre.56），
> 用它的 `EnumBuilder` 注册新按键，`OptionsPanelHandler` 注册设置页。

## 安装

需要 BepInEx 5.4.23.x 与 Nautilus。把 `QuickSlotsPlus/` 目录解压到 `BepInEx/plugins/` 下：

```
BepInEx/plugins/QuickSlotsPlus/
├── QuickSlotsPlus.dll
├── Localization/           # 39 种语言，含简体 / 繁体中文
└── mod.json                # 模组管理器 v0.2.0+ 的包内元数据
```

进游戏后 **选项 → Mods → QuickSlots+**：

| 选项 | 说明 |
|---|---|
| 快捷栏数量 | 5~20，默认 10；降到 5 以下需重启 |
| 不要将新物品放入空快捷栏 | 开启后拾取物品不会自动占用空槽（`allowItems.json` 里指定的除外） |
| 显示快捷键标签 | 在槽位图标上画出键位，可调大小 / 位置 |
| 驾驶载具时显示标签 | 默认关 |

### 可选文件（放在 DLL 同目录）

- `allowItems.json`：`{ "Knife": 1, "Flashlight": 2 }` — 物品的 TechType 名 → 槽位号（从 1 起），拾取时自动放到该槽。支持 `//` 和 `/* */` 注释。
- `customLabels.json`：`{ "<Keyboard>/minus": "-", "<Keyboard>/equals": "=" }` — 自定义标签文字。

## 评论区反馈："滚轮能到所有槽，快捷键只能选中 1~5"

这是**结构性**的，不是随机 bug：

| 输入 | 原版走的路径 | 覆盖范围 |
|---|---|---|
| 滚轮 | `uGUI_QuickSlots.HandleInput` → `QuickSlots.SlotNext()`，按 `binding.Length` 循环 | 本模组把 `binding` 加长到 N → **所有槽** |
| 数字键 | `uGUI_QuickSlots.HandleInput` 里遍历 `quickSlotButtons`——一个 **固定 5 个的 `static readonly` 数组** | 永远只有 1~5 |

所以 6 号以后的快捷键，上游完全靠另加的 `InputHandler.Update()` 轮询 Nautilus 注册的新 Button 来补。
这条路径在当前 Nautilus + 游戏版本上能不能通，取决于 Nautilus 的 `GameInputPatcher` 是否把
新 Button 的 `InputAction` 真正绑定上——**静态分析看不出断点**，上游也没有任何诊断信息。

本版做了三件事（见下一节），其中诊断日志会在启动时直接告诉我们答案。

## 与上游 3.2.0 的差异

| 项 | 上游 | 本版 |
|---|---|---|
| **快捷键兜底** | 只信 `GameInput.GetButtonDown(Nautilus Button)`，返回 false 就没反应 | 按钮确实没有绑定（`GameInput.GetBinding` 为空）时改用默认键 `Input.GetKeyDown`；有绑定则只信绑定，重映射不受影响 |
| **诊断日志** | 无 | 启动时打一行 `[input] extended keys with a binding: Slot6, Slot7, ...`，哪些键真正绑上了一目了然 |
| **输入保护** | `InputHandler.Update` 只判 `Inventory.main` | 加上原版同款的 `GetCanItemBeUsed()` / 序章 / 手持物品检查，PDA 打开或过场动画时不再误触 |
| **`allowItems.json` 读取** | **每次调用都读文件 + 正则 + JSON 反序列化**；`FirstEmpty` 对每个槽位调一次 → 拾取一个物品读 N 次文件 | 按文件修改时间缓存，文件没变不重读；解析失败只弹一次错误 |
| `binding` / `quickSlots` / `icons` 私有成员 | 直接 IL 写（上游用 publicized 程序集编译） | `PrivateAccess` + Harmony `AccessTools.FieldRef` |
| 反编译产物 | `((T)(ref v))`、`op_Implicit`、`BepInDependency` 丢参数、`Button` 类型歧义 | 全部归一化 |
| 死代码 | `PluginInfo.cs`（`PLUGIN_NAME = ""`、版本 `1.0.0.0`，从未被引用） | 删除 |
| **中文错字** | `快捷栁`（"栏"误作"栁"，贯穿 18 处） | `快捷栏` |

## 与 SlotExtender 的兼容

两者改的不是同一个东西：本模组改**玩家**的 `Inventory.quickSlots`，SlotExtender 改**载具**的
升级模块槽。原版 `QuickSlots.SlotKeyDown` 在载具内会被 `GetMode() != Normal` 挡住，所以
按 6 不会在驾驶时误切玩家快捷栏。

可能的冲突点在 **UI**：两者都在 `uGUI_QuickSlots.Init` 后画键位标签，驾驶载具时可能重叠或错位。
上游 `LabelUtil` 对海虾号有 `槽位 - 2` 的偏移处理，SlotExtender 加长槽位后这个偏移是否还对，
**需要实测**：驾驶海虾号 / 海蛾号时看一眼快捷栏标签。

## 目录

- `src/QuickSlotsPlus/`：源码、csproj、`assets/Localization/`
- `work/`：`package.py`；`original/` 是上游原包（不入库）
- `mod.json`：按《模组自描述文件 mod.json 规范 v1》填写的包内元数据，`package.py` 会一起打进 zip
- `screenshots/`：模组管理器里「已安装模组」页的实拍截图（`01-manager-installed.png`），同时作为 `cover`
