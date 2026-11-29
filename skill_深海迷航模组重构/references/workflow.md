# 标准工作流（10 步）

## 1. 解压

```bash
mkdir -p <系列>/{src,work/original}
python -c "import zipfile; zipfile.ZipFile(r'<zip>').extractall('<系列>/work/original')"
```

记下结构：DLL、Assets/bundle、Localization、有没有 `Config/`、有没有 Configuration Manager 的 DLL。
**单 DLL + 大 bundle** 是最常见的形态。`work/original/` 不入库，也是原 DLL 的备份位置。

## 2. 查安装与日志

```bash
find <plugins> -iname "*<模组>*" -exec ls -la {} \;
grep -n -i "<模组>" <LogOutput.log> | grep -v "File Tree"
grep -n "\[Error\|Exception\|\[Fatal" <LogOutput.log> | grep -v "RestoreEquipment\|JukeBox"
```

- 没装过 → 没日志，纯靠代码分析（QuickSlotsPlus 就是这样）。
- 装过 → **日志是第一手证据**。把该模组的所有异常、`MissingMethodException`、`TypeLoadException`
  逐条看堆栈，再去看代码。
- 两条固定的老面孔可以忽略：`Equipment.RestoreEquipment ... no longer compatible`（SlotExtender 存档槽位冲突）、
  `JukeBox: no base manager`（FCS 旧存档实例）。
- 日志里只有一行 `Loading [X]` 没有后续 → 要么补丁没生效，要么模组启动时不打日志，两种都要查。

## 3. 反编译 + 找源码（并行）

```bash
ilspycmd -p -o work/decompiled <dll>
find work/decompiled -name "*.cs" -not -path "*CompilerServices*" -not -path "*Diagnostics*" | wc -l
```

同时：Nexus 页面找 GitHub 链接 → `curl -s https://api.github.com/repos/<owner>/<repo>/tags`
确认有与 DLL 版本一致的 tag → 下载 tarball 只解压模组目录。

| 情况 | 选择 |
|---|---|
| 作者仓库有同版本源码 | **用源码**（DeExtinction 5683 行 vs 反编译 7847 行；SnapBuilder 12 个错 vs 反编译 128+） |
| 没源码，但反编译质量能接受 | 归一化反编译（QuickSlotsPlus、MoreChipSlots、RadialTabs） |
| 没源码，协程/状态机多 | 直接**手工重写**（EasyCraft 1585 行、ECC） |
| 上游用 publicized 编译 | 无论哪条路都要做 `publicized-access.md` 的替换 |

## 4. 建项目

复制 `templates/csproj.template`，改 `AssemblyName`、`Version`，按需增删 `UnityEngine.*Module` 引用：

| 代码用到 | 要加的引用 |
|---|---|
| `Sprite`/`Texture2D` | `UnityEngine.CoreModule` 已含 |
| `ImageConversion`（`LoadImage`） | `UnityEngine.ImageConversionModule` |
| `Physics.Raycast` | `UnityEngine.PhysicsModule` |
| `Animator` | `UnityEngine.AnimationModule` |
| `TextMeshPro` | `Unity.TextMeshPro.dll` |
| `FMODAsset`/`Sound`/`MODE` | `FMODUnity.dll`（在 Managed） |
| `AssetBundle` | `UnityEngine.AssetBundleModule` |
| `Input.GetKey` | `UnityEngine.InputLegacyModule` |
| Nautilus `ImageUtils`/`Options` | `plugins/Nautilus/Nautilus.dll` |
| 依赖 ECC | `plugins/ECCLibrary/ECCLibrary.dll`——**链接重构版，编译期就能发现 API 不兼容** |

资源与语言文件用 `Link` 放到 `assets/`、`language/`、`Localization/`：

```xml
<None Include="assets\**\*.png" Link="Assets\%(Filename)%(Extension)">
  <CopyToOutputDirectory>PreserveNewest</CopyToOutputDirectory>
</None>
```

**坑**：`Link="Assets\%(RecursiveDir)%(Filename)..."` 会多出一层 `Assets/Assets/`，去掉 `RecursiveDir`。

