"""Sixth-pass fixes: CraftTree.Type locals, EntitySlot.Type slot, remaining InstantiateDeactivated, required ctor."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"

EDITS = {
    "NautilusExpander/ModPrefab_Craftable.cs": [
        ("\t\t\t\tType treeType = treeType3.TreeType;", "\t\t\t\tCraftTree.Type treeType = treeType3.TreeType;", 1),
        ("\t\t\t\tType treeType2 = treeType3.TreeType;", "\t\t\t\tCraftTree.Type treeType2 = treeType3.TreeType;", 1),
    ],
    "NautilusExpander/ModPrefab_Fragment.cs": [
        ("protected readonly Type SlotType;", "protected readonly EntitySlot.Type SlotType;", 1),
        ("Type slotType, bool prefabZUp", "EntitySlot.Type slotType, bool prefabZUp", 1),
        ("GameObjectClone = Utils.InstantiateDeactivated(val, (Transform)null, Vector3.zero, Quaternion.identity);",
         "GameObjectClone = PrefabUtils.InstantiateDeactivated(val);", 1),
        ("GameObjectClone = Utils.InstantiateDeactivated(val);", "GameObjectClone = PrefabUtils.InstantiateDeactivated(val);", 1),
    ],
    "CyclopsLaserCannonModule/CannonPrefab.cs": [
        ("using System.Collections;", "using System.Collections;\nusing System.Diagnostics.CodeAnalysis;", 1),
        ("\tinternal CannonPrefab()", "\t[SetsRequiredMembers]\n\tinternal CannonPrefab()", 1),
    ],
}


def main():
    problems = []
    for rel, edits in EDITS.items():
        path = SRC / rel
        text = path.read_text(encoding="utf-8")
        for old, new, expected in edits:
            count = text.count(old)
            if count != expected:
                problems.append(f"{rel}: expected {expected} of {old[:45]!r}, found {count}")
            if count:
                text = text.replace(old, new)
        path.write_text(text, encoding="utf-8")
    print("problems:", problems if problems else "none")


if __name__ == "__main__":
    main()
