# PrawnDrillUpgrades（海虾号钻臂升级）

为海虾号新增两档可制造的强化钻臂模块：**海虾号钻臂 MK2** 与 **海虾号钻臂 MK3**。装进海虾号左右手臂槽后按倍率加快钻矿并提高矿石产量，倍率 / 产量加成可在 Mods 选项里随时调整；两只手臂同时使用不同等级的钻臂时会给出警告且不生效。

英文名 **Prawn Drill Arm Upgrades**，作者 **Cracky**，版本 **0.9.3**，插件 GUID `de.cracky.prawndrillarmupgrades`，程序集 `PrawnDrillUpgrades.dll`。

> 来源：反编译自 `PrawnDrillUpgrades-2847-0-9-3-1775221442.zip` 内的 `PrawnDrillUpgrades.dll`（BepInEx + Harmony + Nautilus 模组），按真实游戏程序集重新编译。
> 硬依赖 **Nautilus**（`com.snmodding.nautilus`），前置 BepInEx 5.4.23.x + Harmony（随 BepInEx 自带）。

## 安装

```
BepInEx/plugins/PrawnDrillUpgrades/
├── PrawnDrillUpgrades.dll
├── language/
│   ├── English.json
│   └── Chinese (Simplified).json
└── LICENSE.txt
```

把整个 `PrawnDrillUpgrades` 文件夹解压到 `BepInEx/plugins/`。无需预置配置文件，首次启动会自动生成 `BepInEx/config/de.cracky.prawndrillarmupgrades.cfg`。

旧版提示：

- 上游把语言包放在插件旁的 `lang/*.hjson`，本版改为 `language/*.json`（英文 + 简体中文，跟随游戏语言），旧的 `lang/` 目录可删。
- 上游用 Nautilus `ConfigFile` 保存设置在 `BepInEx/config/.../PrawnDrillArmUpgrades.json`，本版改用 BepInEx `.cfg`；旧 json 不再读取，可删。若你在旧 json 里改过数值，请在新 `.cfg` 里重新填写。

## 使用方式与参数

### 物品

| TechType / ClassID | 英文名 | 中文名 | 克隆模板 | 图标 |
|---|---|---|---|---|
| `PrawnDrillArmMK2` | Prawn Drill Arm MK2 | 海虾号钻臂 MK2 | 原版海虾号钻臂模块 `TechType.ExosuitDrillArmModule`（2116） | 原版钻臂图标 `SpriteManager.Get(TechType.ExosuitDrillArmModule)` |
| `PrawnDrillArmMK3` | Prawn Drill Arm MK3 | 海虾号钻臂 MK3 | 同上 | 同上 |

- **装备槽**：`EquipmentType.ExosuitArm`（海虾号左右手臂槽），`QuickSlotType.Selectable`（与原版钻臂一致）。
- **手臂模型**：装备后 `Exosuit.GetArmPrefab` 对两个自定义 TechType 返回原版钻臂预制体，因此模型、动画、音效、准星与耗能全部沿用原版海虾号钻臂；`Exosuit.HasDrill()` 对两档模块同样返回 `true`。
- **物品描述**：
  - MK2：`Upgraded Prawn drill arm with increased drilling efficiency.` / “升级版海虾号钻臂，钻探效率更高。”
  - MK3：`Extreme end-game drill arm with massively increased power.` / “极致强力的终局钻臂，钻探能力大幅提升。”

### 钻矿效果

钻矿时（`Drillable.OnDrill`）根据**当前装备的两只海虾号手臂**判定生效档位：

| 左右手臂情况 | 生效档位 |
|---|---|
| 只有一侧是 MK2（另一侧非钻臂 / 空） | MK2 |
| 只有一侧是 MK3（另一侧非钻臂 / 空） | MK3 |
| 两侧都是同级升级钻臂（原版 + 原版、MK2+MK2、MK3+MK3） | 对应档位（原版钻臂没有加成） |
| 两侧都是钻臂但等级不同（原版 / MK2 / MK3 任意混搭） | **不生效**，最多每秒弹一次警告：`Mismatched drill tiers detected! ...`（中文见语言包） |

