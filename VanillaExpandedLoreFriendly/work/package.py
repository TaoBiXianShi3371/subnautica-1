"""Stage and zip Vanilla Expanded (Lore Friendly): DLL + Assets + language + LICENSE.

The 52 MB asset bundle (Assets/ve_assets and the two PNGs) stays in work/original/ and is
copied straight into the package; it is never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "VanillaExpandedLoreFriendly"
SRC = SERIES / "src" / "VanillaExpandedLoreFriendly"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "VanillaExpandedLoreFriendly"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.1"
PLUGIN = "VanillaExpandedLoreFriendly"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"原版扩展（背景友好）_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")

    assets_src = ORIGINAL / "Assets"
    if not (assets_src / "ve_assets").is_file():
        raise FileNotFoundError(f"Upstream asset bundle not found: {assets_src / 've_assets'}")

    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")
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
    print(f"{RELEASE_NAME}: {len(infos)} files, {release_path.stat().st_size / 1024 / 1024:.1f} MB")
    for i in infos:
        print(f"  {i.file_size:>10}  {i.filename}")


if __name__ == "__main__":
    main()
