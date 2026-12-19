"""Stage and zip Forcefield Hatches: DLL + CustomHatch model files + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "ForcefieldHatches"
SRC = SERIES / "src" / "ForcefieldHatches"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "ForcefieldHatches"

VERSION = "1.2"
PLUGIN = "ForcefieldHatches"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"力场舱门_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    # Runtime model data (OBJ/MTL) is read from the plugin folder; it is kept out of src/ and
    # taken from work/original/ at packaging time.
    shutil.copytree(ORIGINAL / "CustomHatch", plugin_dir / "CustomHatch")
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
