# 原版扩展（背景友好） / Vanilla Expanded (Lore Friendly)

给《深海迷航》加入一批"符合背景设定"的基地与防御内容：科幻储物箱/储物柜/橱柜、便携式发电站、
（高级）太阳能板、警报器、钻井站、传送平台、三种自动炮塔（爆能 MK1 / 等离子 / 鱼雷）、
弹药补给站、三种炮塔弹药与"死神利维坦肉"食物。作者 Shaanig03（Nexus mod 2561），版本 1.0.1。

> 来源：反编译自上游 `VanillaExpandedLoreFriendly.dll` v1.0.1 成品 DLL，按真实游戏程序集
> （Assembly-CSharp + BepInEx 5.4.23 + Nautilus 1.0.0.56）重新编译。依赖 **BepInEx 5.4.23.x** 与
> **Nautilus**（`com.snmodding.nautilus`，硬依赖）。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/VanillaExpandedLoreFriendly/
├── VanillaExpandedLoreFriendly.dll
├── Assets/
│   ├── ve_assets              # 52 MB 原版资源包，未改动
│   ├── bright_red.png
│   └── dark_red.png
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json           # 仅作翻译键表，不注册进 Nautilus
└── LICENSE.txt
```

上游随包的 `HtmlAgilityPack.dll` 与 `Newtonsoft.Json.dll` 已移除：前者只用于已删除的在线 HUD，
后者改用游戏 `Subnautica_Data/Managed/Newtonsoft.Json.dll`（Nautilus 也依赖它）。
插件目录不再生成 `config.json` / `lang.json` / `recipes.json` / `all-ingame-recipe-ids.txt`。

## 玩法与参数

### Mods 选项（选项 → Mods → 原版扩展（背景友好））

配置文件：`BepInEx/config/VanillaExpandedLoreFriendly/config.json`（Nautilus `ConfigFile` 自动读写）。
中文界面显示中文标签与菜单标题；英文界面保持原文。

| 标签 | JSON 键 | 范围（步长） | 默认 | 说明 |
|---|---|---|---|---|
| 警报器音量 | `alarmSirenVolume` | 0 ~ 0.8（0.001，格式 `{0:F1}x`） | 0.5 | 警报器循环音效（`ve_alarm_siren_loop`）音量 |
| 炮塔开火音量 | `turretFireVolume` | 0 ~ 1（0.001，格式 `{0:F1}x`） | 0.5 | 三种炮塔开火音效音量 |
| 鱼雷爆炸音量 | `torpedoExplosionVolume` | 0 ~ 1（0.001，格式 `{0:F1}x`） | 0.5 | 鱼雷爆炸音效音量（每次随机 `explo1`/`explo2`） |
| 传送镜头震动 | `teleportCameraShake` | 开 / 关 | 开 | 传送时播放 4 强度、0.3 秒的镜头震动 |

### 高级配置（BepInEx cfg）

`BepInEx/config/VanillaExpandedLoreFriendly.cfg`，启动时读取一次（改后需重启）：

| 段 | 键 | 默认 | 范围 | 说明 |
|---|---|---|---|---|
| Keys | `SaveKey` | `F2` | KeyCode 名称 | 快速存档键 |
| Keys | `TurretConfigKey` | `T` | KeyCode 名称 | 打开炮塔配置面板（射线 1.2m 前、6m 内准星对准的炮塔） |
| Keys | `OnlineHudKey` | `O` | KeyCode 名称 | 打开"模组信息"面板（原在线 HUD） |
| Turrets | `InfiniteTurretAmmo` | `false` | bool | 开启后炮塔不消耗弹药（不扣电池电量、不销毁空弹） |
| Turrets | `TurretConsumesPower` | `true` | bool | 炮塔运行是否耗电 |
| Turrets | `TurretConsumePowerAmount` | `0.2` | 0 ~ 100 | 每座炮塔每秒耗电 |
| Turrets | `TurretPowerSearchRadius` | `250` | 0 ~ 1000 | 炮塔未接基地电网时搜索最近 `Base` 的半径（米） |
| Drilling Station | `DrillStationConsumesPower` | `true` | bool | 钻井站运行是否耗电 |
| Drilling Station | `DrillStationConsumePowerAmount` | `1` | 0 ~ 100 | 钻井站每秒耗电 |
| Drilling Station | `DrillStationPowerSearchRadius` | `250` | 0 ~ 1000 | 钻井站搜索最近 `Base` 电网的半径（米） |
| Portable Power Station | `PowerGenDelay` | `1` | 0.1 ~ 60 | 便携式发电站发电间隔（秒） |
| Portable Power Station | `PowerGenUnits` | `10` | 0 ~ 1000 | 每次最多从当前动力电池抽取并转化的电量 |
| Object Pools | `PoolSizeFxMuzzleSmoke` | `40` | 1 ~ 1000 | 枪口烟雾粒子池大小 |
| Object Pools | `PoolSizeFxPlasmaHit` | `18` | 1 ~ 1000 | 等离子命中特效池大小 |
| Object Pools | `PoolSizeBulletBlasterMK1` | `100` | 1 ~ 1000 | 爆能 MK1 子弹池大小 |
| Object Pools | `PoolSizeBulletPlasma` | `100` | 1 ~ 1000 | 等离子炮塔子弹池大小 |
| Object Pools | `PoolSizeBulletTorpedo` | `100` | 1 ~ 1000 | 鱼雷池大小 |
| Teleporter | `TeleporterPowerCost` | `15` | 0 ~ 1000 | 每次传送从当前传送平台电网扣除的电量 |
| Ammunition Supplier | `AmmunitionSupplierRange` | `250` | 0 ~ 1000 | 弹药补给站补给炮塔的半径（米） |
| Ammunition Supplier | `AmmunitionSupplierRefillAmount` | `2` | 0 ~ 100 | 每座炮塔补满到的弹药数量 |
| Resources | `DepositSizeMin` | `250` | 1 ~ 100000 | 每个矿藏随机资源储量下限 |
| Resources | `DepositSizeMax` | `3000` | 1 ~ 100000 | 每个矿藏随机资源储量上限 |

**代码内固定值（不开放配置）**：

- 钻井掉落间隔 `resourcesInfo.drillDropDuration`（秒）：盐 30；铜/金/石英/银/钛/硫 60；蓝晶石/铅/锂/磁铁矿/镍/铀晶体/离子晶体/氧化铝/钻石 120。
- 炮塔视野半径默认 100m、最大配置范围 1000m；索敌周期 0.5s；炮塔开火间隔：爆能 MK1 0.7s、等离子 0.3s、鱼雷 0.5s；开火角度容差 10°；子弹伤害 10、寿命 5s、速度 8000（鱼雷寿命 60s、速度 3000，命中爆炸伤害 50、半径 3.95m）。
- 便携式发电站内部储电上限 800；（高级）太阳能板储电上限 1275、最大工作深度 300m、发电系数 25/秒 × 光照与深度系数；钻井站资源搜索半径 7.2167m、内部储物 9×9；补给站储物 9×9。

### 基地建筑（制造器 / 建造器）

| 入口 ID（ClassID） | 名称 | 配方（Fabricator） | 解锁条件 | 分类 / 放置 | 参数 |
|---|---|---|---|---|---|
| `ve_scificrate` | 储物箱 | 钛 ×2 | 获得/解锁钛 | 室内模块 / 基地内地面 | 7×5=35 格；开关音效 `ve_crate_open` |
| `ve_locker` | 储物柜 | 钛 ×3 | 获得/解锁钛 | 室内模块 / 基地内地面 | 5×8=40 格；`ve_locker_open/close` |
| `ve_cabinet` | 橱柜 | 钛 ×8 | 获得/解锁钛 | 室内模块 / 基地内地面 | 9×9=81 格；`ve_cabinet_open/close` |
| `ve_portablegen` | 便携式发电站 | 钛 ×2 + 铜 ×2 | 获得/解锁铜 | 室内模块 / 基地内地面（不可放潜艇） | 1×2 格，只接受动力电池（Power Cell）；每 `PowerGenDelay` 秒从第一块有电电池抽 `PowerGenUnits` 电量充入内部电网（上限 800），面板显示电量百分比 |
| `ve_largesolarpanel` | （高级）太阳能板 | 钛锭 ×2 + 铜 ×12 + 石英 ×12 | 获得/解锁铜 | 室外模块 / 基地外地面 | 复制原版太阳能板深度曲线；最大深度 300m；上限 1275；悬停显示光照%、当前/最大电量 |
| `ve_alarmsiren` | 警报器 | 钛 ×1 + 铜 ×1 + 石英 ×1 | 获得/解锁铜 | 室内模块 / 仅天花板，放置距离 10m | 公开 `Alarming` 属性：开启发光/灯光/旋转并循环播放警报音；未建造完成自动关闭（需外部模组如基地攻击模组驱动） |
| `ve_telepad` | 传送平台 | 钛锭 ×1 + 计算机芯片 ×1 + 铜 ×2 + 离子晶体 ×2 | 扫描先驱者传送器（`PrecursorTeleporter`，TechType 4207） | 室内模块 / 基地内 | 2m 内可打开传送界面；需通电且已建成才能作为起点/终点；界面列出所有已建成且通电的传送平台，可改名；点击目标后 0.63s 传送到目标上方 +2.5m，扣除当前平台电网 `TeleporterPowerCost`（创造模式免费）；名称随存档保存 |
| `ve_drillingstation` | 钻井站 | 钛锭 ×4 + 铜 ×12 + 铅 ×4 | 铜 + 扫描 3 个 `ve_DrillingStationFragmentA` | 室外模块 / 仅基地外，放置距离 20m，不可贴建造物 | 9×9 格；需通电（基地电网 ≤250m）；每 1s 按当前随机矿石的间隔产出 1 个资源到内部储物，消耗 1 电/秒（可关）；矿藏储量 250~3000 按矿藏 UID 存档；在一座 `Drillable` 7.2m 内工作；显示浮动矿石模型并随供电抖动 |
| `ve_ammosupplier` | 弹药补给站 | 钛 ×4 + 铜 ×2 | 扫描 3 个 `ve_AmmunitionSupplierFragmentA` | 室内模块 / 基地内地面 | 9×9 格；只接受游戏物体名含 `ammo` 的弹药，其他物品退回背包并提示；需通电（只判断是否通电，不耗电）；每 1s 给半径 `AmmunitionSupplierRange` 内弹药不足 `AmmunitionSupplierRefillAmount` 的炮塔补齐对应弹药 |
| `ve_rifleturretmk1` | 爆能炮塔 MK1 | 钛 ×5 + 计算机芯片 ×1 | 扫描 3 个 `ve_RifleTurretMK1FragmentA` | 室外模块 / 基地外，放置距离 10m | 3×3 弹药仓（`turretblastermk1_ammo`，每发扣 1 电量）；射速 0.7s/发；2 枪口烟雾 + 2 子弹点 |
| `ve_plasmaturret` | 等离子炮塔 | 钛 ×8 + 计算机芯片 ×1 + 蓝晶石 ×2 | 扫描 3 个 `ve_PlasmaTurretMK1FragmentA` | 室外模块 / 基地外，放置距离 10m | 3×3 弹药仓（`turretplasma_ammo`，每发扣 1 电量）；射速 0.3s/发；命中生成等离子特效 |
| `ve_torpedoturret` | 鱼雷炮塔 | 钛锭 ×2 + 计算机芯片 ×1 + 铅 ×2 | 扫描 3 个 `ve_TorpedoTurretFragmentA` | 室外模块 / 基地外，放置距离 10m | 3×3 弹药仓（`turrettorpedo_ammo`，每发扣 1 电量）；射速 0.5s/发；8 联装鱼雷发射管显示；命中范围爆炸 |

**炮塔通用机制**：炮塔必须处于 `PowerStatus.Normal` 且已建成才会开火；每座炮塔 3×3 弹药仓只认对应弹药
TechType；默认 `targetNames` 为空（不索敌），需按 `T` 打开**炮塔配置**：设置瞄准范围（≤1000）与逗号分隔的
目标名称片段（如 `reaper, ghost, peep`，不区分大小写），可应用到当前炮塔或 100m 内所有炮塔；配置随存档
按 `PrefabIdentifier.Id` 保存。索敌每 0.5s 在视野球内找存活 `LiveMixin`，并做地形/遮挡射线校验。

### 物品与配方

| 入口 ID | 名称 | 配方 / 获取 | 制作位置 | 解锁 | 说明 |
|---|---|---|---|---|---|
| `turretblastermk1_ammo` | 弹药箱（爆能炮塔 MK1） | 钛 ×1 + 海藻种子簇（CreepvineSeedCluster）×1 → 4 个 | Fabricator → 资源 → 基础材料 | 解锁爆能炮塔 MK1 后 | 复制电池，容量 500，每发扣 1 |
| `turretplasma_ammo` | 弹药箱（等离子炮塔） | 钛 ×1 + JellyPlant(3010) ×2 → 4 个 | Fabricator → 资源 → 基础材料 | 解锁等离子炮塔后 | 容量 1000，每发扣 1 |
| `turrettorpedo_ammo` | 鱼雷（鱼雷炮塔） | 钛 ×1 + 海藻种子簇（CreepvineSeedCluster）×2 → 4 个 | Fabricator → 资源 → 基础材料 | 解锁鱼雷炮塔后 | 容量 50，每发扣 1，显示鱼雷模型 |
| `ve_reapermeat` | 死神利维坦肉 | 用刀切割死神利维坦尸体；尸体累计被切割 4 次后销毁 | — | 无蓝图（直接获得） | 背包 4×4，可食用（克隆营养块模板） |
| `ve_reapermeatcooked` | 烤死神利维坦肉 | 死神利维坦肉 ×1 | Fabricator → 生存 → 熟食 | 获得死神利维坦肉后 | 背包 4×4，`foodValue = 300` |

**碎片刷新**：炮塔与弹药补给站的 5 种碎片（`ve_RifleTurretMK1FragmentA`、`ve_PlasmaTurretMK1FragmentA`、
`ve_TorpedoTurretFragmentA`、`ve_AmmunitionSupplierFragmentA`）均生成在**水母蘑菇洞**的 4 个群系
（601 水母蘑菇、603 洞穴地面、604 洞穴沙地、612 废弃基地外部），每群系数量 1、概率 0.6，每次扫描 5 秒、需 3 个。
钻井站碎片 `ve_DrillingStationFragmentA` 生成在**蘑菇森林**（407 沙地、423 草地、410 洞穴地面），
每群系数量 1、概率 0.5，每次扫描 5 秒、需 3 个。

## 与上游 1.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **联网抓取 / 版本检测** | `OnlineDefs.IMain` 启动 5 秒后用 `UnityWebRequest` 请求 `https://github.com/Shaanig03/Modding/blob/main/Subnautica/VE_OnlineHUD`，用 **HtmlAgilityPack** 解析 HTML、用 **Newtonsoft.Json.Linq** 解析内嵌 JSON，取在线备注与 `online_version`；每 300 秒重复请求；解析 `{online_version:...}` 并与硬编码 `1.0.1` 比较，旧版会在屏幕弹通知并打印日志 | **完全移除**。删除 `OnlineDefs`、`onlineHUDEnabled` 与对应协程、`UnityWebRequest` 引用、`HtmlAgilityPack` 引用与随包 DLL；在线 HUD 改名"模组信息（Mod Info）"，只显示本地版本号与离线提示；Nexus 模组页 / 报告 Bug / Patreon 三个按钮保留，仅在玩家点击时用 `Process.Start` 打开。**功能缺失**：不再显示 GitHub 在线备注，也不再检测/通知新版本 |
| **配置** | 首次启动在插件目录写 `config.json`（Newtonsoft）、`lang.json`、`recipes.json`，并 dump 全部 TechType 到 `all-ingame-recipe-ids.txt`；启动时读回 | 删除上述 4 个运行时文件及其读写逻辑。高级可调项改为 BepInEx cfg（`BepInEx/config/VanillaExpandedLoreFriendly.cfg`，`Config.cs` 的 `Bind()`，带说明与范围）；配方固定为代码默认 `Recipes`；文案改用 `language/*.json`。**旧插件目录配置文件不再读取** |
| **依赖 DLL** | 随包 `HtmlAgilityPack.dll`（0.17 MB）+ `Newtonsoft.Json.dll`（0.7 MB） | 不再随包分发，均不打包；Newtonsoft 引用游戏 `Managed/Newtonsoft.Json.dll`。插件目录只有 DLL + Assets + language + LICENSE |
| **日志** | 启动 `LogDebug("mod has loaded")`；在线 HUD 网络错误 LogError、解析通知、在线更新提示刷屏 | 移除 `Plugin.Log` 与全部在线日志；仅在 `Awake` 保留 1 条 `LogInfo("Vanilla Expanded (Lore Friendly) loaded")`，错误路径保留 `LogError` |
| **publicized 访问** | 直接用 publicized 程序集访问 `PowerRelay.powerStatus/constructable/lastCanConnect`、`UniqueIdentifier.id`、`Pickupable.inventoryItem`、`FMOD_CustomEmitter.evt/_playing`、`SkyApplier.environmentSky/ApplySkybox`、`PowerFX.vfxVisible`、`MainCameraControl.UpdateCamShake`、`GameModeUtils.currentGameMode`、`uGUI_InputGroup.LockMovement` 等 | 改用公开 API（`GetPowerStatus()`、`Id`、`GetTechType()`、`GetEventInstance()`、`playing`、`InspectorEnvironmentSky`、`SetCustomSky()`、`GetGameMode()`、`FPSInputModule.current.lockMovement`）与 `GameAccess.cs` 缓存委托/字段（`UpdateCamShake`、`PowerRelay.constructable/lastCanConnect`）；`ParseKey` 解析按键并回退默认键 |
| **炮塔射速 bug** | 创建鱼雷炮塔后误写 `turretPlasma.fireDelay = 0.5f`，覆盖了等离子炮塔先前设的 0.3s，鱼雷炮塔保持默认 0.5s | 改为 `turretTorpedo.fireDelay = 0.5f`：等离子 **0.5s → 0.3s**（恢复前文意图），鱼雷仍 0.5s，爆能 MK1 仍 0.7s |
| **钻井掉落表越界** | `SelectRandomDropItem` 直接 `resourcesInfo[key]`，矿藏含表外资源时 KeyNotFoundException | `TryGetValue`，缺失时回退 60s |
| **性能** | 无电/无基地时：炮塔每 0.5s、钻井站每 1s 调用 `FindObjectsOfType<Base>()`；炮塔空弹药时每 0.5s 重建空列表；钻井站找电网时每找到一次泄漏 1 个空 `GameObject`；显示矿石每次泄漏 1 个 `oreHolder`；`TargetingCore` 每帧空 `Update` | 最近基地搜索限流为 **5s 一次**（首次立即）；炮塔仅在储物非空时补扫；删除空对象泄漏与空 `Update` |
| **健壮性** | `Harmony.CreateAndPatchAll` 无 try/catch，任一补丁失败整个插件不加载 | 包进 try/catch 并 `LogError`；`Localization` 读取失败只警告并回退英文 |
| **汉化** | 全部英文硬编码在 `Lang.cs` 与 Nautilus 选项里；`lang.json` 可被玩家改写 | 新增 `language/Chinese (Simplified).json`（103 条，key 与 `English.json` 完全一致）+ `Localization.cs`：当前语言为中文时翻译 `Vars.lang`、选项标签/标题（`Patches/OptionsLocalization.cs` 的 `AddHeading`/`AddToggleOption`/`AddSliderOption`/`AssignTooltip` 前缀/后缀）以及 TechType 名称/提示（按 ClassID / `Tooltip_ClassID` 注册给 Nautilus）；`English.json` 仅作键表不注册。修正 `accquired` 等英文拼写 |
| **死代码** | `VanillaExpandedLoreFriendly.Converters.Dictionary_V3ResourceDepositJSON`、`JsonDefs`（无任何引用） | 删除 |

