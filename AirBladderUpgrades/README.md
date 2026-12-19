# AirBladderUpgrades（气囊升级）

为**气囊（Air Bladder）**添加 3 级容量升级与 3 级推力升级，共 6 个可安装到气囊升级槽位的模块。

> 来源：反编译自 Nexus 模组 3016 的成品 `AirBladderUpgrades.dll` v0.1.7.5（BepInEx + Nautilus 版），按真实游戏程序集重新编译，补丁目标与业务流程保持一致。
> 依赖 **BepInEx 5.4.23**、**Nautilus**（1.0.0-pre.56 实测）以及前置库 **UpgradesLIB**（`com.lawabidingmodder.upgradeslib`，Nexus mod 2430）。
> 注意：UpgradesLIB 不在本包内，必须由玩家另行安装；本机游戏目录目前没有安装 UpgradesLIB，因此本模组虽然编译通过，但实机运行前需要先装好 UpgradesLIB。

## 使用方式

1. 安装前置：BepInEx、Nautilus、**UpgradesLIB**（UpgradesLIB 自带手持制造机，制造机位于 Fabricator 的 `Personal → Tools`）。
2. 在手持制造机的 `Tools → Air Bladder` 标签页制作 6 种升级模块（配方见下表）。
3. 手持气囊时按 **V**（默认键位，可在「Mods → Mod 输入」的 `Tools Upgrades` 分类里改键）打开气囊的升级面板（2 个槽位）。
4. 把升级模块放进面板；可多选叠加时**取最高倍率**，不是相乘：
   - **容量升级**：提高气囊的氧气容量（`oxygenCapacity` = 气囊初始容量 × 最高容量倍率），决定一次能储存/喷射多少氧气，也就决定了配合推力升级时能上升的高度。
   - **推力升级**：提高气囊的上升浮力（`buoyancyForce` = 气囊初始浮力 × 最高推力倍率）。
   - **氧气消耗**：气囊放气上升时每秒消耗的氧气 = 原版 `2/秒` × 最高推力倍率（推力越高耗氧越快）；只装推力不装容量很快会用光。
   - **漂白剂彩蛋**：升级面板里放入 `Bleach`（漂白剂）会把气囊氧气容量变成 0 并弹出一次提示；取走漂白剂后恢复正常。

### 物品与配方

| 物品（TechType / ClassID） | 效果 | 解锁 | 配方（手持制造机 → Tools → Air Bladder） |
|---|---|---|---|
| `AirBladderCapacityUpgradeMk1` | 氧气容量 ×2 | 扫描 1 个气囊碎片（与气囊蓝图同步解锁） | 电池 ×1 + 硅橡胶（Silicone）×1 |
| `AirBladderCapacityUpgradeMk2` | 氧气容量 ×4 | 同上 | 硅橡胶 ×2 + 容量 MK1 ×1 |
| `AirBladderCapacityUpgradeMk3` | 氧气容量 ×7 | 同上 | 金 ×1 + 钛 ×1 + 容量 MK2 ×1 |
| `AirBladderForceUpgradeMk1` | 浮力（上升推力）×2，耗氧 ×2 | 同上 | 钛 ×1 + 锂 ×1 |
| `AirBladderForceUpgradeMk2` | 浮力 ×4，耗氧 ×4 | 同上 | 锂 ×1 + 推力 MK1 ×1 |
| `AirBladderForceUpgradeMk3` | 浮力 ×7，耗氧 ×7 | 同上 | 宝石盘碎片（JeweledDiskPiece）×2 + 推力 MK2 ×1 |

- 制作时间均为 5 秒，每次产出 1 个；配方使用 `Handheldprefab.HandheldfabTreeType`（UpgradesLIB 的手持制造机），路径 `Tools → AirBladderTab`（显示名 `Air Bladder`，中文语言文件补为 `气囊升级`）。
- 所有升级模块的模型克隆自 `TechType.VehiclePowerUpgradeModule`（载具动力升级模块，游戏 TechType 2101），图标复用气囊图标；物品归入 `UpgradesLIB.Plugin.toolupgrademodules` 科技组下的 `Air Bladder Upgrades` 分类。
- 未解锁前也可在 PDA 蓝图页看到分类 `Air Bladder Upgrades`（中文「气囊升级」）。

### 配置项

**没有可调配置项。** 上游的 `ModOptions` 是空的 Nautilus `ConfigFile`（只生成一个 Mods 空白页 `Air Bladder Upgrades`），没有 cfg 键、默认值或范围；本版原样保留，未新增配置文件。

