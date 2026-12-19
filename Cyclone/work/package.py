"""Stage and zip Cyclone: DLL + wav audio (from work/original) + language + README.txt + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "Cyclone"
SRC = SERIES / "src" / "Cyclone"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "Cyclone"

VERSION = "0.1.7"
PLUGIN = "Cyclone"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"气旋_Nautilus_v{VERSION}.zip"

# Large audio assets stay in work/original (gitignored) and are copied straight into the zip.
AUDIO_FILES = ("rain.wav", "wind.wav", "thunder1.wav", "thunder2.wav", "thunder3.wav", "thunder4.wav")


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    for name in AUDIO_FILES:
        shutil.copy2(ORIGINAL / name, plugin_dir / name)
    shutil.copy2(ORIGINAL / "README.txt", plugin_dir / "README.txt")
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024 / 1024:.2f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