**没动的**：

- 资源包 `ve_assets` 与两张警报贴图（原样未改）；全部建筑/物品 ID、配方、解锁条件、刷点表、伤害与特效数值。
- `TurretBullet` 速度按 `Time.deltaTime` 缩放的写法、`TargetingCore.SearchTarget` 每次无目标时 0.5s 的
  `OverlapSphere` 搜索、`UITeleporter` 的 Exit 按钮重复监听（`Close` 幂等，无副作用）、储物箱关闭使用开启音效等上游细节。
- 英文界面下上游碎片显示名为原始 TechType 字符串；中文界面补充了碎片类名翻译。

## 目录

- `src/VanillaExpandedLoreFriendly/`：源码、csproj、`language/`
  - `Config.cs`：BepInEx cfg 高级选项；`InGameConfig.cs`：Nautilus Mods 页 4 项
  - `Localization.cs` + `Patches/OptionsLocalization.cs`：语言文件加载、Nautilus 中文行与选项界面翻译
  - `Registries.cs` / `VEMethods.cs` / `Recipes.cs`：注册、配方、预制体工厂
  - `VESaveData.cs` / `VESavedVars.cs` / `DrillingStationDefs.cs`：存档与钻井站
  - `VanillaExpandedLoreFriendly.Buildables/`：炮塔、警报器、太阳能板、便携发电站、传送平台、钻井站、储物等 MonoBehaviour
  - `VanillaExpandedLoreFriendly.UI/`：炮塔配置、传送界面、模组信息面板
  - `GameAccess.cs`：publicized 成员的 Harmony 访问封装
- `work/`：`package.py`；`original/`（上游原包，含 52 MB 资源包与内层 zip，不入库）；`decompiled/`（不入库）
