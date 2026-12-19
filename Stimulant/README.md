# Stimulant（兴奋剂）

为《深海迷航》添加一次性应急兴奋剂「Stimulant」：使用后 20 秒内游泳 / 奔跑速度 +25%、工具切换时间 ×0.8；效果结束后进入 30 秒冷却；在载具（海蛾号 / 海虾号 / 独眼巨人号）中无法使用。可选联动 **FatigueSystem** 模组：使用后耐力恢复到 100，并按配置值降低疲劳值。使用期间右上角显示 HUD 面板（图标、状态文字、剩余秒数、进度条）。

> 来源：反编译自上游 `Stimulant 1.0.0` 成品 DLL（BepInEx + Nautilus 版，压缩包内只有 `Stimulant.dll` 与 `README-Stimulant.txt`），按当前真实游戏程序集（`Assembly-CSharp` / `UnityEngine` / `BepInEx` / `Nautilus`）重新编译。
> 英文名：**Stimulant**；版本：**1.0.0**；作者：上游未署名；插件 GUID：`com.multitool.subnautica.stimulant`。
> 依赖：**BepInEx 5.4.23.x** + **Nautilus**（`com.snmodding.nautilus`，已补 `[BepInDependency]`）。仅适用于初代《深海迷航》（`Subnautica.exe`）。FatigueSystem 为可选前置，未安装时仅跳过耐力/疲劳联动。

## 安装

