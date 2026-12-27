import os
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
OUT = ROOT / "out"
NAME = "CyclopsNuclearReactor_Nautilus_v4.2.5"
STAGE = OUT / NAME
SERIES = ROOT / "CyclopsNuclearReactor"
GAME_PLUGINS = Path(r"D:/GAME/steam/steamapps/common/Subnautica/BepInEx/plugins")
DLL = SERIES / "src/CyclopsNuclearReactor/bin/Build/CyclopsNuclearReactor.dll"
OLD_ASSETS = SERIES / "work/cnr_old/CyclopsNuclearReactor/Assets"
if not OLD_ASSETS.is_dir():
    OLD_ASSETS = GAME_PLUGINS / "CyclopsNuclearReactor/Assets"
MCU = SERIES / "work/mcu_purple/plugins/MoreCyclopsUpgrades"
if not MCU.is_dir():
    MCU = GAME_PLUGINS / "MoreCyclopsUpgrades"
SRC = SERIES / "src/CyclopsNuclearReactor"
SRC_LANG = SRC / "language"

if STAGE.exists():
    shutil.rmtree(STAGE)
STAGE.mkdir(parents=True)

# Main plugin
plugin = STAGE / "CyclopsNuclearReactor"
(plugin / "Assets").mkdir(parents=True)
shutil.copy2(DLL, plugin / DLL.name)
for f in OLD_ASSETS.iterdir():
    if f.is_file():
        shutil.copy2(f, plugin / "Assets" / f.name)

# External language files (Simplified Chinese is the default)
if SRC_LANG.exists():
    shutil.copytree(SRC_LANG, plugin / "language", dirs_exist_ok=True)
else:
    raise SystemExit("language folder missing from source project")

# Required dependency (the user's own downloaded MCU Purple Edition build)
mcu_dest = STAGE / "MoreCyclopsUpgrades"
shutil.copytree(MCU, mcu_dest)

# Zip for one-step install
zip_path = OUT / (NAME + ".zip")
if zip_path.exists():
    zip_path.unlink()
with zipfile.ZipFile(zip_path, "w", zipfile.ZIP_DEFLATED) as z:
    for f in sorted(STAGE.rglob("*")):
        if f.is_file():
            z.write(f, f.relative_to(STAGE))

print("=== staged package ===")
for f in sorted(STAGE.rglob("*")):
    if f.is_file():
        print(" ", f.relative_to(STAGE), f.stat().st_size)
print("=== deliverables ===")
for p in (zip_path,):
    print(" ", p.name, p.stat().st_size)
