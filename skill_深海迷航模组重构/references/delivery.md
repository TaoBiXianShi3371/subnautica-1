# 交付、打包、提交

## 仓库结构

```
仓库根/
├── LICENSE                     MIT
├── README.md                   系列表格 + 每个系列一段 + 目录约定
├── <系列名>/                   一个模组一个目录，并列
│   ├── README.md               介绍 / 使用 / 与上游差异表
│   ├── src/<模组>/             源码 + csproj + assets/ + language/
│   └── work/                   package.py；original/ decompiled/ ghsrc/（都不入库）
└── release/                    只有成品 zip（gitignore）
```

`.gitignore` 至少要有：`**/work/original/`、`**/work/decompiled/`、`**/work/ghsrc/`、`**/work/gamecls/`、
`**/work/gh_*`、`__pycache__/`、`*.pyc`、`release/`、`out/`。

## 插件目录（交付形态硬约定）

```
BepInEx/plugins/<模组>/
├── <模组>.dll
├── Assets/                 # bundle / 图标（原样，未改动）
├── language/ 或 Localization/
└── LICENSE.txt             # MIT，公开发布须保留版权声明
```

- **禁止任何 `Configurations/*.json`**。可调项是代码内常量或 BepInEx cfg。
- 上游用作者自己的包裹文件夹（`plugins/Tobey/<模组>/`）：**拉平到 `plugins/<模组>/`，DLL 文件名不变**；
  部署时删掉旧子目录，否则同一插件加载两次。
- 上游失效的配置文件（`Config/*.json` 永远 `{}`）：删掉，README 说明。
- 运行库：用 `dynamic` 的插件要带 `Microsoft.CSharp.dll` + `System.Dynamic.dll`（公开前确认再分发条款）。

## release 只打成品（用户规则）

- **不再打包源码 zip**。`package.py` 里不生成 `*_Source.zip`。
- 命名：`<中文名>[_<依赖>]_v<版本>.zip`，依赖 Nautilus 的加 `_Nautilus`。
  例：`快捷栏扩展_Nautilus_v3.2.2.zip`、`吸附建造_v2.4.2.zip`、`灭绝重生_Nautilus_v2.3.2.zip`。
- 固定规则直接覆写，不加 `_rN`。老版本的 zip 留着，用户自己清。
- 大 bundle（55MB）从 `work/original/` 直接复制，不经过 `src/`。
- `CyclopsNuclearReactor/work/package.py` 是**过程式**脚本（没有 `def main`），批量正则改写会破坏缩进，要单独手改。

`templates/package.py` 是标准模板。

## 系列 README 骨架

```
# <模组名>
一句话功能。
> 来源：反编译自 X.Y.Z 成品 DLL / 取自作者仓库 <tag>，按真实程序集重新编译。依赖 ...。

## 安装         目录树 + 前置
## 选项          Mods 页表格（项 / 范围 / 默认 / 说明）
## 修掉的 bug    每个一节：现象 → 根因（贴代码片段）→ 改了什么 → 旧存档怎么恢复
## 与上游的差异  表格：类别 / 上游 / 本版；末尾"没动的：...（为什么）"
## 目录          src/ work/ 说明
```

**差异表是硬要求**：改了什么、没动什么、为什么，三条都要能回答。

## 根 README

- 表格加一行 `| [<系列>](<系列>/) | 一句话 |`
- "基于 Nautilus" 那一行按依赖加进去
- 在 `---\n\n## 目录约定` 之前插入一段：功能 / 使用方式 / 说明（改了什么）
- 脚本见 `templates/README.template.md`

## 版本号

三处同步：`PluginInfo.PLUGIN_VERSION`（或 `BepInPlugin` 特性）、csproj `<Version>`、`package.py` 的 `VERSION`。
版本号规则：上游 `X.Y.Z` → 本版 `X.Y.Z+1`；每次再改动再 +1。

## 提交

- `git status --short --untracked-files=all | grep work/` 确认没有 `decompiled/`、`ghsrc/`、`*.pyc`、反编译的游戏类副本进索引。
- 提交信息**写清 why**：修了什么 bug、为什么改、验证了什么。不写"更新文件"。
- 一次重构一个 commit；后续小修单独 commit。
- 推送：`git push <远程1> main`；`git -c http.proxy=<代理> push <远程2> main`。
- **隐私红线**：提交前 `grep -rn "token\|password\|ghp_\|gitee_<hash>" <系列>/` 扫一遍。

## 部署

```bash
cp <plugins>/<模组>/<模组>.dll <系列>/work/original/<模组>_<旧版本>_original.dll   # 先备份
cp src/<模组>/bin/Build/<模组>.dll <plugins>/<模组>/
cp src/<模组>/bin/Build/language/*.json <plugins>/<模组>/language/
md5sum <src dll> <deployed dll>   # 前 12 位一致
```

用户的 cfg 要动时（默认值变更）在部署步骤里直接改，并在回复里说明。

## 记忆（每轮收尾必做）

- 日志 `memory/<日期>.md`（append-only）：输入包、根因、修法、坑、产物路径、MD5、提交哈希。
- `memory/MEMORY.md`：长期约定 + 踩过的坑（按主题）+ 移植进度行。
- 新的**通用**坑同时更新到本 skill 对应的 `references/*.md`（用户已授权）。
