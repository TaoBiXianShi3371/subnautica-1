using System;
using System.Collections;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;
using FCSCommon.Utilities;
using UnityEngine;
using UnityEngine.SceneManagement;
using UWE;

/// <summary>
/// PingInstance only serializes its id, visibility and colour - pingType and the
/// label are run-time only. A beacon that is saved together with a device therefore
/// comes back from a save as a visible ping with no icon and no text, which the HUD
/// draws as an anonymous blue square.
///
/// Repairing it inside the owning device's Start coroutine is not reliable (that
/// coroutine can stall or never run at all), so the fix is applied from the ping
/// itself: PingInstance_Start_Patch calls TryApply the moment the component comes
/// alive, no matter who created it. A periodic scene scan is kept as a backstop.
///
/// Note: this used to host its own DontDestroyOnLoad GameObject, which is created
/// during plugin Awake - before any scene exists - so it was destroyed by the first
/// scene load and every later call threw NullReferenceException.
/// </summary>
public static class FcsPingRepair
{
    internal const string StationLabel = "AlterraHub Fabrication Facility";
    internal const string DroneLabel = "Transport Drone";

    private static bool _installed;
    private static bool _runnerStarted;
    private static readonly System.Collections.Generic.HashSet<string> _reported =
        new System.Collections.Generic.HashSet<string>();
    private static readonly System.Collections.Generic.HashSet<int> _localizedDevices =
        new System.Collections.Generic.HashSet<int>();

