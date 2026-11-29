"""Round 42 - make every non-FCS mod own its language folder (user chose option 2).

The FCS trio keeps its shared dictionary, but that dictionary now contains FCS
text only. MoreCyclopsUpgrades gets its own language/ folder; CNR is rebuilt
with a loader that scans sibling plugin folders (skipping FCS and English.json)
plus its own tooltip-caption Harmony patch, so no FCS code is needed to render
Chinese captions for Cyclops-family mods.

Run order: fix_round42.py -> dotnet build -> package.py -> sync to game.
Idempotent.
"""
import json
import zipfile
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
WORK = ROOT / "work"
OUT = ROOT / "out"
GAME = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins")

FCS_PROJECTS = ("FCS_AlterraHub", "FCS_HomeSolutions", "FCS_EnergySolutions")
NAMES = ("English.json", "Chinese (Simplified).json")

MCU_KEYS = (
    "MoreCyclopsUpgrades",
    "Auxiliary Upgrade Console",
    "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.",
    "AuxCyUpgradeConsole",
    "Tooltip_AuxCyUpgradeConsole",
)
MCU_EN = {
    "MoreCyclopsUpgrades": "More Cyclops Upgrades",
    "Auxiliary Upgrade Console": "Auxiliary Upgrade Console",
    "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.":
        "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.",
    "AuxCyUpgradeConsole": "Auxiliary Upgrade Console",
    "Tooltip_AuxCyUpgradeConsole":
        "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.",
}
MCU_ZH = {
    "MoreCyclopsUpgrades": "更多独眼巨人号升级",
    "Auxiliary Upgrade Console": "辅助升级控制台",
    "A secondary upgrade console to connect a greater number of upgrades to your Cyclops.":
        "辅助升级控制台，让你的独眼巨人号能够接入更多升级模块。",
    "AuxCyUpgradeConsole": "辅助升级控制台",
    "Tooltip_AuxCyUpgradeConsole": "辅助升级控制台，让你的独眼巨人号能够接入更多升级模块。",
}

# CNR must only hold its own strings; these three now live in MCU's folder.
CNR_FOREIGN = (
    "MoreCyclopsUpgrades",
    "AuxCyUpgradeConsole",
    "Tooltip_AuxCyUpgradeConsole",
)

MCU_FOLDERS = (
    GAME / "MoreCyclopsUpgrades" / "language",
    WORK / "mcu_purple" / "plugins" / "MoreCyclopsUpgrades" / "language",
)


def load_json(path):
    return json.loads(path.read_text(encoding="utf-8"))


def write_json(path, data):
    path.parent.mkdir(parents=True, exist_ok=True)
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2, sort_keys=True) + "\n",
                    encoding="utf-8")


def drop_keys(folder, keys):
    if not folder.exists():
        return
    for name in NAMES:
        path = folder / name
        if not path.exists():
            continue
        data = load_json(path)
        for key in keys:
            data.pop(key, None)
        write_json(path, data)


def step1_source():
    print("[1/6] removing the round-41 block from the FCS translation source")
    path = WORK / "fcs_translations.py"
    data = path.read_bytes()
    start = data.find(b"# Round 41")
    marker = b"EXTRA.update(R41_MCU_TOOLTIP)"
    if start >= 0:
        end = data.find(marker, start)
        if end >= 0:
            line_end = data.find(b"\n", end) + 1
            path.write_bytes(data[:start] + data[line_end:])
            print("  removed R41_MCU_TOOLTIP from fcs_translations.py")
    # Round-41 scripts would reintroduce the wrong shared-dictionary entries.
    for old in ("fix_round41.py", "fix_round41b.py"):
        target = WORK / old
        if target.exists():
            target.unlink()
            print("  removed superseded " + old)


def step2_fcs():
    print("[2/6] FCS dictionaries: purge every MCU line")
    for project in FCS_PROJECTS:
        for folder in (ROOT / "src" / project / "language",
                       WORK / "inject" / project / "language",
                       GAME / project / "language"):
            drop_keys(folder, MCU_KEYS)
        zh = load_json(GAME / project / "language" / NAMES[1])
        en = load_json(GAME / project / "language" / NAMES[0])
        print("  %-22s EN=%d ZH=%d" % (project, len(en), len(zh)))