| 档位 | 速度倍率（`speedMultiplier`） | 产量加成（`yieldMultiplier`） |
|---|---|---|
| MK2（默认） | `Mk2SpeedMultiplier` = **5** 倍 | `1 + Mk2YieldBonusPercent / 100` = **1.25**（+25%） |
| MK3（默认） | `Mk3SpeedMultiplier` = **10** 倍；`Mk3UltraMode50x` 开启时固定 **50** 倍 | `1 + Mk3YieldBonusPercent / 100` = **1.5**（+50%） |

- **速度**：原版钻臂每次命中扣 5 点 `Drillable.health`；本版在该次 `OnDrill` 内等效扣除 `5 × 速度倍率` 点，钻空一个分段的命中次数约为原版的 `1 / 速度倍率`，世界里的矿脉血量始终是真实值。
- **产量**：该次 `OnDrill` 内把 `minResourcesToSpawn` / `maxResourcesToSpawn` 乘以产量倍率（`min = max(1, round(min × 倍率))`，`max = max(min, round(max × 倍率))`），因此碎块那一击的 `SpawnLootAsync` 按加成后的数量掉落；同一帧结束后立即还原原始字段。
- **实时生效**：所有倍率每次 `OnDrill` 都从当前 `ConfigEntry.Value` 读取，改选项 / 切 Ultra 模式立即生效（MK3 Ultra 的 tooltip 沿用上游“建议重启”，实际无需重启）。

### 解锁条件

- **MK2**：前置 TechType = 原版海虾号钻臂模块 `TechType.ExosuitDrillArmModule`（`SetUnlock(ExosuitDrillArmModule, 1)`）。解锁原版钻臂蓝图时一并解锁 MK2 蓝图。
- **MK3**：前置 TechType = `PrawnDrillArmMK2`（`SetUnlock(DrillMk2TechType, 1)`）。解锁 MK2 时一并解锁 MK3。
- **老存档补齐**：新增 `PDAScanner.Deserialize` 后缀。读档后若已解锁原版钻臂但未解锁 MK2，则静默 `KnownTech.Add(MK2, false)`（同时经由解锁链发放 MK3）；若已解锁 MK2 但未解锁 MK3，则静默 `KnownTech.Add(MK3, false)`。

### 制作位置与配方

- **制作站**：高级工作台 / 改造台（`CraftTree.Type.Workbench`）新增标签页 `PDAU_Tab`，标签名 `WorkbenchMenu_PDAU_Tab` = “Prawn Drill Arm Upgrades” / “海虾号钻臂升级”，图标 `SpriteManager.Get(TechType.Exosuit)`（海虾号图标）。
- **制作时间**：**5 秒**，每次产出 1 个。
- **PDA 蓝图分组**：`TechGroup.VehicleUpgrades` / `TechCategory.VehicleUpgrades`（载具升级）。

| 产物 | 配方 |
|---|---|
| `PrawnDrillArmMK2` ×1 | `ExosuitDrillArmModule`（原版海虾号钻臂模块）×1、`PlasteelIngot`（塑钢锭）×5、`Diamond`（钻石）×4、`Nickel`（镍）×4 |
| `PrawnDrillArmMK3` ×1 | `PrawnDrillArmMK2` ×1、`PrecursorIonCrystal`（先驱者离子晶体）×4、`AdvancedWiringKit`（高级接线套件）×4、`Kyanite`（蓝晶石）×5 |

## 选项

**选项 → Mods → 海虾号钻臂升级**（英文界面 `Prawn Drill Arm Upgrades`；cfg 段名 `Prawn Drill Arm Upgrades`，文件 `BepInEx/config/de.cracky.prawndrillarmupgrades.cfg`）：

| cfg 键 / 中文标签 | 范围 | 默认 | 步长 / 格式 | 说明 |
|---|---|---|---|---|
| `MK2 speed multiplier` / MK2 速度倍率 | 1 – 10 | 5 | 0.5 / `{0:F1}` | MK2 钻臂的钻探速度倍率，越高越快 |
| `MK3 speed multiplier` / MK3 速度倍率 | 1 – 10 | 10 | 1 / `{0:F0}` | MK3 钻臂的钻探速度倍率，越高越快 |
| `MK3 Ultra Mode (50x)` / MK3 极限模式（50 倍） | 开 / 关 | 关 | 开关 | 开启后把 MK3 速度倍率覆盖为 50 倍（忽略 `MK3 speed multiplier`） |
| `MK2 ore yield bonus (%)` / MK2 矿物产量加成（%） | 0 – 200 | 25 | 5 / `{0:F0}` | MK2 钻臂开采矿藏的产量加成百分比 |
| `MK3 ore yield bonus (%)` / MK3 矿物产量加成（%） | 0 – 200 | 50 | 5 / `{0:F0}` | MK3 钻臂开采矿藏的产量加成百分比 |