**坑**：Windows 大小写不敏感，bundle 文件 `subnauticamap` 和源码目录 `SubnauticaMap/` 同名，
`rm -rf` 会把源码一起删——资源一律放 `assets/`，删除前先 `ls` 确认。

## 5. 归一化到 0 错误

按 `decompile-normalization.md` 逐类修。**策略**：
- 先修语法错（`ref`、`op_Implicit`），再修语义错（`Object` 歧义、嵌套类型、publicized）。
- **每一类用一次正则/脚本批量处理，然后立刻编译看计数**。如果错误数不减反增，立刻回滚——
  SnapBuilder 正则归一化从 128 涨到 252 就是没及时止损。
- 复杂/多次修改的文件直接整份 `Write`，别在 bash heredoc 里套带转义的 Python/C# 字符串
  （`\r?\n`、`\n` 会被 shell 吃掉）。含转义序列的改动一律用 Edit 工具。

## 6. 类型清单对比

```bash
ilspycmd -l c work/original/<...>.dll | sort > work/t1.txt
ilspycmd -l c src/<...>/bin/Build/<...>.dll | sort > work/t2.txt
comm -23 work/t1.txt work/t2.txt   # 只在旧版：必须是死代码或 polyfill
comm -13 work/t1.txt work/t2.txt   # 只在新版：只能是自己加的辅助类
```

允许缺失的：`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`、`System.Index/Range`、
`<PrivateImplementationDetails>`、`Properties/AssemblyInfo`——都是编译器 polyfill。
**不允许缺失的**：任何业务类。删除死代码前先 `grep -rn` 确认无引用。

## 7. 修 bug / 性能

优先级：**日志里有证据的 > 用户点名的 > 扫描出来的**。扫描清单见 `performance-patterns.md`。

每个修复都要在 README 里写清"现象 → 根因 → 改了什么"。拿不准的不要改，写进 README 的"没动的"段落。

## 8. 汉化 / 选项

见 `localization.md` 与 `config-and-mods-options.md`。用户点名要做的：Mods 选项汉化、
简体中文语言包、新增参数（按用户给的语义、范围、默认值）。

## 9. 部署验证

```bash
cp <plugins>/<模组>/<模组>.dll <系列>/work/original/<模组>_<旧版本>_original.dll   # 先备份
cp src/<模组>/bin/Build/<模组>.dll <plugins>/<模组>/
md5sum src/.../x.dll <plugins>/.../x.dll   # 两边一致才算部署成功
```

- 已有的 cfg **不会被新默认值覆盖**（BepInEx 只在 key 不存在时写默认值）。要让老用户拿到新默认值，
  要么直接改用户的 cfg，要么在代码里做"值 == 旧默认 → 换新默认"的迁移。
- 然后交给用户实机。用户回来后**先读日志**：该模组的异常必须归零。
- 升级/降级 DLL 后注意旧的子目录（`plugins/Tobey/<模组>/`）要删，否则**同一插件加载两次**。

## 10. 打包提交

见 `delivery.md`。顺序：`package.py` → `release/` → 系列 README → 根 README 加一行 + 一段 →
`git add -A` → commit（**提交信息写清 why，不写"更新文件"**）→ 双推 → 记忆（日志 + MEMORY）。

提交前 `git status --untracked-files=all | grep work/`，确认 `work/decompiled`、`work/ghsrc`、`*.pyc`、
反编译的游戏类副本都没进索引（`.gitignore` 加 `**/work/ghsrc/`、`**/work/gamecls/`、`__pycache__/`）。

## 验证清单（每个模组收尾时过一遍）

- [ ] `dotnet build` 0 错误
- [ ] 类型清单对比通过（业务类一一对应）
- [ ] 部署后 MD5 一致
- [ ] 用户实机后日志里该模组异常 = 0
- [ ] `release/` 只有成品 zip，无源码 zip
- [ ] 系列 README 有"与上游的差异"表（改了什么 / 没动什么 / 为什么）
- [ ] 根 README 表格 + 段落已加
- [ ] 两个远程都推成功
