"""Stage and zip ShowUnlockRequirements: DLL + Localization + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "ShowLockedItems"
SRC = SERIES / "src" / "ShowUnlockRequirements"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.0.1"
PLUGIN = "ShowUnlockRequirements"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"显示未解锁物品_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Localization").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    for json in sorted((build / "Localization").glob("*.json")):
        shutil.copy2(json, plugin_dir / "Localization" / json.name)
    for json in sorted((build / "language").glob("*.json")):
        shutil.copy2(json, plugin_dir / "language" / json.name)
    shutil.copy2(LICENSE, plugin_dir / "LICENSE.txt")

    zip_path = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(plugin_dir.rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(plugin_dir))
    return zip_path


def main():
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME)

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    size = (RELEASE / RELEASE_NAME).stat().st_size
    print(f"{RELEASE_NAME}: {len(names)} files, {size} bytes ({size / 1024:.1f} KB)")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
