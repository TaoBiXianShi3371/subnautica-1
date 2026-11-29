# Subnautica Mods

个人 Subnautica 模组集合，按**系列并列**组织。每个系列独立维护自己的源码、
构建脚本与打包流程，互不干扰。

## 目录约定

```
仓库根/
├── LICENSE                     全局许可（MIT）
├── README.md                   本文件
├── <系列名>/                   一个模组系列一个目录
│   ├── README.md               该系列的说明
│   ├── src/                    系列内各插件，一插件一目录
│   │   └── <插件名>/
│   └── work/                   构建、本地化、打包脚本
└── out/                        打包输出（不入库）
```

**新增一个系列**：在仓库根建 `系列名/`，内部按 `src/` + `work/` 组织，
在下方表格登记一行即可。各系列之间不共享代码，可以有不同的构建方式。

## 系列列表

| 系列 | 说明 | 状态 |
|---|---|---|
| [FCS](FCS/) | Alterra 科技生态，6 个插件（核心 / 家居 / 能源 / 生命维持 / 存储 / 生产）。已迁移到 Nautilus 并完成简中本地化 | 开发中 |
| [CyclopsNuclearReactor](CyclopsNuclearReactor/) | 独眼巨人号核反应堆 | 开发中 |
| [HabitatPlatform](HabitatPlatform/) | 基地平台，扩展基地外围的建造空间（Nautilus 版 v2.1.0） | 开发中 |

## 构建设置

各系列的构建方式不同，请查看对应目录下的 `README.md`。

## 许可

MIT，见 [LICENSE](LICENSE)。各系列内若另有许可声明，以该系列为准。
