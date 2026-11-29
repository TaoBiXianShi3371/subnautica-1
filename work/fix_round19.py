"""Round 19: make drone deliveries actually reach the depot, keep the FCS save
from aborting, and localize the ping manager entries.

Symptoms fixed here:
  * A drone docked on a player-built pad (built on a HabitatPlatform, so it has
    no SubRoot and therefore no BaseManager of its own) dropped the whole order
    on the floor: the depot search only looked at the port's own manager.
  * DroneController.Save() threw a NullReferenceException while the state
    machine had no current state, aborting Mod.Save() for the entire session.
  * Port animations could hang forever, leaving _isPlaying stuck and skipping
    every later offload.
  * "PingStation - AlterraHub Fabrication Facility (320m)" stayed English.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
PORT = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
DRONE = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/DroneController.cs"
DEPOT = HUB / "Mods/AlterraHubDepot/Mono/AlterraHubDepotController.cs"
WORLD = HUB / "Helpers/WorldHelpers.cs"
TRANSLATIONS = ROOT / "work/fcs_translations.py"


def patch(path, marker, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if marker in text:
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
    if "R19_PINGS" in text:
        print("  already applied: round-19 translations")
        return
    block = '''

# Round 19: ping manager entries (PingManager prints "Ping<EnumName> - <label>").
R19_PINGS = {
    "PingStation": "制造站",
    "PingAlterraTransportDrone": "运输无人机",
}
EXTRA.update(R19_PINGS)
'''
    p.write_text(text + block, encoding="utf-8")
    print("  patched: round-19 translations")


# ---------------------------------------------------------------- 2. offload
def offload():
    old = '''        public void Offload(DroneController drone)
        {
            if (GetCurrentOrder(out var order)) return;

            if (FindHubDepot(order, out var devices)) return;

            OffloadItemsInBase(order, devices);

            AlterraFabricatorStationController.Main.ClearCurrentOrder();

            VoiceNotificationSystem.main.DisplayMessage( $"{AlterraHub.OrderHasBeenShipped()} {GetBaseName()}");
        }
'''
    new = '''        public void Offload(DroneController drone)
        {
            var station = AlterraFabricatorStationController.Main;
            var order = station?.GetCurrentOrder();

            // ClearCurrentOrder() leaves an empty Shipment behind, so an empty
            // cart means "nothing to deliver", not a failed delivery.
            if (order == null || order.CartItems == null || order.CartItems.Count == 0)
            {
                QuickLogger.Info($"[FCS] Offload skipped at {UnitID}: no pending order");
                return;
            }

            bool stationPort = station.IsStationPort(this);

            QuickLogger.Info($"[FCS] Offload start at {UnitID}: stationPort={stationPort}, " +
                             $"items={order.CartItems.Count}, manager={(Manager == null ? "null" : Manager.GetBaseName())}");

            if (stationPort)
            {
                var port = (AlterraDronePortController)FCSAlterraHubService.PublicAPI
                    .FindDeviceWithPreFabID(order.PortPrefabID).Value;
                var items = order.CartItems;
                station.ClearCurrentOrder();
                station.PendAPurchase(port, items);
                QuickLogger.Info("[FCS] Offload: station pad, order re-pended for another shipment");
                return;
            }

            var depots = ResolveDepots();

            if (depots.Count == 0)
            {
                QuickLogger.Info("[FCS] Offload: no depot reachable from " + UnitID + ", refunding the order");
                QuickLogger.ModMessage(FcsLocalization.Localize("Failed to find any Hub Depots giving a refund."));
                VoiceNotificationSystem.main.DisplayMessage(
                    FcsLocalization.Localize("Your order has been refunded. Please report to FCStudios"));
                foreach (CartItemSaveData cartItem in order.CartItems)
                {
                    cartItem.Refund();
                }

                station.ClearCurrentOrder();
                return;
            }

            OffloadItemsInBase(order, depots);

            station.ClearCurrentOrder();

            VoiceNotificationSystem.main.DisplayMessage($"{AlterraHub.OrderHasBeenShipped()} {GetBaseName()}");
        }
'''
    patch(PORT, "Offload start at", old, new, "offload rewritten")

    old_items = '''        private static void OffloadItemsInBase(Shipment order, IEnumerable<FcsDevice> devices)
        {
            var pendingItems = new List<TechType>();

            foreach (CartItemSaveData cartItem in order.CartItems)
            {
                for (int i = 0; i < cartItem.ReturnAmount; i++)
                {
                    pendingItems.Add(cartItem.ReceiveTechType);
                }
            }

            foreach (FcsDevice device in devices)
            {
                if(device == null || device is not AlterraHubDepotController depot) continue;

                //var avaliableSpace = depot.GetFreeSlotsCount();

                for (int i = pendingItems.Count - 1; i >= 0; i--)
                {
                    if (!depot.IsFull())
                    {
                        depot.AddItemToStorage(pendingItems[i]);
                        pendingItems.RemoveAt(i);
                    }
                    else
                    {
                        break;
                    }
                }
            }
        }
'''
    new_items = '''        /// <summary>Maximum distance at which a depot still counts as "same base".</summary>
        private const float MaxDepotLinkDistance = 120f;

        /// <summary>
        /// Pads built on modded platforms have no SubRoot, so their BaseManager is
        /// the fallback singleton and never holds the base depot. Resolve the
        /// delivery target through the base id and, failing that, through the
        /// closest registered depot instead of silently dropping the order.
        /// </summary>
        private List<AlterraHubDepotController> ResolveDepots()
        {
            var found = new List<AlterraHubDepotController>();
            var seen = new HashSet<AlterraHubDepotController>();

            void Add(FcsDevice device)
            {
                if (device is not AlterraHubDepotController depot || depot == null) return;
                if (seen.Add(depot)) found.Add(depot);
            }

            try
            {
                if (Manager != null)
                {
                    foreach (FcsDevice device in Manager.GetDevices(Mod.AlterraHubDepotTabID))
                    {
                        Add(device);
                    }
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Offload: local depot lookup failed: " + ex.Message);
            }

            if (found.Count > 0)
            {
                QuickLogger.Info($"[FCS] Offload: {found.Count} depot(s) found on the same base manager");
                return found;
            }

            string baseId = GetBaseID();

            var globalDepots = new List<AlterraHubDepotController>();
            try
            {
                foreach (var pair in FCSAlterraHubService.PublicAPI.GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID))
                {
                    if (pair.Value is AlterraHubDepotController depot && depot != null)
                    {
                        globalDepots.Add(depot);
                    }
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Offload: global depot lookup failed: " + ex.Message);
            }

            if (!string.IsNullOrEmpty(baseId))
            {
                foreach (AlterraHubDepotController depot in globalDepots)
                {
                    if (string.Equals(depot.BaseId, baseId, StringComparison.OrdinalIgnoreCase))
                    {
                        Add(depot);
                    }
                }
            }

            if (found.Count == 0)
            {
                AlterraHubDepotController nearest = null;
                float best = float.MaxValue;
                Vector3 here = transform.position;

                foreach (AlterraHubDepotController depot in globalDepots)
                {
                    if (depot == null) continue;
                    float distance = Vector3.Distance(here, depot.transform.position);
                    if (distance < best)
                    {
                        best = distance;
                        nearest = depot;
                    }
                }

                QuickLogger.Info($"[FCS] Offload: nearest depot {(nearest == null ? "none" : nearest.UnitID)}" +
                                 (nearest == null ? string.Empty : $" at {best:F1} m"));

                if (nearest != null && (best <= MaxDepotLinkDistance || globalDepots.Count == 1))
                {
                    Add(nearest);
                }
            }

            QuickLogger.Info($"[FCS] Offload: {found.Count} depot(s) resolved from the registry " +
                             $"(base id '{baseId ?? "unknown"}', registered {globalDepots.Count})");
            return found;
        }

        private static void OffloadItemsInBase(Shipment order, IEnumerable<AlterraHubDepotController> depots)
        {
            var pendingItems = new List<TechType>();

            foreach (CartItemSaveData cartItem in order.CartItems)
            {
                for (int i = 0; i < cartItem.ReturnAmount; i++)
                {
                    pendingItems.Add(cartItem.ReceiveTechType);
                }
            }

            QuickLogger.Info($"[FCS] Offload: {pendingItems.Count} item(s) to deliver into {depots.Count()} depot(s)");

            foreach (AlterraHubDepotController depot in depots)
            {
                if (depot == null) continue;

                for (int i = pendingItems.Count - 1; i >= 0; i--)
                {
                    if (!depot.IsFull())
                    {
                        depot.AddItemToStorage(pendingItems[i]);
                        pendingItems.RemoveAt(i);
                    }
                    else
                    {
                        QuickLogger.Info($"[FCS] Offload: depot {depot.UnitID} is full");
                        break;
                    }
                }
            }

            if (pendingItems.Count > 0)
            {
                QuickLogger.Info($"[FCS] Offload: {pendingItems.Count} item(s) could not be stored (all depots full)");
            }
        }
'''
    patch(PORT, "ResolveDepots()", old_items, new_items, "depot resolution")

    old_find = '''        private bool FindHubDepot(Shipment order, out IEnumerable<FcsDevice> devices)
        {
            if (AlterraFabricatorStationController.Main.IsStationPort(this))
            {
                if (order.CartItems != null)
                {
                    var port = (AlterraDronePortController)FCSAlterraHubService.PublicAPI.FindDeviceWithPreFabID(order.PortPrefabID).Value;
                    var items = order.CartItems;
                    AlterraFabricatorStationController.Main.ClearCurrentOrder();
                    AlterraFabricatorStationController.Main.PendAPurchase(port,items);
                }
                devices = null;
                return true;
            }

            devices = Manager?.GetDevices(Mod.AlterraHubDepotTabID);

            if (devices == null)
            {
                QuickLogger.ModMessage(FcsLocalization.Localize("Failed to find any Hub Depots giving a refund."));
                VoiceNotificationSystem.main.DisplayMessage(FcsLocalization.Localize("Your order has been refunded. Please report to FCStudios"));
                foreach (CartItemSaveData cartItem in order.CartItems)
                {
                    cartItem.Refund();
                }

                return true;
            }

            return false;
        }
'''
    patch(PORT, "ResolveDepots()", old_find, "", "old depot search removed")


# ---------------------------------------------------------------- 3. port plumbing
def port():
    old = '''        public string GetBaseName()
        {
            return Manager?.GetBaseName() ?? FcsLocalization.Localize("Station Port");
        }'''
    new = '''        public string GetBaseName()
        {
            string renamed = FcsPortNames.Get(UnitID);
            if (!string.IsNullOrWhiteSpace(renamed)) return renamed;

            string name = Manager?.GetBaseName();
            return string.IsNullOrWhiteSpace(name)
                ? FcsLocalization.Localize("AlterraHub Drone Port")
                : name;
        }'''
    patch(PORT, "string renamed = FcsPortNames.Get(UnitID);", old, new, "base name fallback")

    old = '''        public string GetBaseID()
        {
            return _portManager.GetBaseID();
        }'''
    new = '''        public string GetBaseID()
        {
            try
            {
                string id = _portManager?.GetBaseID();
                if (!string.IsNullOrEmpty(id)) return id;
            }
            catch (Exception)
            {
                // PortManager lives on the station only; player-built pads do not have one.
            }

            if (!string.IsNullOrEmpty(BaseId)) return BaseId;

            try
            {
                var subRoot = GetComponentInParent<SubRoot>();
                return subRoot?.gameObject.GetComponent<PrefabIdentifier>()?.Id;
            }
            catch (Exception)
            {
                return null;
            }
        }'''
    patch(PORT, "PortManager lives on the station only", old, new, "base id fallback")

    old = '''        public IEnumerator PlayAndWaitForAnim(int valueToSet, string stateName, Action onCompleted)
        {
            _isPlaying = true;
            _animator.SetInteger(_stateHash, valueToSet);

            //Wait until we enter the current state
            while (!_animator.GetCurrentAnimatorStateInfo(0).IsName(stateName))
            {
                //QuickLogger.Debug("Wait until we enter the current state.");
                yield return null;
            }

            //Now, Wait until the current state is done playing
            while ((_animator.GetCurrentAnimatorStateInfo(0).normalizedTime) % 1 < 0.99f)
            {
                //QuickLogger.Debug("Now, Wait until the current state is done playing");
                yield return null;
            }

            //Done playing. Do something below!
            onCompleted?.Invoke();
'''
    new = '''        public IEnumerator PlayAndWaitForAnim(int valueToSet, string stateName, Action onCompleted)
        {
            _isPlaying = true;

            // A pad whose animator lacks the expected state used to hang here
            // forever, which left _isPlaying stuck and made every later dock
            // skip its offload. Always resolve the coroutine.
            float deadline = Time.time + 8f;

            if (_animator != null)
            {
                _animator.SetInteger(_stateHash, valueToSet);

                while (!_animator.GetCurrentAnimatorStateInfo(0).IsName(stateName) && Time.time < deadline)
                {
                    yield return null;
                }

                while (_animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1 < 0.99f && Time.time < deadline)
                {
                    yield return null;
                }
            }

            if (Time.time >= deadline)
            {
                QuickLogger.Info("[FCS] Port animation '" + stateName + "' timed out on " + UnitID);
            }

            onCompleted?.Invoke();
'''
    patch(PORT, "Port animation '", old, new, "animation timeout")

    old = '''        private void PlayAnimation(int value, string animationName, Action callBack)
        {
            if (_isPlaying) return;

            StartCoroutine(PlayAndWaitForAnim(value, animationName, () =>
                {
                    _isPlaying = false;
                    callBack?.Invoke();
                    CloseDoors();
                    _animator.SetInteger(_stateHash, 0);
                }
            ));
        }'''
    new = '''        private void PlayAnimation(int value, string animationName, Action callBack)
        {
            if (_isPlaying)
            {
                // Never drop a docking event on the floor: without it the drone
                // parks but Offload() (and thus the depot delivery) never runs.
                QuickLogger.Info("[FCS] Port " + UnitID + " busy, running '" + animationName +
                                 "' callback immediately");
                try { callBack?.Invoke(); }
                catch (Exception ex) { QuickLogger.Error("[FCS] Port callback failed: " + ex); }
                return;
            }

            StartCoroutine(PlayAndWaitForAnim(value, animationName, () =>
                {
                    _isPlaying = false;
                    try
                    {
                        callBack?.Invoke();
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Error("[FCS] Port callback failed: " + ex);
                    }
                    CloseDoors();
                    if (_animator != null) _animator.SetInteger(_stateHash, 0);
                }
            ));
        }'''
    patch(PORT, "busy, running '", old, new, "busy animation fallback")


# ---------------------------------------------------------------- 4. drone save
def drone():
    old = '''        public AlterraTransportDroneEntry Save()
        {
            return new()
            {
                Position = transform.position.ToVec3(),
                Rotation = transform.rotation.QuaternionToVec4(),
                State = StateMachine.CurrentState.Name,'''
    new = '''        public AlterraTransportDroneEntry Save()
        {
            // A drone that was just spawned (or one whose state machine has not
            // been ticked yet) has a null CurrentState; reading .Name there
            // aborted the whole FCS save with a NullReferenceException.
            string stateName;
            try
            {
                stateName = GetState()?.Name ?? "Idle";
            }
            catch (Exception)
            {
                stateName = "Idle";
            }

            return new()
            {
                Position = transform.position.ToVec3(),
                Rotation = transform.rotation.QuaternionToVec4(),
                State = stateName,'''
    patch(DRONE, "stateName = GetState()", old, new, "drone save guarded")

    old = '''            _beacon = WorldHelpers.CreateBeacon(gameObject, Mod.AlterraTransportDronePingType, $"Transport Drone", false);'''
    new = '''            // The ping list renders "<ping type> - <label>"; the drone type is
            // already called "Transport Drone", so an extra label would repeat it.
            _beacon = WorldHelpers.CreateBeacon(gameObject, Mod.AlterraTransportDronePingType, string.Empty, false);'''
    patch(DRONE, "an extra label would repeat it", old, new, "drone beacon label")


# ---------------------------------------------------------------- 5. localization
def localization():
    old = '''                pingInstance.SetLabel(label);'''
    new = '''                // The ping manager prints the stored label verbatim (it never
                // goes through the language system), so translate it up front.
                pingInstance.SetLabel(string.IsNullOrEmpty(label) ? label : FcsLocalization.Localize(label));'''
    patch(WORLD, "translate it up front", old, new, "beacon label localized")

    old = '''        internal bool AddItemToStorage(TechType item)
        {
            if(IsFull()) return false;
            if (_storage.ContainsKey(item))
            {
                _storage[item] += 1;
            }
            else
            {
                _storage.Add(item,1);
            }

            _inventoryGrid.DrawPage();
            return true;
        }

        public string GetStatus()
        {
            return IsFull() ? "Full" : "Ready";
        }'''
    new = '''        internal bool AddItemToStorage(TechType item)
        {
            if(IsFull())
            {
                QuickLogger.Info($"[FCS] Depot {UnitID} refused {item}: storage full");
                return false;
            }

            if (_storage.ContainsKey(item))
            {
                _storage[item] += 1;
            }
            else
            {
                _storage.Add(item,1);
            }

            QuickLogger.Info($"[FCS] Depot {UnitID} stored {item} (types now {_storage.Count}, " +
                            $"units {_storage.Values.Sum()})");

            _inventoryGrid?.DrawPage();
            RefreshUI();
            return true;
        }

        public string GetStatus()
        {
            return IsFull() ? FcsLocalization.Localize("Full") : FcsLocalization.Localize("Ready");
        }'''
    patch(DEPOT, "refused {item}", old, new, "depot storage logging")

    old = '''        public override void RefreshUI()
        {
            if (_status == null || _storage == null) return;
            _status.text = _storage.Count > 0 ? "PICK AVAILABLE" : "EMPTY";
        }'''
    new = '''        public override void RefreshUI()
        {
            if (_status == null || _storage == null) return;
            _status.text = FcsLocalization.Localize(_storage.Count > 0 ? "PICK AVAILABLE" : "EMPTY");
        }'''
    patch(DEPOT, 'FcsLocalization.Localize(_storage.Count > 0 ? "PICK AVAILABLE" : "EMPTY")',
          old, new, "depot status localized")


def depot_pickup():
    old = '''                case "InventoryBTN":
                    TechType techType = (TechType) arg2;
#if SUBNAUTICA
                    var size = FcsLegacy.Invoke(typeof(CraftData), "GetItemSize", techType);
#else
                    var size = TechData.GetItemSize(techType);
#endif
                    if (Inventory.main.HasRoomFor(size.x, size.y))
                    {
#if SUBNAUTICA
                        QuickLogger.Debug($"Trying to remove techtype {Language.main.Get(techType)} | {techType}",true);
                        PlayerInteractionHelper.GivePlayerItem(RemoveItemFromContainer(techType));
#else
                        
                        StartCoroutine(RemoveAndGivePlayerItem(techType));
#endif
                    }
                    break;'''
    new = '''                case "InventoryBTN":
                    TechType techType = (TechType) arg2;
                    // CraftData.GetItemSize is no longer public in current builds;
                    // the reflection call returned null and the dynamic member
                    // access threw, so picking items up from the depot did nothing.
                    if (!Inventory.main.HasRoomFor(techType))
                    {
                        QuickLogger.Info($"[FCS] Depot {UnitID}: no inventory space for {techType}");
                        break;
                    }

#if SUBNAUTICA_STABLE
                    QuickLogger.Debug($"Trying to remove techtype {Language.main.Get(techType)} | {techType}",true);
                    PlayerInteractionHelper.GivePlayerItem(RemoveItemFromContainer(techType));
#else
                    StartCoroutine(RemoveAndGivePlayerItem(techType));
#endif
                    break;'''
    patch(DEPOT, "no inventory space for", old, new, "depot pickup room check")

    old = '''        private IEnumerator RemoveAndGivePlayerItem(TechType techType)
        {
            var pickupableTask = new TaskResult<Pickupable>();'''
    new = '''        private IEnumerator RemoveAndGivePlayerItem(TechType techType)
        {
            QuickLogger.Info($"[FCS] Depot {UnitID}: picking up {techType}");
            var pickupableTask = new TaskResult<Pickupable>();'''
    patch(DEPOT, "picking up {techType}", old, new, "depot pickup logging")


def drone_respawn():
    old = '''                else
                {
                    var drone = GameObject.FindObjectOfType<DroneController>();
                    _drones.Add(drone);
                    drone.LoadData();
                }'''
    new = '''                else
                {
                    var drone = GameObject.FindObjectOfType<DroneController>();

                    // The saved drone prefab can fail to reload (the serializer
                    // logs "Failed to load prefab" and leaves the drone out of
                    // the scene). Spawn a fresh one instead of dereferencing null.
                    if (drone == null)
                    {
                        QuickLogger.Info("[FCS] Transport drone missing from the scene; spawning a new one");
                        Mod.GamePlaySettings.TransDroneSpawned = false;
                        SpawnMissingDrones();
                        return;
                    }

                    if (_drones.Add(drone))
                    {
                        drone.LoadData();
                    }
                }'''
    patch(ROOT / "src/FCS_AlterraHub/Mods/AlterraHubFabricatorBuilding/Mono/AlterraFabricatorStationController.cs",
          "spawning a new one", old, new, "drone respawn guard")


def main():
    dictionary()
    offload()
    port()
    drone()
    localization()
    depot_pickup()
    drone_respawn()
    print("round 19 patches applied")


if __name__ == "__main__":
    main()
