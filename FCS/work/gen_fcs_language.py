"""Build the authoritative external bilingual language files for both plugins.

Sources, merged in priority order:
  1. Existing hand-curated Chinese (Simplified).json (keeps previous work).
  2. The shipped, already-localized DLL's AHB_* dictionary (77 authoritative
     English -> Chinese pairs, aligned against the English source dictionary).
  3. work/fcs_translations.EXTRA (screenshots, item names, runtime messages,
     baked uGUI/TextMesh text).
  4. Auto-discovered English UI strings (source literals + AssetBundle text)
     added as English-only keys so future text needs no rebuild.

Output per plugin: language/English.json (identity) and
language/Chinese (Simplified).json (English -> Chinese). Both plugins get the
same complete dictionary so a string registered by either one resolves.

No Chinese text lives in the C# sources: every player-facing label is an
English key resolved through FcsLocalization at runtime.
"""
import json
import re
import struct
import sys
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
sys.path.insert(0, str(ROOT / "work"))
from fcs_translations import EXTRA  # noqa: E402

DECOMPILED_ZH = ROOT / "decompiled/fcs_hub/FCS_AlterraHub.Buildables/AlterraHub.cs"
EN_DICT = ROOT / "src/FCS_AlterraHub/Buildables/AlterraHubAuxPatcher.cs"
PROJECTS = ("FCS_AlterraHub", "FCS_HomeSolutions", "FCS_EnergySolutions", "FCS_LifeSupportSolutions", "FCS_StorageSolutions", "FCS_ProductionSolutions")
CJK = re.compile(r"[\u4e00-\u9fff]")
STR = re.compile(r'"((?:[^"\\]|\\.)*)"')


def shipped_zh_dictionary():
    """Align the localized DLL's AHB_* entries with the English source ones."""
    result = {}
    if not DECOMPILED_ZH.exists() or not EN_DICT.exists():
        return result
    zh_text = DECOMPILED_ZH.read_text(encoding="utf-8", errors="replace")
    en_text = EN_DICT.read_text(encoding="utf-8", errors="replace")

    zh = {}
    for key, value in re.findall(r'\{\s*"(AHB_\w+)"\s*,\s*"((?:[^"\\]|\\.)*)"\s*\}', zh_text):
        if CJK.search(value):
            zh[key] = value.replace('\\n', '\n').replace('\\"', '"')

    en = {}
    for key, value in re.findall(r'\{\s*\$?"\{ModKey\}_(\w+)"\s*,\s*"((?:[^"\\]|\\.)*)"\s*\}', en_text):
        en["AHB_" + key] = value.replace('\\n', '\n').replace('\\"', '"')

    for key, english in en.items():
        if key in zh and len(english.strip()) >= 2:
            result[english] = zh[key]
    return result


def source_ui_strings():
    """English literals that a player can actually see at runtime."""
    found = set()
    for project in PROJECTS:
        root = ROOT / "src" / project
        for path in root.rglob("*.cs"):
            if "obj" in path.parts or "language" in path.parts:
                continue
            text = path.read_text(encoding="utf-8", errors="replace")
            for lit in STR.findall(text):
                t = lit.strip()
                if not (3 <= len(t) <= 200):
                    continue
                if not re.search(r"[A-Za-z]{3}", t) or CJK.search(t):
                    continue
                if re.search(r'[{}<>]|\\n|\\t|://|\.(?:png|jpg|mp3|wav|bundle|json|txt|dll|prefab|mat|shader)', t):
                    continue
                if t.startswith(("_", "m_", "AHB_", "shader", "bus:/", "event:/", "archive:")):
                    continue
                if "/" in t and " " not in t:
                    continue
                found.add(t)
    return found


def bundle_ui_strings():
    """Readable English text baked into uGUI Text / TextMesh components."""
    blob = ROOT / "work/fcs_bundles_all.bin"
    if not blob.exists():
        return set()
    data = blob.read_bytes()
    found = set()
    noise = re.compile(
        r"archive:|Assets/|assets/|Packages/|resources\.assets|\(\d+\)|Missing Prefab|"
        r"\.txt$|\.mp3$|\.jpeg$|\.wav$|\.mov$|\.tga$|\.resS$|/CAB-|No Name|New Text|"
        r"Sector [A-F]|JukeboxIcon|\.png|\.mat$|\.prefab$|\.shader$|\.asset$|\.fbx$|"
        r"Base Layer|Legacy Shaders|Particles/|Standard \(|Enum\(|icon |Sliding Area|"
        r"Fill Area|Handle Slide|Scrollbar|Scroll View|Point Light|Spot Light|"
        r"Alpha Cutoff|Normal Map|Height Map|Detail |Smoothness|Specular|Glossy|"
        r"Rim |Scan |Glow |Glitch |Flicker |UV Set|Soft Particles|Camera |Font |"
        r"Particle Texture|Square721|Steam Release|Tint Color|PS ring|Chief button|"
        r"HH |QT screen|Z1Chips|SpicyChips|New State|BootScreen|Audio Source|"
        r"Builder Trigger|icon online|Unity_Collison|box B"
    )
    for i in range(len(data) - 8):
        length = struct.unpack_from("<I", data, i)[0]
        if not (3 <= length <= 160):
            continue
        raw = data[i + 4:i + 4 + length]
        if not all(32 <= c < 127 or c in (9, 10, 13) for c in raw):
            continue
        text = raw.decode("ascii", "replace").strip()
        if len(text) < 4 or not re.search(r"[a-z]{3}", text):
            continue
        if not re.search(r"\s|[.!?:]", text):
            continue
        if noise.search(text) or re.search(r"[{}<>]|\\n|://", text):
            continue
        found.add(text)
    return found


def merge_existing(project):
    path = ROOT / "src" / project / "language" / "Chinese (Simplified).json"
    if not path.exists():
        return {}
    data = json.loads(path.read_text(encoding="utf-8"))
    return {k: v for k, v in data.items()
            if isinstance(v, str) and CJK.search(v) and len(v.strip()) >= 1}


def main():
    translations = {}
    for project in PROJECTS:
        translations.update(merge_existing(project))
    translations.update(shipped_zh_dictionary())
    translations.update(EXTRA)

    keys = set(translations)
    keys |= source_ui_strings()
    keys |= bundle_ui_strings()
    keys |= set(EXTRA)

    # Voice-notification subtitles are single keys of 700+ characters; do not
    # cap key length or those translations silently disappear.
    keys = {k for k in keys if isinstance(k, str) and 2 <= len(k) <= 2000
            and not k.startswith(("AHB_", "shader", "archive:"))}

    english = {k: k for k in sorted(keys)}
    chinese = {k: translations[k] for k in sorted(keys)
               if k in translations and translations[k] and CJK.search(translations[k])}

    for project in PROJECTS:
        for folder in (ROOT / "src" / project / "language",
                       ROOT / "work" / "inject" / project / "language"):
            folder.mkdir(parents=True, exist_ok=True)
            (folder / "English.json").write_text(
                json.dumps(english, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                encoding="utf-8")
            (folder / "Chinese (Simplified).json").write_text(
                json.dumps(chinese, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                encoding="utf-8")
        print(f"{project}: {len(english)} keys, {len(chinese)} translated")

    missing = [k for k in ("Alterra Ore Consumer",
                           "Further electrical boxes in need of repair {0}/{1}",
                           "Online",
                           "ERROR : Power Restore of AlterraHub Station in Progress",
                           "Connected") if k not in chinese]
    print("missing key translations:", missing)


if __name__ == "__main__":
    main()