- 中文标签 / 悬停提示由 `language/Chinese (Simplified).json` + `OptionsLocalization.cs`（Harmony 前缀改 `AddHeading` / `AddToggleOption` / `AddSliderOption` 的 label，`uGUI_Controls.AssignTooltip` 后缀改 `MenuTooltip.key`）提供；`English.json` 仅作键表与英文回退，**不注册**进 Nautilus 的 English 行。
- 上游的语言下拉选项（`SelectedLanguage`，从 `lang/` 目录动态发现 en / de / ru）已移除：现在按游戏语言自动切换英文 / 简体中文。

## 修掉的 bug / 清理

### 1. 钻矿速度倍率会永久污染矿脉血量并写进存档

- 现象：
  - 用 MK3 钻了一半的矿脉，切回 MK2 / 关掉加成 / 卸下钻臂 / 换成两只不同等级钻臂（不生效档位）后，矿脉剩余血量仍停在“已除以旧倍率”的值——继续用原版钻臂挖也只需 1/10 的命中次数；存档后再读档仍是坏血量。
  - 反过来，把速度倍率调低（例如 10 调到 5）后再调高（5 调回 10），同一个矿脉的血量会被**再除一次**（原 10 倍 → 记录 5 → 变 10 时又按 10/5 再除 2 倍，等效 20 倍）。
- 根因：上游 `Drillable_OnDrill_Patch` 在 `OnDrill` 前缀里把 `Drillable.health[i]` 直接除以倍率，并用 `appliedSpeed` 字典跨调用保存状态；`AppliedDivider` 被直接覆盖而不是双向换算，且倍率降回 1 时前缀在 `if (num2 <= 1f && num3 <= 1f) return;` 提前返回，完全不会恢复血量：
  ```csharp
  if (num2 > 1f) {
      if (!appliedSpeed.TryGetValue(__instance, out var value)) {
          ApplySpeed(__instance, num2);                       // health[i] = max(1, health[i] / num2)
      } else {
          if (totalHealth > value.LastObservedTotalHealth + 0.01f) ApplySpeed(__instance, num2);
          else if (num2 > value.AppliedDivider) ApplySpeed(__instance, num2 / value.AppliedDivider);
          value.AppliedDivider = num2;                        // 倍率下降时也直接覆盖
      }
  }
  ```
- 修法：不再跨调用保留缩放后的血量。每次 `OnDrill` 前缀先备份原始 `health` 数组、按当前倍率缩放；后缀识别本次被命中的分段（`health[i] < scaled`），把它精确还原为 `max(0, original[i] - 5 × divider)`，其余分段还原为原始值。矿脉血量在每次调用后都回到真实值，调参 / 换臂 / 不匹配 / 读档都不会残留缩放；命中次数与上游稳定运行时一致（约 `ceil(health / (5 × 倍率))`）。同时删掉会无限累积已销毁 `Drillable` 引用的 `appliedSpeed` 静态字典。
- 旧存档：已被上游写坏（血量被缩小）的矿脉无法自动还原；重进世界后新钻的矿脉正常，若想恢复可用控制台/存档工具处理或等资源重置。

### 2. `GetArmPrefab` 补丁依赖 `ref` 改写按值参数

- 上游用 `[HarmonyPrefix] Prefix(ref TechType techType)` 把 MK2/MK3 改写为 `ExosuitDrillArmModule`，依赖 Harmony 把前缀 `ref` 写回原方法的按值参数，且当前游戏该方法是私有 `private GameObject GetArmPrefab(TechType techType)`。
- 本版改为 `Postfix(Exosuit __instance, TechType techType, ref GameObject __result)`：当 `techType` 是 MK2/MK3 时，从公开字段 `Exosuit.armPrefabs` 找到 `TechType.ExosuitDrillArmModule` 的预制体并写入 `__result`（与同仓库 `UpgradedGrapplingArm` 的已验证写法一致），不依赖参数写回。

