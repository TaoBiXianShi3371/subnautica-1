import json
from pathlib import Path

# Single source of truth. work/package.py copies this folder into the release.
LANG = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/CyclopsNuclearReactor/src/CyclopsNuclearReactor/language")
LANG.mkdir(parents=True, exist_ok=True)

zh = {
    "CyNukReactor": "独眼巨人号核反应堆",
    "Tooltip_CyNukReactor": "经过重新设计、可安装在独眼巨人号内部的核反应堆。",
    "CyNukeUpgrade1": "核能增幅器 Mk1",
    "Tooltip_CyNukeUpgrade1": "提升独眼巨人号上所有核反应堆的燃料棒容量。\n不与其他同类升级叠加。",
    "CyNukeUpgrade2": "核能增幅器 Mk2",
    "Tooltip_CyNukeUpgrade2": "大幅提升独眼巨人号上所有核反应堆的燃料棒容量。\n不与其他同类升级叠加。",
    "CyNukeRodsLabel": "独眼巨人号核反应堆燃料棒",
    "CyNukeRodDepleted": "独眼巨人号内有一根核燃料棒已耗尽",
    "CyNukeOnHover": "独眼巨人号核反应堆\n{0}（{1}/{2}）",
    "CyNukeHoverUnpowered": "独眼巨人号核反应堆\n无电力",
    "CyNukeNoPower": "无电力",
    "CyNukeUpgradedKey": "独眼巨人号核反应堆已完成增幅",
    "CyNukeInactiveRod": "未启用",
    "CyNukeEnergyFormat": "{0}",
}

en = {
    "CyNukReactor": "Cyclops Nuclear Reactor",
    "Tooltip_CyNukReactor": "A nuclear reactor re-designed to fit and function inside the Cyclops.",
    "CyNukeUpgrade1": "Cyclops Nuclear Enhancer Mk1",
    "Tooltip_CyNukeUpgrade1": "Increases the capacity of all nuclear reactors aboard the cyclops.\nDoes not stack with other similar upgrades.",
    "CyNukeUpgrade2": "Cyclops Nuclear Enhancer Mk2",
    "Tooltip_CyNukeUpgrade2": "Greatly increases the capacity of all nuclear reactors aboard the cyclops.\nDoes not stack with other similar upgrades.",
    "CyNukeRodsLabel": "Cyclops Nuclear Reactor Rods",
    "CyNukeRodDepleted": "A nuclear reactor rod has depleted in the Cyclops",
    "CyNukeOnHover": "Cyclops Nuclear Reactor\n {0} ({1}/{2})",
    "CyNukeHoverUnpowered": "Cyclops Nuclear Reactor\nNo Power",
    "CyNukeNoPower": "No Power",
    "CyNukeUpgradedKey": "Cyclops nuclear reactor has been enhanced",
    "CyNukeInactiveRod": "Inactive",
    "CyNukeEnergyFormat": "{0}",
}

if set(zh) != set(en):
    raise SystemExit("Language files are out of sync")

for name, data in (("Chinese (Simplified).json", zh), ("English.json", en)):
    path = LANG / name
    path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
    print("wrote", path.name, len(data), "keys")
