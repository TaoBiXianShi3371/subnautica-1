"""Stage and zip CustomInventoryColors: DLL + Assets + language + LICENSE.

Idempotent: rebuilds work/out from the current bin/Build and overwrites the release zip.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "CustomInventoryColors"
SRC = SERIES / "src" / "CustomInventoryColors"
BUILD = SRC / "bin" / "Build"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.0.1"
PLUGIN = "CustomInventoryColors"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"物品栏颜色自定义_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "language").mkdir(parents=True)

    shutil.copy2(BUILD / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    for asset in sorted((BUILD / "Assets").rglob("*")):
        if asset.is_file():
            dst = plugin_dir / "Assets" / asset.relative_to(BUILD / "Assets")
            dst.parent.mkdir(parents=True, exist_ok=True)
            shutil.copy2(asset, dst)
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
    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.exists():
        raise SystemExit(f"{dll} missing - build first")
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME)

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size} bytes ({zip_path.stat().st_size / 1024:.1f} KB)")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