## 与上游 0.1.7.5 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **编译期前置** | 引用作者私有目录下的 `UpgradesLIB.dll`；作者 GitHub 仓库已删除，本机未安装 | 在 `work/refs/UpgradesLIBStub` 按上游 IL 里的调用签名做了**仅编译期**引用桩（`Private=false`，不进包）；运行时仍依赖真实 UpgradesLIB，行为不变 |
| **publicized 访问** | 直接用 publicized 程序集读气囊私有字段 `oxygenCapacity` / `buoyancyForce` / `oxygen` 和 `Equipment.equipment` | 改为 `GameAccess`（缓存 `AccessTools.FieldRefAccess`）与 `Equipment.GetEquipment()` 公共枚举器 |
| **Harmony 保护** | `Harmony.CreateAndPatchAll` 无异常保护 | 包进 `try/catch`，补丁失败只记录错误日志，不拖垮插件加载 |
| **转译器** | `CodeMatcher` 匹配不到会抛异常 | 匹配失败时原样返回指令，让原版逻辑接手；匹配成功时替换 `ldc.r4 2` 为 `this.GetOxygenConsumption()`（与上游一致：`deltaTime * 2f` → `deltaTime * GetOxygenConsumption(this)`） |
| **每帧查找** | `Update` 与放气时每帧都调用 `Utilities.GetPanel` 重新查找面板 | 按气囊实例缓存非空面板（`OnDestroy` 时清除），减少每帧查找 |
| **每帧 GC** | 手持气囊时 `UpdateInflateState` 前缀每帧 `new UpgradeData(...)` 一次 | 新增不分配的 `TryGetHighestUpgrade`，前缀不再每帧分配；原 `GetHighestUpgrade` 保留 |
| **空引用 / 除零** | `GetHighestUpgrade` 直接访问 `panel.equipment.equipment`；先钳制 `oxygen` 再改 `oxygenCapacity`，放漂白剂或拆容量升级的同一帧会出现 `oxygen / 0`（动画参数 Infinity）或氧气一帧超上限 | 对 `panel.equipment` 判空；先计算新容量再统一钳制 `oxygen`，避免除零与一帧超限 |
| **漂白剂提示** | 只要面板里有漂白剂，每帧都 `ErrorMessage.AddWarning` 刷屏 | 每个气囊实例只提示一次，取走漂白剂后再放会重新提示；提示文本走语言文件 |
| **日志** | 加载/初始化/每个物品注册/打开面板都打 `LogInfo`；面板缺失或未知模块时每帧 `LogError` | 移除刷屏日志：只在加载完成时打 1 条 `LogInfo`，面板缺失/未知模块静默跳过；本次上游 DLL 中不存在版本检测代码，无可移除项 |
| **本地化** | 无语言文件，物品名/提示/分类/按键全部硬编码英文 | 新增 `language/Chinese (Simplified).json`（20 条）与 `English.json` 对照表（不注册进 Nautilus 的 English）；覆盖 6 个物品名与 tooltip、`TechCategoryAir Bladder Upgrades`、`OptionOpenABUpgrades` / `OptionDesc_OpenABUpgrades`、气囊升级页签（运行时拼出 `"<HandheldfabTreeType>Menu_AirBladderTab"` 注册中文）、漂白剂提示与菜单名 |

**没动的**：

- 物品数值（容量 2/4/7 倍、推力 2/4/7 倍、耗氧 `2 × 推力倍率`）、物品 ID、配方原料与数量、制作时间、2 个升级槽位、克隆模板 `VehiclePowerUpgradeModule`、所属科技组/分类、解锁条件（扫描 1 个气囊碎片）全部保持上游原值。
- 按键仍使用 `GameInputHandler.Paths.Keyboard.V` + 分类 `Tools Upgrades`，只是补了中文显示名与说明。
- `ModOptions` 仍为空菜单，不增删存档/配置结构。
- 转译器只替换耗氧常量，不改 `AirBladder.UpdateInflateState` 其余逻辑（`Update` / `UpdateInflateState` 的游戏 IL 已对照当前版本，模式匹配成立）。

## 已知限制 / 存疑

- **UpgradesLIB 缺失**：本机游戏目录没有 UpgradesLIB，且其 GitHub 源码仓库已被作者删除，无法获得真实 DLL 做运行时验证。本版的 `AirBladderUpgrades.dll` 引用签名逐条取自上游 IL，理论上与真实 UpgradesLIB 的二进制接口一致；但如果线上 UpgradesLIB 版本（如 pre-1.4.0.2）改过 `Utilities` / `Handheldprefab` 的成员签名，可能出现 `MissingMethodException`，需要装对应版本 UpgradesLIB 实测。实机前请把 UpgradesLIB（Nexus 2430）解压到 `BepInEx/plugins/`。
- 升级面板的 `ModdedUpgradeConsoleInput` 组件、手持制造机、`EquipmentType` 分配都由 UpgradesLIB 提供，不在本仓库范围内。
- 本版未在游戏内运行验证（按要求不部署到游戏）；类型对比与编译已通过，日志表现需实机确认。

## 目录

- `src/AirBladderUpgrades/`：重建源码（`Plugin.cs`、`UpgradeData.cs`、`AirBladderPatches.cs`、`AirBladder_UpdateInflateState_Patch.cs`、`Items/`、`GameAccess.cs`、`Localization.cs`、`ModOptions.cs`、`language/`）
- `work/refs/UpgradesLIBStub/`：仅编译期用的 UpgradesLIB 接口桩（先 `dotnet build work/refs/UpgradesLIBStub/UpgradesLIBStub.csproj -c Release` 生成 `work/refs/bin/UpgradesLIB.dll`，输出目录被 `.gitignore` 忽略，不进发布包）
- `work/package.py`：打包 `release/气囊升级_Nautilus_v0.1.7.5.zip`（DLL + `language/` + `LICENSE.txt`）
- `work/original/`：上游原包（不入库）
