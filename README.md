# FCS 系列模组（Nautilus 版）

Subnautica 大型模组合集，围绕「Alterra 科技生态」展开，共六个插件，
共享统一的 FCS PDA 商店、全球基地网络与电量体系。

已从旧版 SMLHelper 迁移到 **Nautilus**，并完成中文本地化。

## 项目结构

```
src/
  FCS_AlterraHub/              核心框架（其余五个依赖它）
  FCS_HomeSolutions/           家居与装饰（27 件）
  FCS_EnergySolutions/         能源设备（7 个）
  FCS_LifeSupportSolutions/    生命维持（4 个）
  FCS_StorageSolutions/        存储与网络（C48 终端、服务器机架等）
  FCS_ProductionSolutions/     生产设备（深钻井、水培、复制机等）
work/
  *.py                         构建、移植、打包脚本
  inject/                      关键改动的独立备份副本
  fcs_translations.py          中英词条源（生成 language/*.json）
  gen_fcs_language.py          词典生成器
  package_fcs.py               打包脚本
```

## 环境要求

| 项目 | 版本 |
|---|---|
| 游戏 | Subnautica 当前正式版 |
| 加载器 | BepInEx 5.4.23.5 |
| 模组框架 | Nautilus 1.0.0-pre.56 |
| .NET SDK | 随环境而定（见 `DOTNET_ROOT`） |

## 构建

```bash
export DOTNET_ROOT="D:/TOOL/.NET"
export DOTNET_ROLL_FORWARD=Major

dotnet build src/FCS_AlterraHub/FCS_AlterraHub.csproj -c Release
```

产物位于 `src/<项目>/bin/Build/<项目>.dll`。

## 打包

```bash
python work/gen_fcs_language.py     # 生成 language/*.json
python work/package_fcs.py          # 输出到 out/FCS_Nautilus_Pilot/
```

## 汉化

全部界面文本走外置词典 `language/Chinese (Simplified).json`，
源码中无中文硬编码。词条源在 `work/fcs_translations.py`，
随词典生成脚本合并，共 1100+ 条。

## 已知限制

- **风力涡轮机平台**：因稳定性问题停用（`IsWindSurferEnabled = false`）
- **点唱机三件套**：移植后建造流程无法完成（`Constructable.constructed` 不置真），
  已从建造菜单与商店隐藏；老存档中已放置的实例建议拆除
- **PDA「载具方案」页为空**：该分类从未有商品，属设计遗留入口
- **远处基地设备不加载**：游戏本身的流式加载机制

## 许可

MIT，见 [LICENSE](LICENSE)。
