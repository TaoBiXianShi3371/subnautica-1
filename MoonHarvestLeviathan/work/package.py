"""Stage and zip MoonHarvestLeviathan: DLL + Assets + Localization + LICENSE.

The 5.02 MB asset bundle stays untouched in work/original/ (upstream package) and is
copied straight into the package; it is never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "MoonHarvestLeviathan"
SRC = SERIES / "src" / "MoonHarvestLeviathan"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "MoonHarvestLeviathan"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.1.0"
PLUGIN = "MoonHarvestLeviathan"
BUNDLE_NAME = "moonharvestleviathan"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"月华利维坦_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Assets").mkdir(parents=True)
    (plugin_dir / "Localization").mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")
    bundle_src = ORIGINAL / "Assets" / BUNDLE_NAME
    if not bundle_src.is_file():
        raise FileNotFoundError(f"Upstream asset bundle not found: {bundle_src}")

    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")
    shutil.copy2(bundle_src, plugin_dir / "Assets" / BUNDLE_NAME)
    for json in sorted((BUILD / "Localization").glob("*.json")):
        shutil.copy2(json, plugin_dir / "Localization" / json.name)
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