### 3. `TechType.None` 误判（默认值当模块）

- 上游在 `GetDrillTier` / `HasDrill` / `GetArmPrefab` 直接比较 `tech == DrillMk2TechType` 等静态字段；若注册失败或比较发生在 TechType 赋值前，`TechType.None (0)` 会与默认字段相等，导致空手臂被当成 MK2（`HasDrill` 恒真、空槽也被替换成钻臂）。
- 本版新增 `IsUpgradedDrill(TechType)`（先判 `techType != TechType.None`），`GetDrillTier` 也先排除 `TechType.None`；`GetArmPrefab` 找不到原版钻臂预制体时不覆盖结果。

### 4. `Exosuit.OnUpgradeModuleChange` 补丁每次反射 + 无保护

- 上游后缀每次模块变化都 `AccessTools.Method(...)` 反射查找 `MarkArmsDirty` / `UpdateExosuitArms` 并 `Invoke`，还打一条 `Forced Exosuit arm refresh.` 日志。
- 本版缓存 `UpdateExosuitArms` 的 `MethodInfo`（静态只查一次），直接调用当前游戏已公开的 `__instance.MarkArmsDirty()`，`Invoke` 包 `try/catch`，移除该日志。

### 5. 老存档看不到蓝图

- 上游只用 `SetUnlock(ExosuitDrillArmModule, 1)` / `SetUnlock(MK2, 1)` 挂 `AnalysisTech` 解锁链；已解锁原版钻臂的老存档不会再触发该表项，工作台看不到 MK2/MK3。
- 新增 `PdaScannerDeserializePatch`（`PDAScanner.Deserialize` 后缀）按前置已解锁静默补发，整段包 `try/catch` 不影响读档。

### 6. Mods 选项用私有反射构造 + 冗余配置加载

- 上游通过反射调用 Nautilus 私有构造函数创建 `ModChoiceOption<string>` / `ModSliderOption` / `ModToggleOption`，再用 `Delegate.CreateDelegate` 挂 6 个回调手动写回 `Config` 字段并 `Save()`；`NormalizeLanguageSelection()` 还会新建第二个 `PrawnDrillArmUpgradesConfig` 重新 `Load(true)` 再覆盖静态 `Config`。
- 本版改为标准 BepInEx `Config.Bind` + Nautilus 公开扩展 `ToModSliderOption` / `ToModToggleOption`（自带写回），范围 / 默认值 / 步长 / 数值格式逐项与上游一致；删除整个自定义 `PrawnDrillArmUpgradesConfig` JSON 配置类及其二次加载逻辑。

### 7. 版本检测、语言系统与刷屏日志清理

- **版本检测 / 联网检查**：上游没有此类逻辑（无版本打印、无更新检查、无文件扫描）。
- 删除刷屏日志：
  - `Drillable_OnDrill_Patch.ApplySpeed` 每次应用倍率都打的 `[PrawnDrillArmUpgrades] Applied drill speed divider x... to ...`（钻每个矿都会触发）；
  - `Exosuit_OnUpgradeModuleChange_RefreshArms` 每次模块变化都打的 `[PrawnDrillArmUpgrades] Forced Exosuit arm refresh.`；
  - 旧语言加载器的 `No lang folder found next to the plugin DLL.` / 逐文件解析失败警告（改用 `Localization.cs` 注册，失败时才 warn）。
- 只保留一条启动日志 `Prawn Drill Arm Upgrades 0.9.3 loaded.`，以及中文环境首次加载选项文本时的一条 `Loaded Chinese (Simplified) options text (18 entries)`。
- 移除上游的 `lang/*.hjson` 自建语言系统（含 `LoadLocalizationFiles` / `GetLanguageOptions` / `NormalizeLanguageSelection` / `GetSelectedLanguageIndex` / `GetConfiguredLanguageCode` / `GetLocalizedLine` / `ApplyTechTypeLocalization` 约 150 行）：改为 `language/English.json` + `language/Chinese (Simplified).json` 经 Nautilus `LanguageHandler.RegisterLocalization` 注册（`English.json` 不注册），并新增 `Localization.cs`（英文键表兜底 + 当前语言覆盖）与 `OptionsLocalization.cs`（Mods 选项汉化）。上游德语 / 俄语翻译文件不再随包（按仓库约定只保留英文 + 简体中文）。

