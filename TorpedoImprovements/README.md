# Torpedo Improvements（鱼雷改进）

把海蛾号（Seamoth）的鱼雷舱从 2 个扩成 4 个（对应 4 个升级模块槽），新增 4 个鱼雷舱的 HUD 指示、主用鱼雷切换、每个鱼雷舱的储物区大小与鱼雷发射冷却调节。

> 来源：反编译自 Nexus 成品 `TorpedoImprovements.dll` v1.0.5（作者 RandyKnapp，QModManager/Harmony 1.2 时代），按当前 BepInEx + Nautilus 游戏程序集重新编译移植。  
> 插件 GUID：`com.randyknapp.torpedoimprovements`　依赖：**Nautilus**（`com.snmodding.nautilus`）。

## 使用方式

- 海蛾号有 4 个升级模块槽，每个槽都可以装入原版的**海蛾号鱼雷系统**（`TechType.SeamothTorpedoModule`）；本模组为第 3、4 槽补上模块外观（`TorpedoSiloUpperLeft` / `TorpedoSiloUpperRight`），并让 4 个槽各自对应一个鱼雷发射口。
- 每个鱼雷舱的储物区默认 `6 × 2`（可在配置中修改），只允许存放该载具 `torpedoTypes` 中的鱼雷（漩涡鱼雷、毒气鱼雷以及其它模组登记的鱼雷类型）。
- 驾驶海蛾号时屏幕上的 HUD 会显示 4 个鱼雷舱：编号、当前激活标记、舱内各鱼雷图标与数量，以及当前主用鱼雷的图标/数量。
- 驾驶时屏幕提示：
  - 按屏幕显示的 **Deconstruct 绑定键**（`Change Torpedo`）切换主用鱼雷（排在 `torpedoTypes` 最前，发射时优先消耗）；
  - 按屏幕显示的 **AltTool 绑定键**（`Access Torpedo Storage`）打开当前激活鱼雷舱的储物界面（也可在独眼巨人号载具储物终端中点击对应鱼雷舱打开，终端会打开所选槽位而不是原版全部舱位）。
- 鱼雷舱非空时无法拆下鱼雷系统模块（会提示 `Torpedo silo is not empty`）。
- **不新增物品、配方或解锁条件**：仍使用原版海蛾号鱼雷系统，在载具升级控制台（Vehicle Upgrade Console）按原版配方制造；物品 ID / TechType：`SeamothTorpedoModule`（数值 2109）。发射的鱼雷类型沿用原版 `WhirlpoolTorpedo` / `GasTorpedo`（以及其它模组追加的 `TorpedoType`）。

## 配置与 Mods 选项

配置保存在 `BepInEx/config/TorpedoImprovements.cfg`，节名 `General`，键名与上游 `mod.json` 的 `Config` 完全一致（旧值可按同名键迁移）。同时注册到 Nautilus 的 Mods 选项页（9 个滑块，带中文标签与提示）。HUD 偏移 / 不透明度在 HUD 创建时读取（通常进入海蛾号或读档时生效），冷却与储物尺寸在下次使用时生效。

| cfg 键 | 默认值 | 范围 | 步进 | 中文标签 | 说明 |
|---|---|---|---|---|---|
| `TorpedoShotCooldown` | `3` | `0.5 ~ 30` | `0.5` | 鱼雷发射冷却 | 两次发射鱼雷之间的冷却秒数（原版固定 5 秒） |
| `TorpedoStorageWidth` | `6` | `1 ~ 10` | `1` | 鱼雷舱宽度 | 每个鱼雷舱储物区宽度（原版类默认 4） |
| `TorpedoStorageHeight` | `2` | `1 ~ 10` | `1` | 鱼雷舱高度 | 每个鱼雷舱储物区高度（原版类默认 4） |
| `HudXOffset` | `200` | `0 ~ 800` | `10` | HUD 水平偏移 | 下方两个鱼雷舱相对屏幕中心的水平偏移（像素） |
| `HudXSpacing` | `-30` | `-100 ~ 100` | `5` | HUD 水平间距 | 上方两个鱼雷舱的水平位置调整 |
| `HudYOffset` | `-480` | `-1000 ~ 0` | `10` | HUD 竖直偏移 | 下方两个鱼雷舱相对屏幕中心的竖直偏移 |
| `HudYSpacing` | `70` | `0 ~ 200` | `5` | HUD 竖直间距 | 上下两排鱼雷舱之间的竖直距离 |
| `HudBackgroundAlpha` | `0.9` | `0 ~ 1` | `0.05` | HUD 背景不透明度 | 鱼雷 HUD 背景透明度（0 透明，1 不透明） |
| `HudIconYOffset` | `-60` | `-200 ~ 200` | `5` | HUD 图标竖直偏移 | 主用鱼雷图标的竖直偏移 |

## 修掉 / 清理的内容

