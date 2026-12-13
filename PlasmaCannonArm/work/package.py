"""Stage and zip PlasmaCannonArm: DLL + assets + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "PlasmaCannonArm"
SRC = SERIES / "src" / "PlasmaCannonArm"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.8"
PLUGIN = "PlasmaCannonArm"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = "海虾号等离子炮机械臂_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    for asset in (build / "assets").glob("*"):
        shutil.copy2(asset, plugin_dir / "assets" / asset.name)
    for json in (build / "language").glob("*.json"):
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
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME.format(VERSION=VERSION))

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size / 1048576:.1f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
