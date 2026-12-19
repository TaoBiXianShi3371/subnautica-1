"""Stage and zip NeonStarworLeviathan: DLL + Assets + language + LICENSE.

The upstream assets (4.28 MB bundle, 2.78 MB pda image, roar.mp3, bite.wav) stay untouched in
work/original/ and are copied straight into the package; they are never copied into src/ or any
tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "NeonStarwormLeviathan"
SRC = SERIES / "src" / "NeonStarworLeviathan"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "NeonStarworLeviathan"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.4.25"
PLUGIN = "NeonStarworLeviathan"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"霓虹星虫利维坦_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")
    assets_src = ORIGINAL / "Assets"
    if not assets_src.is_dir():
        raise FileNotFoundError(f"Upstream assets not found: {assets_src}")

    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")
    for asset in sorted(assets_src.iterdir()):
        if asset.is_file():
            shutil.copy2(asset, plugin_dir / "Assets" / asset.name)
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
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME)

    with zipfile.ZipFile(zip_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {zip_path.stat().st_size / 1048576:.2f} MB")
    for info in infos:
        print(f"  {info.filename} ({info.file_size / 1048576:.2f} MB)")


if __name__ == "__main__":
    main()