- **移除日志刷屏**：删除 `OnDockedChanged` 每次停靠/脱离时 `Logger.Log` 的输出与 `Mod.Patch` 的 `[TorpedoImprovements] Patched` 控制台输出；只保留启动时 1 条注册日志和鱼雷舱模型缺失时的 1 条警告。上游旧模组**没有游戏/模组版本检测逻辑**，无版本检测可移除。
- **删除死代码与旧框架依赖**：去掉未使用的 SimpleJSON（`Common.Utility.JSON*`）、`Common.Mod` 模板代码（`BuilderUtils` / `CustomTechInfo` / `CustomIngredient` / `LockerPrefabShared` / `ModSaver` / `CallbackOnDestroy` / `SerializableColor` / `GetPrefabDelegate`）、未使用的 ProtoBuf 自定义序列化器（`ProtobufSerializerPatcher` / `AlternativeSerializer` / `ICustomSerializer`）、`ModUtils` 的存档读写/打印对象等，以及没有实际行为的 `Exosuit_Start_Patch`（原版前缀直接 `return true`）。旧 `Logger` 类改为 BepInEx `ManualLogSource`。
- **排序比较器修复**：`PrimaryTorpedo.Next` 与 `OnUpgradeModuleUse` 的原排序委托在存在 2 个以上鱼雷类型时不是一致的比较器（既非主用类型的两个元素互相都返回 `-1`，有触发 `List.Sort` 异常的风险）；改为按“是否主用类型”稳定排序（主用在前，其余保持原顺序），两类型场景行为不变。
- **空引用与状态保护**：
  - `SeaMoth` 上找不到 `TorpedoSiloLeft/Right` 时打一次警告并放弃克隆，不再 NRE；
  - `OnUpgradeModuleChange` / `OpenTorpedoStorageEx` / `OnUpgradeModuleUse` / `IsAllowedToRemove` / `OnHoverTorpedoStorageEx` 在储物容器、炮口、`PrimaryTorpedo`、`PDA`、`HandReticle` 为空时安全返回；
  - `OnUpgradeModuleUse` 无弹药时先报 `VehicleTorpedoNoAmmo` 并直接结束，不再带着 `null` 鱼雷继续走发射流程；
  - `TorpedoHud.Reset` 在图标尚未创建（图标数量与 `torpedoTypes` 不一致）时直接返回，避免按切换键时越界；
  - `TorpedoHud` 仅在绑定新的海蛾号/首次创建图标时订阅一次 `onToggle`，并在 `OnDestroy` 退订，避免重复订阅和悬挂委托；
  - `TorpedoHudController` 打开鱼雷舱时只对第一个激活的鱼雷舱调用打开，避免多个激活标记时重复清空/改写 `Inventory` 的 used storage。
- **旧 API → 当前游戏 API 移植**：
  - Harmony 1.2 `HarmonyInstance.Create` / `PatchAll` → Harmony 2 `Harmony.CreateAndPatchAll`，并用 `try/catch` 包裹（补丁失败时回退原版）；
  - QModManager `mod.json` / `QPatch.Patch` / `Mod.Patch("QMods/TorpedoImprovements")` → BepInEx `BaseUnityPlugin`，资源目录从 DLL 所在目录的 `Assets/` 读取；
  - `mod.json` 的 `Config` 段 → BepInEx `ConfigFile` + Nautilus `ModOptions` 滑块；
  - `HandReticle.SetUseTextRaw(primary, secondary)` → 当前 `HandReticle.main.SetTextRaw(HandReticle.TextType.Use, ...)` + `SetTextRaw(UseSubscript, ...)`；
  - `HandReticle.SetInteractTextRaw(primary, secondary)` → 当前 `SetTextRaw(TextType.Hand, ...)` + `SetTextRaw(TextType.HandSubscript, ...)` + `SetIcon(IconType.Hand, 1f)`；
  - 旧 `ModUtils.GetTextPrefab()`（读取已删除的 `HandReticle.interactPrimaryText` 旧版 `UnityEngine.UI.Text` 预制体）→ 改用 Unity 内置 Arial 字体（失败时回退系统动态字体）与手动挂载的 `Outline` / `Shadow`；
  - 硬编码枚举数值改为名字：`(TechType)2109` → `TechType.SeamothTorpedoModule`、`(PDATab)1` → `PDATab.Inventory`、`(Button)2/13/3` → `GameInput.Button.Deconstruct/AltTool/Exit`、`(IconType)2` → `HandReticle.IconType.Hand`、`(DockType)2` → `Vehicle.DockType.Cyclops`、`(TextAnchor)4/2` → `TextAnchor.MiddleCenter/UpperRight`、`(Image.Type)1` → `Image.Type.Sliced`、`(SpriteMeshType)1` → `SpriteMeshType.Tight`；`OnDockedChanged` 的参数类型改为 `Vehicle.DockType`；`Language.main.Get(TechType)` 使用当前扩展方法；
  - 反射字段（`Vehicle.quickSlotToggled` / `quickSlotTimeUsed` / `quickSlotCooldown`、`CyclopsVehicleStorageTerminalManager.currentVehicle`）改为静态缓存的 Harmony `AccessTools.FieldRefAccess`，不再每次发射/点击都反射 `GetValue/SetValue`；
  - `ImageConversion.LoadImage` 的贴图格式从旧版的 `(TextureFormat)25` 改为 `TextureFormat.RGBA32`；9 切片 `Sprite.Create` 的 `border` 按 `(left, bottom, right, top)` 正确构造（上游把 `RectOffset(left, right, top, bottom)` 原顺序传入，导致 `Background.png` 边框方向错误）；
  - 旧 `Localization` 无（上游只有硬编码英文提示）；本版新增 `language/English.json` 与 `language/Chinese (Simplified).json`，中文条目覆盖选项标签/提示、HUD 操作提示和“鱼雷舱非空”错误提示；`English.json` 只作为键表不注册给 Nautilus，英文回退为键本身。

