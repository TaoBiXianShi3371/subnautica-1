"""Stage and zip IceDragon: DLL + Assets + Localization + Structures + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "IceDragon"
SRC = SERIES / "src" / "IceDragon"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "IceDragon"

VERSION = "1.2.0"
PLUGIN = "IceDragon"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"冰龙_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Localization").mkdir(parents=True)
    (plugin_dir / "Structures").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    # The 44 MB asset bundle and its manifests stay untouched in work/original and are copied straight into the package.
    shutil.copytree(ORIGINAL / "Assets", plugin_dir / "Assets")

    for json in sorted((build / "Localization").glob("*.json")):
        shutil.copy2(json, plugin_dir / "Localization" / json.name)

    shutil.copy2(ORIGINAL / "Structures" / "IcebergBiome.structure", plugin_dir / "Structures" / "IcebergBiome.structure")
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
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {zip_path.stat().st_size / 1048576:.1f} MB")
    for info in infos:
        print(f"  {info.filename} ({info.file_size / 1048576:.2f} MB)")


if __name__ == "__main__":
    main()
