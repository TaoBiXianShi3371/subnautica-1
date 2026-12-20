"""Stage and zip CustomBatteries: DLL + Packs + language + LICENSE."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "CustomBatteries2"
SRC = SERIES / "src" / "CustomBatteries"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "CustomBatteries"
EXTRA_PACKS = SERIES / "extra_packs"

VERSION = "1.0.3"
PLUGIN = "CustomBatteries"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"自定义电池_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    packs_dir = plugin_dir / "Packs"
    shutil.copytree(ORIGINAL / "Packs", packs_dir)
    if not EXTRA_PACKS.is_dir():
        raise FileNotFoundError(f"Extra packs folder not found: {EXTRA_PACKS}")
    for pack in sorted(EXTRA_PACKS.iterdir()):
        if not pack.is_dir():
            continue
        txt = pack / "CustomBatteriesPlugin.txt"
        if not txt.is_file():
            raise FileNotFoundError(f"Pack folder is missing CustomBatteriesPlugin.txt: {pack}")
        dest = packs_dir / pack.name
        if dest.exists():
            raise FileExistsError(f"Pack name conflict: {dest}")
        shutil.copytree(pack, dest)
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024:.1f} KB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
