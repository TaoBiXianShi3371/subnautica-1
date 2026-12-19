"""Stage and zip WarpStabilizationSuit: DLL + Assets/Textures/Recipes (from the original package) + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "WarpStabilizationSuit"
SRC = SERIES / "src" / "WarpStabilizationSuit"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "WarpStabilizationSuit"

VERSION = "1.5.0"
PLUGIN = "WarpStabilizationSuit"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"折跃稳定套装_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    # Textures / icons / recipes stay out of the source tree (large PNGs live only in work/original).
    shutil.copytree(ORIGINAL / "Assets", plugin_dir / "Assets")
    shutil.copytree(ORIGINAL / "Recipes", plugin_dir / "Recipes")

    (plugin_dir / "language").mkdir()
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1048576:.2f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
