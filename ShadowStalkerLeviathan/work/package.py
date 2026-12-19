"""Stage and zip ShadowStalkerLeviathan: DLL + assets + language + LICENSE.

The 30 MB upstream assets (OBJ models, PNG textures, WAV audio) stay untouched in
work/original/ (git-ignored upstream package) and are copied straight into the package;
they are never copied into src/ or any tracked directory.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "ShadowStalkerLeviathan"
SRC = SERIES / "src" / "ShadowStalkerLeviathan"
BUILD = SRC / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "ShadowStalkerLeviathan"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"

VERSION = "3.1"
PLUGIN = "ShadowStalkerLeviathan"
LICENSE = ROOT / "LICENSE"
RELEASE_NAME = f"暗影潜行利维坦_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    assets_dir = plugin_dir / "assets"
    language_dir = plugin_dir / "language"
    assets_dir.mkdir(parents=True)
    language_dir.mkdir(parents=True)

    dll = BUILD / f"{PLUGIN}.dll"
    if not dll.is_file():
        raise FileNotFoundError(f"Build output not found: {dll}")
    shutil.copy2(dll, plugin_dir / f"{PLUGIN}.dll")

    original_assets = ORIGINAL / "assets"
    if not original_assets.is_dir():
        raise FileNotFoundError(f"Upstream assets not found: {original_assets}")
    count = 0
    for asset in sorted(original_assets.iterdir()):
        if asset.is_file():
            shutil.copy2(asset, assets_dir / asset.name)
            count += 1
    if count == 0:
        raise RuntimeError("No upstream assets copied")

    languages = sorted((BUILD / "language").glob("*.json"))
    if not languages:
        raise FileNotFoundError("No language files in build output")
    for json in languages:
        shutil.copy2(json, language_dir / json.name)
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

    with zipfile.ZipFile(zip_path) as z:
        infos = z.infolist()
    print(f"{RELEASE_NAME}: {len(infos)} files, {target.stat().st_size / 1048576:.2f} MB")
    for info in infos:
        print(f"  {info.filename} ({info.file_size / 1048576:.2f} MB)")


if __name__ == "__main__":
    main()
