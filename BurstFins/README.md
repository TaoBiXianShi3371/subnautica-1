# Burst Fins（爆发脚蹼）

为《深海迷航》添加一件脚蹼装备「爆发脚蹼（Burst Fins）」：装备后获得常驻游泳/行走加速，按激活键可短时间爆发冲刺，松开（或再次按键）后消耗图标能量，能量耗尽自动结束，约 5 秒回满。

> 来源：反编译自 Nexus 成品 `BurstFins-1950-1-0-0-1733448293.zip` 内的 `Plugins/BurstFins/BurstFins.dll`，按当前真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus` / 重构版 `EquippableItemIcons`）重新编译。
> 作者 **EldritchCarMaker**；插件 GUID `EldritchCarMaker.BurstFins`；程序集 `BurstFins.dll`；版本 **1.0.1**。
> （Nexus 包文件名标注 1.0.0，但 DLL 内 `[BepInPlugin]` 实际版本为 `1.0.1`、原 `AssemblyVersion` 为 `1.0.0.0`；本版三处统一为 `1.0.1`。）

## 安装

前置：
- **BepInEx 5.4.23.x**
- **Nautilus**（`com.snmodding.nautilus`，硬依赖）
- **Equippable Item Icons**（`EldritchCarMaker.EquippableItemIcons`，硬依赖，需 **1.4.1 重构版**）
  - 原因：上游 2024 年的旧版 `EquippableItemIcons.dll` 与 `BurstFins.dll` 都引用当前游戏已移除的 `Atlas.Sprite`，旧 DLL 在当前游戏 + Nautilus 1.0.0-pre.56 下会 `TypeLoadException`。

解压到 `BepInEx/plugins/`，目录为 `BurstFins`：

```
BepInEx/plugins/BurstFins/
├── BurstFins.dll
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

- 上游压缩包内的 `Plugins/BurstFins/` 包裹层已拉平为 `BepInEx/plugins/BurstFins/`；旧目录若装在别处请删除，避免同一插件加载两次。
- 上游 `Assets/` 为空目录，本版不包含；无图标资源文件（复用原版超级滑翔脚蹼图标）。
- 插件目录内没有配置文件；配置在 `BepInEx/config/BurstFins/config.json`。

## 玩法与参数

- **物品**：
  - 物品 ID / ClassID：`BurstFinsItem`（`TechType` 名 `BurstFinsItem`）
  - 显示名：`Burst Fins` / 简体中文 `爆发脚蹼`
  - 描述：`Allows a short burst of speed before going on cooldown` / `可短时间爆发冲刺加速，之后进入冷却。`
  - 图标：复用原版 `TechType.UltraGlideFins`（805，超级滑翔脚蹼）的 `SpriteManager.Get` 精灵。
  - 预制体：`CloneTemplate(prefab.Info, TechType.UltraGlideFins)`，即克隆超级滑翔脚蹼的外观/拾取/装备组件。
  - 装备槽：**脚蹼（`EquipmentType.Foots`，值 5）**。
- **解锁**：`SetUnlock(TechType.UltraGlideFins, 1)`——扫描 **1 个超级滑翔脚蹼（`UltraGlideFins`，805）碎片**后解锁蓝图（走 `KnownTech` / 扫描解锁表）。
- **PDA 分类**：**Personal → Equipment**（`TechGroup.Personal`=2 / `TechCategory.Equipment`=6）。
- **制作位置与配方**：**制造机（Fabricator）→ Personal → Equipment**（`CraftTree.Type.Fabricator`，`StepsToFabricatorTab = { "Personal", "Equipment" }`），产出 1 个：

  | 材料 | TechType | 数量 |
  |---|---|---|
  | 铀晶矿（Uraninite Crystal） | `UraniniteCrystal`（63） | 3 |
  | 玩具车（Toy Car） | `ToyCar`（1828） | 1 |
  | 超级滑翔脚蹼（Ultra Glide Fins） | `UltraGlideFins`（805） | 1 |

