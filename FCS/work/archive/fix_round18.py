"""Round 18: exclude station-owned drone ports from delivery destinations,
guard checkout against them, make port renaming trigger reliably, and stop the
beacon ping exception.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
DIALOGS = HUB / "Mods/FCSPDA/Mono/Dialogs"
TRANSLATIONS = ROOT / "work/fcs_translations.py"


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


# ---------------------------------------------------------------- 1. dictionary
def dictionary():
    p = TRANSLATIONS
    text = p.read_text(encoding="utf-8")
    if "R18_DESTINATION" not in text:
        block = """

# Round 18: delivery destination hints.
R18_DESTINATION = {
    "Please select a destination for your items to be transferred to. You must have an AlterraHub Depot at a base.":
        "请为您的物品选择一个目的地。您的基地里必须有一个 AlterraHub 仓库（提货站）和无人机停机坪。",
    "Station ports cannot receive deliveries. Build a drone pad on the same base as your depot.":
        "工作站自带的停机坪不能作为送货目的地。请在提货站所在基地建造一个无人机停机坪。",
}
EXTRA.update(R18_DESTINATION)
"""
        p.write_text(text + block, encoding="utf-8")
        print("  patched: round-18 translations")
    else:
        print("  already applied: round-18 translations")


# ---------------------------------------------------------------- 2. filter station ports
def filter_ports():
    p = DIALOGS / "DestinationDialogController.cs"
    old = """using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;"""
    new = """using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;"""
    patch(p, old, new, "using station controller namespace")

    old2 = """            var ports = new System.Collections.Generic.List<AlterraDronePortController>();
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
            }"""
    new2 = """            var ports = new System.Collections.Generic.List<AlterraDronePortController>();
            foreach (var fcsDevice in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.DronePortPadHubNewTabID))
            {
                var port = fcsDevice.Value as AlterraDronePortController;
                if (port == null || IsStationOwnedPort(port)) continue;
                ports.Add(port);
            }
            // Station-owned pads must never appear: the delivery drone hands
            // the order back to the station when it docks there, which made it
            // bounce in and out forever. If no player pad is registered, look
            // for pads attached to the same base manager as a depot.
            if (ports.Count == 0)
            {
                foreach (var depot in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID))
                {
                    var manager = depot.Value?.Manager;
                    if (manager == null) continue;
                    foreach (var device in manager.GetDevices(Mod.DronePortPadHubNewTabID))
                    {
                        var port = device as AlterraDronePortController;
                        if (port != null && !IsStationOwnedPort(port) && !ports.Contains(port))
                            ports.Add(port);
                    }
                }
            }
            QuickLogger.Info("[FCS] Player-owned destination ports: " + ports.Count);"""
    patch(p, old2, new2, "exclude station ports from destinations")

    old3 = """            doneBTN.onClick.AddListener((() =>
            {
                foreach (AlterraHubDepotItemController toggle in _toggles)"""
    new3 = """            doneBTN.onClick.AddListener((() =>
            {
                if (_toggles.Count == 0)
                {
                    QuickLogger.ModMessage(FcsLocalization.Localize(
                        "Station ports cannot receive deliveries. Build a drone pad on the same base as your depot."));
                    Close(true);
                    return;
                }
                foreach (AlterraHubDepotItemController toggle in _toggles)"""
    patch(p, old3, new3, "empty destination list hint")

    old4 = """        private void Close(bool isCancel = false)"""
    new3 = """        private static bool IsStationOwnedPort(AlterraDronePortController port)
        {
            if (port == null) return false;
            try
            {
                if (port.GetComponentInParent<AlterraFabricatorStationController>() != null)
                    return true;
                var station = AlterraFabricatorStationController.Main;
                return station != null && station.IsStationPort(port);
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Station port check failed: " + ex.Message);
                return false;
            }
        }

        private void Close(bool isCancel = false)"""
    patch(p, old4, """        private void Close(bool isCancel = false)""", "station port helper")


# ---------------------------------------------------------------- 3. checkout guard
def guard():
    p = DIALOGS / "CheckOutPopupDialogWindow.cs"
    old = """            if (SelectedDestination == null)
            {
                MessageBoxHandler.main.Show( Buildables.AlterraHub.NoDestinationFound(),FCSMessageButton.OK);
                return false;
            }"""
    new = """            if (SelectedDestination == null)
            {
                MessageBoxHandler.main.Show( Buildables.AlterraHub.NoDestinationFound(),FCSMessageButton.OK);
                return false;
            }

            // A station-owned pad would hand the order straight back to the
            // station and loop the drone, so block it even if the list missed
            // the filter.
            try
            {
                var station = AlterraFabricatorStationController.Main;
                if (station != null && station.IsStationPort(SelectedDestination))
                {
                    MessageBoxHandler.main.Show(
                        FcsLocalization.Localize("Station ports cannot receive deliveries. Build a drone pad on the same base as your depot."),
                        FCSMessageButton.OK);
                    return false;
                }
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Station port checkout check failed: " + ex.Message);
            }"""
    patch(p, old, new, "checkout blocks station ports")

    old2 = """using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;"""
    new2 = """using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;"""
    patch(p, old2, new2, "checkout using station namespace")


# ---------------------------------------------------------------- 4. rename trigger
def rename():
    p = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    old = """        public override void OnHandHover(GUIHand hand)
        {
            if(!IsInitialized || !IsConstructed) return;
            base.OnHandHover(hand);
            var data = new string[]{};
            data.HandHoverPDAHelperEx(GetTechType());
        }

        public void OnHandClick(GUIHand hand)
        {
            if (!IsInitialized || !IsConstructed) return;
            var player = Player.main;
            if (player == null) return;

            // Only within 2 m and while aiming at the pad; the game already
            // guarantees the crosshair points at this collider.
            if ((player.transform.position - transform.position).magnitude > 2f) return;

            if (uGUI.main == null || uGUI.main.userInput == null) return;
            string current = FcsPortNames.Get(UnitID) ?? string.Empty;
            uGUI.main.userInput.RequestString(
                FcsLocalization.Localize("Rename Drone Port"),
                FcsLocalization.Localize("Save"),
                current, 24, OnPortRenamed);
        }"""
    new = """        private int _lastRenameFrame = -1;

        public override void OnHandHover(GUIHand hand)
        {
            if(!IsInitialized || !IsConstructed) return;
            base.OnHandHover(hand);
            var data = new string[]{};
            data.HandHoverPDAHelperEx(GetTechType());

            // IHandTarget.OnHandClick is not delivered when another component
            // consumes the click, so also watch the mouse while hovering.
            if (Input.GetMouseButtonDown(0)) TryRename();
        }

        public void OnHandClick(GUIHand hand)
        {
            TryRename();
        }

        private float DistanceToPlayer()
        {
            var player = Player.main;
            if (player == null) return float.MaxValue;
            float best = (player.transform.position - transform.position).magnitude;
            foreach (var collider in GetComponentsInChildren<Collider>())
            {
                if (collider == null) continue;
                float distance = (collider.ClosestPoint(player.transform.position)
                                  - player.transform.position).magnitude;
                if (distance < best) best = distance;
            }
            return best;
        }

        private void TryRename()
        {
            if (!IsInitialized || !IsConstructed) return;
            if (Time.frameCount == _lastRenameFrame) return;
            _lastRenameFrame = Time.frameCount;

            float distance = DistanceToPlayer();
            QuickLogger.Info("[FCS] Port rename attempt: distance=" + distance.ToString("F2"));
            if (distance > 2.5f) return;

            if (AlterraFabricatorStationController.Main != null
                && AlterraFabricatorStationController.Main.IsStationPort(this))
            {
                QuickLogger.Info("[FCS] Port rename skipped: station-owned pad");
                return;
            }

            if (uGUI.main == null || uGUI.main.userInput == null)
            {
                QuickLogger.Warning("[FCS] Port rename unavailable: uGUI user input missing");
                return;
            }

            string current = FcsPortNames.Get(UnitID) ?? string.Empty;
            uGUI.main.userInput.RequestString(
                FcsLocalization.Localize("Rename Drone Port"),
                FcsLocalization.Localize("Save"),
                current, 24, OnPortRenamed);
            QuickLogger.Info("[FCS] Port rename dialog requested for " + UnitID);
        }"""
    patch(p, old, new, "rename via hover click + collider distance")


# ---------------------------------------------------------------- 5. beacon exception
def beacon():
    p = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/DroneController.cs"
    old = """        private void UpdateBeacon()
        {
            if (_beacon != null)
            {
                var result = IsTransporting();
                _beacon.enabled = result;
                _beacon.SetVisible(result);
                PingManager.NotifyVisible(_beacon); 
            }
        }"""
    new = """        private void UpdateBeacon()
        {
            if (_beacon == null) return;
            try
            {
                var result = IsTransporting();
                _beacon.enabled = result;
                _beacon.SetVisible(result);
                // Current builds throw from PingInstance.get_Id until the
                // instance has been registered; a missing beacon must not
                // interrupt the drone state machine.
                PingManager.NotifyVisible(_beacon);
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Beacon notify skipped: " + ex.Message);
            }
        }"""
    patch(p, old, new, "beacon notify guarded")


def main():
    dictionary()
    filter_ports()
    guard()
    rename()
    beacon()
    print("round 18 patches applied")


if __name__ == "__main__":
    main()
