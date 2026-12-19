"""Stage and zip Kallie's Prop Pack: DLL + Assets + language + LICENSE.

The 177 MB asset bundle is taken directly from work/original/ (upstream package)
and never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "KalliesPropPack"
SRC = SERIES / "src" / "KalliesPropPack"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "Kallie'sPropPack"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.3.18"
PLUGIN = "Kallie'sPropPack"                 # folder name, matches upstream layout
DLL_NAME = "Kallie\u02bcsPropPack.dll"      # upstream assembly name uses U+02BC
BUNDLE_NAME = "kalliesproppack"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"卡莉道具包_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / DLL_NAME
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")

    bundle_src = ORIGINAL / "Assets" / BUNDLE_NAME
    if not bundle_src.is_file():
        raise FileNotFoundError(f"Upstream asset bundle not found: {bundle_src}")

    shutil.copy2(dll, plugin_dir / DLL_NAME)
    shutil.copy2(bundle_src, plugin_dir / "Assets" / BUNDLE_NAME)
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
    print(f"{RELEASE_NAME}: {len(infos)} files, {release_path.stat().st_size / 1024 / 1024:.1f} MB")
    for i in infos:
        print(f"  {i.file_size:>10}  {i.filename}")


if __name__ == "__main__":
    main()
