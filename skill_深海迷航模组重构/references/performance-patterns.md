# 性能反模式清单

拿到源码后按这张表扫一遍。**用户说"只调 bug 和性能"时，这就是改动范围的依据。**

## 每帧（最优先）

| 模式 | 案例 | 修法 |
|---|---|---|
| **空的 Harmony 后缀**挂在热方法上 | MoreChipSlots：`Player.Update` 上一个空 Postfix，每帧白跑一次调度 | 删 |
| **后缀调用一个永远空转的类** | MoreChipSlots：`uGUI_PDA.OpenTab/OnClosePDA` 后缀调 `ChipTabVisibility.SetVisible`，但 `_tracked` 从没 `Register` 过 | 删 |
| **每帧 NRE** | SubnauticaMap：`Controller.Update()` 里 `GetBiome()` 返回 null 直接 `.ToUpper()`，鼠标停在地图边缘就刷 | 判空 |
| **每帧读文件 + 正则 + JSON** | QuickSlotsPlus `allowItems.json` 每次调用重读，`FirstEmpty` **每槽调一次** | 按文件 `LastWriteTimeUtc` 缓存 |
| **热路径反射不缓存** | EasyCraft：`Constructable.Construct` 每帧 4 次 `GetField/GetMethod`，`GhostCraft` 每次 6 次 | `Reflection` 静态缓存 + `Validate()` |
| **每帧字符串拼接查绑定** | QuickSlotsPlus 兜底：每帧每槽 `GameInput.GetBinding` | `BindingState` 缓存，只在 `Initialize` / `TryBind` 后刷新 |
| **每帧 `FindObjectsOfType` / `GameObject.Find`** | `GameObject.Find` 是全场景扫描 | 一次性调用可留（`AssignSlotIcon` ×10），每帧必删 |
| **`ItemsContainer.isAllowedToAdd` 里推消息** | 该委托每帧轮询，推 HUD 会刷屏 `(x5245)` | 不要在里面推 |

## 启动 / 加载

| 模式 | 案例 | 修法 |
|---|---|---|
| **静态构造里全场景扫描** | MoreChipSlots：`ModInfo` 静态构造 `GameObject.Find("Chip9")`，结果 `TestObject` 无人用 | 删（静态构造抛异常会让整个类型永久不可用） |
| **日志噪音** | 每次进游戏 `Defining slot` ×10 + `already exists` ×10 警告（Awake 和 Postfix 做同一件事） | 降 Debug |
| **重复计算** | `RadialCell.Create` 递归到根，每个图标重算父节点 | 打开菜单时一次，几百次 × 几微秒，**不值得优化**，别动 |

## 死代码（删前 `grep -rn` 确认无引用）

| 类型 | 案例 |
|---|---|
| 作者的调试工具 | MoreChipSlots `TestUIPosition`（按方向键调 UI 位置）、`KeyCodeUtils` |
| 从未被引用的公共库类 | RadialTabs `Common/` 下 8 个类；SnapBuilder 没用的扩展方法 |
| 未使用的 `PluginInfo.cs`（`PLUGIN_NAME = ""`） | QuickSlotsPlus |
| 空方法 | MoreChipSlots `SetSlotPosition` |
| 注释掉实现但补丁仍注册 | SnapBuilder `EscapePodPatches`（`nameof(EscapePod.Awake)` 补丁体是注释）——**保留**（最小改动，一次 Awake 调用开销可忽略） |
| 未完成的占位生物 | DeExtinction `SnowThalassacean`：有 prefab 无生成点，语言条目 `"???"`，在 Mods 里显示成"???"开关——从选项里过滤掉 |

## 反射的正确姿势

| 频率 | 方式 |
|---|---|
| 每帧 | `AccessTools.FieldRef`（编译成委托，和直接字段访问一样快） |
| 每次 UI 操作 | 缓存 `FieldInfo`/`MethodInfo` + `GetValue`/`Invoke` |
| 启动一次 | 普通 `AccessTools.Field` 反射，读一次缓存值 |

## 判定原则

- **一次性开销**（进游戏时 10 次 `GameObject.Find`、打开菜单时几百次递归）：**不动**，改了风险大于收益，在 README"没动的"段落说明。
- **每帧 / 每次调用 / 每帧轮询里**：必改。
- **改了会在 README 列出**：现象 → 根因 → 改法，和"没动的及为什么"。

## 日志排查命令

```bash
# 每帧异常：同一行重复出现
grep -c "Controller.Update\|GetBiome" LogOutput.log

# GC 与实体堆积（Heartbeat 每 60 秒一行）
grep "Heartbeat CSV" LogOutput.log | tail -5    # 看 GCCount 是否稳定、CellManager MB 是否随时间暴涨
```

`GCCount` 稳定、`CellManager MB` 随玩家移动缓慢增长 = 正常加载；两者随时间**单调暴涨**才是实体堆积。
