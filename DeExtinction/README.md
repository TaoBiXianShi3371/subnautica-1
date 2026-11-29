# De-Extinction

给 4546B 加回 **19 种"已灭绝"生物**：11 种小型可食用鱼、7 种大型不可食用生物、1 种利维坦级。
每种都有完整行为、偏好生态区、PDA 百科条目与生成规则。

> 依赖 **[ECCLibrary](../ECCLibrary/) ≥ 2.2.9** 与 **Nautilus**。本版不是反编译产物——
> 源码取自作者仓库 [32Kallies/SubnauticaMods](https://github.com/32Kallies/SubnauticaMods/tree/main/DeExtinction)
> 的 `main`（csproj 版本 **2.3.0**，与发布的 DLL 同版本），按真实游戏程序集重新编译。

## 安装

需要 BepInEx 5.4.23.x、Nautilus、ECCLibrary。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/DeExtinction/
├── DeExtinction.dll
├── Assets/deextinctionassets    # 55 MB 资源包，未改动
└── Localization/                # English.json + 简体中文
```

## Mods 选项

**选项 → Mods → De-Extinction 生物生成**（中文界面下显示中文）：

| 项 | 说明 |
|---|---|
| **蛋生成速率 (%)** | **新增**。0~300，默认 100=原始设定，50=蛋减半，0=完全不生成蛋 |
| 每种生物一个开关（18 个） | 关闭后不再生成该生物的新个体 |

生物开关只阻止**新的**生成，已存在的个体不受影响；蛋生成速率只作用于**蛋**的概率，不改生物本身的生成。
两者都需要重启生效。

**汉化**：菜单位于中文环境时显示「De-Extinction 生物生成」，19 个开关的标签直接取自语言包里的中文生物名，
选项说明与「需重启」提示也已翻译。翻译走外置 `Localization/Chinese (Simplified).json`，
查不到时回退英文原文。

## Mods 里的「???」是什么

上游包里还有一只**未完成的雪海生鲸**（`SnowThalassacean`）：prefab 注册了，但**没有蛋、没有生成点**，
语言条目就是占位的 `"???"`，源码里还留着作者自己的 `// MUST CHANGE` 注释（百科也借用碧玉海生鲸的）。
它只会在 Mods 列表里多出一个「???」开关，而那开关**没有任何作用**——`CollectCreatures` 遍历所有 prefab
属性时把它一起收了进去。

本版把它从生成选项里过滤掉（控制台仍可 `spawn SnowThalassacean`，中文名「雪海生鲸（未完成）」）。
如果以后作者补完这只生物，删掉 `CreatureSpawnsToggler.CollectCreatures` 里那一行 `continue` 即可。

## 简体中文语言包

`Localization/Chinese (Simplified).json` 共 **146 条**：141 条覆盖上游英文包的每一项（生物名、
物品提示、熟食/腌制品、PDA 百科标题与长描述），另 5 条是选项界面文本。生物名采用意译：

| 原名 | 中文 |
|---|---|
| Filtorb / Floral Filtorb | 滤球虫 / 花滤球虫 |
| Axetail | 斧尾鱼 |
| Jelly Spinner | 旋转水母 |
| Ribbon Ray | 缎带鳐 |
| Trianglefish | 三角鱼 |
| Ruby / Sapphire / Emerald / Amber / Citrine Clown Pincher | 红宝石 / 蓝宝石 / 翡翠 / 琥珀 / 黄水晶 小丑钳虾 |
| Stellar / Jasper Thalassacean | 星辰 / 碧玉海生鲸 |
| Grand Glider | 大滑翔者 |
| Twisteel | 扭钢鳗 |
| Gulper Leviathan | 吞咽者利维坦 |
| Dragonfly | 蜻蜓 |
| Pyrambassis | 金字塔虫 |

## 修掉的 bug：吞咽者利维坦抓取载具

**这是本模组自身的 bug，与 ECCLibrary 重构无关。**

`Mono/GulperBehaviour.cs` 的 `GrabVehicle` 里，碰撞模型那段读的是 `_heldVehicle`，而
`_heldVehicle = vehicle` 在下面十几行之后才执行：

```csharp
vehicle.GetComponent<Rigidbody>().isKinematic = true;   // 载具冻住
if (_heldVehicle.collisionModel != null)                // ← 此时 _heldVehicle 还是 null
...
_heldVehicle = vehicle;                                 // ← 原本在这里才赋值
```

第一次被抓取时 `_heldVehicle` 必然是 null → `NullReferenceException`。异常从
`GulperMeleeAttackMouth.OnTouch` 经 ECC 的 `SetOnTouchCallbackDelayed` 反射抛出
（日志里表现为 `TargetInvocationException`），方法后半段全部跳过：

- `_heldVehicle` / `_heldVehicleType` 没赋值 → `Update` 里的兜底释放逻辑判断不到
- 抓取音效、镜头震动、载具位姿插值全部没执行 → **镜头不会转向利维坦的嘴**
- `ReleaseVehicle` 从未被安排 → 载具的 `Rigidbody.isKinematic` 永远是 `true` → **潜艇永久无法移动**

修复：方法开头先赋值 `_heldVehicle` / `_heldVehicleType`，碰撞模型改用传入的 `vehicle` 访问，
并对 `Rigidbody`、`_voice.emitter` 加了判空。

**旧存档里已经卡住的载具**：修复后仍卡着的话，用控制台 `entreset` 重置载具，或靠近同一只利维坦让它
再抓一次（这次会正常释放）。

## 关于"鱼越玩越多导致掉帧"

在 2.3.0 源码里**没有找到无限繁殖逻辑**：

- 所有蛋都用 Nautilus 的 `EggTemplate`（单次孵化），不存在"孵化后再产蛋"的循环
- `SpawnDragonfliesAroundEscapePod` 有存档标记，全流程只生成 4 只蜻蜓
- `WaterParkCreatureData.canBreed = true` 是原版水族箱机制，只在水族箱内生效
- `ModifyBaseGameSpawns` 只调整了几种原版生物的生成率（甚至移除了水下群岛的骨鲨）

你这次运行的日志里 `Heartbeat CSV` 的 `GCCount` 稳定在 226~227，`CellManager MB` 随玩家移动
缓慢增长（正常加载，不是实体堆积）。如果你在长局里仍看到鱼群异常增长，可以开
`Egg spawn rate` 调到 50 观察——蛋的生成概率是最可能的堆积源。

## 与上游 2.3.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **抓取 NRE** | 见上，每次抓取必崩、载具永久卡死 | 修复 |
| **蛋生成速率** | 无选项 | 新增 0~300% 滑块 |
| **选项汉化** | 菜单名/提示硬编码英文 | 语言包驱动 |
| **简体中文** | 无 | 146 条完整翻译 |
| **publicized 访问** | `Creature.UpdateBehaviour`、`Creature.lastUpdateTime`、`Creature.lastAction`、`Vehicle.collisionModel` 直接访问（上游用 publicized 程序集编译） | `GameAccess` 缓存 `AccessTools` 委托 |
| **EscapePod 空补丁** | `[HarmonyPatch(nameof(EscapePod.Awake))]` 补丁体被注释，但 patch 仍注册 | 保留（`nameof` 改用字符串，私有方法） |
| **PluginInfo** | 由 `BepInEx.PluginInfoProps` NuGet 生成 | 手写常量 |

**没动的**：19 种生物的 prefab 构建、AI 组件、生成点数据、PDA 百科、声音、材质修饰器——
全部原样保留，只做编译适配。

## 目录

- `src/DeExtinction/`：源码（来自作者仓库）、csproj、`Localization/`
- `work/`：`package.py`；`ghsrc/` 是拉取的源码快照，`original/` 是上游原包（都不入库）
