# HabitatPlatform

基地平台（Habitat Platform）模组，**Nautilus 版**（v2.1.0）。

在基地外围扩展可建造的六边形平台，提供额外的设备摆放空间；
附带控制面板、水下舱门修复与指令集。

> 本目录为在 Nautilus 环境下的重构版本源码。

## 项目结构

```
src/HabitatPlatform.Nautilus/
├── Plugin.cs                 BepInEx 入口（GUID / 版本 2.1.0）
├── ModPrefab.cs              平台预制体的构建与装配
├── PlatformInitializer.cs    平台实例初始化、存档恢复
├── PlatformControlPanel.cs   平台控制面板
├── Patches.cs                Harmony 补丁
├── UnderwaterHatchFix.cs     水下舱门修复
├── Localization.cs           本地化
├── Commands.cs               控制台指令
└── Helpers.cs                工具方法
```

## 构建

```bash
dotnet build src/HabitatPlatform.Nautilus/HabitatPlatform.csproj -c Release
```

目标框架 `net472`，产物为 `HabitatPlatform.dll`。

## 安装

```
BepInEx/plugins/HabitatPlatform/
├── HabitatPlatform.dll
└── language/
```

需要 **BepInEx 5.4.23.5** 与 **Nautilus 1.0.0-pre.56**。

## 工具

`tools/` 下是预制体分析脚本（`dump_full.py`、`dump_hierarchy.py`、
`dump_positions.py`、`find_prefab.py`、`probe_bundle.py`），
用于解析资源包结构与坐标，不参与构建。

## 不入库的内容

| 目录 | 说明 |
|---|---|
| `_decomp/` | 反编译参考代码（13M） |
| `_analysis/` | 预制体分析输出（7.1M） |
| `dist/` | 构建产物与历史发布包（4M） |
