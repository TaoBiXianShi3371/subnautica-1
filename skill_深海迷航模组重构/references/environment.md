# 环境与工具

所有路径都是示例值，**按用户实际环境改**。仓库里不要出现用户名、账号、令牌。

## 路径约定

| 项 | 示例 | 说明 |
|---|---|---|
| 游戏目录 | `D:\game\steam\steamapps\common\Subnautica` | Steam 默认位置 |
| Managed | `<游戏目录>\Subnautica_Data\Managed` | 真实程序集：`Assembly-CSharp.dll`、`UnityEngine.*.dll`、`FMODUnity.dll`、`Newtonsoft.Json.dll` |
| BepInEx core | `<游戏目录>\BepInEx\core` | `BepInEx.dll`、`0Harmony.dll` |
| 插件目录 | `<游戏目录>\BepInEx\plugins` | `<模组>/<模组>.dll`，一插件一目录 |
| 配置 | `<游戏目录>\BepInEx\config` | BepInEx cfg（`<GUID>.cfg`）；Nautilus 的在 `<Menu名>/config.json` |
| 日志 | `<游戏目录>\BepInEx\LogOutput.log` | 每次启动覆写 |
| Unity 日志 | `%USERPROFILE%\AppData\LocalLow\Unknown Worlds\Subnautica\Player.log` | **硬崩（StackOverflow、原生崩溃）时比 BepInEx 日志多几行**，末尾停在崩溃前最后一行 |
| 工具 | `D:\TOOL`（`dotnet`、`ilspycmd`） | .NET SDK 与 ILSpy 8.2 |
| Python | `D:\CODE\python\python.exe` | 3.15 + pip；**没有 PIL / numpy / requests**。图像走无头浏览器或 `zlib+struct` |
| 仓库 | `<仓库根>`（monorepo） | 一个系列一个目录 |

## 构建命令

```bash
DOTNET_ROOT=D:/TOOL/.NET DOTNET_ROLL_FORWARD=Major D:/TOOL/.NET/dotnet.exe build <系列>/src/<模组> -c Release -v m
```

- 只看错误：`2>&1 | grep -oE "[A-Za-z]+\.cs\([0-9]+,[0-9]+\): error CS[0-9]+: .*" | sort -u`
- 计数：`grep -cE "error CS"`
- `DOTNET_ROLL_FORWARD=Major` 是让新版 SDK 跑老版 `dotnet` host 必须的。

## ilspycmd 8.2

```bash
# 整个 DLL 反编译成项目
D:/TOOL/ilspycmd/ilspycmd.exe -p -o work/decompiled <dll>

# 列类型（没有 --list-types；-t 过滤也不生效，要整份输出后 grep）
D:/TOOL/ilspycmd/ilspycmd.exe -l c <dll> | sort > work/t1.txt

# 只反编译一个类（查游戏私有成员时用）
D:/TOOL/ilspycmd/ilspycmd.exe -t Creature -o work/gamecls <Managed>/Assembly-CSharp.dll

# 看 IL（确认 call vs callvirt、补丁目标）
D:/TOOL/ilspycmd/ilspycmd.exe -il <dll> | grep "EscapePod::"
```

**ILSpy 8.2 输出质量很差**，反编译产物必须归一化（见 `decompile-normalization.md`）。

## 其他工具

| 工具 | 用途 |
|---|---|
| `dnfile`（pip） | 读 .NET 元数据：`CustomAttribute` 表还原 `BepInDependency` 丢掉的参数、`FieldRVA` 表还原 `<PrivateImplementationDetails>` 数组 |
| `codeload.github.com/<owner>/<repo>/tar.gz/refs/tags/<tag>` | 下载作者源码 tarball；`git clone --sparse` 在这个网络下失败，tarball 更稳 |
| `comm -23 t1 t2` / `comm -13` | 类型清单对比：只在旧版里的 / 只在新版里的 |
| `py_compile.compile(f, doraise=True)` | 批量改 `package.py` 后的语法校验 |

## 隐私红线（绝不进仓库）

- 远程仓库地址、账号名、**令牌 / token / 密码**——由用户在推送时临时提供，用完即弃。
- 本地代理地址（GitHub 直连 SSL 握手失败时需要）——写在 skill 里只放占位。
- Release ID、用户目录路径（`C:\Users\<name>`）。
- 需要时写成 `<占位>` 并备注"请用户补充"。

## 推送

两个远程：一个可直连；另一个直连 `schannel` 握手失败，需 `git -c http.proxy=<本地代理> push`。
推送命令模板：

```bash
git push <远程1> main
git -c http.proxy=<本地代理> push <远程2> main
```