解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/Stimulant/
├── Stimulant.dll
├── language/
│   ├── Chinese (Simplified).json
│   ├── English.json      # 仅作键表，不注册进 Nautilus 的 English 行
│   └── Russian.json      # 保留上游俄语翻译
└── LICENSE.txt
```

- 物品图标（302 KB PNG）内嵌在 `Stimulant.dll` 内（manifest resource `StimulantMod.stimulant-icon.png`，与上游一致），因此没有 `Assets/` 目录。
- 配置由 BepInEx 自动生成：`BepInEx/config/com.multitool.subnautica.stimulant.cfg`。
- 从旧版升级无需删除旧 cfg：`General/Enabled` 与 `Integration/FatigueRelief` 的段名/键名保持不变；旧版的 `[Debug] SelfTest` 已废弃，留着也不会被读取。

## 玩法与参数

- **物品 ID（TechType / ClassID）**：`Stimulant`（显示名 `Stimulant` / 兴奋剂）
- **Prefab**：`CloneTemplate(info, TechType.FirstAidKit)`（克隆原版急救包，4514）
- **背包尺寸**：`Vector2int(1, 1)`（1×1 格）
- **装备类型**：`EquipmentType.Hand`（枚举值 1，与上游一致）
- **PDA 分类**：`TechGroup.Personal` → `TechCategory.Equipment`（个人 → 装备）
- **解锁条件**（两个条件都满足才解锁蓝图）：
  1. 制作过一个 **急救包（First Aid Kit / `TechType.FirstAidKit`，4514）**——通过 Harmony 后缀监听 `GhostCrafter.OnCraftedItemPickup`（从制造机取出成品时触发）；
  2. 扫描过 **凝胶球 / Gel Sack（`TechType.JellyPlant`，3010）**——通过 `PDAScanner.ContainsCompleteEntry(TechType.JellyPlant)` 每 0.25 秒检查一次（兼容安装模组前就已扫描的老存档）。
  - 两个标记都记录在 Nautilus `SaveDataCache`（`StimulantSaveCache`）里，满足后调用 `KnownTech.Add(Stimulant, true)` 解锁蓝图并弹出游戏原生解锁提示；已解锁的存档不会重复解锁。
  - 如果存档中 `KnownTech.Contains(Stimulant)` 已为 true 但缓存 `Unlocked` 为 false，会自动补齐两个标记并保存。
- **制作位置**：制造机（`CraftTree.Type.Fabricator`，枚举值 1）→ `Personal` → `Equipment`
- **配方**（产出 1 个，制作时间 2 秒）：

  | 材料 | TechType | 枚举值 | 数量 |
  |---|---|---|---|
  | 凝胶球（Gel Sack） | `JellyPlant` | 3010 | 1 |
  | 血油（Blood Oil） | `BloodOil` | 3034 | 1 |
  | 盐（Salt） | `Salt` | 9 | 1 |

- **使用方式**：在背包中对兴奋剂选择「使用」（`ItemAction.Use`，模组为其补上该动作），或放入快捷栏后使用。使用成功后消耗 1 个并播放原版急救包使用音效（`TechData.GetSoundUse(TechType.FirstAidKit)`）。
- **效果参数**（代码内常量）：
  - 持续时间 `EffectDuration = 20` 秒；
  - 游泳 / 奔跑速度倍率 `SpeedMultiplier = 1.25`（+25%）；
  - 工具切换时间倍率 `SwitchTimeFactor = 0.8`（`QuickSlots.GetTransitionTime` 结果 ×0.8，仅对 >0.01 秒的切换时间生效）；
  - 冷却时间 `CooldownDuration = 30` 秒（效果结束那一刻开始计时）；
  - 效果期间再次使用、冷却期间使用都会弹出警告且不消耗物品；
  - 在载具内（`Player.IsInSubmarine()`、`currentMountedVehicle != null`、`motorMode` 为 `Vehicle` / `Mech`）使用会弹出警告且不消耗物品；`Seaglide` 模式可使用；
  - 奔跑加速：`GroundMotor.MaxSpeedInDirection` 后缀 ×1.25（排除载具 / 海虾号 / 海蜥滑板车）；游泳加速：`UnderwaterMotor.AlterMaxSpeed` 后缀 ×1.25（仅 `Player.MotorMode.Dive`）。
- **HUD**：右上角半透明面板（`Canvas` sortingOrder 32000，1920×1080 参考分辨率），显示物品图标、`STIMULANT` / `COOLDOWN` 标签、剩余秒数（`{0} s`）与进度条（效果期间 `_effectLeft / 20`，冷却期间 `_cooldownLeft / 30`）；效果与冷却都不存在时隐藏。
- **可选联动 FatigueSystem**（反射查找 `FatigueSystem.FatiguePlugin` 的静态字段 `Fatigue` / `Stamina`，两者必须为 `float`）：使用刺激剂时 `Stamina = 100`，`Fatigue = clamp(Fatigue - FatigueRelief, 0, 100)`；未安装该模组时静默跳过（首次查找失败会缓存，不重复扫描程序集）。

### 配置项（Mods 选项 / BepInEx cfg）

BepInEx 配置文件：`BepInEx/config/com.multitool.subnautica.stimulant.cfg`

| Mods 页标签（英 / 中） | cfg 段 / 键 | 类型 | 范围 | 默认值 | 说明 |
|---|---|---|---|---|---|
| `Enable Stimulant` / `启用兴奋剂` | `General` / `Enabled` | bool | — | `true` | 主开关：关闭后禁用兴奋剂效果（使用会被拒绝并提示，不消耗物品；进行中的效果与冷却每帧清零，HUD 隐藏） |
| `Fatigue Relief` / `疲劳缓解量` | `Integration` / `FatigueRelief` | float | 0 ~ 100（滑块步进 1） | `10` | 使用兴奋剂时从 FatigueSystem 疲劳值中减去的数值；耐力始终恢复到 100 |

- Mods 页标题：`Stimulant` / 兴奋剂（`OptionsPanelHandler.RegisterModOptions(new StimulantOptions())`，手动 `ModOptions`）。
- 上游的 `[Debug] SelfTest`（世界加载后自动跑一遍开发自测并大量打日志）已移除，不再生成该配置项。
- 已有 cfg 中 `FatigueRelief` 超出 0~100 时 BepInEx 会按 `AcceptableValueRange<float>(0, 100)` 限制；代码里仍保留 `Mathf.Clamp` 兜底。

## 修掉的 bug 与清理

### 1. `Enabled = false` 时仍会消耗兴奋剂、播放音效并结算疲劳联动

根因：`StimulantPlugin.Update()` 在主开关关闭时会立即清零效果，但 `TryUseStimulant()` 完全没有检查 `CfgEnabled`：

```csharp
// 上游
public static bool TryUseStimulant()
{
    Player main = Player.main;
    if (main == null) return false;
    // 没有检查 CfgEnabled …
    _effectLeft = 20f;
    ...
    PlayInjectSound(main);
    ApplyFatigueRelief();
    return true;   // 返回 true → Survival.ExecuteItemAction 移除并销毁 1 个兴奋剂
}
```

现象：关闭模组后使用兴奋剂，物品被吃掉、音效播放、FatigueSystem 的耐力和疲劳被修改，但效果下一帧就被 `Update()` 清零（20 秒增益完全没有生效）。本版在 `TryUseStimulant()` 开头检查 `CfgEnabled`，关闭时弹出提示「兴奋剂已在模组设置中被禁用。」并返回 `false`（不消耗物品、不播放音效、不改疲劳值）。

### 2. 补丁缺少失败保护

- 上游在 `Awake()` 里连续 6 次 `PatchAll(typeof(...))` 没有 `try/catch`，任何一个补丁类型加载/匹配失败都会中断后续 `Awake`（物品已注册但其余补丁未打上）。本版改为 `Harmony.CreateAndPatchAll(Assembly, GUID)` 并包 `try/catch`，失败只记 `LogError`。
- `SurvivalUsePatch.Prefix` 没有异常保护；一旦抛异常会影响原版 `Survival.Use` 的其他物品（急救包等）。本版包 `try/catch`，失败时 `return true` 让原版逻辑接手。

### 3. FatigueSystem 反射查找结果未缓存、死代码清理

- 上游每次使用兴奋剂都会调用 `TryHookFatigueSystem()` 遍历 `AppDomain.CurrentDomain.GetAssemblies()`（未安装 FatigueSystem 时每次使用都全量扫描一次程序集）；本版用 `_fatigueLookupDone` 缓存「查无此模组 / 字段不匹配」的结果，并删除从未被读取的 `_fatiguePluginType` 字段。
- 删除从未被任何补丁调用的死方法 `StimulantPlugin.OnGelSackScanned()`（凝胶球扫描状态实际由 `CheckUnlock()` 轮询 `PDAScanner.ContainsCompleteEntry` 处理，行为不变）；同时移除其日志。
- 硬编码枚举数字改为枚举名（`4514` → `TechType.FirstAidKit`、`3010` → `TechType.JellyPlant`、`3034` → `TechType.BloodOil`、`9` → `TechType.Salt`、`(TechGroup)2`/`(TechCategory)6` → `TechGroup.Personal`/`TechCategory.Equipment`、`(EquipmentType)1` → `EquipmentType.Hand`、`(CraftTree.Type)1` → `CraftTree.Type.Fabricator`、`(ItemAction)1` → `ItemAction.Use`、`motorMode` 3/4/2/1 → `Player.MotorMode.*`、TMP/Unity 枚举同理），行为与上游数值完全一致。

### 4. 移除开发自测与刷屏日志（版本/信息检测清理）

上游没有游戏/模组版本检测逻辑，但带有大量调试输出：

- 删除 `Debug > SelfTest` 配置项、`RunSelfTest`、`FirstStimItem`、`_selfTestStep`、`_selfTestTimer` 以及全部 `STIMTEST ...` 日志（上游仅在自测开启时生效，默认 false；属于开发调试代码，且会直接往背包塞物品、调用 `ExecuteItemAction`）。
- 版本/注册/解锁/联动日志全部删除或精简：`"Stimulant 1.0.0 loaded."` → `"Stimulant loaded."`（去掉版本号）；删除 `"Stimulant registered: <TechType>"`、`"Stimulant unlock: ..."`（3 处）、`"Stimulant: FatigueSystem integration enabled."`、`"Stimulant: FatigueSystem relief applied (...)"`。
- 保留必要日志：启动 1 行 `LogInfo("Stimulant loaded.")`；仅失败时输出的 `LogWarning/LogError`（物品注册、补丁、语言文件、HUD、内嵌图标、音效、存档保存、FatigueSystem 首次失败），其中 FatigueSystem 报错只打一次。

### 5. 本地化（简体中文 + 英文 + 保留俄语）

- 上游把英文/俄语文案硬编码在 `T()` + `IsRussian()` 里，并在 `RegisterStimulant` 中直接 `LanguageHandler.SetTechTypeName(..., "Russian")`。本版删除 `IsRussian()`/`T()` 与全部俄语硬编码字符串，改为统一的 `Localization.Translate(key)`（`Language.main.Get(key)`，查不到回退英文 key），所有文本外置到 `language/`：
  - `Chinese (Simplified).json`：物品名「兴奋剂」、物品描述、警告文案、HUD 标签/秒数格式、两个 Mods 选项标签与 tooltip；
  - `Russian.json`：保留上游全部俄语物品名/描述/警告/HUD 文案，并补充 Mods 选项俄语；
  - `English.json`：与中文 13 个 key 完全一致的键表（仅作对照，`Localization.Register()` 显式跳过 `English.json`，不注册进 Nautilus 的 English 行；英文显示由 `PrefabInfo.WithTechType(..., "English", ...)` 与 key 本身兜底）。
- 物品名/描述 key 为 `Stimulant` / `Tooltip_Stimulant`（Nautilus 规则）；警告与 HUD 直接用英文原句作 key。C# 源码中**没有任何中文字符串**。

## 与上游 1.0.0 的差异

| 类别 | 上游 1.0.0 | 本版 |
|---|---|---|
| 框架 | BepInEx 5 + Nautilus，`[BepInPlugin]` 无 `[BepInDependency]` | 保留 GUID/程序集名/版本 `1.0.0`，补上 `[BepInDependency("com.snmodding.nautilus")]` |
| 物品/配方/数值 | CloneTemplate(FirstAidKit)、1×1、Hand、Personal→Equipment、配方 凝胶球+血油+盐、制作 2s；20s / +25% / ×0.8 / 30s 冷却 | 完全保留（仅把枚举数字换成枚举名） |
| 解锁 | 制作急救包 + 扫描凝胶球，`Update` 里 0.25s 轮询 + `OnFirstAidCrafted` 补丁 | 完全保留（删除未被调用的 `OnGelSackScanned` 死方法） |
| 配置 | BepInEx cfg：`General/Enabled`、`Debug/SelfTest`、`Integration/FatigueRelief`；无 Mods 页 | 保留 `General/Enabled`、`Integration/FatigueRelief`（加上 0~100 范围）；新增 Mods 页两项（可汉化）；移除 `Debug/SelfTest` |
| 主开关行为 | 关闭后 `Update` 清零效果，但 `TryUseStimulant` 仍消耗物品并结算疲劳 | 关闭时拒绝使用（警告提示、不消耗物品、不改疲劳、不播音效） |
| 补丁保护 | `PatchAll` 与 `SurvivalUsePatch.Prefix` 无 `try/catch` | `CreateAndPatchAll` 包 `try/catch`；前缀异常时返回 `true` 交还原版 |
| FatigueSystem 联动 | 每次使用都重扫程序集 | 缓存未找到结果；其余反射逻辑与数值一致 |
| 自测/日志 | `Debug/SelfTest` 自测 150 行 + `STIMTEST` 大量日志 + 注册/解锁/联动信息日志 | 自测全部删除；只保留启动 1 行 LogInfo + 失败警告（FatigueSystem 警告一次） |
| 本地化 | 英文/俄语硬编码在 C#（`T()` + `IsRussian()`）+ 仅俄语 TechType 注册 | `language/` 外置：简中 + 英文键表 + 俄语；C# 零中文、零俄语；Mods 选项中文 |
| HUD/图标 | 内嵌 `StimulantMod.stimulant-icon.png`（失败回退程序化图标）、程序化圆角背景/白色填充 | 完全保留（PNG 嵌入方式与资源名相同；代码重排但像素/布局数值一致） |

**没动的**：

- 解锁检测仍用 `Update()` 每 0.25 秒轮询 `PDAScanner.ContainsCompleteEntry`（一次性轻量查询，改为事件补丁收益小、改动面大，保持与上游一致）；
- HUD 的程序化 `Texture2D`/`Sprite` 生成、`TMP_Settings.defaultFontAsset` 失败时 `FindObjectOfType<TextMeshProUGUI>()` 兜底都在首次显示 HUD 时执行一次，未优化；
- `EquipmentType.Hand`、`CloneTemplate(TechType.FirstAidKit)`、`SetRecipe` / `SetStepsToFabricatorTab("Personal","Equipment")` 与原版数值均未改动；
- 上游 `README-Stimulant.txt` 不再打入发布包（由本 README 替代），`work/original/` 保留原包备份。

## 目录

- `src/Stimulant/`：源码（`StimulantPlugin.cs`、`StimulantSaveCache.cs`、6 个 Harmony 补丁类、`Localization.cs`、`Options.cs`）、`Stimulant.csproj`、`Properties/AssemblyInfo.cs`、`assets/stimulant-icon.png`（编译时嵌入 DLL）、`language/`（简中 / 英文键表 / 俄语）
- `work/`：`package.py`；`original/` 是上游原包（不入库）；`decompiled/` 为反编译参考（不入库）
- 产物：`release/兴奋剂_Nautilus_v1.0.0.zip`
