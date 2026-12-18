"""Stage and zip SubnauticaPets2 (深海宠物): DLL + Assets + language + LICENSE.

The 93 MB asset bundle is taken directly from work/original/ (upstream package)
and never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "SubnauticaPets2"
SRC = SERIES / "src" / "SubnauticaPets2"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "SubnauticaPets2_SN"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.13.0"
PLUGIN = "SubnauticaPets2_SN"          # plugin folder name, matches upstream layout
DLL_NAME = "SubnauticaPets2.dll"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"深海宠物_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / DLL_NAME
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")

    assets_src = ORIGINAL / "Assets"
    bundle_src = assets_src / "subnauticapets2assetbundle"
    if not bundle_src.is_file():
        raise FileNotFoundError(f"Upstream asset bundle not found: {bundle_src}")

    shutil.copy2(dll, plugin_dir / DLL_NAME)
    shutil.copytree(assets_src, plugin_dir / "Assets")
    for json in sorted((BUILD / "language").glob("*.json")):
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
    release_path = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, release_path)

    with zipfile.ZipFile(release_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {release_path.stat().st_size / 1048576:.2f} MB")
    for i in infos:
        print(f"  {i.file_size:>10}  {i.filename}")


if __name__ == "__main__":
    main()
