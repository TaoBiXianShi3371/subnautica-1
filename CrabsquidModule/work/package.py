"""Stage and zip CrabsquidModule: DLL + icon + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "CrabsquidModule"
SRC = SERIES / "src" / "CrabsquidModule"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "2.1"
PLUGIN = "CrabsquidModule"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"蟹鱿防护模块_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    shutil.copy2(build / "CrabSquidModuleIcon.png", plugin_dir / "CrabSquidModuleIcon.png")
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024:.1f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