- **使用**：
  1. 把爆发脚蹼装备到脚蹼槽；屏幕 HUD 会出现一个专用图标（由 Equippable Item Icons 的 `ActivatedEquippableItem("BurstFinsIcon", …)` 创建，`equipmentType = Foots`）。
  2. 按下激活键使用（默认 **F**，`KeyCode` 102）。`Held` 默认开启（`true`）：
     - `Held = true`：`ActivationType.Held`，**按住**按键时发动冲刺，松开即停。
     - `Held = false`：`ActivationType.Toggle`，**按一下**开启冲刺，再按一下关闭。
  3. 能量：由 Equippable Item Icons 提供。`MaxCharge = 100`（默认），`DrainRate = 20/s`（本模组设定）→ 持续按住最多 **5 秒**；`ChargeRate = 20/s`（默认）→ 从空到满约 **5 秒**；能量降到 0 自动结束冲刺。
- **速度加成**（全部为 Harmony 后缀，仅在 `BurstFinsMono` 存在时生效）：
  - 已装备、未激活（被动）：`UnderwaterMotor.AlterMaxSpeed` 结果 `+2.5`；`GroundMotor.MaxSpeedInDirection` 结果 `+2.5`。
  - 冲刺激活中：
    - `UnderwaterMotor.AlterMaxSpeed`：`(__result + 2.5) × 2`（先加被动 2.5 再翻倍）。
    - `GroundMotor.MaxSpeedInDirection`：`__result × 2`（注意：此分支**不加** 2.5，与水下分支不一致，上游原样保留）。
    - `UnderwaterMotor.UpdateMove` 后缀：返回速度向量 `× 1.025`，写回 `rb.velocity`、`UnderwaterMotor.vel` 与 `__result`（激活期间每帧额外加速 2.5%，即速度雪球）。
- **配置项**（Nautilus `ConfigFile` 属性选项，保存于 `BepInEx/config/BurstFins/config.json`）：

  | 界面标签（英 / 中） | cfg 键 | 类型 | 默认值 | 说明 |
  |---|---|---|---|---|
  | `BurstFinsKey` / `爆发脚蹼按键` | `BurstFinsKey` | `KeyCode`（JSON 字符串，如 `"F"`） | `F`（102） | 装备爆发脚蹼时的激活键。**当前 Nautilus 1.0.0-pre.56 已移除 `ModKeybindOption`，Mods 页不会生成此项**（`OptionsMenuBuilder` 只记 `Failed to add ModKeybindOption …` 警告），需手动编辑 `config.json` 修改；改后需重新进入游戏/重建图标生效。 |
  | `Held` / `按住激活` | `HeldKey` | `bool` 开关 | `true` | Mods 页可见。开启 = 按住按键冲刺，松开停止（`ActivationType.Held`）；关闭 = 按一下开启 / 再按一下关闭（`ActivationType.Toggle`）。tooltip：`Toggles whether the activation key should be pressed or held to use the fins` / `开启：按住按键才发动冲刺；关闭：按一下开启、再按一下关闭`（当前 Nautilus 的 `ModToggleOption.Create(id,label,value)` 不带 tooltip 参数，属性上的 tooltip 不会显示，译文仍保留在语言文件里）。 |

  - 菜单标题：`BurstFins`（上游 `[Menu("BurstFins")]` 原样保留），中文显示为 `爆发脚蹼`。
  - `BurstFinsKey` / `HeldKey` 只在创建 HUD 图标时读取一次，改配置后需重启/重进存档才能完整生效。

## 修掉的 bug / 清理

### 1. 游戏 API 变更：`Atlas.Sprite` 已从当前游戏移除（上游 DLL 直接无法加载）

上游编译目标为旧版 `Assembly-CSharp`，`SpriteManager.Get(TechType)` 返回 `Atlas.Sprite`，并利用其可写的 `size` 字段做「镜像图标」hack：

```csharp
// 上游 BurstFinsItem.GetItemSprite()
Sprite val = sprite;
val.size = new Vector2(0f - val.size.x, val.size.y);   // 原地翻转共享缓存精灵

// 上游 BurstFinsMono.Awake()
Sprite val = SpriteManager.Get((TechType)805);
val.size = new Vector2(0f - val.size.x, val.size.y);   // 又翻回来
```

当前游戏里 `Atlas.Sprite` 类型已不存在（`SpriteManager.Get` 返回 `UnityEngine.Sprite`），旧 DLL 运行时会因找不到类型而全盘失效；而且 `SpriteManager.Get` 返回的是图集里的**共享精灵**，`GetItemSprite()` 翻转的是原版超级滑翔脚蹼自己的图标，随后 `Awake()` 又翻回去（净效果为 0，但中途把原版图标改歪了）。

