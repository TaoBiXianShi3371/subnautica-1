"""Repair the upstream sources and recover types that only exist in the shipped DLLs.

The GitHub master tree is incomplete (dozens of types are missing). The shipped
DLLs are the behavioural baseline, so missing types are recovered from the
decompiled projects while everything else stays as upstream source.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"

PAIRS = [
    ("FCS_AlterraHub", "decompiled/fcs_hub"),
    ("FCS_HomeSolutions", "decompiled/fcs_home"),
]

DECOMP_REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),
]

SOURCE_REWRITES = [
    (re.compile(r"using FCS_AlterraHub\.Mono\.FCSPDA"), "using FCS_AlterraHub.Mods.FCSPDA"),
    (re.compile(r"using FCS_AlterraHub\.Mono\.OreConsumer;"),
     "using FCS_AlterraHub.Mods.OreConsumer.Mono;\nusing FCS_AlterraHub.Mods.OreConsumer.Model;"),
    (re.compile(r"using FCSCommon\.Abstract;"), "using FCS_AlterraHub.Abstract;"),
    (re.compile(r"using FCSCommon\.Extensions;"), "using FCS_AlterraHub.Extensions;"),
]


def ns_and_types(text):
    m = re.search(r"^namespace\s+([\w.]+)", text, re.M)
    ns = m.group(1) if m else ""
    types = re.findall(r"\b(?:class|struct|interface|enum|record)\s+(\w+)", text)
    return ns, types


def read(path):
    return path.read_text(encoding="utf-8-sig", errors="replace")


def apply_all(text, rules):
    for pattern, replacement in rules:
        text = pattern.sub(replacement, text)
    return text


def main():
    for proj, dec_rel in PAIRS:
        src_dir = SRC / proj
        dec_dir = ROOT / dec_rel

        # 1. AssemblyInfo conflicts with SDK-generated attributes.
        for name in ("AssemblyInfo.cs",):
            p = src_dir / "Properties" / name
            if p.exists():
                p.unlink()

        # 2. Mechanical source fixes.
        for f in src_dir.rglob("*.cs"):
            if "Recovered" in f.parts:
                continue
            text = apply_all(read(f), SOURCE_REWRITES)
            rel = f.relative_to(src_dir).as_posix()

            if rel == "Model/FCSToolTip.cs":
                text = text.replace("#if BELOWZERO", "#if SUBNAUTICA")

            if rel == "Configuration/Mod.cs":
                # The game exposes a static TechData type in the global namespace;
                # fully qualify the SMLHelper data class instead of using an alias.
                text = re.sub(r"(?<![.\w])TechData\b", "SMLHelper.V2.Crafting.TechData", text)

            # uGUI_InputGroup members are protected in the current build.
            if rel.lower() in ("mono/searchfield.cs",
                               "mods/alterrahubfabricatorbuilding/mono/securityscreencontroller.cs",
                               "patches/powerindicatorpatch.cs"):
                text = re.sub(r"public override (void|bool|IEnumerator) (Awake|Update)\(",
                              r"protected override \1 \2(", text)

            # StorageContainer.OnClose is protected, but Awake stayed public.
            if rel == "Mono/FCSStorage.cs":
                text = text.replace("public override void OnClose()", "protected override void OnClose()")

            # These were virtual on the old build only.
            if rel == "Mono/AlterraHub/AlterraHubController.cs":
                text = re.sub(r"public override (void|bool) (OnProtoSerialize|OnProtoDeserialize|CanDeconstruct|OnConstructedChanged|AddItemToContainer)\(",
                              r"public \1 \2(", text)

            # Harmony targets that were renamed/removed in the new build.
            text = text.replace("nameof(EndCreditsManager.Start)", '"Start"')
            text = text.replace("nameof(PDAEncyclopedia.NotifyAdd)", '"NotifyAdd"')
            text = text.replace("nameof(PDAEncyclopedia.GetParent)", '"GetParent"')

            f.write_text(text, encoding="utf-8")

        # 3. Types present in the shipped DLL but missing from master.
        src_types = set()
        src_names = set()
        for f in src_dir.rglob("*.cs"):
            ns, types = ns_and_types(read(f))
            src_types.update(f"{ns}.{t}" for t in types)
            src_names.add(f.name)

        recovered = 0
        out_dir = src_dir / "Recovered"
        out_dir.mkdir(exist_ok=True)
        for f in dec_dir.rglob("*.cs"):
            if f.name.endswith("AssemblyInfo.cs"):
                continue
            ns, types = ns_and_types(read(f))
            missing = [t for t in types if f"{ns}.{t}" not in src_types]
            if not missing or f.name in src_names:
                continue
            text = apply_all(read(f), DECOMP_REWRITES)
            target = out_dir / f.parent.name / f.name
            target.parent.mkdir(parents=True, exist_ok=True)
            target.write_text(text, encoding="utf-8")
            recovered += 1

        print(f"{proj}: recovered {recovered} type files from decompiled DLL")


if __name__ == "__main__":
    main()
