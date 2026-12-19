"""Stage and zip the De-Extinction plugin (DLL + 55 MB asset bundle + Localization + LICENSE)."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "DeExtinction"
SRC = SERIES / "src" / "DeExtinction"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "DeExtinction"

VERSION = "2.4.0"
PLUGIN = "DeExtinction"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "Localization").mkdir(parents=True)
    (plugin_dir / "Assets").mkdir(parents=True)

    shutil.copy2(SRC / "bin" / "Build" / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    # the 55 MB bundle is untouched, copy straight from the released package
    shutil.copy2(ORIGINAL / "Assets" / "deextinctionassets", plugin_dir / "Assets" / "deextinctionassets")
    for json in (SRC / "bin" / "Build" / "Localization").glob("*.json"):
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
    shutil.copy2(zip_path, RELEASE / f"灭绝重生（增加生物）_Nautilus_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size / 1048576:.1f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
