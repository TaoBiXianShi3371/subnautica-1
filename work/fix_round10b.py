"""Round 10 follow-ups: harden drone docking, cover TMP/world-space text,
remove the last two log noise sources."""
import re
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"


def patch(path, old, new, label):
    text = path.read_text(encoding="utf-8", errors="replace")
    if old not in text:
        if new.strip() in text:
            print("  already applied:", label)
            return
        print("  PATTERN NOT FOUND:", label)
        return
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)


# --- 1. Bind the drone to the station port so IdleState does not dispatch it.
def drone():
    print("[1] drone stays docked")
    p = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/DroneController.cs"
    old = """                    if (anchor != null && idle)
                    {
                        _trans.position = anchor.position;
                        _trans.rotation = anchor.rotation;
                        QuickLogger.Info("[FCS] Re-anchored transport drone to station dock at " +
                                          anchor.position.ToString());
                    }"""
    new = """                    if (anchor != null && idle)
                    {
                        _trans.position = anchor.position;
                        _trans.rotation = anchor.rotation;
                        if (anchorPort is AlterraDronePortController stationPort)
                        {
                            departurePort = stationPort;
                            destinationPort = stationPort;
                            stationPort.SetDockedDrone(this);
                        }
                        QuickLogger.Info("[FCS] Re-anchored transport drone to station dock at " +
                                          anchor.position.ToString());
                    }"""
    patch(p, old, new, "bind departure/destination to station port")

    idle = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/StatesMachine/States/IdleState.cs"
    old = """            if (!AlterraFabricatorStationController.Main.IsStationPort(_drone.GetCurrentPort()))
            {
                QuickLogger.Debug("Getting port from station", true);
                _drone.ShipOrder(AlterraFabricatorStationController.Main.GetOpenPort());                
            }"""
    new = """            if (!AlterraFabricatorStationController.Main.IsStationPort(_drone.GetCurrentPort()))
            {
                // An idle drone already seated on the station dock must stay
                // there; dispatching it again is what left it beside the base.
                var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetEntryPoint();
                if (dock != null && Vector3.Distance(transform.position, dock.position) < 3f)
                {
                    _drone.SetDeparturePort(AlterraFabricatorStationController.Main.GetStationPort());
                    return null;
                }
                QuickLogger.Debug("Getting port from station", true);
                _drone.ShipOrder(AlterraFabricatorStationController.Main.GetOpenPort());
            }"""
    patch(idle, old, new, "IdleState keeps a seated drone parked")


# --- 2. Localize every text component type, including TextMeshPro.
def localization():
    print("[2] world-space + TMP text localization")
    p = HUB / "Compat/FcsLocalization.cs"
    old = """            // World-space screens store their captions in TextMesh, not uGUI.
            foreach (var label in root.GetComponentsInChildren<TextMesh>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string source = label.text;
                string translated = Lookup(source);
                if (!string.Equals(translated, source, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }
        }"""
    new = """            // World-space screens store their captions in TextMesh, not uGUI.
            foreach (var label in root.GetComponentsInChildren<TextMesh>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string source = label.text;
                string translated = Lookup(source);
                if (!string.Equals(translated, source, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }

            // TextMeshPro (Unity.TextMeshPro.dll) is referenced by reflection so
            // the plugin does not need a compile-time dependency on it.
            foreach (var component in root.GetComponentsInChildren<Component>(true))
            {
                if (component == null) continue;
                string typeName = component.GetType().FullName ?? string.Empty;
                if (!typeName.StartsWith("TMPro.", StringComparison.Ordinal)
                    && !typeName.Contains("TextMeshPro")) continue;
                var prop = component.GetType().GetProperty("text");
                if (prop == null || !prop.CanRead || !prop.CanWrite) continue;
                try
                {
                    string source = prop.GetValue(component, null) as string;
                    if (string.IsNullOrEmpty(source)) continue;
                    string translated = Lookup(source);
                    if (!string.Equals(translated, source, StringComparison.Ordinal))
                    {
                        prop.SetValue(component, translated, null);
                        changed++;
                    }
                }
                catch { /* a few TMP variants expose text through a different API */ }
            }
        }"""
    patch(p, old, new, "TMP text via reflection")

    # Station world-space screens are built at runtime, so localize once after
    # the controller has finished creating them (end of Start coroutine).
    st = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/AlterraFabricatorStationController.cs"
    text = st.read_text(encoding="utf-8")
    if "LocalizeScreensWhenReady" not in text:
        text = text.replace("        private IEnumerator Start()\n        {\n",
                            "        private IEnumerator Start()\n        {\n"
                            "            StartCoroutine(LocalizeScreensWhenReady());\n", 1)
        helper = """
        private System.Collections.IEnumerator LocalizeScreensWhenReady()
        {
            yield return null;
            int changed = FcsLocalization.LocalizeChildText(gameObject);
            if (changed > 0) QuickLogger.Info("[FCS] Localized " + changed + " station screen labels");
        }
"""
        anchor = """        private void TryApplyStationPlacement()
        {
            if (_placementApplied) return;
            _placementApplied = true;
            ApplyStationPlacement(transform);
        }
"""
        assert anchor in text
        text = text.replace(anchor, anchor + helper, 1)
        st.write_text(text, encoding="utf-8")
        print("  patched: station screen localization hook")
    else:
        print("  already applied: station screen localization hook")


# --- 3. Silence on-screen debug spam and fix the databox NRE.
def log_noise():
    print("[3] log noise")
    p = HUB / "Systems/CardSystem.cs"
    text = p.read_text(encoding="utf-8")
    for msg in ("Setting wait timer Credit", "Removing Credit"):
        text = text.replace(f'QuickLogger.Info("{msg}", true);',
                            f'QuickLogger.Debug("{msg}");')
    p.write_text(text, encoding="utf-8")
    print("  patched: credit debug messages no longer on screen")

    p = HUB / "Mods/FCSDataBox/Spawnable/FCSDataBoxSpawnable.cs"
    old = """                prefab.AddComponent<BlueprintHandTarget>();

                prefab.AddComponent<FCSDataBoxController>();
                
                var resourceTracker =  prefab.AddComponent<ResourceTracker>();
                resourceTracker.overrideTechType = TechType.Databox;
                resourceTracker.prefabIdentifier = prefabIdentifier;
                resourceTracker.rb = rb;"""
    new = """                var blueprintTarget = prefab.AddComponent<BlueprintHandTarget>();

                prefab.AddComponent<FCSDataBoxController>();
                
                var resourceTracker =  prefab.AddComponent<ResourceTracker>();
                resourceTracker.overrideTechType = TechType.Databox;
                resourceTracker.prefabIdentifier = prefabIdentifier;
                resourceTracker.rb = rb;
                // Vanilla OnTargetUsed() dereferences resourceTracker; without
                // this assignment scanning a databox throws a NullReference.
                blueprintTarget.resourceTracker = resourceTracker;"""
    patch(p, old, new, "databox BlueprintHandTarget fields")


def main():
    drone()
    localization()
    log_noise()
    print("round 10b patches applied")


if __name__ == "__main__":
    main()