### 8. 制作时间缺失（上游 0 秒即时完成）

- 上游调用 `SetRecipe(recipe).WithFabricatorType(Workbench)` 却从未调用 `WithCraftingTime`；Nautilus `CraftingGadget.CraftingTime` 默认 0 且 `>= 0` 会写入 `craftTime = 0`，`CrafterLogic.Craft` 判定 `craftTime > 0` 才走制作进度，因此上游两个配方实际是瞬间完成。
- 本版补上 `.WithCraftingTime(5f)`（与原版升级模块 / 同仓库升级模块系列一致）。

### 9. 补丁健壮性

- 上游 `new Harmony(...).PatchAll()` 无保护且裸调用，任意一个补丁目标失配都会中断 `Awake`。本版按类型逐个 `CreateClassProcessor(type).Patch()` 并 `try/catch`，单个补丁失败只记录 `LogWarning`，其余补丁照常生效；配置 / 选项 / 注册仍在补丁前完成。
- `[BepInDependency("com.snmodding.nautilus")]`（上游特性参数反编译不可解码，DLL 字符串确认依赖该 GUID）与 `[BepInProcess("Subnautica.exe")]` 显式写出。上游 `[BepInPlugin]` 的版本字符串残留 `0.9.2`（压缩包为 0.9.3），本版统一为 `0.9.3`。

## 与上游 0.9.3 的差异

| 类别 | 上游 0.9.3 成品 DLL | 本版 |
|---|---|---|
| 标识 / 版本 | GUID `de.cracky.prawndrillarmupgrades`，`[BepInPlugin]` 版本字符串 0.9.2 | GUID 不变，版本统一 0.9.3 |
| 依赖声明 | `BepInDependency` 参数不可解码（实际含 `com.snmodding.nautilus`） | 显式 `[BepInDependency("com.snmodding.nautilus")]` + `[BepInProcess("Subnautica.exe")]` |
| 钻矿血量缩放 | `health` 跨调用保持除以倍率的状态，倍率切换/关闭/换臂后永久残留并写入存档，切回低倍率再升高会二次缩小 | 每次 `OnDrill` 内缩放并在后缀精确还原真实血量，无跨调用状态、无内存泄漏 |
| 不匹配钻臂 / 关闭加成 | 前缀提前 return，已缩放的矿脉血量不恢复 | 每次命中按当前倍率重新计算，不残留任何缩放 |
| 手臂预制体 | 前缀 `ref TechType` 改写按值参数为 `ExosuitDrillArmModule` | 后缀从公开 `armPrefabs` 取原版钻臂预制体写入 `__result` |
| `TechType.None` | 与默认静态 TechType 比较可能误命中 | 显式排除 `None`，统一 `IsUpgradedDrill` |
| 模块变化刷新 | 每次反射查找并 Invoke，打日志 | 缓存 `MethodInfo`，直接 `MarkArmsDirty()`，try/catch，无日志 |
| 老存档蓝图 | 仅靠 AnalysisTech 解锁链，老存档看不到 | 新增 `PDAScanner.Deserialize` 后缀补发 MK2 / MK3 |
| Mods 选项 | 反射私有构造函数 + Delegate 回调写回 + 6 个 `SelectedLanguage` 相关方法 | `Config.Bind` + `ToModSliderOption` / `ToModToggleOption` 公开 API；范围 / 默认值 / 步长 / 格式不变；补了 4 条滑块 tooltip 描述 |
| 语言选择 / 语言包 | `lang/*.hjson`（en / de / ru），`lang/` 目录 + `SelectedLanguage` 下拉，`ModOptions` 菜单标题不能随语言变 | 删除 `lang/` 与下拉；使用 `language/English.json` + `language/Chinese (Simplified).json` + Nautilus 注册，跟随游戏语言；物品名 / 描述 / 标签页 / 警告 / 菜单标题 / 5 个选项均有中文 |
| 配置文件 | Nautilus `ConfigFile` JSON（`PrawnDrillArmUpgrades.json`，字段名 `Mk2SpeedMultiplier` 等） | BepInEx `ConfigEntry` `.cfg`（键为英文标签，如 `MK2 speed multiplier`），范围写入 `AcceptableValueRange`；旧 json 不迁移 |
| 制作时间 | 未设置，`craftTime = 0` 秒 | 5 秒 |
| 数值枚举 | `(TechType)2116` / `41` / `36` / `69` / `66` / `34` / `68` / `(EquipmentType)15` / `(QuickSlotType)3` / `(TechGroup)6` / `(TechCategory)11` / `(Type)3` / `(Type)2001` | 全部替换为当前游戏枚举名，数值逐一核对一致 |
| 补丁应用 | `PatchAll()` 裸调 | 按类型逐个 apply + try/catch |
| 日志 | `Applied drill speed divider x...`、`Forced Exosuit arm refresh.`、`Loaded successfully.`、语言加载警告 | 仅 1 条启动日志（+ 首次加载中文选项文本 1 条） |
| 死代码 / 旧系统 | `PrawnDrillArmUpgradesConfig` JSON 配置类、自建 hjson 语言解析约 150 行 | 删除（由 BepInEx cfg 与 Nautilus 语言文件取代） |

