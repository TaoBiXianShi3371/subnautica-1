"""Stage and zip BloopAndBlaza: DLL + language/*.json + Assets (the creature asset bundle) + LICENSE."""
import shutil, zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BloopAndBlaza"
BUILD = SERIES / "src" / "BloopAndBlaza" / "bin" / "Build"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
VERSION = "1.1.3"
PLUGIN = "BloopAndBlaza"
RELEASE_NAME = f"布卢普与布拉扎_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    d = OUT / PLUGIN
    (d / "language").mkdir(parents=True)
    shutil.copy2(BUILD / f"{PLUGIN}.dll", d / f"{PLUGIN}.dll")
    for js in sorted((BUILD / "language").glob("*.json")):
        shutil.copy2(js, d / "language" / js.name)
    assets = BUILD / "Assets"
    if assets.exists():
        shutil.copytree(assets, d / "Assets")
    shutil.copy2(ROOT / "LICENSE", d / "LICENSE.txt")

    z = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(z, "w", zipfile.ZIP_DEFLATED) as w:
        for f in sorted(d.rglob("*")):
            if f.is_file():
                w.write(f, Path(PLUGIN) / f.relative_to(d))
    return z


if __name__ == "__main__":
    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.exists():
        raise SystemExit("build first")
    z = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(z, RELEASE / RELEASE_NAME)
    print(RELEASE_NAME, len(zipfile.ZipFile(z).namelist()), "files")
