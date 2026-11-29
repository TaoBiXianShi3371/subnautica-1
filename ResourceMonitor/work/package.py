"""Stage and zip ResourceMonitor: DLL + Assets + OdinSerializer + LICENSE.

Note: OdinSerializer.dll must stay next to the plugin - the DLL references it and BepInEx resolves
dependencies from the plugins tree.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "ResourceMonitor"
SRC = SERIES / "src" / "ResourceMonitor"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "ResourceMonitor"

VERSION = "1.0.1"
PLUGIN = "ResourceMonitor"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    # asset bundle, settings, do-not-track list and the four PNGs: all untouched from the release
    shutil.copytree(ORIGINAL / "Assets", plugin_dir / "Assets")
    shutil.copy2(ORIGINAL / "OdinSerializer.dll", plugin_dir / "OdinSerializer.dll")
    shutil.copy2(ORIGINAL / "Settings.json", plugin_dir / "Settings.json")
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
    shutil.copy2(zip_path, RELEASE / f"资源监视器_Nautilus_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size / 1024:.0f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
