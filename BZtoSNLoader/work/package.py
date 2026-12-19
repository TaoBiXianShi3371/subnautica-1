"""Stage and zip BZtoSNLoader: DLL + 3rd-Party-Licenses + LICENSE.

Release ships the build only, never source. No language folder: the library has no
Mods options or localizable menu entries.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BZtoSNLoader"
SRC = SERIES / "src" / "BZtoSNLoader"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.2.0"
PLUGIN = "BZtoSNLoader"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"零度之下内容加载器_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
    shutil.copy2(SRC / "3rd-Party-Licenses.txt", plugin_dir / "3rd-Party-Licenses.txt")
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
    target = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, target)

    with zipfile.ZipFile(target) as z:
        names = z.namelist()
    print(f"{target.name}: {len(names)} files, {target.stat().st_size} bytes ({target.stat().st_size / 1048576:.2f} MB)")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