    public static void Install()
    {
        if (_installed) return;
        _installed = true;

        try
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Ping repair hook failed: " + ex.Message);
        }
    }

    private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // One permanent runner, created after the scene is alive so the game's
        // own DontDestroyOnLoad coroutine host is valid. The save game is loaded
        // long after startup, so a short one-shot sweep never saw the objects
        // restored from disk - keep sweeping for the whole session instead.
        if (_runnerStarted) return;
        _runnerStarted = true;
        try
        {
            CoroutineHost.StartCoroutine(RepairPasses());
        }
        catch (Exception ex)
        {
            _runnerStarted = false;
            QuickLogger.Warning("[FCS] Ping scan skipped: " + ex.Message);
        }
    }

    private static IEnumerator RepairPasses()
    {
        float[] early = { 1f, 3f, 8f };
        foreach (float delay in early)
        {
            yield return new WaitForSecondsRealtime(delay);
            Sweep();
        }
        while (true)
        {
            yield return new WaitForSecondsRealtime(15f);
            Sweep();
        }
    }

    private static void Sweep()
    {
        try
        {
            Repair();
            RemoveDisabledStation();
            AdoptStrayFcsEntities();
            ScanOrphanChildIdentifiers();
            CleanStaleTemporaryObjects();
            WarmVanillaPrefabs();
            LocalizeDeviceScreens();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Ping scan failed: " + ex.Message);
        }
    }

    /// <summary>
    /// Removes the AlterraHub station from saves that still contain it.
    /// <para>
    /// The store now unlocks the PDA from the start and hands purchases straight
    /// to the player's inventory, so the whole station puzzle (welded gate, five
    /// power cells, three keypads, five electrical boxes, pin 1993) is optional.
    /// New saves never spawn it; old saves still carry it as a persisted global
    /// entity, and the only way to get rid of it for good is to destroy it so the
    /// next save no longer writes it.
    /// </para>
    /// <para>
    /// Destruction waits until the player is at least 60 m away so nobody has the
    /// floor removed from under them. The drones go with it: their state machine
    /// dereferences the station singleton and they have no purpose without it.
    /// </para>
    /// </summary>
    private static void RemoveDisabledStation()
    {
        if (!FcsVisualTuning.DisableStationBuilding) return;

        AlterraFabricatorStationController[] stations;
        try
        {
            stations = Resources.FindObjectsOfTypeAll<AlterraFabricatorStationController>();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Station scan failed: " + ex.Message);
            return;
        }

        for (int i = 0; i < stations.Length; i++)
        {
            var station = stations[i];
            if (station == null || station.gameObject == null) continue;
            // DontDestroyOnLoad objects live in their own scene; prefab assets
            // returned by FindObjectsOfTypeAll have no scene name at all.
            var stationScene = station.gameObject.scene;
            if (!stationScene.IsValid() && stationScene.name != "DontDestroyOnLoad") continue;

            if (Player.main != null &&
                (Player.main.transform.position - station.transform.position).sqrMagnitude < 3600f)
            {
                // Still within 60 m - try again on the next sweep.
                continue;
            }

            QuickLogger.Info("[FCS] Station building removed (DisableStationBuilding=1): " + station.name);

            DroneController[] drones;
            try
            {
                drones = Resources.FindObjectsOfTypeAll<DroneController>();
            }
            catch (Exception)
            {
                drones = new DroneController[0];
            }

            for (int d = 0; d < drones.Length; d++)
            {
                var drone = drones[d];
                if (drone == null || drone.gameObject == null) continue;
                var droneScene = drone.gameObject.scene;
                if (!droneScene.IsValid() && droneScene.name != "DontDestroyOnLoad") continue;
                UnityEngine.Object.Destroy(drone.gameObject);
            }

            UnityEngine.Object.Destroy(station.gameObject);
            return;
        }
    }

    /// <summary>
    /// CellManager.RegisterGlobalEntity only reparents the entity to the
    /// streamer's global root. While a save is loading that root does not exist
    /// yet, so the compatibility patch defers the call - but if the deferred
    /// coroutine misses its window the entity stays parentless ("Registering
    /// stray entity AlterraHubStation(Clone)"). An unparented entity is never
    /// serialized, which is why the station never wrote its own save data
    /// (break-through progress, doors, power cells and BreakerOn all stayed at
    /// their defaults and the PDA showed the 404 panel). Reparent anything that
    /// is still loose as soon as the root exists.
    /// </summary>
    private static void AdoptStrayFcsEntities()
    {
        var streamer = LargeWorldStreamer.main;
        if (streamer == null)
        {
            ReportOnce("streamer-null", "[FCS] Stray adoption skipped: LargeWorldStreamer.main is null");
            return;
        }

        if (streamer.globalRoot == null)
        {
            ReportOnce("root-null", "[FCS] Stray adoption skipped: streamer.globalRoot is still null");
            return;
        }

        Adopt<AlterraFabricatorStationController>(streamer.globalRoot.transform);
        Adopt<DroneController>(streamer.globalRoot.transform);
        Adopt<FCS_AlterraHub.Mono.FcsDevice>(streamer.globalRoot.transform);
    }

    /// <summary>Logs a diagnostic line at most once per session.</summary>
    private static void ReportOnce(string key, string message)
    {
        if (!_reported.Add("diag:" + key)) return;
        QuickLogger.Info(message);
    }

    private static void Adopt<T>(Transform root) where T : Component
    {
        T[] found;
        try
        {
            found = Resources.FindObjectsOfTypeAll<T>();
        }
        catch
        {
            return;
        }

        int seen = 0, adopted = 0, hasParent = 0, noLwe = 0, badScene = 0, inactive = 0;

        for (int i = 0; i < found.Length; i++)
        {
            var component = found[i];
            if (component == null) continue;
            seen++;

            var go = component.gameObject;
            if (go == null) continue;

            var scene = go.scene;
            if (!scene.IsValid() && scene.name != "DontDestroyOnLoad")
            {
                badScene++;
                continue;
            }

            // "Stray" entities are not parentless - they sit under the temporary
            // container the deserializer uses (Player/SerializerEmptyGameObject).
            // Requiring parent == null therefore skipped every single one of them.
            var parent = go.transform.parent;
            bool isStray = parent == null
                           || parent.name == "SerializerEmptyGameObject"
                           || parent.name == "Player";

            if (parent == root) { hasParent++; continue; }   // already adopted
            if (!isStray) { hasParent++; continue; }
            if (go.GetComponent<LargeWorldEntity>() == null) { noLwe++; continue; }

            if (!go.activeInHierarchy) inactive++;

            go.transform.SetParent(root, true);
            adopted++;
            QuickLogger.Info("[FCS] Adopted stray entity " + go.name + " into the global root (active=" + go.activeInHierarchy + ")");
        }

        ReportOnce("adopt-" + typeof(T).Name,
            $"[FCS] Adopt<{typeof(T).Name}>: seen={seen} adopted={adopted} " +
            $"hasParent={hasParent} noLWE={noLwe} badScene={badScene} inactive={inactive}");
    }

    private static void WarmVanillaPrefabs()
    {
        // Several FCS buildables borrow the vanilla solar panel's PowerFX while
        // their own prefab is built; the synchronous prefab lookup only works
        // once that asset is in memory.
        if (Player.main == null) return;
        if (LargeWorldStreamer.main == null || !LargeWorldStreamer.main.IsWorldSettled()) return;
        FcsPrefabWarmup.Request(TechType.SolarPanel);
    }

    /// <summary>
    /// Device screens restored from a save never pass through the prefab
    /// factory again, so their baked English labels stay English forever.
    /// Localize each device once when it shows up in the scene; dynamic values
    /// (numbers, charge percentages) simply find no dictionary entry and are
    /// left untouched.
    /// </summary>
    private static void LocalizeDeviceScreens()
    {
        FCS_AlterraHub.Mono.FcsDevice[] devices;
        try
        {
            devices = Resources.FindObjectsOfTypeAll<FCS_AlterraHub.Mono.FcsDevice>();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Device screen scan failed: " + ex.Message);
            return;
        }

        for (int i = 0; i < devices.Length; i++)
        {
            var device = devices[i];
            if (device == null) continue;
            GameObject go = device.gameObject;
            if (go == null || !go.scene.IsValid()) continue;
            if (!_localizedDevices.Add(go.GetInstanceID())) continue;

            try
            {
                FcsLocalization.LocalizeChildText(go);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Device screen localization failed: " + ex.Message);
            }
        }
    }

    /// <summary>
    /// A failed prefab restore leaves a "MISSING CHILD OBJECT" /
    /// "FAILED TO LOAD PREFAB" TemporaryObjectIdentifier behind. Its Start()
    /// destroys it, but if the parent is inactive at that moment Start never
    /// runs and the object is written back into the next save with a freshly
    /// generated GUID ClassId - which fails again on the following load.
    /// Destroy any such leftover under an FCS device to break that cycle.
    /// </summary>
    internal static void CleanStaleTemporaryObjects()
    {
        TemporaryObjectIdentifier[] temps;
        try
        {
            temps = Resources.FindObjectsOfTypeAll<TemporaryObjectIdentifier>();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Temporary object scan failed: " + ex.Message);
            return;
        }

        for (int i = 0; i < temps.Length; i++)
        {
            var temp = temps[i];
            if (temp == null) continue;
            GameObject go = temp.gameObject;
            if (go == null || !go.scene.IsValid()) continue;
            if (!IsUnderFcsDevice(go.transform)) continue;

            QuickLogger.Info("[FCS] Removed stale temporary object '" + go.name +
                             "' path='" + BuildPath(go.transform) + "'");
            UnityEngine.Object.Destroy(go);
        }
    }

    private static bool IsUnderFcsDevice(Transform t)
    {
        return t.GetComponentInParent<AlterraFabricatorStationController>() != null ||
               t.GetComponentInParent<DroneController>() != null ||
               t.GetComponentInParent<FCS_AlterraHub.Mono.FcsDevice>() != null;
    }

    /// <summary>
    /// Every save so far contains a nameless child object with a freshly
    /// generated GUID ClassId directly under the station (the next load logs
    /// "Failed to load prefab" for it and skips it). UniqueIdentifier.ClassId
    /// regenerates a GUID every time it is read while empty, which means some
    /// component re-creates this child every session without ever assigning a
    /// class id. Nothing in the FCS sources creates such a child, so until the
    /// creator is identified this scan logs name, hierarchy path and component
    /// list of every suspicious child under an FCS device.
    /// </summary>
    internal static void ScanOrphanChildIdentifiers()
    {
        ChildObjectIdentifier[] kids;
        try
        {
            kids = Resources.FindObjectsOfTypeAll<ChildObjectIdentifier>();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Child scan failed: " + ex.Message);
            return;
        }

        for (int i = 0; i < kids.Length; i++)
        {
            var kid = kids[i];
            if (kid == null) continue;
            GameObject go = kid.gameObject;
            if (go == null || !go.scene.IsValid()) continue;
            // Any FCS device, not just the station: the orphan may be created
            // by a device from another pack in the same session.
            if (!IsUnderFcsDevice(kid.transform)) continue;

            // Reading ClassId on an unset identifier latches a new GUID into the
            // component - harmless, the save path does exactly the same thing.
            string cid = kid.ClassId;
            if (!LooksLikeFreshGuid(cid)) continue;

            // Report each object once per session; the sweep runs every 15 s.
            string reportKey = BuildPath(kid.transform) + "|" + go.name;
            if (!_reported.Add(reportKey)) continue;

            var sb = new System.Text.StringBuilder();
            var comps = kid.GetComponents<Component>();
            for (int c = 0; c < comps.Length; c++)
            {
                if (c > 0) sb.Append(',');
                sb.Append(comps[c] != null ? comps[c].GetType().Name : "<null>");
            }

            QuickLogger.Warning("[FCS] Orphan child identifier: name='" + go.name +
                                "' path='" + BuildPath(kid.transform) +
                                "' classId='" + cid +
                                "' comps=[" + sb +
                                "] active=" + go.activeInHierarchy);
        }
    }

    private static bool LooksLikeFreshGuid(string value)
    {
        // A GUID that UniqueIdentifier.EnsureGuid produced (36 chars, 4 dashes).
        // Real FCS class ids are plain words, so this only matches unset ones.
        return value != null && value.Length == 36 &&
               value[8] == '-' && value[13] == '-' && value[18] == '-' && value[23] == '-';
    }

    private static string BuildPath(Transform t)
    {
        var sb = new System.Text.StringBuilder(t.name);
        var p = t.parent;
        int depth = 0;
        while (p != null && depth++ < 6)
        {
            sb.Insert(0, p.name + "/");
            p = p.parent;
        }
        return sb.ToString();
    }

    /// <summary>
    /// Re-applies the FCS type/label to every beacon that belongs to an FCS device.
    /// </summary>
    internal static int Repair()
    {
        PingInstance[] pings;
        try
        {
            pings = Resources.FindObjectsOfTypeAll<PingInstance>();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Ping scan failed: " + ex.Message);
            return 0;
        }

        int changed = 0;
        for (int i = 0; i < pings.Length; i++)
        {
            if (TryApply(pings[i], false)) changed++;
        }

        return changed;
    }

    /// <summary>
    /// Applies the correct type/label to a single ping when it belongs to an FCS
    /// device. Returns true when something had to be written.
    /// </summary>
    internal static bool TryApply(PingInstance ping, bool verbose)
    {
        if (ping == null) return false;

        try
        {
            var go = ping.gameObject;
            // Prefab assets from the bundles have no scene; only touch live objects.
            if (go == null || !go.scene.IsValid()) return false;

            PingType type;
            string label;

            if (go.GetComponentInParent<AlterraFabricatorStationController>() != null)
            {
                if (FcsVisualTuning.HideStationBeacon)
                {
                    // The ping is a component on the station and survives saves, so
                    // it has to be switched off on every load, not just skipped.
                    if (ping.visible) ping.SetVisible(false);
                    ping.displayPingInManager = false;
                    return false;
                }

                type = Mod.AlterraHubStationPingType;
                label = FcsLocalization.Localize(StationLabel);
            }
            else if (go.GetComponentInParent<DroneController>() != null)
            {
                type = Mod.AlterraTransportDronePingType;
                label = FcsLocalization.Localize(DroneLabel);
            }
            else
            {
                return false;
            }

            // PingType.None means the registration failed; assigning it would strip
            // the icon instead of restoring it.
            if (type == PingType.None) return false;

            string before = ping.GetLabel();
            bool changed = false;

            if (ping.pingType != type)
            {
                // SetType (not a field write) is what refreshes the HUD icon.
                ping.SetType(type);
                changed = true;
            }

            if (!string.Equals(before, label, StringComparison.Ordinal))
            {
                ping.SetLabel(label);
                changed = true;
            }

            if (changed)
            {
                QuickLogger.Info("[FCS] Beacon restored on " + go.name + ": " + type + " / '" + label +
                                 "' (was '" + before + "' type=" + ping.pingType + ")");
            }
            else if (verbose)
            {
                QuickLogger.Info("[FCS] Beacon ok on " + go.name + ": " + ping.pingType + " / '" + before +
                                 "' visible=" + ping.visible);
            }

            return changed;
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Beacon repair failed: " + ex.Message);
            return false;
        }
    }
}
