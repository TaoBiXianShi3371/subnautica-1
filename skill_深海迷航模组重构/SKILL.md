---
name: skill_深海迷航模组重构
description: 《深海迷航》(Subnautica) BepInEx 模组的反编译重构、移植、修 bug、性能优化、Mods 选项与简体中文本地化、打包发布的标准流程与踩坑手册。当用户给出模组压缩包、说"下一个模组 / 重构 / 反编译 / 移植 / 排查日志 / 汉化 mods 选项 / 打包成品"，或讨论 BepInEx、Nautilus、Harmony、AccessTools、publicized 程序集、ilspycmd 时加载。
---

# 深海迷航模组重构

把 Nexus 上下载的成品模组（通常只有 DLL）重建成可维护的源码：反编译 → 按真实游戏程序集重新编译 →
修 bug 与性能问题 → 汉化 → 打包成品。本仓库已用这套流程完成 12 个系列，下面的每一条坑都真实踩过。

## 核心原则（先读这个）

1. **行为基线 = 成品 DLL。** 重构的目的是"能编译、行为一致、顺手修已知问题"，不是重新设计。
   改动前后用 `ilspycmd -l c` 对比类型清单，业务类型必须一一对应。
2. **能找到作者源码就别硬啃反编译。** 反编译 2662 行里塞 128 处 `((T)(ref x))`，正则越修越乱
   （错误从 128 膨胀到 252）；作者仓库同版本源码只有 12 个编译错误。顺序：
   Nexus 页面 → GitHub 搜 `<模组名> subnautica` → 确认 tag/版本号与 DLL 一致 → `codeload` 下载 tarball。
3. **最小改动。** 用户说"只调 bug 和性能"就只动这两类；功能逻辑没复现出问题的，原样保留。
   每次改动都要能回答"这行为什么必须改"。
4. **补丁失败就让原版接手。** 所有 Harmony 前缀统一 `失败 → return true`，`PatchAll` 必须包
   `try/catch`——一个补丁炸了不能拖垮整个插件。
5. **绝不改第三方模组的 prefab。** 跨模组视觉改动一律不做（剥掉 HabitatPlatform 的外壳会让甲板一起消失）。
6. **先读日志再下结论。** 游戏日志已授权每轮自行读取，任何"我猜是 X 导致的"都要先在日志里找证据。

## 标准工作流

```
 1. 解压         work/original/，列出文件与体积
 2. 查安装与日志  游戏目录是否已装？LogOutput.log 里该模组的全部记录 + 全部 [Error/Exception]
 3. 反编译        ilspycmd -p -o work/decompiled <dll>；同时找作者源码（原则 2）
 4. 建项目        templates/csproj.template → 真实程序集引用 → DOTNET_ROOT=D:/TOOL/.NET dotnet build
 5. 归一化        按 references/decompile-normalization.md 逐类修到 0 错误
 6. 类型对比      ilspycmd -l c 旧/新各一份，comm 对比，只允许少编译器 polyfill
 7. 修 bug/性能   先修日志里有证据的；再按 references/performance-patterns.md 扫一遍
 8. 汉化/选项     用户要求时做：references/localization.md + references/config-and-mods-options.md
 9. 部署验证      备份原 DLL → 覆盖到 plugins/<模组>/ → 用户实机 → 读日志确认
10. 打包提交      work/package.py → release/（只打成品）→ README → git commit → 双推 → 记忆
```

每一步的细节与命令见 `references/workflow.md`。

## 环境约定

| 项 | 值 |
|---|---|
| 游戏 | `<游戏目录>`（示例 `D:\game\steam\steamapps\common\Subnautica`，按实际改） |
| 日志 | `<游戏目录>\BepInEx\LogOutput.log`；硬崩另看 `AppData\LocalLow\Unknown Worlds\Subnautica\Player.log` |
| .NET SDK | `DOTNET_ROOT=<.NET 目录>` + `DOTNET_ROLL_FORWARD=Major`，target `net472` |
| 反编译 | `<工具目录>\ilspycmd\ilspycmd.exe`（8.2，列类型用 `-l c`，没有 `--list-types`） |
| 仓库 | `<仓库根>`（monorepo，一个系列一个目录，并列） |
| 远程 | 两个远程仓库，地址由用户补充；**令牌绝不写进任何文件**，由用户临时提供 |

完整说明与工具用法见 `references/environment.md`。

## 参考索引