def step3_cnr():
    print("[3/6] CNR dictionary: keep only its own strings")
    for folder in (ROOT / "src" / "CyclopsNuclearReactor" / "language",
                   GAME / "CyclopsNuclearReactor" / "language"):
        drop_keys(folder, CNR_FOREIGN)
    zh = load_json(GAME / "CyclopsNuclearReactor" / "language" / NAMES[1])
    print("  ZH=%d, CyclopsNuclearReactor -> %s"
          % (len(zh), zh.get("CyclopsNuclearReactor")))


def step4_mcu():
    print("[4/6] MoreCyclopsUpgrades: standalone language folders")
    for folder in MCU_FOLDERS:
        write_json(folder / NAMES[0], MCU_EN)
        write_json(folder / NAMES[1], MCU_ZH)
        print("  " + str(folder))


def step5_siblings():
    print("[5/6] verify the other two independent folders")
    cnu = WORK / "cnu_purple" / "plugins" / "CyclopsNuclearUpgrades" / "language"
    hp = GAME / "HabitatPlatform" / "language"
    cnu_zh = load_json(cnu / NAMES[1])
    hp_zh = load_json(hp / NAMES[1])
    print("  CyclopsNuclearUpgrades -> %s" % cnu_zh.get("CyclopsNuclearUpgrades"))
    print("  HabitatPlatform        -> %s" % hp_zh.get("HabitatPlatform"))
    assert cnu_zh.get("CyclopsNuclearUpgrades") == "独眼巨人号核能升级"
    assert hp_zh.get("HabitatPlatform") == "栖息平台"


def rewrite_zip(zip_path, replacements):
    if not zip_path.exists():
        return
    tmp = zip_path.with_name(zip_path.name + ".tmp")
    hit = 0
    with zipfile.ZipFile(zip_path, "r") as zin, \
         zipfile.ZipFile(tmp, "w", zipfile.ZIP_DEFLATED) as zout:
        for item in zin.infolist():
            data = replacements.get(item.filename)
            if data is None:
                data = zin.read(item.filename)
            else:
                hit += 1
            zout.writestr(item, data)
    tmp.replace(zip_path)
    print("  %-46s %d entries" % (zip_path.name, hit))


def step6_verify():
    print("[6/6] refreshing FCS zips and verifying ownership")
    cache = {}

    def content(project, name):
        key = (project, name)
        if key not in cache:
            path = ROOT / "src" / project / "language" / name
            cache[key] = path.read_bytes() if path.exists() else None
        return cache[key]

    for zip_path in sorted((OUT / "FCS_Nautilus_Pilot").rglob("*.zip")):
        with zipfile.ZipFile(zip_path, "r") as zin:
            names = zin.namelist()
        replacements = {}
        for name in names:
            parts = name.split("/")
            if (len(parts) >= 3 and parts[-2] == "language"
                    and parts[-1] in NAMES and parts[-3] in FCS_PROJECTS):
                data = content(parts[-3], parts[-1])
                if data is not None:
                    replacements[name] = data
        if replacements:
            rewrite_zip(zip_path, replacements)

    fcs_zh = load_json(GAME / "FCS_AlterraHub" / "language" / NAMES[1])
    leaked = [k for k in MCU_KEYS if k in fcs_zh]
    print("  FCS dictionary MCU leak: %s" % (leaked or "none"))
    assert not leaked, "MCU entries still in FCS dictionary"

    for project in FCS_PROJECTS:
        assert (GAME / project / "language" / NAMES[1]).read_bytes() == \
               (GAME / "FCS_AlterraHub" / "language" / NAMES[1]).read_bytes()

    mcu_zh = load_json(MCU_FOLDERS[0] / NAMES[1])
    for key in MCU_KEYS:
        assert key in mcu_zh, "missing MCU key: " + key
    cnr_zh = load_json(GAME / "CyclopsNuclearReactor" / "language" / NAMES[1])
    assert all(k not in cnr_zh for k in CNR_FOREIGN)
    assert cnr_zh.get("CyclopsNuclearReactor") == "独眼巨人号核反应堆"
    print("OK: four mods own separate language folders; FCS is FCS-only")


if __name__ == "__main__":
    step1_source()
    step2_fcs()
    step3_cnr()
    step4_mcu()
    step5_siblings()
    step6_verify()
