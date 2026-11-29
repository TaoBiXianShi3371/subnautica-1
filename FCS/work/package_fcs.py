"""Package the BepInEx/Nautilus FCS plugins as independent install zips."""
import json
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "FCS"   # 本系列目录（仓库根下按系列划分）
OUT = ROOT / "out" / "FCS_Nautilus_Pilot"
RELEASE = SERIES / "work" / "fcs_release"
SRC = SERIES / "src"
UP = SERIES / "work" / "fcs_github" / "FCStudios_SubnauticaMods-master"
LICENSE = UP / "LICENSE.txt"

MODS = [
    ("FCS_AlterraHub", "1.0.1.91"),
    ("FCS_HomeSolutions", "1.1.1.96"),
    ("FCS_EnergySolutions", "1.0.2.1"),
    ("FCS_LifeSupportSolutions", "1.0.1.13"),
    ("FCS_StorageSolutions", "1.0.1.26"),
    ("FCS_ProductionSolutions", "1.0.1.117"),
]


def clean_language(project):
    """Keep the full external dictionary intact.

    Chinese (Simplified).json only carries translated entries, while
    English.json is the complete key list (identity values). gen_fcs_language.py
    is the single source of truth; do not shrink either file here.
    """
    for folder in (SRC / project / "language", SERIES / "work" / "inject" / project / "language"):
        zh_path = folder / "Chinese (Simplified).json"
        en_path = folder / "English.json"
        if not zh_path.exists():
            continue
        zh = json.loads(zh_path.read_text(encoding="utf-8"))
        # Single-character Chinese translations ("低", "空", "高") are valid;
        # the old >= 2 filter silently removed them from the shipped package.
        cleaned = {k: v for k, v in zh.items()
                   if isinstance(v, str) and len(v.strip()) >= 1
                   and not (v.endswith(" ") and not k.endswith(" "))}
        zh_path.write_text(json.dumps(cleaned, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                           encoding="utf-8")

        keys = set(cleaned)
        if en_path.exists():
            try:
                keys |= set(json.loads(en_path.read_text(encoding="utf-8")))
            except (ValueError, OSError):
                pass
        en_path.write_text(json.dumps({k: k for k in sorted(keys)}, ensure_ascii=False,
                                      indent=2, sort_keys=True) + "\n", encoding="utf-8")


RUNTIME_DIR = Path(r"C:\Windows\Microsoft.NET\Framework64\v4.0.30319")
RUNTIME_FILES = ("Microsoft.CSharp.dll", "System.Dynamic.dll")


def stage(project, version):
    dest = OUT / f"{project}_Nautilus_v{version}" / project
    if dest.parent.exists():
        shutil.rmtree(dest.parent)
    dest.mkdir(parents=True)

    shutil.copy2(SRC / project / "bin" / "Build" / f"{project}.dll", dest / f"{project}.dll")
    # The game's Mono runtime ships no Microsoft.CSharp.dll; FcsLegacy uses
    # dynamic, so the matching .NET Framework 4.x assembly must travel with
    # each plugin (Version=4.0.0.0, PublicKeyToken=b03f5f7f11d50a3a).
    for runtime_name in RUNTIME_FILES:
        runtime_path = RUNTIME_DIR / runtime_name
        if runtime_path.exists():
            shutil.copy2(runtime_path, dest / runtime_name)
    shutil.copytree(RELEASE / project / "Assets", dest / "Assets")
    # No Configurations folder on purpose: every setting is a fixed value in the
    # assembly, the only external files are the language dictionaries.
    shutil.copytree(SRC / project / "language", dest / "language")
    shutil.copy2(LICENSE, dest / "LICENSE.txt")
    if (RELEASE / project / "NAudio.dll").exists():
        shutil.copy2(RELEASE / project / "NAudio.dll", dest / "NAudio.dll")

    zip_path = OUT / f"{project}_Nautilus_v{version}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(dest.parent.rglob("*")):
            if f.is_file():
                z.write(f, f.relative_to(dest.parent))
    return zip_path, dest.parent


def source_zip():
    zip_path = OUT / "FCS_Pilot_Source.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for project, _ in MODS:
            base = SRC / project
            for f in sorted(base.rglob("*")):
                if not f.is_file() or any(p in ("bin", "obj") for p in f.relative_to(base).parts):
                    continue
                z.write(f, Path("src") / project / f.relative_to(base))
        for script in sorted((SERIES / "work").glob("*.py")):
            z.write(script, Path("scripts") / script.name)
        z.write(LICENSE, "LICENSE.txt")
    return zip_path


def main():
    OUT.mkdir(parents=True, exist_ok=True)

    # Every plugin ships the same full external dictionary; mods that have no
    # own translation pass yet inherit the shared files from the Hub.
    shared_lang = SRC / "FCS_AlterraHub" / "language"
    for project, _ in MODS:
        lang = SRC / project / "language"
        lang.mkdir(exist_ok=True)
        for name in ("English.json", "Chinese (Simplified).json"):
            target = lang / name
            if not target.exists() and (shared_lang / name).exists():
                shutil.copy2(shared_lang / name, target)
        clean_language(project)
    for project, version in MODS:
        zip_path, stage_dir = stage(project, version)
        files = list(stage_dir.rglob("*"))
        print(f"{zip_path.name}: {sum(1 for f in files if f.is_file())} files, {zip_path.stat().st_size} bytes")
    src_zip = source_zip()
    print(f"{src_zip.name}: {src_zip.stat().st_size} bytes")


if __name__ == "__main__":
    main()
