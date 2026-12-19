# De-Extinction

给 4546B 加回 **19 种"已灭绝"生物**：11 种小型可食用鱼、7 种大型不可食用生物、1 种利维坦级。
每种都有完整行为、偏好生态区、PDA 百科条目与生成规则。

> 依赖 **[ECCLibrary](../ECCLibrary/) ≥ 2.2.9** 与 **Nautilus ≥ 1.0.0.57**。本版不是纯反编译产物——
> 源码基线取自作者仓库 [32Kallies/SubnauticaMods](https://github.com/32Kallies/SubnauticaMods/tree/main/DeExtinction)
> 的 `main`（2.3.0），再把上游 **2.4.0** 成品 DLL 的差异合并进来，按真实游戏程序集重新编译。

## 安装

需要 BepInEx 5.4.23.x、Nautilus、ECCLibrary。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/DeExtinction/
├── DeExtinction.dll
├── Assets/deextinctionassets    # 56 MB 资源包，未改动
└── Localization/                # English.json + 简体中文
```

## Mods 选项

**选项 → Mods → De-Extinction 生物生成**（中文界面下显示中文）：

| 项 | 说明 |
|---|---|
| **蛋生成速率 (%)** | **新增**。0~300，默认 100=原始设定，50=蛋减半，0=完全不生成蛋 |
| 每种生物/蛋一个开关（29 个） | 关闭后不再生成该生物（或该蛋）的新个体 |

生物开关只阻止**新的**生成，已存在的个体不受影响；蛋生成速率只作用于**蛋**的概率，不改生物本身的生成。
两者都需要重启生效。

**汉化**：菜单位于中文环境时显示「De-Extinction 生物生成」，29 个开关的标签直接取自语言包里的中文名，
选项说明与「需重启」提示也已翻译。翻译走外置 `Localization/Chinese (Simplified).json`，
查不到时回退英文原文。

## 2.4.0 合并的改动（相对 2.3.x）

上游 2.4.0 把之前未完成的雪海生鲸补完为 **冰川海生鲸（Glacial Thalassacean）**，并调整了一批数值：

- **冰川海生鲸补完**：内部 ClassID 仍沿用 `SnowThalassacean` / `SnowThalassaceanEgg`（存档与资源兼容）。
  新增图标 `SnowThal_Item`、百科 `SnowThal_Ency` / `SnowThal_Popup`；蛋 3×3、孵化 2 秒，材质
  `color(0.8, 0.8, 0.8)` / `_SpecInt=1.4` / `_Shininess=6`。生成点：大礁石区 OpenShallow / OpenDeep
  概率 0.01；蛋：大礁石区 `GrandReef_CaveFloor` 概率 2。
- **三种海生鲸的生成点重排**：星辰海生鲸只保留草甸区（0.05 / 0.01）与沙丘区（0.01 / 0.01），
  大礁石区让给冰川海生鲸；星辰蛋只保留草甸 / 沙丘洞底（各 0.5），大礁石洞底让给冰川蛋（概率 2）。
- **修复碧玉海生鲸的蛋指向**：`JasperThalassacean.EggInfo` 原来错指向星辰蛋，现指向自己的
  `JasperThalassaceanEgg`。
- **小丑钳虾食物白名单**：从 8 项减到 5 项，移除三种"未发现蛋"（`StalkerEggUndiscovered`、
  `GasopodEggUndiscovered`、`RabbitrayEggUndiscovered`），只给已发现蛋挂自定义 `EcoTarget`。
- **食物数值**：熟滤球虫 `(5, 20)` → `(6, 20)`；熟花滤球虫 `(26, 18)` → `(12, 15)`。
- **行为 LOD**：大滑翔者新增 `(30, 80, 200)`；扭钢鳗 `(20, 100, 150)` → `(30, 120, 200)`。
- **雪地体色**：海生鲸雪地变体的 `ApplySNShaders` 高光强度 `0.4` → `5`，Fresnel `0.2` → `0.21`。
- **启动流程**：不再在 `Awake` 里直接 `CoroutineHost.StartCoroutine`，改为
  `WaitScreenHandler.RegisterEarlyAsyncLoadTask("De-Extinction", ...)`，串行执行
  `AddEcoTargetTypesToClownPincherFood` → `ModifyBloomPlankton`；`EcoTarget` 改用 `EnsureComponent`，
  精灵浮游生物（Bloom）改挂 `LimitAngularVelocity` 组件来控制角速度。
- **依赖版本**：Nautilus 最低版本 `1.0.0.56` → `1.0.0.57`；模组版本 `2.4.0`。
- **英文语言包**：141 → 146 条；新增冰川海生鲸 5 条（名称 / 蛋 / 提示 / 百科），修正
  `thallasaceans` 拼写，碧玉海生鲸百科首句改为 "Most specimens appear to inhabit..."。
- **资源包**：`deextinctionassets` 更新（57.9 MB → 59.1 MB，含冰川海生鲸图标与百科贴图）。

合并时 2.3.x 已修的 bug、Mods 选项汉化与蛋生成速率滑块均保留；旧版源码 `Plugin.cs` 里
`#if SN1` 未定义导致 `ModifyBloomPlankton` 从未被调用的问题，随 2.4.0 启动流程重写一并修正。

## 简体中文语言包

`Localization/Chinese (Simplified).json` 共 **151 条**：146 条覆盖上游 2.4.0 英文包的每一项
（生物名、蛋名、物品提示、熟食/腌制品、PDA 百科标题与长描述），另 5 条是选项界面文本。
生物名采用意译：

| 原名 | 中文 |
|---|---|
| Filtorb / Floral Filtorb | 滤球虫 / 花滤球虫 |
| Axetail | 斧尾鱼 |
| Jelly Spinner | 旋转水母 |
| Ribbon Ray | 缎带鳐 |
| Trianglefish | 三角鱼 |
| Ruby / Sapphire / Emerald / Amber / Citrine Clown Pincher | 红宝石 / 蓝宝石 / 翡翠 / 琥珀 / 黄水晶 小丑钳虾 |
| Stellar / Jasper / Glacial Thalassacean | 星辰 / 碧玉 / 冰川海生鲸 |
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

在 2.3.x / 2.4.0 源码里**没有找到无限繁殖逻辑**：

- 所有蛋都用 Nautilus 的 `EggTemplate`（单次孵化），不存在"孵化后再产蛋"的循环
- `SpawnDragonfliesAroundEscapePod` 有存档标记，全流程只生成 4 只蜻蜓
- `WaterParkCreatureData.canBreed = true` 是原版水族箱机制，只在水族箱内生效
- `ModifyBaseGameSpawns` 只调整了几种原版生物的生成率（甚至移除了水下群岛的骨鲨）

如果长局里仍看到鱼群异常增长，可以开 `Egg spawn rate` 调到 50 观察——蛋的生成概率是最可能的堆积源。

## 与上游 2.4.0 的差异

| 类别 | 上游 2.4.0 | 本版 |
|---|---|---|
| **抓取 NRE** | 见上，每次抓取必崩、载具永久卡死 | 修复 |
| **蛋生成速率** | 无选项 | 新增 0~300% 滑块 |
| **选项汉化** | 菜单名/提示硬编码英文 | 语言包驱动 |
| **简体中文** | 无 | 146 条正文翻译 + 5 条选项文本 |
| **publicized 访问** | `Creature.UpdateBehaviour`、`Creature.lastUpdateTime`、`Creature.lastAction`、`Vehicle.collisionModel` 直接访问（上游用 publicized 程序集编译） | `GameAccess` 缓存 `AccessTools` 委托 |
| **EscapePod 空补丁** | `[HarmonyPatch(nameof(EscapePod.Awake))]` 补丁体被注释，但 patch 仍注册 | 保留（`nameof` 改用字符串，私有方法） |
| **PluginInfo** | 由 `BepInEx.PluginInfoProps` NuGet 生成 | 手写常量 |
| **翻译辅助** | 无 | `Translate()` 用 `Language.main.Get`，未就绪时回退英文 key |

**没动的**：19 种生物的 prefab 构建、AI 组件、生成点数据（除上面列出的 2.4.0 调整）、PDA 百科、声音、
材质修饰器——全部原样保留，只做编译适配与重建。2.4.0 新增内容全部按上游成品 DLL 行为合并。

## 目录

- `src/DeExtinction/`：源码（作者 2.3.0 源码 + 2.4.0 差异合并）、csproj、`Localization/`
- `work/`：`package.py`；`original/` 是上游 2.4.0 原包，`new_decompiled/` 是 2.4.0 反编译参考（都不入库）
