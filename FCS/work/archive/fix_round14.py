"""Round 14: fix the 80k-per-frame null reference that froze the Ore Consumer,
give freestanding ports readable names, and make the destination toggle group
single-select.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"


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


# ---------------------------------------------------------------- 1. power / base name
def base_manager():
    p = HUB / "Mono/BaseManager.cs"
    old = """        public bool HasEnoughPower(float power)
        {
            if (Habitat.powerRelay == null)
            {
                //QuickLogger.DebugError("Habitat is null");
            }

            if (!GameModeUtils.RequiresPower()) return true;

            if (Habitat.powerRelay == null || Habitat.powerRelay.GetPower() < power) return false;
            return true;
        }"""
    new = """        public bool HasEnoughPower(float power)
        {
            // Freestanding devices (HabitatPlatform and other modded bases)
            // have no vanilla power relay. Dereferencing Habitat used to throw
            // every frame from OreConsumer.Update, which aborted the whole
            // update and froze the processing timer at 45 s.
            if (Habitat == null) return true;

            if (!GameModeUtils.RequiresPower()) return true;

            if (Habitat.powerRelay == null || Habitat.powerRelay.GetPower() < power) return false;
            return true;
        }"""
    patch(p, old, new, "HasEnoughPower null-safe for freestanding devices")

    old2 = """        public string GetBaseName()
        {
            return _baseName;
        }"""
    new2 = """        public string GetBaseName()
        {
            if (!string.IsNullOrEmpty(_baseName)) return _baseName;
            // Freestanding managers never run Initialize(), so they have no
            // saved base name. The destination dialog used to show an empty
            // "Name:" row for every port on a modded platform.
            return FcsLocalization.Localize("AlterraHub Drone Port");
        }"""
    patch(p, old2, new2, "GetBaseName fallback label")


# ---------------------------------------------------------------- 2. ore consumer robustness
def ore_consumer():
    p = HUB / "Mods/OreConsumer/Mono/OreConsumerController.cs"
    old = """        private void UpdateVisibleElements()
        {
            if (!IsOperational && _antenna.IsRunning)"""
    new = """        private void UpdateVisibleElements()
        {
            // This runs on a 1 s repeating invoke. Any exception here would
            // spam the log for the rest of the session, so keep it contained.
            try
            {
                UpdateVisibleElementsInternal();
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Ore consumer status update skipped: " + ex.Message);
            }
        }

        private void UpdateVisibleElementsInternal()
        {
            if (!IsOperational && _antenna.IsRunning)"""
    patch(p, old, new, "UpdateVisibleElements guarded")


# ---------------------------------------------------------------- 3. destination rows
def destination_rows():
    p = DIALOGS / "AlterraHubDepotItemController.cs"
    old = """        internal bool Initialize(AlterraDronePortController depot,ToggleGroup toggleGroup, Transform list)
        {
            try
            {
                if (depot == null || toggleGroup == null || list == null) return false;

                Destination = depot;
                // Ports built outside a player base have no BaseManager. They
                // are still valid delivery targets, so fall back to a label.
                string baseName = depot.Manager != null
                    ? depot.Manager.GetBaseName()
                    : FcsLocalization.Localize("AlterraHub Drone Port");
                string status;
                try { status = depot.GetStatus(); }
                catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
                gameObject.FindChild("ItemName").GetComponent<Text>().text =
                    FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                bool isFull = false;
                try { isFull = depot.Manager != null && depot.IsFull; }
                catch (System.Exception) { isFull = false; }
                if (isFull)
                {
                    _toggle.enabled = false;
                    _toggle.isOn = false;
                }
                gameObject.transform.localScale = Vector3.one;
                gameObject.transform.SetParent(list,false);
                return true;
            }"""
    new = """        internal bool Initialize(AlterraDronePortController depot, ToggleGroup toggleGroup,
            Transform list, int index)
        {
            try
            {
                if (depot == null || toggleGroup == null || list == null) return false;

                Destination = depot;
                string baseName = depot.Manager != null
                    ? depot.Manager.GetBaseName()
                    : FcsLocalization.Localize("AlterraHub Drone Port");
                // Several ports can share the same freestanding manager; add a
                // running number so the rows are distinguishable.
                if (index >= 0) baseName = baseName + " " + (index + 1);
                string status;
                try { status = depot.GetStatus(); }
                catch (System.Exception) { status = FcsLocalization.Localize("Ready"); }
                gameObject.FindChild("ItemName").GetComponent<Text>().text =
                    FcsLocalization.LocalizeFormat("Name: {0}\\nStatus: {1}", baseName, status);
                _toggleGroup = toggleGroup;
                _toggle = gameObject.GetComponentInChildren<Toggle>();
                _toggle.group = toggleGroup;
                // The bundle prefab ships with isOn = true; without this reset
                // every row looked selected at once.
                _toggle.isOn = false;
                bool isFull = false;
                try { isFull = depot.Manager != null && depot.IsFull; }
                catch (System.Exception) { isFull = false; }
                if (isFull)
                {
                    _toggle.enabled = false;
                    _toggle.isOn = false;
                }
                gameObject.transform.localScale = Vector3.one;
                gameObject.transform.SetParent(list, false);
                return true;
            }"""
    patch(p, old, new, "DepotItemController numbered label + unchecked default")

    old2 = """        public void UnRegisterAndDestroy()"""
    new2 = """        internal void SetSelected(bool value)
        {
            if (_toggle != null) _toggle.isOn = value;
        }

        public void UnRegisterAndDestroy()"""
    patch(p, old2, new2, "DepotItemController SetSelected")

    old3 = """            string baseName = Destination.Manager != null
                ? Destination.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");"""
    new3 = """            string baseName = Destination.Manager != null
                ? Destination.Manager.GetBaseName()
                : FcsLocalization.Localize("AlterraHub Drone Port");"""
    # Refresh keeps the plain name; the row text is rewritten on reopen anyway.
    if old3 in p.read_text(encoding="utf-8"):
        print("  ok: Refresh label unchanged")

    dlg = DIALOGS / "DestinationDialogController.cs"
    old4 = """            _toggleGroup = gameObject.GetComponentInChildren<ToggleGroup>();
            _list = _toggleGroup.gameObject.transform;
            FcsLocalization.LocalizeChildText(gameObject);"""
    new4 = """            _toggleGroup = gameObject.GetComponentInChildren<ToggleGroup>(true);
            _toggleGroup.allowSwitchOff = true;
            _list = _toggleGroup.gameObject.transform;
            FcsLocalization.LocalizeChildText(gameObject);"""
    patch(dlg, old4, new4, "toggle group allows a clean reset")

    old5 = """            foreach (var depot in ports)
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
    new5 = """            for (int i = 0; i < ports.Count; i++)
            {
                var depotPrefab = GameObject.Instantiate(Buildables.AlterraHub.AlterraHubDepotItemPrefab);
                var controller = depotPrefab.AddComponent<AlterraHubDepotItemController>();
                if (controller.Initialize(ports[i], _toggleGroup, _list, i))
                {
                    _toggles.Add(controller);
                }
                else
                {
                    Destroy(depotPrefab);
                }
            }
            // Start with nothing selected; the player picks exactly one row.
            foreach (var toggle in _toggles) toggle.SetSelected(false);
            QuickLogger.Info("[FCS] Destinations: " + ports.Count
                + " port(s) found, " + _toggles.Count + " shown");"""
    patch(dlg, old5, new5, "destination rows numbered, none preselected")


# ---------------------------------------------------------------- 4. PDA init diagnostics
def pda_init():
    p = HUB / "Patches/PlayerPatch.cs"
    old = """            try
            {
                controller.SetInstance();
                controller.LoadFromSave(Mod.GetAlterraHubSaveData());
                AddUnlockedEncyclopediaEntries(FCSAlterraHubService.InternalAPI.EncyclopediaEntries);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("FCS PDA initialization partially failed: " + ex);
            }"""
    new = """            try { controller.SetInstance(); }
            catch (Exception ex)
            {
                QuickLogger.Warning("FCS PDA SetInstance failed: " + OneLine(ex));
            }
            try { controller.LoadFromSave(Mod.GetAlterraHubSaveData()); }
            catch (Exception ex)
            {
                QuickLogger.Warning("FCS PDA LoadFromSave failed: " + OneLine(ex));
            }
            try { AddUnlockedEncyclopediaEntries(FCSAlterraHubService.InternalAPI.EncyclopediaEntries); }
            catch (Exception ex)
            {
                QuickLogger.Warning("FCS PDA encyclopedia failed: " + OneLine(ex));
            }"""
    patch(p, old, new, "PDA init split diagnostics")

    old2 = """        private static void AddUnlockedEncyclopediaEntries("""
    new2 = """        private static string OneLine(Exception ex)
        {
            if (ex == null) return "unknown";
            string trace = ex.ToString().Replace("\\r", " ").Replace("\\n", " | ");
            return trace.Length > 600 ? trace.Substring(0, 600) : trace;
        }

        private static void AddUnlockedEncyclopediaEntries("""
    patch(p, old2, new2, "OneLine helper")


def main():
    base_manager()
    ore_consumer()
    destination_rows()
    pda_init()
    print("round 14 patches applied")


if __name__ == "__main__":
    main()