本版改用 `UnityEngine.Sprite`：`GetItemSprite()` / `Awake()` 直接使用 `SpriteManager.Get(TechType.UltraGlideFins)`，不再改动任何精灵。最终画面与上游稳态一致（上游两次翻转互相抵消），且不会再污染原版超级滑翔脚蹼图标。同时在 `GetItemSprite()` 增加了一次空值重试（防 `SpriteManager` 尚未初始化时取到 null）。

### 2. 热路径每次调用 `GetComponent<BurstFinsMono>()`

上游三个速度补丁每次触发都执行 `((Component)Player.main).GetComponent<BurstFinsMono>()`；其中 `UnderwaterMotor.AlterMaxSpeed` 与 `UnderwaterMotor.UpdateMove` 在玩家游泳时**每帧**执行，等于每帧多次 `GetComponent` + 未判空 `Player.main`。

本版在 `BurstFinsMono.Awake` 缓存 `Instance`、`OnDestroy` 清空，补丁直接读 `BurstFinsMono.Instance`（带 Unity 空检查），行为不变，去掉每帧组件查找与 `Player.main` 空引用风险。

### 3. 补丁与注册加固

- 上游 3 个补丁方法（`PlayerPatch.Postfix`、`GroundMotorPatches.Postfix`、`UnderWaterMotorPatches.Postfix`）未标 `[HarmonyPostfix]`、仅靠方法名约定；本版全部显式标注 `[HarmonyPostfix]`，避免 Harmony 版本差异导致静默不生效。
- `new Harmony(...).PatchAll(...)` 与 `BurstFinsItem.Patch()` 各自包 `try/catch`，失败只记错误日志，不再拖垮插件。
- 补上 `[BepInDependency("com.snmodding.nautilus")]`、`[BepInDependency("EldritchCarMaker.EquippableItemIcons")]`、`[BepInProcess("Subnautica.exe")]`；上游没有声明任何前置依赖。
- `UpdateMove` 后缀写 `rb.velocity` 前判空 `__instance.rb`。

### 4. 日志清理（无版本检测逻辑）

- 删掉上游 Awake 的两条启动日志 `Patching EldritchCarMaker_BurstFins` 与 `Patched successfully!`，仅保留一行 `Burst Fins loaded.`；失败路径记 `LogError`。
- 上游**没有**版本检测/版本比对逻辑（只有上述两条启动日志），无相关代码可删。
- 选项本地化首次加载语言文件时记一行 `Loaded <语言> options text (N entries)`（便于确认汉化生效，每语言一次）。

### 5. 简体中文本地化

- 新增 `language/Chinese (Simplified).json` 与 `language/English.json`（键完全一致，7 条）：
  - 物品：`BurstFinsItem` → 爆发脚蹼；`Tooltip_BurstFinsItem` → 可短时间爆发冲刺加速，之后进入冷却。
  - 选项：`BurstFins` → 爆发脚蹼；`Burst Fins Key` → 爆发脚蹼按键；`Held` → 按住激活；两条 tooltip 全文翻译。
- 非英文语言文件通过 `LanguageHandler.RegisterLocalization` 注册（物品名/描述进游戏语言表）；**`English.json` 不注册**，只作键表，避免覆盖 Nautilus 已写入的英文行/中文 TechType 行。
- Mods 选项界面由 `language/<当前语言>.json` + Harmony 前缀（`AddHeading` / `AddToggleOption` 标签）与后缀（`uGUI_Controls.AssignTooltip` 改 `MenuTooltip.key`）翻译，只替换语言文件里存在的字符串，不影响其他模组；英文环境自动回退英文原句。

