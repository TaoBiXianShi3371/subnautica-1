# 零度之下内容加载器（BZtoSNLoader）

**Below Zero to Subnautica Loader**：让《深海迷航》（Subnautica 1）的模组在运行时直接读取本机
《深海迷航：零度之下》（Subnautica: Below Zero）的 Addressables 资源包、FMOD 音频库和语言文件，
是 Below Zero Creatures 等内容移植模组的前置库。库自己不给游戏添加任何物品或生物。

> 来源：反编译自上游 **1.2.0**（Audio Loading Update）成品 `BZtoSNLoader.dll`，按真实游戏程序集
> 重新编译（SDK 8 / C# 12 / net472）。插件 GUID 与版本保持上游不变。
> 依赖：BepInEx 5.4.x、Nautilus ≥ 1.0.0.57（`com.snmodding.nautilus`），以及本机安装的
> Subnautica: Below Zero（只读取文件，不需要给 BZ 安装任何模组）。

| 项 | 值 |
|---|---|
| 中文名 | 零度之下内容加载器 |
| 英文名 | Below Zero to Subnautica Loader |
| 版本 | 1.2.0（未加 `+1`，保持上游版本号） |
| 作者 | 上游 `BepInPlugin` 未标注；程序集 Company 为 `BZtoSNLoader`，控制台帮助里署名 "BtW's Assets Gallery" |
| 插件 GUID | `com.snmodding.BZtoSNLoader`（Harmony ID 同名） |
| 插件文件 | `BepInEx/plugins/BZtoSNLoader/BZtoSNLoader.dll` |
| 程序集名 | `BZtoSNLoader` |
| 依赖 | `com.snmodding.nautilus` 1.0.0.57（硬依赖） |

## 安装

