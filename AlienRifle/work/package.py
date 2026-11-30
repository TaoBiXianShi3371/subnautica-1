"""Stage and zip Alien Rifle: DLL + asset bundle + Assets + language + LICENSE.

Idempotent: rerunning rebuilds work/out from the current bin/Build and overwrites the release zip.
The upstream alienrifle.manifest is a Unity build artifact the game never reads, so it is not shipped.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "AlienRifle"
SRC = SERIES / "src" / "AlienRifle"
BUILD = SRC / "bin" / "Build"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.7.0"
PLUGIN = "AlienRifle"
RELEASE_NAME = f"外星步枪_Nautilus_v{VERSION}.zip"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    shutil.copy2(BUILD / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    shutil.copy2(BUILD / "alienrifle", plugin_dir / "alienrifle")
    for png in sorted((BUILD / "Assets").glob("*.png")):
        shutil.copy2(png, plugin_dir / "Assets" / png.name)
    for js in sorted((BUILD / "language").glob("*.json")):
        shutil.copy2(js, plugin_dir / "language" / js.name)
    shutil.copy2(LICENSE, plugin_dir / "LICENSE.txt")

    zip_path = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
        for f in sorted(plugin_dir.rglob("*")):
            if f.is_file():
                z.write(f, Path(PLUGIN) / f.relative_to(plugin_dir))
    return zip_path


def main():
    dll = BUILD / f"{PLUGIN}.dll"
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
