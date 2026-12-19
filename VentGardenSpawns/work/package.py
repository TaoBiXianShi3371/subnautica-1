"""Stage and zip Large Ventgarden Spawns (pure data add-on for Epic Structure Loader).

No DLL / no build step: the package only ships the upstream AdultVentGardenSpawns.structure
verbatim under EpicStructureLoader/Structures/ (drop-in into BepInEx/plugins/) plus LICENSE.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "VentGardenSpawns"
ORIGINAL = SERIES / "work" / "original" / "VentGarden Spawns"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
LICENSE = ROOT / "LICENSE"

VERSION = "1"
STRUCTURE = "AdultVentGardenSpawns.structure"
# Target layout inside BepInEx/plugins/ (the loader scans EpicStructureLoader/Structures/*.structure).
LOADER = "EpicStructureLoader"
RELEASE_NAME = f"大型花园水母生成_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    structures_dir = OUT / LOADER / "Structures"
    structures_dir.mkdir(parents=True)

    source = ORIGINAL / STRUCTURE
    if not source.is_file():
        raise FileNotFoundError(f"Upstream structure not found: {source}")

    shutil.copy2(source, structures_dir / STRUCTURE)
    shutil.copy2(LICENSE, structures_dir / "LICENSE.txt")

    zip_path = OUT / f"VentGardenSpawns_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(structures_dir.rglob("*")):
            if f.is_file():
                z.write(f, Path(LOADER) / "Structures" / f.relative_to(structures_dir))
    return zip_path


def main():
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    release_path = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, release_path)

    with zipfile.ZipFile(release_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {release_path.stat().st_size} bytes")
    for info in infos:
        print(f"  {info.file_size:>8}  {info.filename}")


if __name__ == "__main__":
    main()