把 `release/零度之下内容加载器_Nautilus_v1.2.0.zip` 解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/BZtoSNLoader/
├── BZtoSNLoader.dll
├── 3rd-Party-Licenses.txt
└── LICENSE.txt
```

必须另装 Nautilus。还需要本机有一份 Subnautica: Below Zero：默认自动在 Subnautica 上一级目录找
`../SubnauticaZero`（本机即 `D:/GAME/steam/steamapps/common/SubnauticaZero`）；找不到时读 cfg 的
`PathToBZFolder`；再找不到会在主菜单弹出警告窗口（Open Plugin Folder / Edit BZ Path / Quit Game /
Purchase Subnautica: Below Zero on Steam）并阻止进入游戏。

## 配置项（BepInEx cfg）

cfg 文件：`BepInEx/config/com.snmodding.BZtoSNLoader.cfg`

| 段 | 键 | 类型 | 默认值 | 说明 |
|---|---|---|---|---|
| `BelowZero` | `PathToBZFolder` | string | `C:\Program Files (x86)\Steam\steamapps\common\SubnauticaZero` | BZ 安装根目录（exe 所在目录，macOS 为 `.app` 所在目录） |

无范围限制、无其它可调项、无 Mods 选项页。路径校验要求：

- Windows：`<root>/SubnauticaZero_Data/StreamingAssets/aa/StandaloneWindows64` 下存在
  `shadowleviathan.prefab_414f7245007e8f135caaae693fbdf7d5.bundle`；
- macOS：`<root>/SubnauticaZero.app/Contents/Resources/Data/StreamingAssets/aa/StandaloneOSX` 同上；
- 语言目录 `<StreamingAssets>/SNUnmanagedData/LanguageFiles/English.json`；
- 音频库目录 `<StreamingAssets>` 下存在 `Player.bank`（`bankName + ".bank"`）。
- 其它平台直接抛 `Unsupported platform detected!`。

## 控制台命令（F1 控制台）

| 命令 | 参数（默认值） | 作用 |
|---|---|---|
| `audiobz <bzSoundName>` | 必填 | 按 `fmodFilePaths.json` 解码一条 BZ FMOD 采样并注册为自定义声音，在玩家位置 `PlayOneShot` |
| `galaudiobz` | 无 | 依次播放 `fmodFilePaths.json` 里的全部 BZ 音频（调试用，耗时很长） |
| `spawnbz <prefabName> [count=1] [distance=12]` | | 用 `BZAssetLoader` 加载 BZ Addressables 预制体，并在玩家前方 `distance` 处生成 `count` 个 |
| `bzgal all [filter]` | filter 可空 | 画廊模式：沿玩家起始位置 X 轴从 12m 起依次摆放所有 BZ `.prefab`（可子串过滤）；每个占位方块用 `StasisFieldMaterial`，间距按包围盒 `size.x` clamp 到 0–50m |
| `bzgal reset` | | 销毁画廊生成物并停止生成协程 |
| `bzgal help` / 无参数 | | 打印用法（英文） |

## 对外 API 与协议（保持上游兼容）

公共 API 与 1.2.0 一致（`ilspycmd -l c` 对比业务类型 1100 个全部对应，公共声明逐行比对一致）：

- `BZtoSNLoader.MyPluginInfo`：`PLUGIN_GUID = "com.snmodding.BZtoSNLoader"`、
  `PLUGIN_NAME = "Below Zero to Subnautica Loader"`、`PLUGIN_VERSION = "1.2.0"`。
- `BZtoSNLoader.BZLocalizationLoader`（`public static`）
  - `string[] GetLocalization(string[] requestedKeys, bool warnMissing, string languageOverride = null)`：
    从 BZ 的 `SNUnmanagedData/LanguageFiles/<当前语言>.json`（LitJson 解析）按 key 取文本，
    缺文件回退 `English.json`，缺 key 时 `warnMissing` 则打 Warning 并原样返回 key。
    只能在 `WaitScreen.IsWaiting` 期间调用，否则抛异常；找不到 BZ 路径抛异常。
    加载界面结束（`WaitScreenHandler.RegisterLateLoadTask` 回调）时清空缓存。
- `BZtoSNLoader.BZAssetLoader`（`public static`）
  - `readonly record struct AssetKey(string Path)`。
  - `IEnumerator LoadAssetAsync<T>(AssetKey asset, IOut<T> result) where T : Object`：
    Addressables 路径 → 由内嵌 `assetPathToBundleDeps.json` 查依赖链（`[主包, 依赖1, ...]`，
    逆序先加载依赖再加载主包），经 `BZBundlePatcher` 改写后通过 `AssetBundle.LoadFromMemoryAsync` 加载，
    按 `GetAllAssetNames()` 文件名匹配取资源。未知路径抛 `InvalidKeyException`；包内缺该文件名抛异常；
    主包已被外部加载返回 `default(T)` 并打 Error。
- `BZtoSNLoader.BZAudioLoader`（`public static`）
  - `readonly record struct FMODRaw(string name)`；
    `record RawNameResult(FMODRaw raw, ReadOnlyMemory<byte> data)`。
  - `void RequestWaitScreenLoadAudio(FMODRaw raw, Action<RawNameResult> onLoaded)` 及数组重载：
    登记加载界面期间的音频解码请求（必须在 late 任务开始前登记，否则抛异常；未知名抛 `InvalidKeyException`）。
    由 `WaitScreenHandler.RegisterAsyncLoadTask` 任务按 bank 分组用 `FModBankParser` 读 `.bank`、
    `Fmod5Sharp` 重建标准文件格式（如 Ogg/WAV 字节），逐个触发单条/数组回调；解码失败打 Error 并跳过回调；
    完成后清空队列并 `RuntimeManager.StudioSystem.flushCommands()`。
- `BZtoSNLoader.Extensions.FmodExtensions.createSound(this FMOD.System system, ReadOnlyMemory<byte> data, FMOD.MODE mode, ref CREATESOUNDEXINFO exinfo, out FMOD.Sound sound)`：
  把内存字节数组直接交给 FMOD `createSound`（`OPENMEMORY_POINT` 标志直接返回 `(RESULT)39`）。
- `DependencyDataFormat.FMODAudioLocator(string bankName, int sampleIndex)`、`BZBundlePatcher`、
  `ManagedBundleLoader`、`BZGameData`、`BZPathLocator` 为 internal 实现。

数据协议（内嵌在 DLL 中，按原逻辑名 `GetManifestResourceStream` 读取）：

- `BZtoSNLoader.Resources.assetPathToBundleDeps.json`（10.81 MB）：`Newtonsoft.Json` 反序列化为
  `{ assetPathToBundleDeps: { "<Addressables 路径>": ["<主 bundle 文件名>", "<依赖 bundle 文件名>", ...] } }`。
- `BZtoSNLoader.Resources.fmodFilePaths.json`（0.66 MB）：`{ fileNameToLocation: { "<FMOD 事件名>": { bankName, sampleIndex } } }`。
- `BZtoSNLoader.Resources.classdata.tpk`（1.54 MB）：AssetsTools.NET 的 Unity 2019.4.36f1 ClassDatabase。
- `Fmod5Sharp.Util.vorbis_headers_converted.json`（0.84 MB）：Fmod5Sharp 重建 Vorbis 头数据。
- `BZtoSNLoader.Resources.System.*.dll`（8 个，共约 1.33 MB）：启动时 `Assembly.Load(raw)` 加载的
  net462 运行库（Buffers / IO.Pipelines / Memory / Numerics.Vectors / Text.Encodings.Web /
  Text.Json / Threading.Tasks.Extensions / ValueTuple），供 Fmod5Sharp 的 System.Text.Json 使用。

Bundle 改写协议（`BZBundlePatcher`）：把每个 bundle 内部 CAB 名改成 `CAB-BZ-<guid>`，清空
MonoBehaviour / MonoScript 的脚本类型引用和 hash（去掉 BZ 脚本依赖），把 `m_AssetBundleName` /
`m_Name` 改为新 GUID 文件名并同步 `m_Dependencies`、Texture2D/Mesh 的 `m_StreamData.path`、
`PreloadData` 依赖和 `archive:/...` 外部路径。`ManagedBundleLoader` 以文件名做引用计数，
归零时 `AssetBundle.Unload(true)`。

## 为什么 DLL 有 16.69 MB

| 组成 | 大小（约） | 说明 |
|---|---:|---|
| 内嵌 `assetPathToBundleDeps.json` | 10.81 MB | 全量 Addressables 资源→bundle 依赖表；JSON 可压缩，zip 里只剩 2.5MB |
| 内嵌 `classdata.tpk` | 1.54 MB | AssetsTools 的 Unity 类型数据库 |
| 内嵌 `fmodFilePaths.json` | 0.66 MB | 全量 FMOD 事件→bank/采样索引表 |
| 内嵌 `vorbis_headers_converted.json` | 0.84 MB | Fmod5Sharp Vorbis 头数据 |
| 内嵌 8 个 `System.*.dll` | 1.33 MB | 运行时 `Assembly.Load` 的 net462 辅助程序集 |
| 合并进来的第三方源码编译出的 IL | 约 1.5 MB | AssetsTools.NET、Fmod5Sharp、FModBankParser/FModBankMerger、NAudio.Core、OggVorbisEncoder、SevenZip(LZMA)、LZ4ps、SubstreamSharp、BitStreams、IndexRange |

即 **15.2 MB 是必须原样嵌入的资源**（运行时按原名读取，缺一不可），其余是 IL 代码。
这些资源都保存在 `src/BZtoSNLoader/resources/`（共 12 个文件），csproj 里逐项指定
`LogicalName` 嵌入且不复制到输出目录；`work/original/` 只放上游原包备份（gitignore）。

## 与上游的差异

行为基线 = 上游 1.2.0 成品 DLL；未改动任何加载/解码/改写逻辑。

| 类别 | 上游 | 本版 | 原因 |
|---|---|---|---|
| 版本检测/反盗版 | 无游戏版本检测、无联网、无反盗版逻辑 | 同样没有；保留"未找到 BZ 安装"检测与弹窗 | 该检测是核心功能（决定能否读取 BZ 数据），不是版本检测 |
| 刷屏日志 | 启动时逐条打印 8 个 `Loaded Resource Assembly: ...`、`Loaded Dependency Data!`；`galaudiobz`/`bzgal all` 每处理一个资源打一条 `Loading... i/N \| path`；`Debug.LogFormat("Spawning ...")` | 删除上述逐项日志；仅保留启动 `Finished Loading!` 与语言加载一次的 `Loaded N entries...` | 去除日志刷屏 |
| 死代码 | `AudioCommands.DumpAudioPaths()`（无引用，硬编码 `C:\Program Files (x86)\...\SubnauticaZero` 并把 `fmodFilePaths.json` 写到插件目录，含 `LogDebug`） | 删除 | 未被引用、路径过时且会写文件 |
| 诊断文本 bug | `BZPathLocator` 校验失败时任何目录/文件都报 `paths.AddressablesFolder`；`BZAudioLoader` 无效音频名报整个 `rawNames` 数组 | 改为报实际 `path` / `fmodRaw.name` | 仅修正错误信息 |
| 编译兼容 | 用 C# 15 预览特性（`[Union]`、extension 块）与 publicized 程序集编译，直接访问 `TaskResult<T>.value` 私有字段 | `FMODRawNameCallback` 改为普通 struct（保留两个构造与 `Value`）；extension 改为普通静态扩展方法；`TaskResult<T>.value` 改调用 `Get()`；`Record RawNameResult` 的 `data` 保持同名属性但改为可写 `set`（上游逻辑需要在回调里赋值） | SDK 8 重新编译必需，公共调用签名不变 |
| 反编译归一化 | — | 清理 ILSpy 的 `((T)(ref x))`、`op_Implicit`、`Object`/`Task` 歧义、`set_X()` 赋值改对象初始化器、`ref`→`out`、`Embedded`/`IsExternalInit` 等 polyfill，删除 4 个无引用的 `<PrivateImplementationDetails>` 静态数据类 | 0 错误 0 警告；类型清单只剩编译器生成的状态机/闭包命名差异与缺失 `IsReadOnlyAttribute` polyfill |
| 本地化/选项 | 无 language 目录、无 Mods 选项 | 同上游；未添加 `language/` | 库没有玩家可调选项；唯一可见文本是缺失 BZ 时的警告弹窗和控制台帮助（硬编码英文） |

**没动的**：`BZBundlePatcher` 改写规则、`ManagedBundleLoader` 引用计数、资产依赖递归顺序、
FMOD bank 分组解码、`WaitScreenHandler` 任务注册时机、缺失 BZ 警告弹窗全部 UI 行为、
`BepInDependency` 版本约束。未修复已知上游限制（见下）。

## 目录

- `src/BZtoSNLoader/`：反编译归一化后的全部源码（主命名空间 + 合并的第三方库）、
  `resources/`（12 个嵌入资源，15.2 MB）、`3rd-Party-Licenses.txt`、`BZtoSNLoader.csproj`
- `work/`：`package.py`、`build_final.log` 等构建日志；`original/` 与 `decompiled/` / `decompiled_new/` 是上游原包与反编译对照（不入库）
- `../release/零度之下内容加载器_Nautilus_v1.2.0.zip`：DLL + 3rd-Party-Licenses + LICENSE

第三方许可（AssetsTools.NET、Fmod5Sharp、SubstreamSharp、FModBankParser 等，MIT / Apache-2.0）
原文保留在 `3rd-Party-Licenses.txt`，随 zip 分发。

## 已知限制 / 未验证

- 本版未部署、未实机运行（按要求未改游戏目录），只做了编译、类型/公开 API 对比与资源存在性检查。
- 运行时强依赖本机 Subnautica: Below Zero 安装；自动探测只认 Subnautica 目录同级的 `SubnauticaZero`，
  其它位置必须手改 cfg 的 `PathToBZFolder`（默认值是 Windows 默认 Steam 路径，对其它盘/平台无效）。
- 仅支持 Windows 与 macOS 平台路径；Linux 未支持（上游即如此）。
- 嵌入的运行库 `System.Text.Json.dll` 是 net462 的较新版本，编译时与游戏自带/其它模组引用版本会产生
  MSB3277 版本冲突警告（已在 csproj 的 `NoWarn` 抑制；运行时先 `Assembly.Load` 这些嵌入程序集，
  Fmod5Sharp 的 JSON 反序列化依赖它们）。
- 上游设计上 `BZAssetLoader.LoadAssetAsync` 请求的 bundle 引用计数不会主动归还（保持常驻直到退出），
  属于上游行为，未改动。
