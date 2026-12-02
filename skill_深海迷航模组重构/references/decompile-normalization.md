# 反编译产物归一化

ILSpy 8.2 输出质量很差，编译前必须逐类修。按"语法错 → 语义错"的顺序，每类用一次正则批量处理，
处理后立刻编译看计数，**不减反增就回滚**。

## 1. 语法错：`((T)(ref x))` 与显式运算符

最常见，一个模组几十到上百处。

| 反编译产物 | 改成 | 说明 |
|---|---|---|
| `((Vector3)(ref v)).x` | `v.x` | 值类型成员访问 |
| `((Vector3)(ref v))._002Ector(a, b, c);` | `v = new Vector3(a, b, c);` | 构造函数被拆成 `_002Ector` |
| `((RaycastHit)(ref hit)).normal = ...` | `hit.normal = ...` | |
| `((object)(TechType)(ref t)).ToString()` | `t.ToString()` | |
| `((KeyCode)(ref k)).ToString()` | `k.ToString()` | |
| `((KeyboardShortcut)(ref s)).MainKey` | `s.MainKey` | |
| `((object)(obj)).ToString()` | `obj.ToString()` | |
| `Vector3.op_Subtraction(a, b)` | `a - b` | `op_Addition/Multiply/Division` 同理 |
| `Vector2.op_Implicit(v3)` | `(Vector2)v3` 或直接隐式 | 不能显式调用运算符（CS0571） |
| `EnumBuilder<Button>.op_Implicit(x)` | `x`（隐式转换）或 `(Button)x` | |
| `Object.op_Implicit((Object)(object)x)` | `x != null` | 注意 `!Object.op_Implicit(...)` → `x == null`，**先替换带 `!` 的** |
| `LayerMask.op_Implicit(x)` | `(LayerMask)x` | |

批量正则（Python，先处理 `_002Ector` 再处理成员访问）：

```python
s = re.sub(r'\(\((\w+(?:\.\w+)*)\)\(ref ([A-Za-z_][\w.]*)\)\)\._002Ector\(([^;]*)\);', r'\2 = new \1(\3);', s)
s = re.sub(r'\(\((\w+(?:\.\w+)*)\)\(ref ([A-Za-z_][\w.]*)\)\)', r'\2', s)
s = re.sub(r'\(\((\w+(?:\.\w+)*)\)\(object\)([A-Za-z_][\w.]*)\)', r'\2', s)
```

**⚠️ 括号必须保留**：`Foo((Object)(object)x)` 里的 `((Object)` 第一个 `(` 就是**函数调用的左括号**。
把 `((T)(object)x)` 直接替换成 `x` 会得到 `Foox`（ResourceMonitor 踩过，报 `DestroyImmediatecomponent`）。
正确替换是 `(x)`：

```python
s = re.sub(r'\(\((\w+(?:\.\w+)*)\)\(object\)([A-Za-z_][\w.]*)\)', r'(\2)', s)
s = re.sub(r'\(\((\w+(?:\.\w+)*)\)\(ref ([A-Za-z_][\w.]*)\)\)', r'(\2)', s)
```

**止损线**：正则跑完错误数不降反升（通常是语义错提前暴露），**不要继续在反编译产物上叠正则**，
回去找作者源码或手工重写。

### 1.1 `out` 被反成 `ref`（CS1620）

ILSpy 常把游戏方法的 `out` 参数反成 `ref`，编译报一堆 `CS1620 参数必须与关键字 out 一起传递`。
常见于：`CraftData.GetBuilderIndex(t, out g, out c, out i)`、`TechTypeExtensions.FromString(s, out t, bool)`、
`EnumHandler.TryGetValue<T>(s, out t)`、`GameObject.TryGetComponent<T>(out c)`。
**按行判断**（含这些方法名才把 `ref `→`out `），别全局替换——Harmony postfix 的 `ref __result` 是真 ref。


**⚠️ 重置源码会覆盖 csproj**：`cp -r work/decompiled/* src/<模组>/` 会用 ilspycmd 生成的那份
csproj 盖掉你写的（没有 `HintPath`）。改完 csproj 后不要再整目录复制；非要重置就把 csproj 先备份。

## 2. 语法错：`ILSpy` 的 `//IL_xxxx:` 注释与 `_002E`

- `//IL_0000: Unknown result type ...` 整行删。
- `_002E` = `.`，`_003C`/`_003E` = `<`/`>`：协程状态机类 `<Spawn>d__2` 直接保留，**不要还原 yield**
  （编译后类名不同但都是 internal，public API 一致）。

## 3. 语义错：`Object` 歧义（CS0104）

`using UnityEngine;` + 代码里裸写 `Object` → `UnityEngine.Object` 与 `System.Object` 冲突。
**每个用到 `Object` 的文件**加别名（放在最后一条 `using` 之后）：

