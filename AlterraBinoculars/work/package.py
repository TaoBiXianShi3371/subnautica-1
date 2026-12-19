"""Stage and zip AlterraBinoculars: DLL + Assets + language + LICENSE.

Assets (obj/fbx/mtl/png) are taken from work/original so the large mesh files never live in src/.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "AlterraBinoculars"
SRC = SERIES / "src" / "AlterraBinoculars"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "BepInEx" / "plugins" / "AlterraBinoculars"

VERSION = "1.2.1"
PLUGIN = "AlterraBinoculars"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"阿尔特拉望远镜_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    shutil.copytree(ORIGINAL / "Assets", plugin_dir / "Assets")
    for json in sorted((build / "language").glob("*.json")):
        (plugin_dir / "language").mkdir(exist_ok=True)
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
    target = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, target)

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{RELEASE_NAME}: {len(names)} files, {target.stat().st_size / 1024:.1f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
