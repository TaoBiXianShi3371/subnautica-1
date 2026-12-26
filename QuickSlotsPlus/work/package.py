"""Stage and zip the Quick Slots Plus plugin (DLL + Localization + LICENSE + mod.json)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "QuickSlotsPlus"
SRC = SERIES / "src" / "QuickSlotsPlus"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "3.2.3"
PLUGIN = "QuickSlotsPlus"
LICENSE = ROOT / "LICENSE"

def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    (OUT / PLUGIN).mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", OUT / PLUGIN / f"{PLUGIN}.dll")
    shutil.copytree(build / "Localization", OUT / PLUGIN / "Localization")
    shutil.copy2(LICENSE, OUT / PLUGIN / "LICENSE.txt")
    shutil.copy2(SERIES / "mod.json", OUT / PLUGIN / "mod.json")
    shots = SERIES / "screenshots"
    if shots.is_dir():
        shutil.copytree(shots, OUT / PLUGIN / "screenshots")

    zip_path = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted((OUT / PLUGIN).rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(OUT / PLUGIN))
    return zip_path

def main():
    zip_path = stage()

    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / f"快捷栏扩展_Nautilus_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")

if __name__ == "__main__":
    main()