```csharp
using Object = UnityEngine.Object;
```

`Button` 同理：`UnityEngine.UI.Button` vs `GameInput.Button`。反编译丢掉的 `using static GameInput;`
要补回来（或全限定 `GameInput.Button`）；`LabelUtil` 这类同时 `using UnityEngine.UI` 的文件要全限定。

## 4. 语义错：嵌套类型不带限定

ILSpy 把嵌套类型当顶层写，编译报 CS0246/CS0426：

| 写成 | 实际 |
|---|---|
| `Button` / `Device` / `BindingSet` / `Axis` / `State`（在 GameInput 上下文） | `GameInput.Button` 等，或 `using static GameInput;` |
| `State`（`Player.main.pda.state`） | `PDA.State` |
| `Axis`（`SetSizeWithCurrentAnchors`） | `RectTransform.Axis` |
| `CellLevel` | `LargeWorldEntity.CellLevel`（`using CellLevel = LargeWorldEntity.CellLevel;`） |
| `OnTouchEvent` | `OnTouch.OnTouchEvent` |
| `DefaultUnlockData` | `KnownTechHandler.DefaultUnlockData` |
| `EntityTag.slotType` | `EntitySlot.Type`（Creature=4） |
| `uGUI_CraftingMenu.Node` | **私有嵌套类**，只能 `object` + 反射（见 `publicized-access.md`） |
| `BindingSet.Default` | **不存在**，只有 `Primary` / `Secondary` |

## 5. 语义错：类名冲突

| 冲突 | 解法 |
|---|---|
| `RamuneLib.Utils.ImageUtils` vs `Nautilus.Utility.ImageUtils` | 调 Nautilus 的地方全限定 |
| 全局类 `Utils` vs `UWE.Utils` | `UWE.Utils.half3` 要全限定 |
| `Utils.KeyCode`（模组自己的静态类）遮蔽 `UnityEngine.KeyCode` | 签名和返回类型全限定 `UnityEngine.KeyCode` |
| `BaseUnityPlugin.Config`（属性）vs 自定义 `Config` 类 | **配置类一律命名 `Settings`** |
| 模组 `Toggle` 类 vs 其他 | 加命名空间即可 |

## 6. 语义错：`nameof(私有成员)`（CS0117）

作者用 publicized 程序集时能写 `nameof(Builder.CreateGhost)`、`nameof(EscapePod.Awake)`。
真实程序集里私有成员不可见，**改成字符串**（Harmony 支持字符串）：

```csharp
[HarmonyPatch("Awake")]            // 原 nameof(EscapePod.Awake)
[HarmonyPatch("CreateGhost")]      // 原 nameof(Builder.CreateGhost)
```

涉及过的：`Builder.CreateGhost`、`Builder.SetPlaceOnSurface`、`Constructable.OnDestroy`、
`PlaceTool.CreateGhostModel`、`PlaceTool.LateUpdate`。

## 6b. `[HarmonyPatch(/*Could not decode attribute arguments.*/)]` —— 最危险的一种丢失

`[HarmonyPatch]` 有多参数重载，ILSpy 解不出时会输出**一个参数都没有的特性**，编译不报错、
运行时 `CreateAndPatchAll` 抛 `ArgumentException: Undefined target method`。**它一个就能让整个插件全灭**
（CustomizedStorage2 2.0.0 就是这样：11 个补丁一个没打上，玩家看到"模组没生效"）。

**必查**：`grep -rn "Could not decode" --include=*.cs .` —— 命中就必须从 IL 还原。
三参数形式（`Type, string, MethodType`）的 blob 解析：

```python
import dnfile
pe = dnfile.dnPE(dll)
for r in pe.net.mdtables.CustomAttribute:
    try: parent = str(r.Parent.row.TypeName)
    except Exception: continue
    if '<补丁类名>' in parent:
        b = r.Value.value; i = 2
        for k in range(2):                      # 两个 SerString：类型全名 + 方法名
            n = b[i]; i += 1
            if n & 0x80: n = ((n & 0x3f) << 8) | b[i]; i += 1
            print(f'arg{k}:', b[i:i+n].decode()); i += n
        print('enum:', int.from_bytes(b[i:i+4], 'little'))   # 1 = Getter, 2 = Setter
```

还原结果形如 `[HarmonyPatch(typeof(BaseBioReactor), "container", MethodType.Getter)]`——
**属性 getter 也要用 `MethodType.Getter`**，光写 `"container"` 找不到方法。

## 7. 属性特性丢参数（CS1729）

反编译输出 `[BepInDependency(/*Could not decode attribute arguments.*/)]`。
用 `dnfile` 读 `CustomAttribute` 表还原：

