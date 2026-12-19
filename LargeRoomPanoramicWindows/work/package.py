"""Stage and zip Large Room Panoramic Windows: DLL + language + LICENSE.

The baked mesh cross-section data (sections.bin) is an embedded resource of the DLL and ships
inside PanoramicWindows.dll; there are no runtime asset files. Release ships the build only.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "LargeRoomPanoramicWindows"
SRC = SERIES / "src" / "PanoramicWindows"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.0"
PLUGIN = "PanoramicWindows"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"大房间全景窗_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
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
    if not (SRC / "bin" / "Build" / f"{PLUGIN}.dll").exists():
        raise SystemExit("build first")
    zip_path = stage()
    RELEASE.mkdir(exist_ok=True)
    dest = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, dest)

    with zipfile.ZipFile(dest) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {dest.stat().st_size} bytes ({dest.stat().st_size / 1024:.1f} KB)")
    for info in infos:
        print(f"   {info.filename}  {info.file_size}")


if __name__ == "__main__":
    main()