**没动的**：

- 物品 ClassID / TechType (`PrawnDrillArmMK2`、`PrawnDrillArmMK3`)、英文名 / 描述、克隆模板 `ExosuitDrillArmModule`、图标来源 `SpriteManager.Get(ExosuitDrillArmModule)`、装备槽 `ExosuitArm`、`QuickSlotType.Selectable`。
- 两档默认数值与范围：MK2 速度 5×（1–10，步长 0.5）、MK3 速度 10×（1–10，步长 1）、Ultra 50×、MK2 产量 +25%（0–200，步长 5）、MK3 产量 +50%（0–200，步长 5）、`yield = 1 + pct/100`、`min/max` 取整公式、不匹配档位不生效并每秒警告一次的逻辑。
- 配方材料与数量、制作站 `CraftTree.Type.Workbench`、自定义标签页 `PDAU_Tab` / 键 `WorkbenchMenu_PDAU_Tab`、图标 `SpriteManager.Get(TechType.Exosuit)`、PDA 分组 `VehicleUpgrades / VehicleUpgrades`、解锁前置 `ExosuitDrillArmModule` → MK2 → MK3 以及 `fragmentsToScan = 1`。
- 钻臂本体行为：使用原版 `ExosuitDrillArm` 的模型 / 判定 / 耗能 / 音效 / 掉落逻辑，不修改原版 `Drillable` 资源表、`resources`、`deleteWhenDrilled`、`lootPinataOnSpawn`。
- `Craftable` 未设置 `BackgroundType`（上游默认 `Normal`），未额外设置 `SetItemSize`（沿用模板物品尺寸）。

## 目录

```
PrawnDrillUpgrades/
├── README.md
├── src/PrawnDrillUpgrades/          源码 + csproj + language/
│   ├── PrawnDrillUpgrades.csproj
│   ├── PrawnDrillUpgrades.cs        插件入口 / 配置 / 注册 / 补丁应用
│   ├── Drillable_OnDrill_Patch.cs   钻速与产量补丁
│   ├── ExosuitPatches.cs            HasDrill / GetArmPrefab
│   ├── Exosuit_OnUpgradeModuleChange_RefreshArms.cs
│   ├── PdaScannerDeserializePatch.cs 老存档蓝图补发
│   ├── PrawnDrillArmUpgradesOptions.cs Mods 选项
│   ├── Localization.cs              language/*.json 注册与回退
│   ├── OptionsLocalization.cs       Mods 选项汉化补丁
│   └── language/{English.json, Chinese (Simplified).json}
└── work/
    ├── package.py                   打包脚本
    ├── original/                    上游原包解压（不入库）
    ├── decompiled/                  上游反编译（不入库）
    └── out/                         打包中间产物（不入库）
```

构建：

```bash
DOTNET_ROOT="D:/TOOL/.NET" PATH="D:/TOOL/.NET:$PATH" DOTNET_ROLL_FORWARD=Major \
  D:/TOOL/.NET/dotnet.exe build PrawnDrillUpgrades/src/PrawnDrillUpgrades/PrawnDrillUpgrades.csproj -c Release
```

打包（输出到 `release/海虾钻臂升级_Nautilus_v0.9.3.zip`）：

```bash
python PrawnDrillUpgrades/work/package.py
```
