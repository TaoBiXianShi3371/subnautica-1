"""Stage and zip Bigger Aquariums (More Aquariums SN): DLL + Assets + language + LICENSE.

The 22 MB asset bundle stays in work/original/ (upstream package) and is copied straight into
the staged plugin folder; it is never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BiggerAquariums"
SRC = SERIES / "src" / "BiggerAquariums_SN"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "BiggerAquariums_SN"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "1.6.3"
PLUGIN = "BiggerAquariums_SN"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"更大水族馆_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")
    assets_src = ORIGINAL / "Assets"
    if not (assets_src / "biggeraquariumsassetbundle").is_file():
        raise FileNotFoundError(f"Upstream asset bundle not found in: {assets_src}")

    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")
    shutil.copytree(assets_src, plugin_dir / "Assets")
    for json in sorted((BUILD / "language").glob("*.json")):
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
    release_path = RELEASE / RELEASE_NAME
    shutil.copy2(zip_path, release_path)

    with zipfile.ZipFile(release_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {release_path.stat().st_size / 1024 / 1024:.1f} MB")
    for i in infos:
        print(f"  {i.file_size:>10}  {i.filename}")


if __name__ == "__main__":
    main()