```python
import dnfile
pe = dnfile.dnPE('<dll>')
for r in pe.net.mdtables.CustomAttribute:
    try: name = str(r.Type.row.Class.row.TypeName)
    except Exception: continue
    if name in ('BepInDependency', 'BepInPlugin'):
        b = r.Value.value   # 01 00 + SerString + int32
        print(name, b.hex(' '))
```

blob 解码：`01 00` 是 prolog，后面 `len + utf8` 是字符串，再 `4 字节小端` 是枚举值。
`DependencyFlags`：`1 = HardDependency`、`2 = SoftDependency`。
Nautilus 的 GUID 是 `com.snmodding.nautilus`。

## 8. `PluginInfo` / `AssemblyInfo`

- `PluginInfo.PLUGIN_GUID/NAME/VERSION` 由 `BepInEx.PluginInfoProps` NuGet 包生成——**手写一个**：

```csharp
internal static class PluginInfo
{
    public const string PLUGIN_GUID = "<作者 GUID，从 BepInPlugin 特性读>";
    public const string PLUGIN_NAME = "<显示名>";
    public const string PLUGIN_VERSION = "<新版本号>";
}
```

GUID 必须和上游一致（cfg 文件名、依赖、存档数据都挂在它上）。

- `Properties/AssemblyInfo.cs` 引用 `RefSafetyRulesAttribute` 等 polyfill → **删掉**，csproj 设
  `<GenerateAssemblyInfo>false</GenerateAssemblyInfo>`。
- 反编译出来的 `System.*`、`System.Diagnostics.CodeAnalysis.*`、`System.Runtime.CompilerServices.*`
  目录整个删掉。

## 9. 条件编译

作者源码常有 `#if SUBNAUTICA / #if SN1 / #if BELOWZERO`，由 csproj 的 `Configuration` 切换。
我们的 csproj 在 `DefineConstants` 里写死：

```xml
<DefineConstants>$(DefineConstants);SUBNAUTICA</DefineConstants>
```

**先 grep 用的是哪个符号**（`grep -rn "#if" --include=*.cs`），DeExtinction 用 `SUBNAUTICA`，不是 `SN1`。

## 10. 字符串字面量与转义

- 反编译的 `"\n\n"` 在 JSON/语言文件里是真实换行，复制时别丢。
- 改 C# 时含 `\n`、`\r`、`\"` 的代码**用 Edit 工具**，不要走 bash heredoc（`\n` 会被 shell 改成 `/n`，踩过两次）。
- `Enum.TryParse<TechType>("X", out var r)` 的 `out` 参数要写全。

## 11. `<PrivateImplementationDetails>` 数组

`RuntimeHelpers.InitializeArray` 反编译后丢值。用 `dnfile` 读 `FieldRVA` 表还原原始字节
（SubnauticaMap 的 `{Wreck, HeatArea, PrecursorPrisonArtifact1}` 就是这么找回的）。

## 12. 协程状态机类

反编译的 `<Method>d__N` 类能编译，**直接保留**。但注意：
- 访问基类 `protected` 字段要加 `internal X Y => y;`。
- **`((Creature)this).Start()` / `((Base)this).Method()` 必须改成 `base.Method()`**——
  反编译成对 `this` 的虚调用，编译后是 `callvirt`，原 IL 是 `call`；重编译后变成**自己调自己 →
  StackOverflow → Unity 硬崩无日志**。用 IL 对照确认 `call` vs `callvirt`。

## 12b. publicized 字段替换时的两个坑

- **`x?._field` 带了 null 条件**：换成 `Access.X(x)` 后 `?` 丢了，`FieldRef(null)` 会直接抛。必须写成 `x != null && Access.X(x) != null`。
  替换后 `grep "Access\."` 逐处看原来有没有 `?.`。
- **先查有没有公开替代再上反射**：`Inventory._container` 有 `public ItemsContainer container => _container;`，
  直接用公开属性，不要加 FieldRef。

## 14. Edit 工具的 old_string 别多带一行

用 Edit 在某行**之前**插入代码时，`old_string` 若把下一行也包进去、`new_string` 却没写回它，那一行就被删了。
本轮把 `if (guiContainer.grid != null …)` 整行吃掉过。**old_string 只取要替换的那几行**，改完立刻 `Read` 回看。

## 13. csproj 被外部还原

csproj 会被 IDE/外部工具还原成初始版本（`<Reference Include="X" />` 无 `HintPath`）。
**改完 csproj 立刻编译验证**，别攒着。

## 15. 大批量错误的分诊顺序（62 文件 / 5867 行实战）

反编译 60+ 文件的大模组，第一次编译会报**几百条**错。别一条条读：错误是**分波**的，后面几波被前面
的挡住了。按下面顺序推，CyclopsLaserCannon 的实测曲线是 **262 → 4 → 36 → 142 → 164 → 96 → 54 → 18 → 0**，
每步只做一类事：

