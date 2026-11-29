"""Stage and zip the SubnauticaMap plugin (DLL + bundle + maps + language)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "SubnauticaMap"
SRC = SERIES / "src" / "SubnauticaMap"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

NAME = "SubnauticaMap_v1.5.13"
PLUGIN = "SubnauticaMap"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    (OUT / PLUGIN).mkdir(parents=True)

    shutil.copy2(SRC / "bin" / "Build" / f"{PLUGIN}.dll", OUT / PLUGIN / f"{PLUGIN}.dll")
    shutil.copy2(SRC / "assets" / "subnauticamap", OUT / PLUGIN / "subnauticamap")
    shutil.copytree(SRC / "assets" / "lang", OUT / PLUGIN / "lang")
    shutil.copytree(SRC / "assets" / "maps", OUT / PLUGIN / "maps")
    shutil.copy2(LICENSE, OUT / PLUGIN / "LICENSE.txt")

    # settings.json is intentionally not shipped: Settings.Load() falls back to the
    # code defaults and writes the file the first time the player changes an option.
    zip_path = OUT / f"{NAME}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted((OUT / PLUGIN).rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(OUT / PLUGIN))
    return zip_path


def source_zip():
    zip_path = OUT / "SubnauticaMap_Source.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(SRC.rglob("*")):
            rel = f.relative_to(SRC)
            if not f.is_file() or any(p in ("bin", "obj") for p in rel.parts):
                continue
            z.write(f, Path(PLUGIN) / rel)
        z.write(LICENSE, "LICENSE.txt")
    return zip_path


def main():
    zip_path = stage()
    src_zip = source_zip()

    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / "地图_Nautilus_v1.5.13.zip")
    shutil.copy2(src_zip, RELEASE / "SubnauticaMap_源码_v1.5.13.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")
    for name in names:
        print("  ", name)

    print(f"{src_zip.name}: {src_zip.stat().st_size} bytes")


if __name__ == "__main__":
    main()
