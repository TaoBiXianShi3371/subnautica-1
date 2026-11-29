"""Rewrite game-API call sites that no longer compile against the current build.

Works from a compiler log: only the reported lines are touched, and each missing
member becomes a reflection-backed FcsLegacy.Get/Set/Invoke call. Re-running is
safe (already rewritten lines no longer contain the old member expression).
"""
import re
import sys
from collections import defaultdict
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")

STATIC_TYPES = {
    "CraftData", "PDA", "PDAEncyclopedia", "TooltipFactory", "EndCreditsManager",
    "Subtitles", "Ocean", "DeferredSpawner", "Player", "HandReticle",
    "BatteryCharger", "PowerCellCharger", "EnergyMixin", "SNCameraRoot",
    "LiveMixin", "LiveMixinData", "ItemsContainer", "GrowingPlant",
    "Builder", "GameInput",
}

# Members that must not be rewritten globally (they are harmless / handled elsewhere).
SKIP_MEMBERS = {"Debug", "TechData", "Ingredient", "SpawnInfo"}


def extract_member(code, msg):
    m = re.search(r"未包含[“'\"]([^”'\"]+)[”'\"]的定义", msg)
    if m:
        return m.group(1)
    m = re.search(r"[“'\"]([\w.]+)[”'\"]不可访问", msg)
    if m:
        return m.group(1).split(".")[-1]
    m = re.search(r"无法为属性或索引器[“'\"]([\w.]+)[”'\"]赋值", msg)
    if m:
        return m.group(1).split(".")[-1]
    m = re.search(r"当前上下文中不存在名称[“'\"]([^”'\"]+)[”'\"]", msg)
    if m:
        return m.group(1)
    m = re.search(r"运算符[“'\"]\.[”'\"]无法应用于", msg)
    if m:
        return None
    return None


def static_target(obj):
    if obj in STATIC_TYPES:
        return f"typeof({obj})"
    return obj


def rewrite_line(line, member, code, msg):
    if not member or member in SKIP_MEMBERS or not re.match(r"^\w+$", member):
        return line
    if f'"{member}"' in line:
        return line

    name = re.escape(member)

    # Static member accessed through an instance (CS0176).
    if code == "CS0176":
        m = re.search(r"[“'\"]([\w.]+)\.([\w]+)\(", msg)
        if m and m.group(2) == member:
            type_name = m.group(1).split(".")[0]
            line = re.sub(r"\b[\w.]+\." + name + r"\(", type_name + "." + member + "(", line)
            return line

    # Zero-argument methods.
    line = re.sub(r"\b([\w.]+)\." + name + r"\(\s*\)",
                  lambda m: f'FcsLegacy.Invoke({static_target(m.group(1))}, "{member}")', line)

    # Methods with arguments (prefix rewrite keeps the argument list intact).
    line = re.sub(r"\b([\w.]+)\." + name + r"\(",
                  lambda m: f'FcsLegacy.Invoke({static_target(m.group(1))}, "{member}", ', line)

    # Assignments.
    line = re.sub(r"\b([\w.]+)\." + name + r"\s*=\s*([^;]+);",
                  lambda m: f'FcsLegacy.Set({static_target(m.group(1))}, "{member}", {m.group(2)});', line)

    # Reads (skip anything already followed by '(' or '=').
    line = re.sub(r"\b([\w.]+)\." + name + r"\b(?!\s*[=(])",
                  lambda m: f'FcsLegacy.Get({static_target(m.group(1))}, "{member}")', line)

    # Bare members (LockMovement, InterceptInput, CreateContainer ...).
    if code == "CS0103":
        line = re.sub(r"\b" + name + r"\(\s*\)", f'FcsLegacy.Invoke(this, "{member}")', line)
        line = re.sub(r"\b" + name + r"\s*=\s*([^;]+);",
                      f'FcsLegacy.Set(this, "{member}", \\1);', line)
        line = re.sub(r"(?<![.\w])" + name + r"\b(?!\s*[=(])",
                      f'FcsLegacy.Get(this, "{member}")', line)

    return line


def normalize_static_targets():
    for path in (ROOT / "src").rglob("*.cs"):
        text = path.read_text(encoding="utf-8", errors="replace")
        original = text
        for verb in ("Get", "Set", "Invoke"):
            for type_name in ("Builder", "GameInput"):
                text = text.replace(f"FcsLegacy.{verb}({type_name},",
                                    f"FcsLegacy.{verb}(typeof({type_name}),")
        if text != original:
            path.write_text(text, encoding="utf-8")


def main():
    log = ROOT / (sys.argv[1] if len(sys.argv) > 1 else "work/build_hub.log")
    project = sys.argv[2] if len(sys.argv) > 2 else None
    normalize_static_targets()
    text = log.read_text(encoding="utf-8", errors="replace")
    pattern = re.compile(r"^(.+?)\((\d+),(\d+)\): error (CS\d+): (.+?) \[", re.M)
    targets = defaultdict(list)
    for file, line, col, code, msg in pattern.findall(text):
        member = extract_member(code, msg)
        if member:
            targets[(file.replace("\\", "/"), int(line))].append((code, msg, member))

    changed = 0
    for (file, line_no), errors in targets.items():
        path = Path(file)
        if project and project not in path.as_posix():
            continue
        if not path.exists():
            continue
        lines = path.read_text(encoding="utf-8", errors="replace").splitlines()
        if line_no > len(lines):
            continue
        original = lines[line_no - 1]
        updated = original
        for code, msg, member in errors:
            updated = rewrite_line(updated, member, code, msg)
        if updated != original:
            lines[line_no - 1] = updated
            path.write_text("\n".join(lines) + "\n", encoding="utf-8")
            changed += 1
    print(f"rewrote {changed} lines from {len(targets)} reported locations")


if __name__ == "__main__":
    main()
