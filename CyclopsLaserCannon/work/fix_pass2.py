"""Second-pass fixes for CyclopsLaserCannonModule after normalisation.

Each entry is (old, new, expected_count) applied literally to one file; expected_count guards
against a silent no-op when the decompiler emits slightly different text next time.
"""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"

# file -> list of (old, new, expected)
FIXES = {
    "Common.GUIHelper/SNGUI.cs": [
        ("TextAnchor textAnchor = 4", "TextAnchor textAnchor = TextAnchor.MiddleCenter", None),
        ("FontStyle fontStyle = 0", "FontStyle fontStyle = FontStyle.Normal", None),
    ],
    "Common.GUIHelper/SNStyles.cs": [
        ("TextAnchor textAnchor = 4", "TextAnchor textAnchor = TextAnchor.MiddleCenter", None),
        ("FontStyle fontStyle = 0", "FontStyle fontStyle = FontStyle.Normal", None),
    ],
    "NautilusExpander/CraftTreeType.cs": [
        ("namespace NautilusExpander;", "using System;\n\nnamespace NautilusExpander;", 1),
    ],
    "NautilusExpander/TabNode.cs": [
        ("using UnityEngine;", "using System;\nusing UnityEngine;", 1),
    ],
    "CyclopsLaserCannonModule.Patch/PDAScanner_Unlock_Patch.cs": [
        ("Prefix(EntryData entryData)", "Prefix(PDAScanner.EntryData entryData)", 1),
    ],
    "CyclopsLaserCannonModule/CannonControl.cs": [
        ("HandleFunction<Mode>", "HandleFunction<Player.Mode>", None),
        ("OnPlayerModeChanged(Mode newMode)", "OnPlayerModeChanged(Player.Mode newMode)", 1),
    ],
    "CyclopsLaserCannonModule/CannonAudio.cs": [
        ("public const MODE k3DSoundModes = 4210704u;", "public const MODE k3DSoundModes = (MODE)4210704u;", 1),
    ],
    "Common.Helpers/UnityHelper.cs": [
        ("this Object ueObject", "this UnityEngine.Object ueObject", 1),
    ],
    "NautilusExpander/ModPrefab_Craftable.cs": [
        ("readonly BackgroundType BackgroundType", "readonly CraftData.BackgroundType BackgroundType", 1),
        ("BackgroundType backgroundType", "CraftData.BackgroundType backgroundType", 1),
    ],
    "NautilusExpander/ModPrefab_Fragment.cs": [
        ("readonly CellLevel CellLevel", "readonly LargeWorldEntity.CellLevel CellLevel", 1),
        ("CellLevel cellLevel", "LargeWorldEntity.CellLevel cellLevel", 1),
        ("List<BiomeData>", "List<LootDistributionData.BiomeData>", 1),
    ],
    "CyclopsLaserCannonModule/CyclopsLaserCannon.cs": [
        ("[BepInDependency(/*Could not decode attribute arguments.*/)]",
         '[BepInDependency("com.snmodding.nautilus")]', 1),
    ],
}


def main():
    problems = []
    for rel, edits in FIXES.items():
        path = SRC / rel
        text = path.read_text(encoding="utf-8")
        for old, new, expected in edits:
            count = text.count(old)
            if expected is not None and count != expected:
                problems.append(f"{rel}: expected {expected} of {old!r}, found {count}")
            if count:
                text = text.replace(old, new)
        path.write_text(text, encoding="utf-8")
    print("problems:", problems if problems else "none")


if __name__ == "__main__":
    main()
