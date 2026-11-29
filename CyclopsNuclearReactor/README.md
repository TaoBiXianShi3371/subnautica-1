# CyclopsNuclearReactor · 独立工作目录

本目录于 **2026-11-22** 从 FCS 工作目录迁出。

## 原因

`D:\CODE\deepseek workspace\subnautica\FCS` 现在**只处理 FCS 系列模组**
（AlterraHub / HomeSolutions / EnergySolutions / LifeSupportSolutions / StorageSolutions）。
CyclopsNuclearReactor 及其相关的独眼巨人模组不属于 FCS 系列，因此独立成目录。

## 目录内容

| 路径 | 说明 |
|---|---|
| `src/CyclopsNuclearReactor/` | CNR 模组源码（32 个文件，含自己的 `language/`） |
| `decompiled/cnr_old/` | CNR 旧版反编译参考 |
| `decompiled/cnu_purple/` | CyclopsNuclearUpgrades 反编译参考 |
| `decompiled/mcu_purple/` | MoreCyclopsUpgrades 反编译参考 |
| `decompiled/habitat/` | HabitatPlatform 反编译参考 |
| `work/gen_language.py` | CNR 词典生成脚本（FCS 用 `gen_fcs_language.py`，互不相干） |
| `work/package.py` | CNR 打包脚本（FCS 用 `package_fcs.py`） |
| `work/fetch_github.py` | 从 PrimeSonic 仓库抓取 CNR 源码 |
| `work/archive/fix_round42.py` | 历史脚本：让非 FCS 模组各自拥有 `language/` 文件夹 |
| `work/archive/sync_round42.py` | 同上，配套同步脚本 |

## 注意

- 这些脚本里的 `ROOT` 仍指向 `.../FCS`，**若要重跑需先改路径**为
  `D:/CODE/deepseek workspace/subnautica/CyclopsNuclearReactor`。
- CNR 的游戏端语言文件由它自己的 DLL 读取（`CyclopsNuclearReactor/language/`），
  FCS 的词典**不包含** CNR 词条，两者互不交叉。
- MCU / CyclopsNuclearUpgrades 的 DLL 不读 language 文件夹，其词条由 CNR 的
  `Localization.LoadSiblingFolders()` 统一扫描注册（排除 FCS 三插件、跳过 `English.json`）。
