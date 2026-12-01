"""Fifth-pass fixes: CraftTree.Type, PDAScanner.EntryData for fragments, required members, removed API."""
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
SRC = ROOT / "work" / "decompiled"

EDITS = {
    # The constructor parameter is CraftTree.Type, not System.Type; ILSpy dropped the outer name.
    "NautilusExpander/CraftTreeType.cs": [
        ("using System;\n\nnamespace NautilusExpander;", "namespace NautilusExpander;", 1),
        ("public Type TreeType { get; }", "public CraftTree.Type TreeType { get; }", 1),
        ("CraftTreeType(Type craftTreeType, string[] stepsToTab)", "CraftTreeType(CraftTree.Type craftTreeType, string[] stepsToTab)", 1),
        ("CraftTreeType(Type craftTreeType)", "CraftTreeType(CraftTree.Type craftTreeType)", 1),
    ],
    "NautilusExpander/TabNode.cs": [
        ("using System;\nusing UnityEngine;", "using UnityEngine;", 1),
        ("public readonly Type craftTree;", "public readonly CraftTree.Type craftTree;", 1),
        ("TabNode(Type craftTree,", "TabNode(CraftTree.Type craftTree,", 1),
    ],
    "NautilusExpander/ModPrefab_Craftable.cs": [
        ("using UWE;", "using System.Diagnostics.CodeAnalysis;\nusing UWE;", 1),
        ("PDAEncyclopedia.EntryData val2 = new PDAEncyclopedia.EntryData();",
         "PDAScanner.EntryData val2 = new PDAScanner.EntryData();", 1),
        ("\tprotected ModPrefab_Craftable(", "\t[SetsRequiredMembers]\n\tprotected ModPrefab_Craftable(", 1),
        ("GameObjectClone = InstantiateDeactivated(result);", "GameObjectClone = PrefabUtils.InstantiateDeactivated(result);", 1),
        ("GameObjectClone = InstantiateDeactivated(result2);", "GameObjectClone = PrefabUtils.InstantiateDeactivated(result2);", 1),
    ],
    "NautilusExpander/ModPrefab_Fragment.cs": [
        ("using UWE;", "using System.Diagnostics.CodeAnalysis;\nusing UWE;", 1),
        ("\tprotected ModPrefab_Fragment(", "\t[SetsRequiredMembers]\n\tprotected ModPrefab_Fragment(", 1),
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
