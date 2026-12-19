"""Stage and zip DeepEngineMod: DLL + Assets + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "DeepEngineMod"
SRC = SERIES / "src" / "DeepEngineMod"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.1"
PLUGIN = "DeepEngineMod"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"深海引擎_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    shutil.copytree(build / "Assets", plugin_dir / "Assets")
    shutil.copytree(build / "language", plugin_dir / "language")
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