## 与上游 1.0.1 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **可编译性 / 运行** | 依赖旧版 `Atlas.Sprite`（当前游戏已删除），旧 DLL 无法在当前游戏加载 | 改用 `UnityEngine.Sprite`，按当前游戏 + Nautilus 1.0.0-pre.56 重新编译 |
| **图标翻转 hack** | `GetItemSprite()` 与 `Awake()` 两次原地翻转共享缓存的 `Atlas.Sprite.size.x`（净效果为 0，中途改动原版超级滑翔脚蹼图标） | 删除翻转与共享精灵修改，直接使用 `SpriteManager.Get(TechType.UltraGlideFins)`；`GetItemSprite()` 增加 null 重试 |
| **性能** | 3 个速度补丁每次调用 `Player.main.GetComponent<BurstFinsMono>()`（`AlterMaxSpeed`/`UpdateMove` 每帧） | 缓存 `BurstFinsMono.Instance`（`Awake` 赋值 / `OnDestroy` 清空），零每帧组件查找 |
| **空引用防护** | 直接访问 `Player.main` / `__instance.rb` | 判空 `BurstFinsMono.Instance`、`hudItemIcon`、`__instance.rb` |
| **Harmony 与初始化** | `PatchAll` 无 try/catch；3 个补丁无 `[HarmonyPostfix]`；无 `BepInDependency` | 显式 `[HarmonyPostfix]`；`PatchAll` 与 `BurstFinsItem.Patch()` 各自 try/catch；声明 Nautilus + Equippable Item Icons 硬依赖与 `BepInProcess` |
| **日志** | Awake 两条 `LogInfo` | 一条 `Burst Fins loaded.` + 错误日志；无版本检测逻辑（上游没有） |
| **本地化** | 无语言文件、无中文 | `language/English.json`（键表，不注册）+ `language/Chinese (Simplified).json`；新增 `Localization` 与 3 个选项翻译补丁类 |
| **版本号** | DLL `[BepInPlugin]` 1.0.1、AssemblyVersion 1.0.0.0；Nexus 包名 1.0.0 | 插件 / csproj / AssemblyVersion / package.py 统一 `1.0.1` |
| **配置** | `[Menu("BurstFins")]` + `BurstFinsKey`/`HeldKey` | 字段名、默认值、JSON 路径不变；保留 `[Keybind]` 属性（当前 Nautilus 不再显示键位选项，需改 cfg），`[Toggle]` 选项正常显示并汉化 |
| **物品 / 配方 / 数值** | 见上文 | 原样保留：`BurstFinsItem`、克隆 `UltraGlideFins`、`EquipmentType.Foots`、扫描 1 个 `UltraGlideFins` 碎片解锁、制造机 `Personal → Equipment`、3 铀晶矿 + 1 玩具车 + 1 超级滑翔脚蹼、DrainRate 20、被动 +2.5 / 冲刺 ×2 / 每帧 ×1.025 |
| **依赖参考程序集** | 上游用旧 `EquippableItemIcons.dll` | 编译引用 `BurstFins/src/EquippableItemIcons.dll`（并列系列重构版 1.4.1，仅编译期使用、`Private=false`，不随包分发） |

**没动的**：
- 配方里 `ToyCar`（1828）这一味看似奇怪的材料（以及全部配方数量）——这是上游成品 DLL 里真实编译进去的值（行为基线），没有擅自替换。
- `GroundMotor.MaxSpeedInDirection` 的 `×2` 与水下 `(x+2.5)×2` 不对称——上游原样保留。
- `GroundMotor.MaxSpeedInDirection` 补丁本身：当前游戏版本里该方法在 `GroundMotor` 内已无调用点（地面移动实际读 `movement.maxForwardSpeed` 等字段），所以这条地面加速补丁实际不产生效果；属上游补丁目标选择问题，按最小改动未改目标。
- `ChargeRate = 20`、`MaxCharge = 100`、`MaxIconFill = 50` 等 Equippable Item Icons 默认参数未改。
- 启动时一次性调用 `SpriteManager.Get` 的开销与注册顺序未改。

## 目录

- `src/BurstFins/`：源码（`QMod.cs`、`Config.cs`、`BurstFinsItem.cs`、`BurstFinsMono.cs`、`Localization.cs`、`Patches/`）、`BurstFins.csproj`、`Properties/AssemblyInfo.cs`、`language/`
- `src/EquippableItemIcons.dll`：编译期参考程序集（来自 `EquippableItemIcons` 系列 1.4.1 重构版，随仓库保存以便直接 `dotnet build`）
- `work/`：`package.py`；`original/` 是上游原包解压（不入库）、`decompiled/` 是反编译产物（不入库）
