"""Stage and zip VehicleFramework: DLL + Localization + all runtime asset folders (+ LICENSE)."""
import shutil, zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
SERIES = ROOT / "VehicleFramework"
SRC = SERIES / "src" / "VehicleFramework"
BUILD = SRC / "bin" / "Build"
OUT = SERIES / "work" / "out"
RELEASE = ROOT / "release"
VERSION = "2.1.1.82"
PLUGIN = "VehicleFramework"
RELEASE_NAME = f"载具框架_Nautilus_v{VERSION}.zip"

ASSET_DIRS = [
    "AutoPilotVoices",
    "EngineSounds",
    "Localization",
    "Sprites",
    "dronestation",
    "modvehiclepingsprite",
]


def stage():
    if OUT.exists():
        shutil.rmtree(OUT)
    d = OUT / PLUGIN
    d.mkdir(parents=True)

    shutil.copy2(BUILD / f"{PLUGIN}.dll", d / f"{PLUGIN}.dll")
    for name in ASSET_DIRS:
        source = SRC / name
        target = d / name
        if name == "Localization":
            target.mkdir()
            for js in sorted(source.glob("*.json")):
                shutil.copy2(js, target / js.name)
        elif source.is_dir():
            shutil.copytree(source, target)
        else:
            # dronestation and modvehiclepingsprite are asset bundles, not folders.
            shutil.copy2(source, target)

    shutil.copy2(ROOT / "LICENSE", d / "LICENSE.txt")

    z = OUT / f"{PLUGIN}_v{VERSION}.zip"
    with zipfile.ZipFile(z, "w", zipfile.ZIP_DEFLATED) as w:
        for f in sorted(d.rglob("*")):
            if f.is_file():
                w.write(f, Path(PLUGIN) / f.relative_to(d))
    return z


if __name__ == "__main__":
    if not (BUILD / f"{PLUGIN}.dll").exists():
        raise SystemExit("build first")
    z = stage()
    RELEASE.mkdir(exist_ok=True)
    shutil.copy2(z, RELEASE / RELEASE_NAME)
    print(RELEASE_NAME, len(zipfile.ZipFile(z).namelist()), "files")
