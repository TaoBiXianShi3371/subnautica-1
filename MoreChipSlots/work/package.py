"""Stage and zip the More Chip Slots plugin (DLL + Assets + language + LICENSE)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "MoreChipSlots"
SRC = SERIES / "src" / "MoreChipSlots"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.1"
PLUGIN = "MoreChipSlots"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    (OUT / PLUGIN).mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", OUT / PLUGIN / f"{PLUGIN}.dll")
    shutil.copytree(build / "Assets", OUT / PLUGIN / "Assets")
    shutil.copytree(build / "language", OUT / PLUGIN / "language")
    shutil.copy2(LICENSE, OUT / PLUGIN / "LICENSE.txt")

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
    shutil.copy2(zip_path, RELEASE / f"更多芯片槽_Nautilus_v{VERSION}.zip")
    shutil.copy2(src_zip, RELEASE / f"{PLUGIN}_源码_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")
    print(f"{src_zip.name}: {src_zip.stat().st_size} bytes")


if __name__ == "__main__":
    main()
