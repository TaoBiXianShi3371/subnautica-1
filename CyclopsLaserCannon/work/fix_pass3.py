"""Third-pass fixes: Object ambiguity, out parameters, Color32 operator call."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"

ALIAS = "using Object = UnityEngine.Object;\n"

# Files that hit CS0104 (System.Object vs UnityEngine.Object).
AMBIGUOUS = [
    "Common.Helpers/DebugHelper.cs",
    "Common.Helpers/GraphicsHelper.cs",
    "Common.Helpers/ReflectionHelper.cs",
    "Common.Helpers/UnityHelper.cs",
    "Common/CommandRoot.cs",
    "NautilusExpander/ModPrefab_Craftable.cs",
    "NautilusExpander/ModPrefab_Fragment.cs",
]

# (file, old, new, expected)
EDITS = [
    ("Common.Helpers/ColorHelper.cs",
     "public static Color Orange => Color32.op_Implicit(new Color32(byte.MaxValue, (byte)146, (byte)71, byte.MaxValue));",
     "public static Color Orange => new Color32(byte.MaxValue, (byte)146, (byte)71, byte.MaxValue);", 1),
    ("CyclopsLaserCannonModule/CannonControl.cs",
     "Targeting.GetTarget(This_Cyclops_Root, 100f, ref targetGameobject, ref targetDist)",
     "Targeting.GetTarget(This_Cyclops_Root, 100f, out targetGameobject, out targetDist)", 1),
    ("CyclopsLaserCannonModule/CannonControl.cs",
     "Targeting.GetRoot(targetGameobject, ref item, ref val);",
     "Targeting.GetRoot(targetGameobject, out item, out val);", 1),
    ("CyclopsLaserCannonModule/CannonControl.cs",
     "PowerSystem.ConsumeEnergy((IPowerInterface)(object)powerRelay, powerConsumption, ref num);",
     "PowerSystem.ConsumeEnergy((IPowerInterface)(object)powerRelay, powerConsumption, out num);", 1),
    ("NautilusExpander/ModPrefab_Fragment.cs",
     "prefabRequest.TryGetPrefab(ref val)", "prefabRequest.TryGetPrefab(out val)", 1),
    ("Common.Helpers/GraphicsHelper.cs",
     "resourceRequest.TryGetPrefab(ref val)", "resourceRequest.TryGetPrefab(out val)", 1),
]


def add_alias(text: str) -> str:
    if ALIAS in text:
        return text
    lines = text.splitlines(keepends=True)
    last_using = -1
    for i, line in enumerate(lines):
        if line.startswith("using "):
            last_using = i
    if last_using == -1:
        return ALIAS + text
    lines.insert(last_using + 1, ALIAS)
    return "".join(lines)


def main():
    problems = []
    for rel in AMBIGUOUS:
        path = SRC / rel
        text = path.read_text(encoding="utf-8")
        new = add_alias(text)
        if new != text:
            path.write_text(new, encoding="utf-8")

    for rel, old, new, expected in EDITS:
        path = SRC / rel
        text = path.read_text(encoding="utf-8")
        count = text.count(old)
        if count != expected:
            problems.append(f"{rel}: expected {expected} of {old[:50]!r}, found {count}")
        if count:
            path.write_text(text.replace(old, new), encoding="utf-8")

    print("problems:", problems if problems else "none")


if __name__ == "__main__":
    main()
