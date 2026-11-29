"""Stage and zip the EasyCraft plugin (DLL + LICENSE only; no assets, no language files)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "EasyCraft"
SRC = SERIES / "src" / "EasyCraft"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.2.0"
PLUGIN = "EasyCraft"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    (OUT / PLUGIN).mkdir(parents=True)

    shutil.copy2(SRC / "bin" / "Build" / f"{PLUGIN}.dll", OUT / PLUGIN / f"{PLUGIN}.dll")
    shutil.copy2(LICENSE, OUT / PLUGIN / "LICENSE.txt")

    # settings.json is written by the game on first use; it is not shipped.
    zip_path = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted((OUT / PLUGIN).rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(OUT / PLUGIN))
    return zip_path


def source_zip():
    zip_path = OUT / f"{PLUGIN}_Source.zip"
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
    shutil.copy2(zip_path, RELEASE / f"简易合成_Nautilus_v{VERSION}.zip")
    shutil.copy2(src_zip, RELEASE / f"{PLUGIN}_源码_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")
    for name in names:
        print("  ", name)
    print(f"{src_zip.name}: {src_zip.stat().st_size} bytes")


if __name__ == "__main__":
    main()
