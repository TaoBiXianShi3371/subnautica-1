"""Round 12 final pass: localize dynamically-created dialogs, make embedded
English translatable, and make the destination list robust for restored saves.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"


def patch(path, old, new, label):
    text = path.read_text(encoding="utf-8")
    if new.strip() in text:
        print("  already applied:", label)
        return
    if old not in text:
        print("  PATTERN MISS:", label)
        return
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)


def embedded():
    f = HUB / "Compat/FcsLocalization.cs"
    old = """                    if (pair.Key.Length < 12 || pair.Key.IndexOf(' ') < 0) continue;"""
    new = """                    // Phrases (containing a space) and identifier-like keys
                    // (assembly/ClassID names shown in tooltips) are both
                    // translatable. Short words stay out to avoid corrupting
                    // unrelated text.
                    if (pair.Key.Length < 8) continue;
                    if (pair.Key.IndexOf(' ') < 0 && pair.Key.Length < 12) continue;"""
    patch(f, old, new, "LocalizeEmbedded covers identifier keys")

    tip = HUB / "Model/FCSToolTip.cs"
    old2 = """            tooltip.prefix.Append(Tooltip);"""
    new2 = """            tooltip.prefix.Append(FcsLocalization.LocalizeEmbedded(Tooltip ?? string.Empty));"""
    patch(tip, old2, new2, "FCSToolTip embedded localization")

    old3 = """            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", stringBuilder, Language.main.Get(techType));
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", stringBuilder, Language.main.Get(TooltipFactory.techTypeTooltipStrings.Get(techType)));
            return stringBuilder.ToString();"""
    new3 = """            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteTitle", stringBuilder,
                FcsLocalization.Localize(Language.main.Get(techType)));
            string descKey = TooltipFactory.techTypeTooltipStrings.Get(techType);
            FcsLegacy.Invoke(typeof(TooltipFactory), "WriteDescription", stringBuilder,
                FcsLocalization.Localize(Language.main.Get(descKey)));
            return FcsLocalization.LocalizeEmbedded(stringBuilder.ToString());"""
    patch(tip, old3, new3, "FCSToolTip.InventoryItemView localization")


def dialogs():
    # Each dialog is instantiated/cloned at runtime; localize its own subtree
    # when it initializes so baked button captions cannot be missed.
    specs = [
        ("CheckOutPopupDialogWindow.cs",
         "            _destinationText = GameObjectHelpers.FindGameObject(gameObject, \"Destination\").GetComponent<Text>();",
         "            _destinationText = GameObjectHelpers.FindGameObject(gameObject, \"Destination\").GetComponent<Text>();\n"
         "            FcsLocalization.LocalizeChildText(gameObject);"),
        ("CartDropDownHandler.cs",
         "            ResetDropDown();\n",
         "            ResetDropDown();\n            FcsLocalization.LocalizeChildText(gameObject);\n"),
        ("DestinationDialogController.cs",
         "            _list = _toggleGroup.gameObject.transform;",
         "            _list = _toggleGroup.gameObject.transform;\n"
         "            FcsLocalization.LocalizeChildText(gameObject);"),
        ("ReturnsDialogController.cs",
         "        internal void Initialize",
         "        internal void Initialize"),
    ]
    for name, old, new in specs:
        if old == new:
            continue
        patch(DIALOGS / name, old, new, "dialog localization: " + name)

    ret = DIALOGS / "ReturnsDialogController.cs"
    text = ret.read_text(encoding="utf-8")
    if "LocalizeChildText" not in text:
        lines = text.splitlines()
        for i, line in enumerate(lines):
            if "internal void Initialize" in line:
                # insert after the opening brace of the method
                for j in range(i, min(i + 4, len(lines))):
                    if "{" in lines[j]:
                        lines.insert(j + 1, "            FcsLocalization.LocalizeChildText(gameObject);")
                        break
                break
        ret.write_text("\n".join(lines) + "\n", encoding="utf-8")
        print("  patched: ReturnsDialogController localization")


def destinations():
    f = DIALOGS / "DestinationDialogController.cs"
    old = """            int candidates = 0;
            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var depot = fcsDevice.Value as AlterraDronePortController;
                if (depot == null) continue;
                // IsOperational requires IsInitialized && IsConstructed; on a
                // restored save a port can be perfectly usable while one of
                // those flags is still false, which used to empty the list.
                if (depot.IsConstructed == false) continue;
                candidates++;
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                if (controller.Initialize(depot, _toggleGroup, _list))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
            QuickLogger.Info("[FCS] Destinations: " + candidates
                + " usable port(s), " + _toggles.Count + " shown");"""
    new = """            var ports = new System.Collections.Generic.List<AlterraDronePortController>();
            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var port = fcsDevice.Value as AlterraDronePortController;
                if (port != null) ports.Add(port);
            }
            // A restored save can register ports under a different tab id or
            // before IsInitialized/IsConstructed flips. Fall back to every
            // registered port so the checkout list is never silently empty.
            if (ports.Count == 0)
            {
                foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevices())
                {
                    var port = fcsDevice.Value as AlterraDronePortController;
                    if (port != null) ports.Add(port);
                }
            }
            foreach (var depot in ports)
            {
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                if (controller.Initialize(depot, _toggleGroup, _list))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
            QuickLogger.Info("[FCS] Destinations: " + ports.Count
                + " port(s) found, " + _toggles.Count + " shown");"""
    patch(f, old, new, "destination list full fallback")


def cache_hardening():
    """Keep the embedded-phrase cache correct across both plugins' RegisterFolder calls."""
    for folder in (ROOT / "src/FCS_AlterraHub/Compat",
                   ROOT / "work/inject/FCS_AlterraHub/Compat"):
        f = folder / "FcsLocalization.cs"
        if not f.exists():
            continue
        text = f.read_text(encoding="utf-8")
        if "_embeddedCache" in text:
            continue
        text = text.replace(
            "    private static List<KeyValuePair<string, string>> _embeddedPhrases;",
            "    private static List<KeyValuePair<string, string>> _embeddedPhrases;\n"
            "    private static readonly Dictionary<string, string> _embeddedCache =\n"
            "        new Dictionary<string, string>(StringComparer.Ordinal);", 1)
        text = text.replace(
            "        if (string.IsNullOrEmpty(text)) return text;\n        if (_embeddedPhrases == null)",
            "        if (string.IsNullOrEmpty(text)) return text;\n"
            "        if (_embeddedCache.TryGetValue(text, out string cached)) return cached;\n"
            "        if (_embeddedCache.Count > 512) _embeddedCache.Clear();\n"
            "        if (_embeddedPhrases == null)", 1)
        text = text.replace(
            "        return text;\n    }\n\n    private static string ReplaceIgnoreCase",
            "        _embeddedCache[text] = text;\n        return text;\n    }\n\n"
            "    private static string ReplaceIgnoreCase", 1)
        text = text.replace(
            "        Debug.Log(\"[FCS] Localization ready: \"",
            "        _embeddedPhrases = null;\n        _embeddedCache.Clear();\n"
            "        Debug.Log(\"[FCS] Localization ready: \"", 1)
        f.write_text(text, encoding="utf-8")
        print("  patched: embedded cache in", folder.parent.name)


def main():
    embedded()
    dialogs()
    destinations()
    cache_hardening()
    print("round 12c applied")


if __name__ == "__main__":
    main()
