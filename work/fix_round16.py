"""Round 16: fix the purchase RuntimeBinderException, default-select the first
destination row, and allow custom drone-port names via a config file.

Idempotent: each step checks a marker before patching.
"""
import json
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"
COMPAT = HUB / "Compat"
INJECT = ROOT / "work/inject/FCS_AlterraHub/Compat"
RELEASE_CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations"
GAME_CFG = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins/FCS_AlterraHub/Configurations")


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if new.strip() and new.strip() in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- 1. purchase
def purchase():
    p = HUB / "Mods/FCSPDA/Mono/FCSPDAController.cs"
    old = """        private static List<Vector2int> GetSizes(CartDropDownHandler cart)
        {
            var items = new List<Vector2int>();
            foreach (CartItem cartItem in cart.GetItems())
            {
                for (int i = 0; i < cartItem.ReturnAmount; i++)
                {
#if SUBNAUTICA
                    items.Add(FcsLegacy.Invoke(typeof(CraftData), "GetItemSize", cartItem.TechType));
#else
                    items.Add(TechData.GetItemSize(cartItem.TechType));
#endif
                }
            }

            return items;"""
    new = """        private static List<Vector2int> GetSizes(CartDropDownHandler cart)
        {
            var items = new List<Vector2int>();
            foreach (CartItem cartItem in cart.GetItems())
            {
                // FcsLegacy.Invoke returns dynamic; passing it straight into
                // List<Vector2int>.Add threw RuntimeBinderException on every
                // purchase, which aborted MakeAPurchase before any order was
                // created. Read the raw object and fall back to 1x1.
                Vector2int size = new Vector2int(1, 1);
                try
                {
                    object raw = FcsLegacy.InvokeRaw(typeof(CraftData), "GetItemSize", cartItem.TechType);
                    if (raw is Vector2int value && value.x > 0 && value.y > 0) size = value;
                }
                catch (System.Exception ex)
                {
                    QuickLogger.Debug("GetItemSize failed for " + cartItem.TechType + ": " + ex.Message);
                }
                for (int i = 0; i < cartItem.ReturnAmount; i++) items.Add(size);
            }

            return items;"""
    patch(p, old, new, "GetSizes without dynamic dispatch")


# ---------------------------------------------------------------- 2. port names
PORT_NAMES = r'''using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Optional friendly names for drone ports. Keys are the UnitID shown in the
/// destination dialog (for example DPP001); values come from
/// Configurations/port-names.json so players can rename pads without a rebuild.
/// </summary>
public static class FcsPortNames
{
    private static Dictionary<string, string> _names;

    public static string Get(string unitId)
    {
        if (string.IsNullOrEmpty(unitId)) return null;
        if (_names == null) Load();
        return _names.TryGetValue(unitId, out string name) && !string.IsNullOrEmpty(name)
            ? name : null;
    }

    private static void Load()
    {
        _names = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        try
        {
            string path = System.IO.Path.Combine(
                FCS_AlterraHub.Configuration.Mod.GetModDirectory(), "Configurations", "port-names.json");
            if (!System.IO.File.Exists(path)) return;
            var root = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(path));
            foreach (var pair in root)
            {
                if (pair.Key.StartsWith("_")) continue;
                string value = pair.Value?.ToString();
                if (!string.IsNullOrEmpty(value)) _names[pair.Key] = value;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] port-names.json read failed: " + ex.Message);
        }
    }
}
'''


def names():
    for folder in (COMPAT, INJECT):
        f = folder / "FcsPortNames.cs"
        if not f.exists() or "FcsPortNames" not in f.read_text(encoding="utf-8"):
            f.write_text(PORT_NAMES, encoding="utf-8")
            print("  wrote FcsPortNames.cs in", folder.parent.name)

    p = DIALOGS / "AlterraHubDepotItemController.cs"
    old = """        private Toggle _toggle;
        private ToggleGroup _toggleGroup;
        private Text _label;"""
    new = """        private Toggle _toggle;
        private ToggleGroup _toggleGroup;
        private Text _label;
        private int _index = -1;"""
    patch(p, old, new, "row stores its index")

    old2 = """                Destination = depot;
                string baseName = depot.Manager != null
                    ? depot.Manager.GetBaseName()
                    : FcsLocalization.Localize("AlterraHub Drone Port");
                // Several ports can share the same freestanding manager; add a
                // running number so the rows are distinguishable.
                if (index >= 0) baseName = baseName + " " + (index + 1);"""
    new2 = """                Destination = depot;
                _index = index;
                string baseName = BuildDisplayName(depot, index);"""
    patch(p, old2, new2, "row uses custom display name")

    old3 = """        internal void SetSelected(bool value)"""
    new3 = """        private static string BuildDisplayName(AlterraDronePortController depot, int index)
        {
            string custom = FcsPortNames.Get(depot.UnitID);
            if (!string.IsNullOrEmpty(custom)) return custom;

            string name = depot.Manager != null
                ? depot.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");
            if (index >= 0) name = name + " " + (index + 1);
            if (!string.IsNullOrEmpty(depot.UnitID)) name = name + " (" + depot.UnitID + ")";
            return name;
        }

        internal void SetSelected(bool value)"""
    patch(p, old3, new3, "display name helper")

    old4 = """        internal void Refresh()
        {
            string baseName = Destination.Manager != null
                ? Destination.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");
            string status;"""
    new4 = """        internal void Refresh()
        {
            string baseName = BuildDisplayName(Destination, _index);
            string status;"""
    patch(p, old4, new4, "Refresh uses display name")


def config():
    for folder in (RELEASE_CFG, GAME_CFG):
        if not folder.parent.exists():
            continue
        path = folder / "port-names.json"
        if path.exists():
            print("  exists:", path.parent.parent.name, path.name)
            continue
        data = {
            "_readme": "给无人机停机坪自定义名称。键 = 目的地列表里括号中的编号（如 DPP001），值 = 想要的名称。改完保存并重进游戏生效；删掉某行则恢复默认名称。",
            "DPP001": "主基地停机坪",
            "DPP002": "分基地停机坪",
        }
        path.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print("  wrote", path.parent.parent.name, path.name)


# ---------------------------------------------------------------- 3. default selection
def default_selection():
    p = DIALOGS / "DestinationDialogController.cs"
    old = """            // Start with nothing selected; the player picks exactly one row.
            foreach (var toggle in _toggles) toggle.SetSelected(false);
            QuickLogger.Info("[FCS] Destinations: " + ports.Count
                + " port(s) found, " + _toggles.Count + " shown");"""
    new = """            // Preselect the first port so the row highlight matches what the
            // checkout will actually use; clicking another row switches it.
            foreach (var toggle in _toggles) toggle.SetSelected(false);
            if (_toggles.Count > 0)
            {
                _toggles[0].SetSelected(true);
                _checkoutWindow.SelectedDestination = _toggles[0].Destination;
            }
            QuickLogger.Info("[FCS] Destinations: " + ports.Count
                + " port(s) found, " + _toggles.Count + " shown, default="
                + (_toggles.Count > 0));"""
    patch(p, old, new, "default-select first destination")


def main():
    purchase()
    names()
    config()
    default_selection()
    print("round 16 patches applied")


if __name__ == "__main__":
    main()
