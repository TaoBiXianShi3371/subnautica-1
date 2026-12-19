"""Stage and zip BuilderModule: built DLL + original Assets (icon) + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BuilderModule"
SRC = SERIES / "src" / "BuilderModule"
ORIGINAL = SERIES / "work" / "original" / "BuilderModule"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.1.0"
PLUGIN = "BuilderModule"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"建造模块_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")

    assets_src = ORIGINAL / "Assets"
    if not assets_src.is_dir():
        raise FileNotFoundError(f"Original assets not found: {assets_src}")
    shutil.copytree(assets_src, plugin_dir / "Assets")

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
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {zip_path.stat().st_size} bytes ({zip_path.stat().st_size / 1024:.1f} KB)")
    for info in infos:
        print(f"  {info.filename}  ({info.file_size} bytes)")


if __name__ == "__main__":
    main()
