using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Extensions;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Managers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mods.AlterraHubDepot.Mono;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.Enums;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.Interfaces;
using FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Objects;
using FCS_AlterraHub.Registration;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem
{
    internal class AlterraDronePortController : FcsDevice, IFCSSave<SaveData>, IDroneDestination, IHandTarget
    {
        private bool _isFromSave;
        private bool _runStartUpOnEnable;
        private AlterraDronePortEntry _savedData;
        private List<Transform> _paths;
        private List<PortDoorController> _doors = new();
        private DroneController _assignedDrone;
        private GameObject _spawnPoint;
        private GameObject _entryPoint;
        private int _portID;
        private PortManager _portManager;
        private bool _isPlaying;
        private Animator _animator;
        private int _stateHash;
        private bool _hasTransportInbound => _droneInbound != null;
        private DroneController _droneInbound;

        public override bool IsOperational => IsInitialized && IsConstructed;
        public Transform BaseTransform { get; set; }
        public bool IsFull => GetIsFull();
        public override bool BypassRegisterCheck => true;

        public override void OnDestroy()
        {
            base.OnDestroy();
            if (_portManager != null)
            {
                _portManager.UnRegisterDronePort(this);
            }
        }

        private bool GetIsFull()
        {
            var devices = Manager.GetDevices(Mod.AlterraHubDepotTabID);

            if (devices == null) return true;

            foreach (FcsDevice device in devices)
            {
                if(device == null) continue;

                if (device is AlterraHubDepotController controller && !controller.IsFull()) return false;
            }
            
            return true;
        }

        public bool IsOccupied => _assignedDrone != null;

        public List<Transform> GetPaths()
        {
            return _paths;
        }

        public Transform GetDockingPosition()
        {
            return _paths.Last();
        }

        /// <summary>The actual pad where a parked drone sits. GetEntryPoint()
        /// is _paths[0], the approach waypoint out at sea, not the dock.</summary>
        public Transform GetParkTransform()
        {
            if (_spawnPoint != null) return _spawnPoint.transform;
            if (_paths != null && _paths.Count > 0) return _paths[_paths.Count - 1];
            return GetEntryPoint();
        }

        void IDroneDestination.OpenDoors()
        {
            OpenDoors();
        }

        void IDroneDestination.CloseDoors()
        {
            CloseDoors();
        }

        public string GetBaseName()
        {
            string renamed = FcsPortNames.Get(UnitID);
            if (!string.IsNullOrWhiteSpace(renamed)) return renamed;

            string name = Manager?.GetBaseName();
            return string.IsNullOrWhiteSpace(name)
                ? FcsLocalization.Localize("AlterraHub Drone Port")
                : name;
        }

        public void Depart(DroneController droneController)
        {
            SetDockedDrone(null);
        }

        internal void ClearInbound()
        {
            _droneInbound = null;
        }

        public void Dock(DroneController droneController)
        {
            SetDockedDrone(droneController);
        }

        public Transform GetEntryPoint()
        {
            return _entryPoint == null ? null : _entryPoint?.transform;
        }

        public int GetPortID()
        {
            return _portID;
        }

        public void SetDockedDrone(DroneController drone)
        {
            _assignedDrone = drone;
        }

        public int SetPortID(int id)
        {
            return _portID = id;
        }

        public void Offload(DroneController drone)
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

        /// <summary>Maximum distance at which a depot still counts as "same base".</summary>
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

        internal bool HasDepot()
        {
            try
            {
                if (Manager?.GetDevices(Mod.AlterraHubDepotTabID)?.Any() ?? false) return true;
                // A depot built on a modded platform can belong to a different
                // manager than the port. Fall back to the global registry.
                return FCSAlterraHubService.PublicAPI
                    .GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID).Count > 0;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        public override void Awake()
        {
            base.Awake();

        }

        #region Unity Methods

        private void Start()
        {
            FCSAlterraHubService.PublicAPI.RegisterDevice(this, Mod.DronePortPadHubNewTabID, Mod.ModPackID);
        }

        private void OnEnable()
        {
            if (_runStartUpOnEnable)
            {
                if (!IsInitialized)
                {
                    Initialize();
                }

                if (_isFromSave)
                {
                    if (_savedData == null)
                    {
                        ReadySaveData();
                    }

                    _colorManager.LoadTemplate(_savedData.ColorTemplate);
                }

                _runStartUpOnEnable = false;
            }
        }

        #endregion

        public override void Initialize()
        {
            BaseTransform = transform;
            _stateHash = Animator.StringToHash("State");
            _animator = GetComponent<Animator>();

            // Player-built pads do not always carry the station hierarchy. A
            // missing path root / PortManager used to throw here and leave the
            // port half-initialized (its entry point stayed null).
            var pathRoot = GameObjectHelpers.FindGameObject(gameObject, "DronePort_DockingPaths");
            _paths = pathRoot != null
                ? pathRoot.GetChildrenT()?.ToList() ?? new List<Transform>()
                : new List<Transform>();
            if (_paths.Count > 0)
            {
                _entryPoint = _paths[0].gameObject;
            }

            _spawnPoint = GameObjectHelpers.FindGameObject(gameObject, "SpawnPoint");

            var doors = GameObjectHelpers.FindGameObjects(gameObject, "DockingPadDoor", SearchOption.StartsWith);
            if (doors != null && doors.Count() >= 2)
            {
                var door1 = doors.ElementAt(0).AddComponent<PortDoorController>();
                door1.OpenPosX = -1.25f;
                _doors.Add(door1);

                var door2 = doors.ElementAt(1).AddComponent<PortDoorController>();
                door2.OpenPosX = 1.25f;
                _doors.Add(door2);
            }

            try { CreateLadders(); }
            catch (Exception ex) { QuickLogger.Warning("Port ladders skipped: " + ex.Message); }

            if (_portManager == null)
            {
                _portManager = gameObject.GetComponentInParent<PortManager>();
                _portManager?.RegisterDronePort(this);
            }

            if (_colorManager == null)
            {
                _colorManager = gameObject.AddComponent<ColorManager>();
                _colorManager.Initialize(gameObject, AlterraHub.BasePrimaryCol,AlterraHub.BaseSecondaryCol,AlterraHub.BaseDecalsEmissiveController);
            }

            var antenna = GameObjectHelpers.FindGameObject(gameObject, "AntennaMeshController")?.AddComponent<MotorHandler>();
            antenna?.Initialize(30);

            try
            {
                MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.cyan);
                MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseSecondaryCol, gameObject, ColorList.GetColor(14));
            }
            catch (Exception ex) { QuickLogger.Warning("Port emission skipped: " + ex.Message); }

            IsInitialized = true;
        }

        public override bool ChangeBodyColor(ColorTemplate template)
        {
            return _colorManager.ChangeColor(template);
        }



#if SUBNAUTICA_STABLE
        public DroneController SpawnDrone()
        {
            var drone = Instantiate(FCSCompat.GetPrefabForTechType(Mod.AlterraTransportDroneTechType), _spawnPoint.transform.position, _spawnPoint.transform.rotation);
            _assignedDrone  = drone.GetComponent<DroneController>();
            return _assignedDrone;
        }
#endif

        public IEnumerator SpawnDrone(Action<DroneController> callback)
        {
            var task = CraftData.GetPrefabForTechTypeAsync(Mod.AlterraTransportDroneTechType, false);
            yield return task;

            var prefab = task.GetResult();
            _assignedDrone = prefab.GetComponent<DroneController>();
            callback?.Invoke(_assignedDrone);
        }


        internal void OpenDoors()
        {
            foreach (PortDoorController door in _doors)
            {
                door.Open();
            }
        }

        internal void CloseDoors()
        {
            foreach (PortDoorController door in _doors)
            {
                door.Close();
            }

            QuickLogger.Debug($"Closing {GetBaseName()} doors:");
        }
        
        private void CreateLadders()
        {
            if(!IsConstructed) return;
            var ladder = GameObjectHelpers.FindGameObject(gameObject, "Trigger_ladder01");
            if (ladder == null) return;
            var t01 = ladder.AddComponent<CinematicLadderController>();
            t01.Set(GameObjectHelpers.FindGameObject(gameObject, "lockingPoint").transform, "use_ladder", "rocketship_outLadder",3);
        }

        private void ReadySaveData()
        {
            QuickLogger.Debug("In OnProtoDeserialize");
            var prefabIdentifier = GetComponentInParent<PrefabIdentifier>() ?? GetComponent<PrefabIdentifier>();
            var id = prefabIdentifier?.Id ?? string.Empty;
            _savedData = Mod.GetAlterraDronePortSaveData(id);
        }

        public void Save(SaveData newSaveData, ProtobufSerializer serializer)
        {
            if (!IsInitialized
                || !IsConstructed) return;

            if (_savedData == null)
            {
                _savedData = new AlterraDronePortEntry();
            }

            _savedData.Id = GetPrefabID();

            QuickLogger.Debug($"Saving ID {_savedData.Id}", true);
            _savedData.ColorTemplate = _colorManager.SaveTemplate();
            _savedData.BaseId = BaseId;
            newSaveData.AlterraDronePortEntries.Add(_savedData);
        }

        public override void OnProtoDeserialize(ProtobufSerializer serializer)
        {
            QuickLogger.Debug("In OnProtoDeserialize");

            if (_savedData == null)
            {
                ReadySaveData();
            }

            _isFromSave = true;
        }

        public override void OnProtoSerialize(ProtobufSerializer serializer)
        {
            QuickLogger.Debug($"In OnProtoSerialize - Port controller");

            if (!Mod.IsSaving())
            {
                QuickLogger.Info($"Saving {GetPrefabID()}");
                Mod.Save();
                QuickLogger.Info($"Saved {GetPrefabID()}");
            }
        }

        public override void OnConstructedChanged(bool constructed)
        {
            IsConstructed = constructed;

            if (constructed)
            {
                if (isActiveAndEnabled)
                {
                    if (!IsInitialized)
                    {
                        Initialize();
                    }

                    IsInitialized = true;
                }
                else
                {
                    _runStartUpOnEnable = true;
                }
            }
        }

        public override bool CanDeconstruct(out string reason)
        {
            reason = string.Empty;

            if (_hasTransportInbound)
            {
                reason = FcsLocalization.Localize("Port has a transport inbound please wait until delivery is complete");
                return false;
            }



            return true;
        }

        public bool HasRoomFor(List<Vector2int> sizes)
        {
            int total = CountDepotSlots();
            if (total == 0)
            {
                // The port and the depot can sit under different managers
                // (freestanding port vs. base-attached depot), which used to
                // report DepotFull even with an empty depot on the same base.
                try
                {
                    foreach (var pair in FCSAlterraHubService.PublicAPI
                                 .GetRegisteredDevicesOfId(Mod.AlterraHubDepotTabID))
                    {
                        if (pair.Value is AlterraHubDepotController device)
                            total += device.GetFreeSlotsCount();
                    }
                }
                catch (System.Exception ex)
                {
                    QuickLogger.Debug("Global depot lookup failed: " + ex.Message);
                }
            }
            QuickLogger.Info("[FCS] Depot room check: free=" + total + ", needed=" + sizes.Count);
            return total >= sizes.Count;
        }

        private int CountDepotSlots()
        {
            int total = 0;
            try
            {
                if (Manager == null) return 0;
                foreach (FcsDevice fcsDevice in Manager.GetDevices(Mod.AlterraHubDepotTabID))
                {
                    if (fcsDevice is AlterraHubDepotController device)
                        total += device.GetFreeSlotsCount();
                }
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("Local depot lookup failed: " + ex.Message);
            }
            return total;
        }

        public string GetStatus()
        {
            return !HasDepot() ? FcsLocalization.Localize("Depot Not Built At Base") : FcsLocalization.Localize("Ready");
        }

        public string GetBaseID()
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
        }

        private int _lastRenameFrame = -1;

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
        }

        private void OnPortRenamed(string text)
        {
            if (string.IsNullOrWhiteSpace(text)) return;
            FcsPortNames.Set(UnitID, text);
            QuickLogger.Info("[FCS] Drone port renamed: " + UnitID + " -> " + text.Trim());
        }

        public IEnumerator PlayAndWaitForAnim(int valueToSet, string stateName, Action onCompleted)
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

            yield break;
        }

        public void PlayAnimationState(DronePortAnimation state, Action callBack)
        {
            switch (state)
            {
                case DronePortAnimation.None:
                    PlayAnimation(0, "IDLE", callBack);
                    CloseDoors();
                    break;
                case DronePortAnimation.Docking:
                    PlayAnimation(2, "Drone_Approaching", callBack);
                    OpenDoors();
                    break;
                case DronePortAnimation.Departing:
                    PlayAnimation(1, "Drone_Departing", callBack);
                    OpenDoors();
                    break;
                default:
                    PlayAnimation(0, "IDLE", callBack);
                    CloseDoors();
                    break;
            }
        }

        private void PlayAnimation(int value, string animationName, Action callBack)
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
        }

        public void SetInboundDrone(DroneController droneController)
        {
            _droneInbound = droneController;
        }
    }
}