"""Stage and zip SnapBuilder (DLL + LICENSE), flat under plugins/SnapBuilder instead of plugins/Tobey/SnapBuilder."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "SnapBuilder"
SRC = SERIES / "src" / "SnapBuilder"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.4.1"
PLUGIN = "SnapBuilder"
DLL = "Tobey.SnapBuilder.dll"
LICENSE = ROOT / "LICENSE"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    shutil.copy2(SRC / "bin" / "Build" / DLL, plugin_dir / DLL)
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
    shutil.copy2(zip_path, RELEASE / f"吸附建造_v{VERSION}.zip")

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size} bytes")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
