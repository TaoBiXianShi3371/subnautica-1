"""Stage and zip Blueprints Improved UI: DLL + LICENSE. No Assets / language for this mod."""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BlueprintsImprovedUI"
SRC = SERIES / "src" / "BlueprintsImprovedUI"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.0.2"
PLUGIN = "Blueprints Improved UI"   # 目录名 = DLL 名（含空格，沿用原包）
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = "蓝图界面优化_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    plugin_dir.mkdir(parents=True)

    build = SRC / "bin" / "Build"
    shutil.copy2(build / f"{PLUGIN}.dll", plugin_dir / f"{PLUGIN}.dll")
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
    shutil.copy2(zip_path, RELEASE / RELEASE_NAME.format(VERSION=VERSION))

    with zipfile.ZipFile(zip_path) as z:
        names = z.namelist()
    print(f"{zip_path.name}: {len(names)} files, {zip_path.stat().st_size / 1048576:.1f} MB")
    for n in names:
        print("  ", n)


if __name__ == "__main__":
    main()
