# Moonpool Vehicle Repair（月池载具维修）

让**月池（Moonpool）里的载具自动修复**，并提高停靠时的充电速度。作者 AHK1221。

## 使用方式

- 把载具停进月池后，每 5 秒自动修复一次（默认每次 25 点生命值）。
- Mods 选项可调两个滑块：
  - `RepairAmount`（修复量，0.1~100，默认 25）：每次修复的生命值。
  - `ChargeSpeedMultiplier`（充电速度倍率，0.1~100，默认 1）：停靠充电速度乘数。

## 与上游的差异

| 项 | 说明 |
|---|---|
| 基线 | 反编译 DLL v1.1.5 |
| 框架移植 | 上游是 QModManager + SMLHelper（`mod.json` + `Main.Patch` 入口、SMLHelper 的 `ConfigFile`/`Slider`/`OptionsPanelHandler`）。本仓库游戏只有 BepInEx + Nautilus，已移植为 BepInEx 插件 + Nautilus 配置：`[BepInPlugin("com.ahk1221.moonpoolvehiclerepair", ...)]`、`Nautilus.Json.ConfigFile`、`Nautilus.Options.Attributes.Slider`、`OptionsPanelHandler.RegisterModOptions<Config>()` |
| 加固 | `Harmony.CreateAndPatchAll` 包进 `try/catch`；转译器遍历改用物化后的 `list.Count`，避免重复枚举 |
| 汉化 | Mods 选项标签外置 `language/`（英文 + 简体中文），标签键 `optRepairAmount` / `optChargeSpeedMultiplier` |
| 未改动 | 三个补丁的行为原样保留：`VehicleDockingBay.Start` 给月池开修复并每 5 秒调用 `RepairVehicle`；`VehicleDockingBay.RepairVehicle` 用配置的 `RepairAmount` 替代原版 25；`Vehicle.UpdateEnergyRecharge` 转译器把 `Mathf.Min` 换成 `Mathf.Min(a, b * ChargeSpeedMultiplier)` |

## 说明

- 依赖 **Nautilus**。
- 上游 `mod.json` / `config.json` 是 QModManager 产物，不再需要（Nautilus 配置会在首次运行时生成 `config.json`）。