1. **先跑归一化正则**（§1）。`((T)(ref v))` / `op_Implicit` / `_002Ector` 一次消掉九成语法错（262 → 4）。
2. **再按 CS 码分组**，一次只修一类：
   `dotnet build ... | grep "error CS" | sed 's/.*error //' | awk '{print $1}' | sort | uniq -c | sort -rn`
   最常见的两类：`CS0104 Object 不明确`（一个 `using Object = UnityEngine.Object;` 解决一片）、
   `CS1620 ref/out 不匹配`（ILSpy 把 `out` 写成 `ref`）。
3. **先砍死代码再看错误**：零引用的旧 UI / 命令框架 / 未用 helper 会贡献大量错误。先按引用确认
   （`grep -rl "\b符号\b" --include=*.cs`），把整类文件排除，164 → 96；省下的修复量比修复本身大。
4. **缺的是程序集引用，不是代码**：`CS0246 找不到 IMGUIUtility / Input / AsyncOperationHandle /
   TextMeshProUGUI` → 补 `UnityEngine.IMGUIModule`、`UnityEngine.InputLegacyModule`、
   `Unity.Addressables` + `Unity.ResourceManager`、`Unity.TextMeshPro`。别去改代码。
5. **剩下才是语义错**，见下。

### 这轮碰到的四类"非归一化"错误

- **CS1620 参数必须用 `out`**：ILSpy 把 `out` 写成 `ref`（`float.TryParse(s, ref result)`），
  报错行把 `ref` 改成 `out` 即可。
- **CS1750 默认参数不能是数字字面量**：枚举默认值被写成 `TextAnchor textAnchor = 4`。
  **普通实参**位置 `(TextAnchor)4` 合法，只有**默认参数**要写 `(TextAnchor)4`。
- **CS0246 找不到 `required` / `SetsRequiredMembers`**：net472 没有 C# 11 特性 → 加 `Polyfills.cs`
  （`RequiredMemberAttribute` / `CompilerFeatureRequiredAttribute` / `SetsRequiredMembersAttribute`），
  构造函数补 `[SetsRequiredMembers]`。Nautilus 的 `CustomPrefab` 就带 `required` 成员。
- **CS0117 已删 API**：`Utils.InstantiateDeactivated`（游戏已移除）→ 自写
  `PrefabUtils.InstantiateDeactivated`（`Instantiate` + `SetActive(false)`）；
  同理 `uGUI.GetDisplayTextForBinding` 见 `game-api-changes.md`。

### 两个"看着是代码错、其实是 ILSpy 丢信息"

- **`using System;` 让 `Type` 变成 `System.Type`**：`CraftTreeType.Type` 实际是 `CraftTree.Type` 枚举，
  ILSpy 丢了外层限定又补了 `using System` → 连锁 `CS0246/CS0104`。遇到"这个类没这个成员"但语义上
  明显存在时，先 `ilspycmd -t <类型> <dll>` 看原字段类型，别猜。
- **嵌套委托丢外层限定**：`UWE.Event<T>.HandleFunction` 被写成 `Event<T>.HandleFunction`；
  `HandleFunction` 只存在于 `UWE.Event<T>` 里，不存在独立类型。

### 收尾核对

- `ilspycmd -l c` 对比新旧 DLL 类型清单（`comm -23` / `comm -13`）：旧版独有的应当**只有**死代码、
  被替换的类、编译器生成的协程状态机（`d__NN` 编号会变，按前缀比）；新版独有的应当只有新增类和 polyfill。
- 0 错误之后 **0 警告** 也看一眼：`CS0219`（赋值未用）常出现在上游写了一半的逻辑里
  （如只解析不使用的音量选项），用 `_ = ...` 消掉，别顺手删功能。

## 快速检查表

| 错误码 | 典型原因 | 跳到 |
|---|---|---|
| CS1525 `ref` | `((T)(ref x))` | §1 |
| CS0571 显式调用运算符 | `op_Implicit` | §1 |
| CS0104 `Object` 不明确 | 别名 | §3 |
| CS0246/CS0426 找不到类型 | 嵌套类型 | §4 |
| CS0721/CS0722 静态类型做参数 | 嵌套类遮蔽 | §5 |
| CS0117 未包含定义 | 私有成员 / `nameof` 私有 / API 已删 | §6 + `game-api-changes.md` |
| CS1729 特性无此构造 | 特性丢参数 | §7 |
| CS0122 保护级别 | publicized | `publicized-access.md` |
| CS1620 `ref`/`out` | ILSpy 把 `out` 写成 `ref` | §15 |
| CS1750 默认参数 | 枚举默认值被写成数字 | §15 |
| CS0246 类型明明存在 | 缺 Unity 模块引用（IMGUI / InputLegacy / Addressables / TextMeshPro） | §15 |
| CS0246 `required` | net472 缺 C# 11 特性 | §15 |
