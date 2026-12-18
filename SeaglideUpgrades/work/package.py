"""Stage and zip SeaglideUpgrades: DLL + original assets + Recipes + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "SeaglideUpgrades"
SRC = SERIES / "src" / "SeaglideUpgrades"
ORIGINAL = SERIES / "work" / "original" / "SeaglideUpgrades"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "5.0.2"
PLUGIN = "SeaglideUpgrades"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"水下推进器升级_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)
    (plugin_dir / "Recipes").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    # The large texture PNGs (17-20 MB each) stay out of src/ and are taken from upstream.
    shutil.copytree(ORIGINAL / "Assets", plugin_dir / "Assets")

    for json in sorted((build / "language").glob("*.json")):
        shutil.copy2(json, plugin_dir / "language" / json.name)
    for json in sorted((build / "Recipes").glob("*.json")):
        shutil.copy2(json, plugin_dir / "Recipes" / json.name)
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size} bytes ({zip_path.stat().st_size / 1024 / 1024:.1f} MB)")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
