import os
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
OUT = ROOT / "out"
NAME = "CyclopsNuclearReactor_Nautilus_v4.2.5"
STAGE = OUT / NAME
DLL = ROOT / "src/CyclopsNuclearReactor/bin/Build/CyclopsNuclearReactor.dll"
OLD_ASSETS = ROOT / "work/cnr_old/CyclopsNuclearReactor/Assets"
MCU = ROOT / "work/mcu_purple/plugins/MoreCyclopsUpgrades"
SRC = ROOT / "src/CyclopsNuclearReactor"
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

# Source project zip (excludes build output)
src_zip = OUT / "CyclopsNuclearReactor_Source.zip"
if src_zip.exists():
    src_zip.unlink()
with zipfile.ZipFile(src_zip, "w", zipfile.ZIP_DEFLATED) as z:
    for f in sorted(SRC.rglob("*")):
        if not f.is_file():
            continue
        rel = f.relative_to(SRC)
        if rel.parts[0] in ("bin", "obj"):
            continue
        z.write(f, Path("CyclopsNuclearReactor") / rel)

print("=== staged package ===")
for f in sorted(STAGE.rglob("*")):
    if f.is_file():
        print(" ", f.relative_to(STAGE), f.stat().st_size)
print("=== deliverables ===")
for p in (zip_path, src_zip):
    print(" ", p.name, p.stat().st_size)
