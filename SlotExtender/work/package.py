"""Stage and zip the Slot Extender plugin (DLL + language + LICENSE only)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "SlotExtender"
SRC = SERIES / "src" / "SlotExtender"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

NAME = "SlotExtender_Nautilus_v3.1.0"
PLUGIN = "SlotExtender"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    (OUT / PLUGIN).mkdir(parents=True)

    shutil.copy2(SRC / "bin" / "Build" / f"{PLUGIN}.dll", OUT / PLUGIN / f"{PLUGIN}.dll")
    shutil.copytree(SRC / "language", OUT / PLUGIN / "language")
    shutil.copy2(LICENSE, OUT / PLUGIN / "LICENSE.txt")

    # Runtime helper for older Mono: nothing else is required, the plugin only uses
    # BepInEx/Harmony and assemblies that the game itself ships.
    zip_path = OUT / f"{NAME}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted((OUT / PLUGIN).rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(OUT / PLUGIN))
    return zip_path


def source_zip():
    zip_path = OUT / "SlotExtender_Source.zip"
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
    shutil.copy2(zip_path, RELEASE / "槽位扩展_Nautilus_v3.1.0.zip")
    shutil.copy2(src_zip, RELEASE / "SlotExtender_源码_v3.1.0.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")
    for name in names:
        print("  ", name)

    print(f"{src_zip.name}: {src_zip.stat().st_size} bytes")


if __name__ == "__main__":
    main()