## 与上游的差异（未改动项）

| 类别 | 上游 v1.0.5 | 本版 |
|---|---|---|
| 加载框架 | QModManager (`mod.json` + `QPatch.Patch`) + Harmony 1.2 | BepInEx 插件 + Harmony 2；GUID `com.randyknapp.torpedoimprovements`；依赖 Nautilus |
| 配置 | `mod.json` 内 `Config`（一次性读取） | `BepInEx/config/TorpedoImprovements.cfg` + Nautilus Mods 选项页（键名/默认值一致） |
| 本地化 | 仅硬编码英文提示 | 简体中文语言包 + 英文键表；选项标签/提示走 `Language.main.Get` |
| 资源读取 | `QMods/TorpedoImprovements/Assets/*.png` | 插件目录 `Assets/*.png`（打包时放于 `TorpedoImprovements/Assets/`） |
| 调试/版本检测日志 | `Logger.Log` 输出 `Patched`，停靠时打印 Docked/Type | 全部移除，仅保留 1 条加载日志/1 条缺失警告；上游无版本检测 |
| 死代码 | 携带整套 `Common.Mod` / SimpleJSON / ProtoBuf 序列化器 / 空 `Exosuit_Start_Patch` | 已删除，仅保留实际使用的 `ImageUtils` 并新增 UI/配置辅助类 |
| 核心玩法 | 4 鱼雷舱布局、克隆上方鱼雷舱与碰撞体、HUD 布局、主用鱼雷切换、鱼雷发射逻辑、模块移除保护、独眼巨人终端/外部交互 | **原样保留**（只做上述 API 适配、空值保护与比较器修复） |
| 未改动 | — | 未改原版鱼雷类型、原版海蛾号鱼雷系统配方/解锁/制造位置，未改 HUD 尺寸/布局常量（60px 图标、70px 背景等），未改鱼雷舱模块的默认 `6×2` 储物尺寸与冷却 `3s` 默认值 |

## 目录

```
TorpedoImprovements/
├── README.md
├── src/TorpedoImprovements/        # 源码 + csproj + assets/ + language/
│   ├── TorpedoImprovements.csproj
│   ├── Main.cs                     # BepInPlugin / 配置 / 本地化 / Mods 选项 / Harmony
│   ├── Settings.cs                 # BepInEx ConfigFile 绑定（9 项）
│   ├── TorpedoOptions.cs           # Nautilus ModOptions 滑块页
│   ├── Localization.cs             # language/*.json 注册（跳过 English.json）
│   ├── ImageUtils.cs / UiUtils.cs  # 贴图/文字/HUD 辅助
│   ├── PrimaryTorpedo.cs
│   ├── TorpedoHud.cs / TorpedoHudController.cs / TorpedoHudIcon.cs
│   ├── Patches/Seamoth_Patches.cs  # 全部 Harmony 补丁与 SeaMoth 扩展方法
│   ├── assets/                     # Background.png / Selected.png
│   └── language/                   # English.json / Chinese (Simplified).json
└── work/
    ├── package.py                  # 打包到 release/鱼雷改进_Nautilus_v1.0.5.zip
    ├── original/                   # 上游压缩包原始内容（不入库）
    ├── decompiled/                 # ilspycmd 反编译产物（不入库）
    └── out/                        # 打包暂存（不入库）
```

## 验证

- `dotnet build -c Release`：0 错误 0 警告（net472，真实游戏程序集引用，`Private=false`）。
- 类型清单：业务类型 `PrimaryTorpedo`、`TorpedoHud`、`TorpedoHudController`、`TorpedoHudIcon`、`Seamoth_Patches` 及其 11 个 Harmony 补丁 1:1 对应；仅删除了上述死代码/模板类型，并新增 `Main` / `Settings` / `TorpedoOptions` / `Localization` / `ImageUtils` / `UiUtils` 等移植辅助类型。
- 语言文件：`English.json` 与 `Chinese (Simplified).json` 各 23 条，键完全一致；C# 源码 0 个中文字符串。
- 未往游戏 `BepInEx/plugins` 部署任何文件；打包产物仅含 `TorpedoImprovements.dll`、`Assets/Background.png`、`Assets/Selected.png`、`language/English.json`、`language/Chinese (Simplified).json`、`LICENSE.txt`。
