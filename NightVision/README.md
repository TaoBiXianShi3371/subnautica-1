# Night Vision Update（夜视芯片）

为潜水 HUD 增加夜视功能：装备「夜视芯片」后按 `Z` 切换，开启时把环境光调成高亮度绿色，关闭或卸下芯片后恢复原本的环境光。作者 mrjumpscare（据插件 GUID）。

> 来源：反编译自 Nexus 成品 `Night Vision Update` v1.2.0 的 DLL，按真实游戏程序集（Assembly-CSharp + BepInEx + Nautilus）重新编译。依赖 **BepInEx 5.4.23** + **Nautilus**（`com.snmodding.nautilus`）。
> 本地修复版：**1.2.1**（上游 1.2.0 + 补 `Night Vision Update` 字幕语言键 + 版本号变更）。

## 安装

解压到 `BepInEx/plugins/`，目录名为 `Night Vision Update`（沿用原包，含空格）：

```
BepInEx/plugins/Night Vision Update/
├── Night Vision Update.dll
├── Assets/
│   └── NightVisionChip.png
├── language/
│   ├── Chinese (Simplified).json
│   └── English.json
└── LICENSE.txt
```

前置：**Nautilus**。无配置文件、无 Mods 选项页（上游也没有，本版未新增可调项）。

## 玩法与参数

- 物品：`NightVisionChip`（夜视芯片 / Night Vision HUD），装备槽位：芯片（`EquipmentType.Chip`）。
- 解锁：开局即解锁蓝图（`KnownTechHandler.UnlockOnStart`），无需扫描。
- 制作：**制造机（Fabricator）→ 个人 → 装备**，配方产出 1 个：
  - 高级接线套件（`AdvancedWiringKit`）× 1
  - 磁铁矿（`Magnetite`）× 1
- 使用：把芯片装备到芯片槽后，按 `Z`（Nautilus 自定义按键 `Night Vision Toggle Button`，默认绑定键盘 `Z`）切换开关。
- 夜视效果：开启时 `RenderSettings.ambientIntensity = 100`、`RenderSettings.ambientLight = Color.green`；关闭或卸下芯片后恢复开启前捕获的原值。
- 可调项 / cfg 键：无。

## 修掉的 bug

### 1. 未开夜视时把世界环境光清成纯黑（并永远无法恢复）

上游补丁里负责保存原始环境光的代码被写成了死分支（IL 里恒为 `if (false)`）：

```csharp
_ = NightVisionChipMain.ambientLight;
if (false)
{
    NightVisionChipMain.ambientIntensity = RenderSettings.ambientIntensity;
    NightVisionChipMain.ambientLight = RenderSettings.ambientLight;
}
```

两个静态字段从未被赋值，保持默认的 `0f` 与 `Color(0,0,0,0)`；之后每一帧在「没装备芯片 / 夜视关闭」分支都执行
`RenderSettings.ambientIntensity = 0; RenderSettings.ambientLight = 黑色`，导致装了这个模组后场景环境光被永久清零。

本版改为在真正开启夜视时捕获当前 `RenderSettings` 两个值并记录 `ambientApplied`，只在关闭夜视或卸下芯片时恢复一次；
离开世界时直接清状态，不把旧场景的值写进新场景。

### 2. 空引用与状态残留

- 补丁原来直接访问 `Inventory.main.equipment` 再判 `Player.main`，进入/退出世界或主菜单切场景时可能 NRE；
  本版先判 `Player.main` / `Inventory.main` / `equipment`。
- 卸下芯片时同步关闭 `nightVisionEnabled`，避免重新装备时未经按键直接进入夜视。
- 自定义按键创建失败（`EnumHandler.AddEntry` 返回 null）时不再把默认值 `Button.Jump` 当成夜视键。

### 3. 补丁加固

`harmony.PatchAll()` 包进 `try/catch`，补丁失败只记错误日志，原版逻辑继续运行。

### 4. 日志噪音清理

- 上游无版本检测逻辑；删除了 `myGUID` / `pluginName` / `versionString` 三个死常量。
- 删除了每次按键切换时的 `Night Vision Toggled: ON/OFF` 日志，以及带版本号的加载日志；
  只保留 Awake 末尾一行 `Night Vision Chip loaded.`。

### 5. 汉化与依赖声明

- 新增 `language/Chinese (Simplified).json`（键与 `English.json` 完全一致）：
  `NightVisionChip` → 夜视芯片，`Tooltip_NightVisionChip` → 为你的潜水 HUD 增加夜视功能，
  `Night Vision Toggle Button` → 夜视开关。`English.json` 仅作键表，不注册给 Nautilus。
- 补上 `[BepInDependency("com.snmodding.nautilus")]`，之前仅在代码中隐式使用 Nautilus，未声明依赖。

## 与上游 1.2.0 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| 基线 | 成品 DLL v1.2.0（已按真实程序集重建源码） | 同名程序集 `Night Vision Update.dll`、同 GUID `com.mrjumpscare.nightvisionupdate` |
| 环境光捕获 | 死分支 `if (false)`，初始值恒为 0 / 黑色，导致环境光被清空 | 开启时捕获原值，关闭/卸下时恢复，离开世界重置状态 |
| 空引用 | 先访问 `Inventory.main.equipment` 再判 `Player.main` | 判空 `Player.main` / `Inventory.main` / `equipment`，失败直接返回 |
| 切换状态 | 卸下芯片后 `nightVisionEnabled` 保留 | 卸下芯片/离开世界时重置为 `false` |
| 补丁保护 | `harmony.PatchAll()` 裸调 | `try/catch` 包裹，失败记日志并让原版接手 |
| 日志 | 加载日志含版本号 + 每次切换打日志 | 删除切换日志与版本号，仅保留一行加载日志；删除三个死常量 |
| 语言 | 仅内嵌英文 TechType 名/描述 | 增加简体中文语言包（物品名、tooltip、按键名），走 Nautilus `RegisterLocalization` |
| 依赖声明 | 无 `BepInDependency` | `[BepInDependency("com.snmodding.nautilus")]` |

**没动的**：物品 ClassID `NightVisionChip`、克隆模板 `TechType.Compass`、配方 `AdvancedWiringKit`×1 + `Magnetite`×1、制造机路径 `Personal/Equipment`、PDA 分类 `Personal/Equipment`、装备槽 `EquipmentType.Chip`、开局解锁方式、`Z` 按键默认绑定、夜视效果数值（`ambientIntensity = 100`、`ambientLight = Color.green`）——均与原版一致，仅修复上述 bug。

## 目录

- `src/NightVisionUpdate/`：源码、`NightVisionUpdate.csproj`（`AssemblyName=Night Vision Update`）、`assets/NightVisionChip.png`、`language/`
- `work/`：`package.py`；`original/` 为上游原包解压（不入库）；`decompiled/` 为反编译产物（不入库）
