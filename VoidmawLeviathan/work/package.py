"""Stage and zip VoidmawLeviathan: DLL + Assets + language + LICENSE.

The 44 MB asset bundle, 8 MB PDA image and roar.wav stay untouched in
work/original/ (upstream package) and are copied straight into the package;
they are never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "VoidmawLeviathan"
SRC = SERIES / "src" / "VoidmawLeviathan"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "BepInEx" / "plugins" / "VoidmawLeviathan"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.3"
PLUGIN = "VoidmawLeviathan"
ASSETS = ("voidmaw_bundle", "voidmaw.pda.png", "roar.wav")
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"虚空巨口利维坦_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")
    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")

    for name in ASSETS:
        asset = ORIGINAL / "Assets" / name
        if not asset.is_file():
            raise FileNotFoundError(f"Upstream asset not found: {asset}")
        shutil.copy2(asset, plugin_dir / "Assets" / name)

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
    target = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, target)

    with zipfile.ZipFile(zip_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {target.stat().st_size / 1048576:.2f} MB")
    for info in infos:
        print(f"  {info.filename} ({info.file_size / 1048576:.2f} MB)")


if __name__ == "__main__":
    main()
