"""Round 42 post-build step: install the rebuilt CNR plugin and verify artifacts.

Run after: fix_round42.py -> dotnet build -> package.py.
Idempotent.
"""
import json
import shutil
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
OUT = ROOT / "out"
GAME = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins")
BUILD = ROOT / "src" / "CyclopsNuclearReactor" / "bin" / "Build" / "CyclopsNuclearReactor.dll"
NAMES = ("English.json", "Chinese (Simplified).json")
MCU_KEYS = (
    "MoreCyclopsUpgrades",
    "Auxiliary Upgrade Console",
    "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.",
    "AuxCyUpgradeConsole",
    "Tooltip_AuxCyUpgradeConsole",
)


def install():
    print("[1/3] installing the rebuilt plugin")
    shutil.copy2(BUILD, GAME / "CyclopsNuclearReactor" / "CyclopsNuclearReactor.dll")
    print("  DLL %d bytes" % (GAME / "CyclopsNuclearReactor" / "CyclopsNuclearReactor.dll").stat().st_size)

    for name in NAMES:
        shutil.copy2(ROOT / "src" / "CyclopsNuclearReactor" / "language" / name,
                     GAME / "CyclopsNuclearReactor" / "language" / name)
    for name in NAMES:
        shutil.copy2(ROOT / "work" / "mcu_purple" / "plugins" / "MoreCyclopsUpgrades"
                     / "language" / name,
                     GAME / "MoreCyclopsUpgrades" / "language" / name)
    print("  CNR + MCU language folders synced")

    main_zip = OUT / "CyclopsNuclearReactor_Nautilus_v4.2.5.zip"
    alias = OUT / "独眼巨人号核反应堆-包含前置-待测试.zip"
    shutil.copy2(main_zip, alias)
    print("  refreshed " + alias.name)


def verify_dll():
    print("[2/3] verifying the rebuilt DLL")
    data = (GAME / "CyclopsNuclearReactor" / "CyclopsNuclearReactor.dll").read_bytes()
    checks = {
        "ModNameLocalizer": b"ModNameLocalizer" in data,
        "LoadSiblingFolders": b"LoadSiblingFolders" in data,
        "WriteModNameFromAssembly": "WriteModNameFromAssembly".encode("utf-16le") in data,
        "sibling log line": "Sibling language folders loaded".encode("utf-16le") in data,
        "caption log line": "Tooltip caption localization applied".encode("utf-16le") in data,
    }
    for key, ok in checks.items():
        print("  %-28s %s" % (key, "OK" if ok else "MISSING"))
    assert all(checks.values()), "new localization code missing from DLL"


def verify_files():
    print("[3/3] verifying dictionaries, staging and zips")
    fcs = json.loads((GAME / "FCS_AlterraHub" / "language" / NAMES[1])
                     .read_text(encoding="utf-8"))
    assert not any(k in fcs for k in MCU_KEYS), "FCS dictionary still has MCU lines"

    cnr = json.loads((GAME / "CyclopsNuclearReactor" / "language" / NAMES[1])
                     .read_text(encoding="utf-8"))
    assert cnr.get("CyclopsNuclearReactor") == "独眼巨人号核反应堆"
    assert "MoreCyclopsUpgrades" not in cnr

    mcu = json.loads((GAME / "MoreCyclopsUpgrades" / "language" / NAMES[1])
                     .read_text(encoding="utf-8"))
    assert all(k in mcu for k in MCU_KEYS)

    hp = json.loads((GAME / "HabitatPlatform" / "language" / NAMES[1])
                    .read_text(encoding="utf-8"))
    cnu = json.loads((ROOT / "work" / "cnu_purple" / "plugins" / "CyclopsNuclearUpgrades"
                      / "language" / NAMES[1]).read_text(encoding="utf-8"))
    print("  FCS ZH=%d (MCU lines: 0)" % len(fcs))
    print("  CNR ZH=%d (own only)" % len(cnr))
    print("  MCU ZH=%d" % len(mcu))
    print("  HabitatPlatform -> %s / CNU -> %s"
          % (hp.get("HabitatPlatform"), cnu.get("CyclopsNuclearUpgrades")))

    stage = OUT / "CyclopsNuclearReactor_Nautilus_v4.2.5"
    assert (stage / "MoreCyclopsUpgrades" / "language" / NAMES[1]).exists()
    assert (stage / "CyclopsNuclearReactor" / "language" / NAMES[1]).exists()

    with zipfile.ZipFile(OUT / "CyclopsNuclearReactor_Nautilus_v4.2.5.zip") as z:
        names = z.namelist()
        for expected in ("CyclopsNuclearReactor/CyclopsNuclearReactor.dll",
                         "CyclopsNuclearReactor/language/Chinese (Simplified).json",
                         "MoreCyclopsUpgrades/language/Chinese (Simplified).json"):
            assert expected in names, "zip missing " + expected
        payload = json.loads(z.read("MoreCyclopsUpgrades/language/Chinese (Simplified).json"))
        assert payload.get("MoreCyclopsUpgrades") == "更多独眼巨人号升级"
    with zipfile.ZipFile(OUT / "CyclopsNuclearReactor_Source.zip") as z:
        names = z.namelist()
        assert "CyclopsNuclearReactor/ModNameLocalizer.cs" in names
        assert "CyclopsNuclearReactor/Localization.cs" in names
    print("  staging + both zips contain the new code and the MCU language folder")
    print("OK: round 42 deliverables are consistent")


if __name__ == "__main__":
    install()
    verify_dll()
    verify_files()
