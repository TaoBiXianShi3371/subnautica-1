"""Stage and zip BelowZeroCreatures: both DLLs + language + SpawnDistributions + Structures + LICENSE.

SpawnDistributions/*.json and Structures/*.structure are untouched upstream data files; they are
kept in work/original/ (extracted from the release zip) and copied straight into the package.
"""
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "BelowZeroCreatures"
BUILD = SERIES / "src" / "BelowZeroCreatures" / "bin" / "Build"
ORIGINAL = SERIES / "work" / "original" / "plugins" / "BelowZeroCreatures"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
LICENSE = ROOT / "LICENSE"

VERSION = "1.1.3"
PLUGIN = "BelowZeroCreatures"
LIBRARY = "ComponentPortFramework"
RELEASE_NAME = f"零度之下生物_Nautilus_v{VERSION}.zip"


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    plugin_dir = OUT / PLUGIN
    (plugin_dir / "language").mkdir(parents=True)

    main_dll = BUILD / f"{PLUGIN}.dll"
    lib_dll = BUILD / f"{LIBRARY}.dll"
    if not main_dll.is_file():
        raise FileNotFoundError(f"Build output not found: {main_dll}")
    if not lib_dll.is_file():
        raise FileNotFoundError(f"Build output not found: {lib_dll}")

    shutil.copy2(main_dll, plugin_dir / f"{PLUGIN}.dll")
    shutil.copy2(lib_dll, plugin_dir / f"{LIBRARY}.dll")
    for json_file in sorted((BUILD / "language").glob("*.json")):
        shutil.copy2(json_file, plugin_dir / "language" / json_file.name)
    shutil.copytree(ORIGINAL / "SpawnDistributions", plugin_dir / "SpawnDistributions")
    shutil.copytree(ORIGINAL / "Structures", plugin_dir / "Structures")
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
    print(f"{RELEASE_NAME}: {len(names)} files, {zip_path.stat().st_size / 1024:.0f} KB")


if __name__ == "__main__":
    main()
