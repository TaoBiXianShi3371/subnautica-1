"""Adds the MK2/MK3 item lines and the tab name to every language file.

Idempotent: re-running rewrites the same values. Also drops the now unused damage-slider line.
"""

import collections
import json
from pathlib import Path

FOLDER = Path(__file__).resolve().parent.parent / "src" / "LaserCannon" / "language"

TAB_KEY = "SeamothUpgradesMenu_Laser"

ADDED = {
    "English": {
        "LaserCannonMK2": "Laser Cannon MK2",
        "Tooltip_LaserCannonMK2": (
            "A laser cannon rebuilt around a high-output power cell bank. "
            "30% more damage for 30% less energy."
        ),
        "LaserCannonMK3": "Laser Cannon MK3",
        "Tooltip_LaserCannonMK3": (
            "Overcharged with reactor-grade components. 60% more damage for 60% less energy."
        ),
        TAB_KEY: "Laser",
    },
    "Chinese (Simplified)": {
        "LaserCannonMK2": "激光炮 MK2",
        "Tooltip_LaserCannonMK2": "换装高输出动力电池组的激光炮。伤害提高 30%，能耗降低 30%。",
        "LaserCannonMK3": "激光炮 MK3",
        "Tooltip_LaserCannonMK3": "以反应堆级部件过载驱动的激光炮。伤害提高 60%，能耗降低 60%。",
        TAB_KEY: "激光",
    },
    "German": {
        "LaserCannonMK2": "Laserkanone MK2",
        "Tooltip_LaserCannonMK2": (
            "Eine Laserkanone mit Hochleistungs-Batteriezellen. "
            "30 % mehr Schaden bei 30 % weniger Energieverbrauch."
        ),
        "LaserCannonMK3": "Laserkanone MK3",
        "Tooltip_LaserCannonMK3": (
            "Mit reaktorklassigen Komponenten überladen. "
            "60 % mehr Schaden bei 60 % weniger Energieverbrauch."
        ),
        TAB_KEY: "Laser",
    },
    "Hungarian": {
        "LaserCannonMK2": "Lézerágyú MK2",
        "Tooltip_LaserCannonMK2": (
            "Nagy teljesítményű telepekkel átépített lézerágyú. "
            "30%-kal több sebzés, 30%-kal kevesebb energia."
        ),
        "LaserCannonMK3": "Lézerágyú MK3",
        "Tooltip_LaserCannonMK3": (
            "Reaktoros alkatrészekkel túlhajtott lézerágyú. "
            "60%-kal több sebzés, 60%-kal kevesebb energia."
        ),
        TAB_KEY: "Lézer",
    },
    "French": {
        "LaserCannonMK2": "Canon Laser MK2",
        "Tooltip_LaserCannonMK2": (
            "Un canon laser reconstruit autour de batteries haute puissance. "
            "30 % de dégâts en plus pour 30 % d'énergie en moins."
        ),
        "LaserCannonMK3": "Canon Laser MK3",
        "Tooltip_LaserCannonMK3": (
            "Surchargé avec des composants de réacteur. "
            "60 % de dégâts en plus pour 60 % d'énergie en moins."
        ),
        TAB_KEY: "Laser",
    },
}


def main():
    for language, added in ADDED.items():
        path = FOLDER / f"{language}.json"
        data = json.loads(path.read_text(encoding="utf-8"), object_pairs_hook=collections.OrderedDict)
        data.pop("Laser beam damage", None)

        out = collections.OrderedDict()
        for key, value in data.items():
            if key in added:
                continue
            out[key] = value
            if key == "Tooltip_LaserCannon":
                for new_key, new_value in added.items():
                    if new_key != TAB_KEY:
                        out[new_key] = new_value

        out[TAB_KEY] = added[TAB_KEY]
        path.write_text(json.dumps(out, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print(f"{language}: {len(out)} keys")


if __name__ == "__main__":
    main()