| 文件 | 内容 | 什么时候看 |
|---|---|---|
| `references/workflow.md` | 10 步流程的逐条命令、日志排查清单、验证标准 | 每个模组开始时 |
| `references/decompile-normalization.md` | 反编译产物归一化：`((T)(ref x))`、`op_Implicit`、嵌套类型、`nameof`、`BepInDependency` 丢参数；**§15 是 60+ 文件大模组的分波分诊顺序**（262→0 实战） | 编译报错时逐类查 |
| `references/publicized-access.md` | 上游用 publicized 程序集直接访问私有成员 → `AccessTools` 映射表，含 `static class`/`List<T>`/ref 的各种坑 | CS0117/CS0122/CS1061 时 |
| `references/harmony-pitfalls.md` | 补丁目标有重载、`PatchAll` 无保护、`ref` 写回不可靠、`Prepare` 保护、`HarmonyWrapSafe` | 写/改补丁时 |
| `references/game-api-changes.md` | 当前游戏版本相对旧模组的 API 变更（`uGUI.GetDisplayTextForBinding` 没了、`ModKeybindOption` 删了……） | `MissingMethodException`/`TypeLoadException` 时 |
| `references/runtime-pitfalls.md` | Unity/游戏运行时陷阱：`GameInput` 初始化时机、协程被异常打断、`base.Start()`→StackOverflow、DLR、每帧 NRE、**`SubName` 覆盖部件颜色、SpriteAtlas 精灵取像素走不通、`HandReticle` 进度重置、共享 `Event` handler 防抛** | 玩家反馈"卡住/没反应/硬崩"时 |
| `references/performance-patterns.md` | 性能反模式清单（每帧空补丁、每次调用读文件、热路径反射……） | 扫描阶段 |
| `references/localization.md` | 汉化三套方案（外置语言包 + Harmony 前缀 / `Language.main.Get` / `ConfigEntry` 迁移）与选择标准 | 用户要"汉化 mods 选项"时 |
| `references/config-and-mods-options.md` | 配置系统（BepInEx `ConfigFile` / Nautilus `ConfigFile`）与 Mods 选项注册 | 加配置项时 |
| `references/delivery.md` | 交付结构、打包、README、提交、release 规则、隐私红线 | 收尾阶段 |
| `references/merging-mods.md` | 两个模组合并成一个：可行性判定表、最小化搬运清单、必做的四个保护 | 用户说"合并"/"少一个模组"时 |
| `references/bug-casebook.md` | 18 个系列各一条经典 bug：现象 → 根因 → 修法 | 遇到相似现象时翻 |
| `references/code-review-checklist.md` | **收尾自查清单**：值类型判空、解锁时机、标签页隐藏、`storageRoot`、存档目录、publicized、生命周期 —— 全是日志里查不到的静默失败 | 每个模组收尾前必过 |
| `templates/` | csproj、package.py、PrivateAccess/GameAccess、Localization、OptionsLocalization、README 骨架 | 建项目时复制 |

## 用户已定下的规则（后续更新也记在这里）

- **release 只放成品**，不再打包源码 zip（`package.py` 里不生成 `*_Source.zip`）。
- **插件目录** = `DLL + Assets + language + LICENSE(+运行库)`，**禁止任何 `Configurations/*.json`**；
  可调项是代码内常量或 BepInEx cfg。C# 源码**不允许中文字符串**，玩家可见文本一律英文 key 经语言文件解析。
- **`English.json` 绝不能注册进 Nautilus 的 English 行**（第二次 `RegisterFolder` 会把中文 TechType 名覆盖回 ClassID）。
- 中文产物命名：`<中文名>_<依赖>_v<版本>.zip`，依赖 Nautilus 的加 `_Nautilus` 后缀；固定规则直接覆写，不加 `_rN`。
- 用户明确说"只调 bug 和性能逻辑，否则不需要改动"时，**严格只动这两类**，死代码也要在 README 里列清楚再删。
- 用户要求去掉作者的包裹文件夹（如 `plugins/Tobey/<模组>/`）时，拉平到 `plugins/<模组>/`，但 **DLL 文件名不变**。
- **Mods 选项汉化、简体中文语言包**：默认要做；新增参数（如蛋生成速率、每层缩小比例）按用户给的语义和默认值实现。
- **合并两个模组时采用最小化改动**：搬运，不重写算法；GUID / Harmony ID / 配置类沿用字段多的那一方，
  被吸收的代码用 `using Plugin = ...;` 别名零改动搬入；加一个 `Enable<X>` 开关补偿"只装一个"的可选性。
- 每轮改动后用户实机验证，**日志里该模组的异常必须归零**才算完成。
