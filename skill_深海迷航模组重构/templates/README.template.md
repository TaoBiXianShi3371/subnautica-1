# <模组名>

<一句话功能。>

> <来源：反编译自上游 X.Y.Z 成品 DLL 重新编译 / 取自作者仓库 <owner>/<repo> 的 <tag>（csproj 版本与 DLL 一致），
> 按真实游戏程序集重新编译。> 依赖 **BepInEx 5.4.23** + **Nautilus**（不需要 Nautilus 的写明"不依赖 Nautilus"）。

## 安装

需要 BepInEx 5.4.23.x <、Nautilus>。解压到 `BepInEx/plugins/`：

```
BepInEx/plugins/<PLUGIN>/
├── <PLUGIN>.dll
├── Assets/          # <说明，未改动>
└── language/        # 简体中文
```

<从旧版升级的注意事项：删掉旧子目录、cfg 是否保留原值等。>

## 选项

**选项 → Mods → <中文菜单名>**（中文界面下显示中文）：

| 项 | 范围 | 默认 | 说明 |
|---|---|---|---|
| <项> | <范围> | <默认> | <说明> |

## 修掉的 bug

### <N>. <一句话现象>

<根因，贴关键代码片段：>

```csharp
<代码>
```

<改了什么；旧存档怎么恢复；>

<关于"没复现的反馈"：把可疑点列成表（可疑点 / 结论），说明为什么没为此改逻辑。>

## 与上游 <X.Y.Z> 的差异

| 类别 | 上游 | 本版 |
|---|---|---|
| **<类别>** | <上游> | <本版> |

**没动的**：<列出来，并说明为什么（一次性开销、改了风险大于收益……）>。

## 目录

- `src/<PLUGIN>/`：源码、csproj、`assets/`、`language/`
- `work/`：`package.py`；`original/` 是上游原包（不入库）

---

<!-- 根 README 更新（复制到 <系列>/work/fix_readme.py，运行后删除） -->

```python
import pathlib

p = pathlib.Path(r"<仓库根>/README.md")
s = p.read_text(encoding="utf-8")

s = s.replace(
    "| [<上一个系列>](<上一个系列>/) | <它的一句话> |",
    "| [<上一个系列>](<上一个系列>/) | <它的一句话> |\n"
    "| [<系列>](<系列>/) | <一句话> |",
)
s = s.replace(
    "> FCS / ... / <上一个系列> 基于 **Nautilus**",      # 按依赖加进这一行
    "> FCS / ... / <上一个系列> / <系列> 基于 **Nautilus**",
)
marker = "---\n\n## 目录约定"
addition = (
    "---\n\n## <系列>\n\n<一段功能描述。>\n\n"
    "**使用方式**：<怎么用。>\n\n"
    "**说明**：<来源。改了什么（最关键的 1~3 条）。>\n\n" + marker
)
assert marker in s
s = s.replace(marker, addition, 1)
p.write_text(s, encoding="utf-8")
```
