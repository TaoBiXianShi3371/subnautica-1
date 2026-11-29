# CyclopsNuclearReactor（独眼巨人号核反应堆）

为《深海迷航》独眼巨人号添加核反应堆的模组。

## 功能

- 在独眼巨人号上建造**核反应堆**，为潜艇持续供电
- 使用**燃料棒**作为燃料，消耗后更换
- 燃料棒充能管理（`CyNukeChargeManager` / `CyNukeReactorSaveData`）
- 反应堆与燃料棒状态随存档保存与恢复

## 安装

```
BepInEx/plugins/CyclopsNuclearReactor/
├── CyclopsNuclearReactor.dll
└── language/
    ├── English.json
    └── Chinese (Simplified).json
```

需要 **BepInEx 5.4.23.5** 与 **Nautilus 1.0.0-pre.56**。

## 使用方式

1. 靠近独眼巨人号，在建造菜单中找到**核反应堆**
2. 将反应堆建造在潜艇上
3. 放入燃料棒即可开始供电
4. 燃料棒耗尽后取出并更换

## 本地化

- 词条由本模组自己的 DLL 读取 `language/` 文件夹
- 词典生成脚本：`work/gen_language.py`
- 本模组的词条**独立维护**，不依赖 FCS 系列词典

## 项目结构

```
src/CyclopsNuclearReactor/     模组源码
work/
├── gen_language.py            词典生成
├── package.py                 打包
└── fetch_github.py            抓取上游源码
```

## 构建

```bash
dotnet build src/CyclopsNuclearReactor/CyclopsNuclearReactor.csproj -c Release
```

## 开发备注

- 从 PrimeSonic 上游仓库移植，`decompiled/` 下保留旧版反编译参考
- MCU / CyclopsNuclearUpgrades 的 DLL 不读 language 文件夹，词条由本模组的
  `Localization.LoadSiblingFolders()` 统一扫描注册（排除 FCS 插件、跳过 `English.json`）
