"""Stage and zip TechPistol: DLL + Assets + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "TechPistol"
SRC = SERIES / "src" / "TechPistol"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL_ASSETS = SERIES / "work" / "original" / "plugins" / "TechPistol" / "Assets"

VERSION = "2.0.0.1"
PLUGIN = "TechPistol"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"科技手枪_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    # The asset bundle (2 MB) stays in work/original and is copied straight into the package.
    shutil.copytree(ORIGINAL_ASSETS, plugin_dir / "Assets")
    for json in sorted((build / "language").glob("*.json")):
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
        names = z.namelist()
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024:.0f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
