"""Stage and zip Light Saber Mod: DLL + Assets (bundle + icon) + language + LICENSE + mod.json + screenshots.

The 3.2 MB 'lightsaber' asset bundle is never copied into src/; it is taken from work/original/.
Idempotent: rebuilds work/out from the current bin/Build and overwrites the release zip.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "LightSaberMod"
SRC = SERIES / "src" / "LightSaberModN"
BUILD = SRC / "bin" / "Build"
ORIGINAL_ASSETS = SERIES / "work" / "original" / "LightSaberMod" / "Assets"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
LICENSE = ROOT / "LICENSE"

VERSION = "1.1.3"
PLUGIN_FOLDER = "LightSaberMod"
DLL_NAME = "LightSaberModN.dll"
RELEASE_NAME = f"光剑_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN_FOLDER
    assets_dir = plugin_dir / "Assets"
    assets_dir.mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    shutil.copy2(BUILD / DLL_NAME, plugin_dir / DLL_NAME)
    # Large bundle and icon come straight from the upstream package in work/original/.
    for asset in ("lightsaber", "lightsabericon.png"):
        source = ORIGINAL_ASSETS / asset
        if not source.exists():
            raise SystemExit(f"{source} missing - extract the upstream package into work/original first")
        shutil.copy2(source, assets_dir / asset)
    for js in sorted((BUILD / "language").glob("*.json")):
        shutil.copy2(js, plugin_dir / "language" / js.name)
    shutil.copy2(LICENSE, plugin_dir / "LICENSE.txt")
    shutil.copy2(SERIES / "mod.json", plugin_dir / "mod.json")
    shots = SERIES / "screenshots"
    if shots.is_dir():
        shutil.copytree(shots, plugin_dir / "screenshots")

    zip_path = OUT / f"{PLUGIN_FOLDER}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(plugin_dir.rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN_FOLDER) / f.relative_to(plugin_dir))
    return zip_path


def main():
    dll = BUILD / DLL_NAME
    if not dll.exists():
        raise SystemExit(f"{dll} missing - build first")
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME)

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024:.0f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
