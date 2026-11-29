using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FCS_AlterraHub.Buildables;
using FCS_AlterraHub.Configuration;
using FCS_AlterraHub.Helpers;
using FCS_AlterraHub.Managers;
using FCS_AlterraHub.Model;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem;
using FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono.DroneSystem.Interfaces;
using FCS_AlterraHub.Mods.FCSPDA.Mono;
using FCS_AlterraHub.Mods.FCSPDA.Mono.Dialogs;
using FCS_AlterraHub.Mods.FCSPDA.Mono.ScreenItems;
using FCS_AlterraHub.Mono;
using FCS_AlterraHub.Registration;
using FCS_AlterraHub.Systems;
using FCSCommon.Utilities;
using Story;
using UnityEngine;
#if SUBNAUTICA_STABLE
using Newtonsoft.Json;
#else
using Newtonsoft.Json;
#endif

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    internal class AlterraFabricatorStationController : MonoBehaviour
    {
        public static AlterraFabricatorStationController Main;
        private const int PowercellReq = 5;
        internal bool IsPowerOn => _generator != null && _generator.IsAllSlotsOccupied() && _isBaseOn;

        /// <summary>True once the player activated the station with a full generator.</summary>
        internal bool IsBaseOn => _isBaseOn;
        public Transform BaseTransform { get; set; }

        private void OnBecameVisible()
        {
            QuickLogger.Debug("Station is now visible", true);
        }

        private void OnBecameInvisible()
        {
            QuickLogger.Debug("Station is now invisible", true);
        }

        public void Offload(Dictionary<TechType, int> order, Action onOffloadCompleted)
        {
            onOffloadCompleted?.Invoke();
        }

        private Light[] _lights;
        private List<KeyPadAccessController> _keyPads = new();

        /// <summary>
        /// Set when the progress restore ran before the station parts existed.
        /// A repeating retry applies it once they do, instead of losing the
        /// player's power cells / door unlocks for the whole session.
        /// </summary>
        private bool _pendingProgressApply;

        /// <summary>
        /// True once the saved progress has actually been applied to this station
        /// instance. Until then the runtime state is not trustworthy (an empty
        /// generator is the *absence* of a restore, not the player removing the
        /// cells), so <see cref="Save"/> must not overwrite the stored lists.
        /// </summary>
        private bool _progressRestored;
        private List<SecurityScreenController> _screens = new();
        private GeneratorController _generator;
        private MotorHandler _motor;
        private AntennaController _antenna;

        private readonly GameObject[] _electList = new GameObject[6];
        private Dictionary<string, IDroneDestination> _ports = new();
        private Dictionary<string, Shipment> _pendingPurchase = new();
        private HashSet<DroneController> _drones = new();
        private string _st;
        private PortManager _portManager;
        private string _baseID;
        private Transform _warpTrans;
        private int MAXDRONECOUNT = 1;
        private float lodBias;
        private PingInstance _ping;
        private Shipment _currentOrder;
        private bool _gamePlaySettingsLoaded;
        private SecurityBoxTrigger _securityBoxTrigger;
        private SecurityGateController _securityGateController;
        private bool _completePendingOrder;
        private FCSGamePlaySettings _fcsGamePlaySettings;
        private bool _isBaseOn;
        private bool _placementApplied;
        private Vector3 _basePosition;
        private bool _basePositionCaptured;
        private int _beaconAttempts;
        private float _nextBeaconAttempt;
        private bool _updateProbeLogged;


        private void Update()
        {
            lodBias = QualitySettings.lodBias;
            TryApplyStationPlacement();
            TryCreateBeacon();
            EnsureProgressRestored();

            if (Time.unscaledTime >= _nextStateHealAt)
            {
                _nextStateHealAt = Time.unscaledTime + 2f;
                HealStationState();
            }
        }

        private float _nextStateHealAt;

        /// <summary>
        /// Re-applies the saved station state for as long as the session runs.
        /// <para>
        /// Every part of the station (keypads, electrical boxes, welded gate,
        /// generator slots, breaker) restores itself once during startup, in an
        /// order that depends on prefab loading. Missing one step - a coroutine that
        /// aborted, a component created late - used to leave the station in a
        /// half-restored state for the whole session (doors relocked, boxes "broken"
        /// again, no power). This sweep only ADDS missing state, it never undoes
        /// something the player just did, so it is safe to run repeatedly.
        /// </para>
        /// </summary>
        private void HealStationState()
        {
            try
            {
                if (_keyPads == null || _keyPads.Count < 5) return;
                if (_generator == null || _antenna == null) return;

                var settings = Mod.GamePlaySettings;

                if (settings.AlterraHubDepotDoors.KeyPad1) EnsurePad(1);
                if (settings.AlterraHubDepotDoors.KeyPad2) EnsurePad(2);
                if (settings.AlterraHubDepotDoors.KeyPad3) EnsurePad(3);
                if (settings.AlterraHubDepotDoors.KeyPad4)
                {
                    EnsurePad(4);
                    EnsurePad(5);
                }

                foreach (int id in settings.FixedPowerBoxes)
                {
                    _antenna.EnsureBoxFixed(id);
                }

                if (settings.AlterraHubDepotDoors.SecurityDoors >= 100 &&
                    _securityGateController != null &&
                    !_securityGateController.IsRepaired)
                {
                    _securityGateController.Unlock(true);
                }

                if (settings.AlterraHubDepotPowercellSlot.Count >= PowercellReq && settings.BreakerOn && !_isBaseOn)
                {
                    TurnOnBase();
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Debug("[FCS] Station state heal failed: " + ex.Message);
            }
        }

        private void EnsurePad(int padId)
        {
            var pad = _keyPads.FirstOrDefault(x => x != null && x.Id == padId);
            if (pad != null && !pad.IsUnlocked())
            {
                pad.UnlockImmediate();
            }
        }

        private float _nextProgressAttempt;
        private int _progressAttempts;
        private bool _startAbortLogged;

        /// <summary>
        /// Safety net for the station progress restore.
        /// <para>
        /// The Start coroutine builds the generator, antenna, doors, ports and
        /// blueprint boxes before it finally calls
        /// <see cref="OnGamePlaySettingsLoaded"/>. Any single missing bundle object
        /// aborts the coroutine silently, and the station then runs a whole session
        /// with an empty generator - no power cells, breaker open, unpowered. Update
        /// is proven to run, so restore from here as soon as the parts exist.
        /// </para>
        /// </summary>
        private void EnsureProgressRestored()
        {
            // Keep retrying while the restore is still partial (key pads not built
            // yet, generator not created, security gate missing, ...). Stops once
            // everything applied.
            if (_progressRestored && !_pendingProgressApply) return;

            // The Start coroutine can abort before it builds the security gate;
            // build it here so the welded entrance door gets its saved state back.
            if (_securityGateController == null)
            {
                try
                {
                    var gate = GameObjectHelpers.FindGameObject(gameObject, "AlterraHubFabStationSecurityGate");
                    if (gate != null)
                    {
                        _securityGateController = gate.GetComponent<SecurityGateController>() ??
                                                  gate.AddComponent<SecurityGateController>();
                        _securityGateController.Initialize();
                        QuickLogger.Info("[FCS] Security gate created by Update fallback");
                    }
                }
                catch (Exception ex)
                {
                    QuickLogger.Warning("[FCS] Security gate creation failed: " + ex.Message);
                }
            }

            if (_generator == null || _antenna == null) return;
            if (_progressAttempts >= 6) return;
            if (Time.unscaledTime < _nextProgressAttempt) return;

            _progressAttempts++;
            _nextProgressAttempt = Time.unscaledTime + 1.5f;
            OnGamePlaySettingsLoaded(Mod.GamePlaySettings);
        }

        private const int BeaconAttempts = 6;

        /// <summary>
        /// The beacon was only created at the very end of Start (after the world
        /// settle wait and the three blueprint box spawns). If any of that stalls -
        /// and on some loads it does - the station never gets a ping and the saved
        /// one stays as a nameless blue square. Update is proven to run, so retry
        /// from here until the ping carries the right type and label.
        /// </summary>
        private void TryCreateBeacon()
        {
            if (!_updateProbeLogged)
            {
                _updateProbeLogged = true;
                QuickLogger.Info("[FCS] Station Update running (active=" + gameObject.activeInHierarchy +
                                 ", ping=" + (_ping != null) + ")");
            }

            // The beacon is opt-out (visual-tuning.json -> HideStationBeacon).
            if (FcsVisualTuning.HideStationBeacon)
            {
                HideStationBeacon();
                _beaconAttempts = BeaconAttempts;
                return;
            }

            if (_beaconAttempts >= BeaconAttempts) return;
            if (Time.unscaledTime < _nextBeaconAttempt) return;

            if (_ping != null && Mod.AlterraHubStationPingType != PingType.None &&
                !(_ping.pingType != Mod.AlterraHubStationPingType) &&
                !string.IsNullOrEmpty(_ping.GetLabel()))
            {
                _beaconAttempts = BeaconAttempts;
                return;
            }

            _beaconAttempts++;
            _nextBeaconAttempt = Time.unscaledTime + 1.5f;
            CreateStationBeacon();
        }

        /// <summary>
        /// Keeps the station out of the HUD and the PDA ping manager. The ping is a
        /// component on this object, so it survives saves and has to be disabled on
        /// every load instead of just skipping its creation.
        /// </summary>
        internal void HideStationBeacon()
        {
            var ping = _ping ?? GetComponent<PingInstance>();
            if (ping == null) return;
            _ping = ping;
            if (ping.visible) ping.SetVisible(false);
            ping.displayPingInManager = false;
        }

        private void TryApplyStationPlacement()
        {
            if (_placementApplied) return;
            _placementApplied = true;
            ApplyStationPlacement(transform);
        }

        private System.Collections.IEnumerator LocalizeScreensWhenReady()
        {
            yield return null;
            int changed = FcsLocalization.LocalizeChildText(gameObject);
            if (changed > 0) QuickLogger.Info("[FCS] Localized " + changed + " station screen labels");
            int signs = FcsWorldSigns.Apply(gameObject);
            if (signs > 0) QuickLogger.Info("[FCS] Localized " + signs + " world-space door signs");
        }

        private void Awake()
        {
            QuickLogger.Debug("FCS Station Awake", true);

            if (Main != null && Main != this)
            {
                // DontDestroyOnLoad keeps the previous station alive when the
                // player loads a save from inside the game. The old code destroyed
                // THIS instance in that case, so the save-restored station never
                // ran Start and never re-applied settings.json: doors, electrical
                // boxes and keypads silently kept the previous session's state on
                // every reload. Drop the stale instance instead and let the fresh
                // one take over.
                bool stale = Main.gameObject.scene.name == "DontDestroyOnLoad" ||
                             Main.gameObject.scene != gameObject.scene;

                if (stale)
                {
                    QuickLogger.Info("[FCS] Replacing stale station instance after a save reload");
                    Destroy(Main.gameObject);
                }
                else
                {
                    // Duplicate instantiation inside the same scene (addressables
                    // preload hands out a second copy): keep the first one.
                    Destroy(gameObject);
                    return;
                }
            }

            Main = this;
            DontDestroyOnLoad(this);


            _warpTrans = GameObjectHelpers.FindGameObject(gameObject, "RespawnPoint").transform;
            BaseTransform = transform;
        }

        private void OnDestroy()
        {
            // The station can be removed at runtime (visual-tuning.json ->
            // DisableStationBuilding). Clear the singleton so every "Main != null"
            // check in the PDA and the devices stays correct afterwards.
            if (Main == this) Main = null;
            _ping = null;
        }


        /// <summary>
        /// The station is spawned once by CoordinatedSpawns and then persisted
        /// in the save. Fixing registration therefore never repairs an existing
        /// save's transform. Apply the authored placement here (after save data
        /// has been deserialized). These are fixed values now - the former
        /// Configurations/station-placement.json override is gone.
        /// </summary>
        private void ApplyStationPlacement(Transform target)
        {
            try
            {
                const float eulerX = 348.7f;
                const float eulerY = 326.24f;
                const float eulerZ = 43.68f;
                const float yOffset = 0f;
                const bool applyRotation = true;
                const bool applyPosition = false;

                if (!_basePositionCaptured)
                {
                    _basePosition = target.position;
                    _basePositionCaptured = true;
                }
                Vector3 beforePos = target.position;
                Quaternion beforeRot = target.rotation;

                if (applyRotation)
                {
                    target.rotation = Quaternion.Euler(eulerX, eulerY, eulerZ);
                }
                if (applyPosition)
                {
                    target.position = new Vector3(82.70f, -316.9f + yOffset, -1434.7f);
                }
                else if (Mathf.Abs(yOffset) > 0.001f)
                {
                    target.position = _basePosition + Vector3.up * yOffset;
                }

                QuickLogger.Info(string.Format(
                    "[FCS] Station placement: pos {0} -> {1}, rot {2} -> {3} (yOffset={4}, rot={5}, pos={6})",
                    beforePos, target.position, beforeRot.eulerAngles, target.rotation.eulerAngles,
                    yOffset, applyRotation, applyPosition));
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station placement failed: " + ex.Message);
            }
        }

        private IEnumerator Start()
        {
            QuickLogger.Info("[FCS] Station Start running");
            StartCoroutine(LocalizeScreensWhenReady());
            TryApplyStationPlacement();
#if SUBNAUTICA
            CreatePorts();

            _generator = GameObjectHelpers.FindGameObject(gameObject, "Anim_Generator")
                .AddComponent<GeneratorController>();

            _generator.Initialize(this);

            _antenna = GameObjectHelpers.FindGameObject(gameObject, "antenna_controller")
                .AddComponent<AntennaController>();
            _antenna.Initialize(this);
            _antenna.OnBoxFixedAction += index => { Destroy(_electList[index]); };

            var antennaDoorMesh = GameObjectHelpers.FindGameObject(gameObject, "LockedDoor02");
            var antennaDoor = GameObjectHelpers.FindGameObject(antennaDoorMesh, "anim_mesh_door")
                .AddComponent<DoorController>();
            antennaDoor.doorOpenMethod = StarshipDoor.OpenMethodEnum.Manual;

            var fabricatorDoorMesh = GameObjectHelpers.FindGameObject(gameObject, "LockedDoor01");
            var fabricatorDoor = GameObjectHelpers.FindGameObject(fabricatorDoorMesh, "anim_mesh_door")
                .AddComponent<DoorController>();
            fabricatorDoor.doorOpenMethod = StarshipDoor.OpenMethodEnum.Manual;

            var transportDoorMesh = GameObjectHelpers.FindGameObject(gameObject, "LockedDoor03");
            var transportDoor = GameObjectHelpers.FindGameObject(transportDoorMesh, "anim_mesh_door")
                .AddComponent<DoorController>();
            transportDoor.doorOpenMethod = StarshipDoor.OpenMethodEnum.Manual;
            transportDoor.ManualHoverText2 = FcsLocalization.Localize("No Power.Please check generator");


            var securityDoorMesh = GameObjectHelpers.FindGameObject(gameObject, "LockedDoor04");
            var securityDoor = GameObjectHelpers.FindGameObject(securityDoorMesh, "anim_mesh_door")
                .AddComponent<DoorController>();
            securityDoor.doorOpenMethod = StarshipDoor.OpenMethodEnum.Manual;
            securityDoor.ManualHoverText2 = "Access to security booth needed to unlock.";

            var antennaDialPad = GameObjectHelpers.FindGameObject(gameObject, "AntennaDialpad")
                .AddComponent<KeyPadAccessController>();
            antennaDialPad.Initialize("3491", antennaDoor, 2);
            _keyPads.Add(antennaDialPad);

            var fabrictorDialPad = GameObjectHelpers.FindGameObject(gameObject, "FabricationDialpad")
                .AddComponent<KeyPadAccessController>();
            fabrictorDialPad.Initialize("8964", fabricatorDoor, 1);
            _keyPads.Add(fabrictorDialPad);

            var transportDialPad = GameObjectHelpers.FindGameObject(gameObject, "TransportDialpad")
                .AddComponent<KeyPadAccessController>();
            transportDialPad.Initialize("4865", transportDoor, 3);
            _keyPads.Add(transportDialPad);

            var securityDialPad = GameObjectHelpers.FindGameObject(gameObject, "SecurityDialpad")
                .AddComponent<KeyPadAccessController>();
            securityDialPad.Initialize("####", securityDoor, 4);
            _keyPads.Add(securityDialPad);

            var securityDialPad2 = GameObjectHelpers.FindGameObject(gameObject, "SecurityDialpad_2")
                .AddComponent<KeyPadAccessController>();
            securityDialPad2.Initialize("####", securityDoor, 5);
            _keyPads.Add(securityDialPad2);

            _motor = GameObjectHelpers.FindGameObject(gameObject, "AlternatorMotor").AddComponent<MotorHandler>();
            _motor.Initialize(100);
            _motor.StopMotor();

            FindScreens();

            FindLights();

            //ToggleIsKinematic(); Disabled for dev use only

            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.red);
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.red);
            MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, FcsVisualTuning.GlowStrength);
            MaterialHelpers.ChangeSpecSettings(AlterraHub.BaseDecalsExterior, AlterraHub.TBaseSpec, gameObject, 2.61f,
                8f);
            MaterialHelpers.ChangeMaterialColor(AlterraHub.BaseSecondaryCol, gameObject, Color.gray);
            FindPortManager();

            // The security gate (the welded door right behind the entrance) must be
            // created before the progress restore, otherwise
            // `_securityGateController.LoadSave()` is skipped and the gate stays at
            // health 0 and locked for the whole session - you could not weld it and
            // could not open it. It used to live after the async blueprint-box
            // spawns; creating it here is synchronous and has no dependencies.
            _securityGateController = GameObjectHelpers.FindGameObject(gameObject, "AlterraHubFabStationSecurityGate")
                .AddComponent<SecurityGateController>();
            _securityGateController.Initialize();

            // Restore the player's progress BEFORE the first yield. Everything the
            // restore needs (key pads, generator, antenna, screens, lights, motor)
            // exists by now, while the blueprint-box spawning below waits for the
            // world to settle and then for async prefab loads - and a prefab that
            // fails to load there leaves the coroutine suspended forever, which is
            // exactly how the station ended up running without power cells.
            OnGamePlaySettingsLoaded(Mod.GamePlaySettings);

            var bp1Pos = GameObjectHelpers.FindGameObject(gameObject, "_BlueprintBoxPnt1_");
            var bp2Pos = GameObjectHelpers.FindGameObject(gameObject, "_BlueprintBoxPnt2_");
            var bp3Pos = GameObjectHelpers.FindGameObject(gameObject, "_BlueprintBoxPnt3_");

            // The blueprint boxes are LargeWorldEntities. Spawning them before the
            // world has settled makes CellManager.RegisterGlobalEntity throw (its
            // cell manager does not exist yet), which spammed NREs on every load.
            // Bounded: the streamer is torn down and rebuilt during a load, so an
            // unbounded wait parked this coroutine forever and the three blueprint
            // boxes (the scanner chips inside the station) were never spawned.
            float settleDeadline = Time.realtimeSinceStartup + 30f;
            while (LargeWorldStreamer.main == null || !LargeWorldStreamer.main.IsWorldSettled())
            {
                if (Time.realtimeSinceStartup > settleDeadline)
                {
                    QuickLogger.Warning("[FCS] World still not settled after 30s - spawning blueprint boxes anyway");
                    break;
                }

                yield return null;
            }

            QuickLogger.Info("[FCS] Spawning blueprint boxes (streamer=" +
                             (LargeWorldStreamer.main != null) + ")");

#if SUBNAUTICA_STABLE
            GameObject dataBox1 = ShouldSpawnDataBox(1, bp1Pos.transform.position)
                ? SpawnHelper.SpawnTechType(Mod.FCSDataBoxTechType, bp1Pos.transform.position,
                    bp1Pos.transform.rotation, true, false)
                : null;
#else
            var task1 = new TaskResult<GameObject>();
            yield return SpawnHelper.SpawnTechTypeAsync(Mod.FCSDataBoxTechType, bp1Pos.transform.position,
                bp1Pos.transform.rotation,
                true, task1);
            var dataBox1 = task1.Get();
#endif

            if (dataBox1 != null)
            {
                CreateBluePrintHandTarget(dataBox1.GetComponent<BlueprintHandTarget>(), dataBox1,
                    Mod.AlterraHubDepotTechType, 1);
            }

#if SUBNAUTICA_STABLE
            GameObject dataBox2 = ShouldSpawnDataBox(2, bp2Pos.transform.position)
                ? SpawnHelper.SpawnTechType(Mod.FCSDataBoxTechType, bp2Pos.transform.position,
                    bp2Pos.transform.rotation, true, false)
                : null;
#else
            var task2 = new TaskResult<GameObject>();
            yield return SpawnHelper.SpawnTechTypeAsync(Mod.FCSDataBoxTechType, bp2Pos.transform.position,
                bp2Pos.transform.rotation, true, task2);
            var dataBox2 = task2.Get();
#endif
            if (dataBox2 != null)
            {
                CreateBluePrintHandTarget(dataBox2.GetComponent<BlueprintHandTarget>(), dataBox2,
                    Mod.OreConsumerTechType, 2);
            }

#if SUBNAUTICA_STABLE
            GameObject dataBox3 = ShouldSpawnDataBox(3, bp3Pos.transform.position)
                ? SpawnHelper.SpawnTechType(Mod.FCSDataBoxTechType, bp3Pos.transform.position,
                    bp3Pos.transform.rotation, true, false)
                : null;
#else
            var task3 = new TaskResult<GameObject>();
            yield return SpawnHelper.SpawnTechTypeAsync(Mod.FCSDataBoxTechType, bp3Pos.transform.position,
                bp3Pos.transform.rotation, true, task3);
            var dataBox3 = task3.Get();
#endif
            if (dataBox3 != null)
            {
                CreateBluePrintHandTarget(dataBox3.GetComponent<BlueprintHandTarget>(), dataBox3,
                    Mod.DronePortPadHubNewTechType, 3);
            }

            // The security gate is already created before the progress restore (see
            // FindPortManager above), so nothing to build here.

            // The depth suffix was noise in the ping list; the station depth is
            // already obvious from the map.
            CreateStationBeacon();
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.red);

            // Progress was already applied earlier in this coroutine (before the
            // world-settle wait). Applying it a second time re-ran every restore
            // step, which toggled the keypad panels and re-locked / re-unlocked
            // doors depending on the order - the source of the "state resets on
            // reload" reports.
            InvokeRepeating(nameof(CheckIfSecurityDoorCanUnlock), 1f, 1f);
            InvokeRepeating(nameof(TryApplyPendingProgress), 1f, 1f);
#endif

            if(!GameModeUtils.RequiresPower())
            {
                Main.CompleteStation();
                if (!CardSystem.main.HasBeenRegistered())
                {
                    CardSystem.main.CreateUserAccount("Ryley Robinson", "RyleyRobinson4546B", "planet4546B", "4546", 0);
                }
            }

            yield break;
        }

        /// <summary>
        /// The blueprint boxes are real global entities now, so a reload restores
        /// the saved ones. Start spawns them unconditionally (the original did too),
        /// which would add another set on every load - skip the spawn when a box of
        /// the same tech type already sits at the anchor.
        /// </summary>
        private static bool DataBoxExistsAt(Vector3 position)
        {
            try
            {
                var tags = Resources.FindObjectsOfTypeAll<TechTag>();
                for (int i = 0; i < tags.Length; i++)
                {
                    var tag = tags[i];
                    if (tag == null || tag.type != Mod.FCSDataBoxTechType) continue;
                    var box = tag.gameObject;
                    if (box == null || !box.scene.IsValid()) continue;
                    if ((box.transform.position - position).sqrMagnitude <= 4f) return true;
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Debug("[FCS] Blueprint box proximity check failed: " + ex.Message);
            }

            return false;
        }

        private void CreateStationBeacon()
        {
            if (FcsVisualTuning.HideStationBeacon)
            {
                HideStationBeacon();
                return;
            }

            try
            {
                var ping = WorldHelpers.CreateBeacon(gameObject, Mod.AlterraHubStationPingType,
                    FcsPingRepair.StationLabel);
                if (ping != null)
                {
                    _ping = ping;
                    QuickLogger.Info("[FCS] Station beacon ensured: " + ping.pingType + " / '" +
                                     ping.GetLabel() + "' visible=" + ping.visible);
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station beacon failed: " + ex.Message);
            }
        }

        /// <summary>
        /// Retries a deferred progress restore once the generator / antenna / key
        /// pads exist, then stops itself.
        /// </summary>
        private void TryApplyPendingProgress()
        {
            if (!_pendingProgressApply) return;
            if (_keyPads == null || _generator == null || _antenna == null) return;

            CancelInvoke(nameof(TryApplyPendingProgress));
            QuickLogger.Info("[FCS] Retrying deferred station progress restore");
            OnGamePlaySettingsLoaded(Mod.GamePlaySettings);
        }

        private void CheckIfSecurityDoorCanUnlock()
        {
            // The trigger used to be created only from SecurityScreenController,
            // so a failed UI screen silently left it null and the entrance gate
            // could never unlock. Create it here too - this check runs every
            // second and does not depend on any UI.
            if (_securityBoxTrigger == null)
            {
                GetSecurityBoxTrigger();
            }

            if (!IsPowerOn)
            {
                ReportSecurityGateState();
                return;
            }

            // The trigger lives on a prefab child that some builds leave inactive
            // (the security screen hides it while unpowered), which means
            // OnTriggerStay never fires and the gate stays locked forever. Fall
            // back to a proximity check when the trigger is not live.
            bool near;
            if (_securityBoxTrigger != null && _securityBoxTrigger.gameObject.activeInHierarchy)
            {
                near = _securityBoxTrigger.IsPlayerInRange;
            }
            else
            {
                var player = Player.main;
                near = player != null &&
                       (player.transform.position - transform.position).sqrMagnitude < 400f;
            }

            if (!near) return;

            UnlockSecurityDoors();
        }

        private bool _securityStateLogged;

        /// <summary>Logs once why the entrance gate stays shut, for diagnostics.</summary>
        private void ReportSecurityGateState()
        {
            if (_securityStateLogged) return;
            _securityStateLogged = true;
            QuickLogger.Info("[FCS] Gate blocked: generator=" + (_generator != null) +
                             " slotsOccupied=" + (_generator != null && _generator.IsAllSlotsOccupied()) +
                             " baseOn=" + _isBaseOn +
                             " keyPads=" + (_keyPads?.Count ?? -1));
        }

        /// <summary>
        /// Repairs and unlocks the welded entrance gate. Called when every
        /// electrical box is fixed (the gate is part of the same powered section).
        /// </summary>
        internal void UnlockSecurityGateFromBoxes()
        {
            if (_securityGateController == null) return;
            if (_securityGateController.IsRepaired) return;

            _securityGateController.Unlock(true);
            QuickLogger.Info("[FCS] Security gate repaired and unlocked (all electrical boxes fixed)");
        }

        private void UnlockSecurityDoors()
        {
            if (_keyPads == null || _keyPads.Count < 5) return;

            if (!_keyPads[3].IsUnlocked() || !_keyPads[4].IsUnlocked())
            {
                _keyPads[3].Unlock();
                _keyPads[3].ForceOpen();
                _keyPads[4].Unlock();
                _keyPads[4].ForceOpen();
                CancelInvoke(nameof(CheckIfSecurityDoorCanUnlock));
            }
        }

        internal SecurityBoxTrigger GetSecurityBoxTrigger()
        {
            if (_securityBoxTrigger == null)
            {
                var triggerObject = GameObjectHelpers.FindGameObject(gameObject, "SecurityBoxTrigger");
                if (triggerObject == null)
                {
                    QuickLogger.Warning("[FCS] SecurityBoxTrigger object missing - entrance gate cannot unlock");
                    return null;
                }
                _securityBoxTrigger = triggerObject.EnsureComponent<SecurityBoxTrigger>();
            }

            return _securityBoxTrigger;
        }

        /// <summary>
        /// A box is re-spawned only when the player has not opened it yet and this
        /// session has not already created one at that anchor.
        /// </summary>
        private static bool ShouldSpawnDataBox(int index, Vector3 position)
        {
            if (Mod.GamePlaySettings.CollectedDataBoxes.Contains(index)) return false;
            return !DataBoxExistsAt(position);
        }

        private static void MarkDataBoxCollected(int index)
        {
            try
            {
                if (Mod.GamePlaySettings.CollectedDataBoxes.Add(index))
                {
                    Mod.SaveGamePlaySettings();
                    QuickLogger.Info("[FCS] Blueprint box collected: " + index);
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Data box record failed: " + ex.Message);
            }
        }

        private static void CreateBluePrintHandTarget(BlueprintHandTarget dataBox, GameObject go,
            TechType unlockTechType, int boxIndex)
        {
            dataBox.animator = go.GetComponent<Animator>();
            dataBox.animParam = "databox_take";
            dataBox.viewAnimParam = "databox_lookat";
            dataBox.unlockTechType = unlockTechType;
            dataBox.useSound = QPatch.BoxOpenSoundAsset;
            dataBox.disableGameObject = GameObjectHelpers.FindGameObject(go, "BLUEPRINT_DATA_DISC");
            dataBox.inspectPrefab = AlterraHub.BluePrintDataDiscPrefab;
            dataBox.onUseGoal = new StoryGoal(string.Empty, Story.GoalType.PDA, 0);
            dataBox.unlockTechType = unlockTechType;

            var genericHandTarget = go.GetComponent<GenericHandTarget>();
            genericHandTarget.onHandHover.AddListener(_ => dataBox.HoverBlueprint());
            genericHandTarget.onHandClick.AddListener(_ =>
            {
                MarkDataBoxCollected(boxIndex);
                UnlockDataBox(dataBox, go, unlockTechType);
            });
        }

        /// <summary>
        /// Vanilla BlueprintHandTarget.UnlockBlueprint depends on a StoryGoal and an
        /// inspect prefab that only exist for the authored databoxes, so clicking a
        /// runtime-spawned box did nothing. Unlock the blueprint directly and play
        /// the databox animation ourselves.
        /// </summary>
        private static void UnlockDataBox(BlueprintHandTarget dataBox, GameObject go, TechType unlockTechType)
        {
            try
            {
                if (!KnownTech.Contains(unlockTechType))
                {
                    KnownTech.Add(unlockTechType, true);
                }

                if (dataBox.animator != null && !string.IsNullOrEmpty(dataBox.animParam))
                {
                    dataBox.animator.SetTrigger(dataBox.animParam);
                }

                if (dataBox.useSound != null)
                {
                    FMODUWE.PlayOneShot(dataBox.useSound, go.transform.position);
                }

                if (dataBox.disableGameObject != null)
                {
                    dataBox.disableGameObject.SetActive(false);
                }

                UnityEngine.Object.Destroy(go, 1.2f);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Data box unlock failed: " + ex.Message);
            }
        }

        private void FindScreens()
        {
            var screensObject = GameObjectHelpers.FindGameObject(gameObject, "SecurityComputers");
            if (screensObject == null)
            {
                QuickLogger.Warning("[FCS] SecurityComputers object missing - station screens skipped");
                return;
            }
            foreach (Transform screen in screensObject.transform)
            {
                var securityScreenController = screen.gameObject.AddComponent<SecurityScreenController>();
                securityScreenController.Initialize(this);
                _screens.Add(securityScreenController);
            }
        }

        private void FindLights()
        {
            _lights = gameObject.GetComponentsInChildren<Light>();
            foreach (Light light in _lights)
            {
                var tracker = light.gameObject.AddComponent<PlayerDistanceTracker>();

                var manager = light.gameObject.EnsureComponent<LightManager>();
                manager.DistanceTracker = tracker;
                manager.Light = light;
            }
        }

        internal void UpdateBeaconState(bool value, int colorIndex = 0)
        {
            if (_ping == null)
            {
                _ping = gameObject?.GetComponentInChildren<PingInstance>();
            }


            QuickLogger.Debug($"Update Beacon State. Is not null Check: {_ping != null}", true);

            if (_ping != null)
            {
                if (FcsVisualTuning.HideStationBeacon)
                {
                    HideStationBeacon();
                    return;
                }

                _ping.SetVisible(value);
                _ping.SetColor(colorIndex);
            }
        }

        private void ApplyDoorProgress(FCSGamePlaySettings settings)
        {
            // Match pads by their station id, not by list index. The list is built in
            // prefab order (0=antenna/id2, 1=manufacturing/id1, 2=transport/id3,
            // 3=security/id4, 4=security/id5), so indexing straight into it mapped
            // KeyPad1 and KeyPad2 onto each other's door.
            SetPadState(1, settings.AlterraHubDepotDoors.KeyPad1);
            SetPadState(2, settings.AlterraHubDepotDoors.KeyPad2);
            SetPadState(3, settings.AlterraHubDepotDoors.KeyPad3);
            SetPadState(4, settings.AlterraHubDepotDoors.KeyPad4);
            SetPadState(5, settings.AlterraHubDepotDoors.KeyPad4);
        }

        private void SetPadState(int padId, bool unlocked)
        {
            if (!unlocked) return;

            var pad = _keyPads != null ? _keyPads.FirstOrDefault(x => x != null && x.Id == padId) : null;
            if (pad == null)
            {
                QuickLogger.Warning("[FCS] Key pad " + padId + " not found - door unlock skipped");
                return;
            }

            pad.UnlockImmediate();
        }

        private bool PadUnlocked(int padId)
        {
            var pad = _keyPads != null ? _keyPads.FirstOrDefault(x => x != null && x.Id == padId) : null;
            return pad != null && pad.IsUnlocked();
        }

        private void OnGamePlaySettingsLoaded(FCSGamePlaySettings settings)
        {
            // Called from the Start coroutine, from the deferred retry and from the
            // Update safety net - once everything is applied this is a no-op.
            if (_progressRestored && !_pendingProgressApply) return;

            // The station is instantiated after Player.Awake, and the settings file
            // used to be read from a path that did not contain this slot yet, so an
            // empty object could still be sitting in memory here. Try once more
            // before concluding the player has no progress.
            if (Mod.GamePlaySettingsState != Mod.SettingsFileState.Loaded &&
                Mod.GamePlaySettingsState != Mod.SettingsFileState.Missing)
            {
                Mod.LoadGamePlaySettings(true);
                settings = Mod.GamePlaySettings;
            }

            _fcsGamePlaySettings = settings;
            QuickLogger.Info($"[FCS] Applying station progress: breaker={settings.BreakerOn} " +
                             $"pda={settings.IsPDAUnlocked} " +
                             $"powercells={settings.AlterraHubDepotPowercellSlot?.Count ?? 0} " +
                             $"fixedBoxes={settings.FixedPowerBoxes?.Count ?? 0}");

            // Every part is restored independently. The old code bailed out of the
            // whole restore when any single component was missing, which left the
            // generator empty and the station unpowered for the entire session.
            bool partial = false;

            if (_keyPads != null && _keyPads.Count >= 5)
            {
                try
                {
                    ApplyDoorProgress(settings);
                }
                catch (Exception ex)
                {
                    partial = true;
                    QuickLogger.Warning("[FCS] Door progress restore failed: " + ex.Message);
                }
            }
            else
            {
                partial = true;
                QuickLogger.Warning("[FCS] Key pads not ready (" + (_keyPads?.Count ?? 0) +
                                    ") - door progress deferred");
            }

            if (_generator != null)
            {
                try
                {
                    _generator.LoadSave();
                }
                catch (Exception ex)
                {
                    partial = true;
                    QuickLogger.Warning("[FCS] Generator restore failed: " + ex.Message);
                }
            }
            else
            {
                partial = true;
            }

            if (_antenna != null)
            {
                try
                {
                    _antenna.LoadSave();
                }
                catch (Exception ex)
                {
                    partial = true;
                    QuickLogger.Warning("[FCS] Antenna restore failed: " + ex.Message);
                }
            }
            else
            {
                partial = true;
            }

            if (_securityGateController != null)
            {
                try
                {
                    _securityGateController.LoadSave();
                }
                catch (Exception ex)
                {
                    partial = true;
                    QuickLogger.Warning("[FCS] Security gate restore failed: " + ex.Message);
                }
            }
            else
            {
                // Retry from Update once the gate exists - skipping this silently is
                // what left the welded entrance door un-repairable and un-openable.
                partial = true;
                QuickLogger.Warning("[FCS] Security gate not ready - gate restore deferred");
            }

            if (Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Count >= PowercellReq &&
                Mod.GamePlaySettings.BreakerOn)
            {
                TurnOnBase();
            }

            _pendingProgressApply = partial;
            // The generator is what matters for "the station has power": once its
            // cells are restored the runtime state is authoritative for saving.
            _progressRestored = _generator != null;

            _currentOrder = settings.CurrentOrder;

            // The restore now runs earlier (before the coroutine's first yield), so
            // the FCS PDA may not exist yet. Shipments are rebuilt from the save on
            // the next load either way, so a missing PDA must not throw here.
            if (FCSPDAController.Main != null && !string.IsNullOrWhiteSpace(_currentOrder?.OrderNumber))
            {
                FCSPDAController.Main.AddShipment(_currentOrder);
                _completePendingOrder = true;
            }

            _pendingPurchase = ConvertPendingPurchase(settings.PendingPurchases) ?? _pendingPurchase;

            if (FCSPDAController.Main != null && _pendingPurchase != null)
            {
                foreach (KeyValuePair<string, Shipment> shipment in _pendingPurchase)
                {
                    FCSPDAController.Main.AddShipment(shipment.Value);
                }
            }

            UpdateBeaconState(settings.FabStationBeaconVisible, settings.FabStationBeaconColorIndex);

            InvokeRepeating(nameof(TryShip), 1f, 1f);

            _gamePlaySettingsLoaded = true;


            if (DetermineIfUnlocked())
            {
                //KnownTech.Add(FCSAlterraHubService.PublicAPI.FcsUnlockTechType);
            }

            Mod.GamePlaySettings.IsStationSpawned = true;
        }



        private Dictionary<string, Shipment> ConvertPendingPurchase(Dictionary<string, Shipment> pendingPurchases)
        {
            if (pendingPurchases == null) return null;

            var result = new Dictionary<string, Shipment>();

            foreach (var purchase in pendingPurchases)
            {
                var station = FCSAlterraHubService.PublicAPI.FindDeviceWithPreFabID(purchase.Value.PortPrefabID);
                result.Add(purchase.Key, new Shipment
                {
                    PortPrefabID = purchase.Value.PortPrefabID,
                    Port = (AlterraDronePortController)station.Value,
                    CartItems = purchase.Value.CartItems.ToList(),
                    OrderNumber = purchase.Key
                });
            }

            return result;
        }

        private void TurnOnLights()
        {
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.cyan);
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseLightsEmissiveController, gameObject, Color.white);

            if (_lights == null) return;

            foreach (Light light in _lights)
            {
                light.color = Color.white;
            }
        }

        internal void AddPowercell(string slot)
        {
            if (IsPowerOn) return;
            Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Add(slot);
        }

        internal void TurnOnBase()
        {
            TurnOnLights();
            TurnOnScreens();
            TurnOnKeyPads();

            // Deliberately no auto-unlock of the transport door here. Powering the
            // station used to open a door the player had never entered a code for,
            // which both skipped gameplay and made the keypad look broken.

            _motor?.StartMotor();
            _isBaseOn = true;
        }

        private void TurnOnKeyPads()
        {
            foreach (KeyPadAccessController controller in _keyPads)
            {
                // A door the player already unlocked must keep showing the lock
                // icon; lighting every keypad again made solved doors look locked.
                if (controller.IsUnlocked())
                {
                    controller.UnlockImmediate();
                }
                else
                {
                    controller.TurnOn();
                }
            }
        }

        private void TurnOnScreens()
        {
            if (_screens == null) return;

            foreach (SecurityScreenController screen in _screens)
            {
                screen?.TurnOn();
            }
        }

        public void PendAPurchase(AlterraDronePortController port, CartDropDownHandler cartItem)
        {
            PendAPurchase(port, cartItem.Save().ToList());
        }

        public void PendAPurchase(AlterraDronePortController port, List<CartItemSaveData> cartItem)
        {
            var orderNumber = Guid.NewGuid().ToString("n").Substring(0, 8);
            var shipment = new Shipment
            {
                CartItems = cartItem,
                OrderNumber = orderNumber,
                Port = port,
                PortPrefabID = port.GetPrefabID()
            };
            _pendingPurchase.Add(orderNumber, shipment);

            FCSPDAController.Main.AddShipment(shipment);

            SavePendingPurchase();
        }

        private void SavePendingPurchase()
        {
            Mod.GamePlaySettings.PendingPurchases = _pendingPurchase;
        }

        internal IDroneDestination GetAssignedPort(string prefabID)
        {
            return Mod.GamePlaySettings.DronePortAssigns.ContainsKey(prefabID)
                ? _ports.ElementAt(Mod.GamePlaySettings.DronePortAssigns[prefabID]).Value
                : null;
        }

        public void TryShip()
        {
            SpawnMissingDrones();

            if (_completePendingOrder && _drones.Any())
            {
                _drones.ElementAt(0).LoadData();
                _completePendingOrder = false;
            }


            if (!LargeWorldStreamer.main.IsWorldSettled() || _pendingPurchase.Count <= 0) return;

            for (int i = _pendingPurchase.Count - 1; i >= 0; i--)
            {
                if (_drones.Count <= 0)
                {
                    ResetDrones();
                }

                foreach (DroneController drone in _drones)
                {
                    var purchase = _pendingPurchase.ElementAt(i);
                    if (purchase.Key is null)
                    {
                        foreach (CartItemSaveData cartItemSaveData in purchase.Value.CartItems)
                        {
                            cartItemSaveData.Refund();
                        }

                        _pendingPurchase.Remove(purchase.Key);
                        return;
                    }

                    if (drone is null)
                    {
                        SpawnMissingDrones(true);
                        continue;
                    }

                    if (!drone.AvailableForTransport()) continue;

                    if (drone.ShipOrder(purchase.Value.Port))
                    {
                        _currentOrder = purchase.Value;
                        _pendingPurchase.Remove(purchase.Key);

                        VoiceNotificationSystem.main.ShowSubtitle($"{AlterraHub.OrderBeingShipped()} {purchase.Value.Port.GetBaseName()}"); 

                        Mod.GamePlaySettings.CurrentOrder = _currentOrder;
                    }

                    if (_pendingPurchase.Count <= 0) break;
                }
            }

            SavePendingPurchase();
        }

        private void SpawnMissingDrones(bool clearDrones = false)
        {
            if (!_gamePlaySettingsLoaded)
            {
                return;
            }

            if (clearDrones)
            {
                ResetDrones();
                _drones?.Clear();
                _drones ??= new HashSet<DroneController>();
            }


            if (_drones.Count < MAXDRONECOUNT)
            {
                if (!Mod.GamePlaySettings.TransDroneSpawned)
                {
                    if (MAXDRONECOUNT > _ports.Count)
                    {
                        MAXDRONECOUNT = _ports.Count;
                    }

                    for (int i = 0; i < MAXDRONECOUNT; i++)
                    {
#if SUBNAUTICA_STABLE
                        var drone = _ports.ElementAt(i).Value.SpawnDrone();
                        _drones.Add(drone);
                        drone.LoadData();
#else
                        _ports.ElementAt(i).Value.SpawnDrone(drone =>
                        {
                            _drones.Add(drone);
                            drone.LoadData();
                        });
#endif
                    }
                }
                else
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
                }
            }
        }

        internal void ResetDrones()
        {
            var drones = GameObject.FindObjectsOfType<DroneController>();

            foreach (DroneController controller in drones)
            {
                DestroyImmediate(controller.gameObject);
            }

            ClearDronesList();

            foreach (KeyValuePair<string, Shipment> shipment in _pendingPurchase)
            {
                FCSPDAController.Main.RemoveShipment(shipment.Value);
                foreach (CartItemSaveData cartItem in shipment.Value.CartItems)
                {
                    cartItem.Refund();
                }
            }
            
            Mod.GamePlaySettings.TransDroneSpawned = false; 

            SpawnMissingDrones();
        }

        internal void ClearShipmentData()
        {
            _pendingPurchase.Clear();

            if (_currentOrder != null)
            {
                foreach (CartItemSaveData cartItem in _currentOrder.CartItems)
                {
                    cartItem.Refund();
                }
                FCSPDAController.Main.RemoveShipment(_currentOrder);
                _currentOrder = new Shipment();
            }


            Mod.GamePlaySettings.CurrentOrder = null;
            Mod.GamePlaySettings.PendingPurchases = new Dictionary<string, Shipment>();
        }

        private void ClearDronesList()
        {
            _drones ??= new HashSet<DroneController>();
            _drones.Clear();
        }

        public IEnumerable<AlterraTransportDroneEntry> SaveDrones()
        {
            var drones = GameObject.FindObjectsOfType<DroneController>();

            foreach (DroneController drone in drones)
            {
                yield return drone.Save();
            }
        }

        public bool IsStationPort(string dockedPort)
        {
            if (string.IsNullOrWhiteSpace(dockedPort)) return false;

            foreach (var port in _ports)
            {
                if (port.Value.GetPrefabID().Equals(dockedPort))
                {
                    return true;
                }
            }

            return false;
        }

        public bool IsStationBaseID(string dockedPort)
        {
            
            return _portManager.GetBaseID().Equals(dockedPort);
        }

        public bool IsStationPort(IDroneDestination dockedPort)
        {
           return IsStationPort(dockedPort.GetPrefabID());
        }

        public IDroneDestination FindPort(int port)
        {
            if (_portManager == null)
            {
                FindPortManager();
            }

            CreatePorts();

            return _portManager.FindPort(port);
        }

        private void CreatePorts()
        {
            if (_ports?.Count > 0) return;
            var ports = GameObjectHelpers.FindGameObjects(gameObject, "DronePortPad_HubWreck", SearchOption.StartsWith)
                .ToArray();
            for (int i = 0; i < 1; i++) // forcing to only make one port
            {
                var portController = ports.ElementAt(i).AddComponent<AlterraDronePortController>();
                portController.SetPortID(i);
                _ports.Add($"Port_{i}", portController);
                portController.Initialize();
            }
        }

        private void FindPortManager()
        {
            if (_portManager == null)
            {
                _portManager = gameObject.GetComponent<PortManager>();
            }
        }

        public string GetPrefabId()
        {
            if (string.IsNullOrWhiteSpace(_baseID))
            {
                _baseID = gameObject.GetComponent<PrefabIdentifier>()?.Id;
            }


            return _baseID;
        }

        public void OnConsoleCommand_warp()
        {
            Player.main.SetPosition(_warpTrans.position);
            Player.main.OnPlayerPositionCheat();
        }

        public Shipment GetCurrentOrder()
        {
            return _currentOrder;
        }

        public AlterraDronePortController GetOpenPort()
        {
            return _portManager?.GetOpenPort();
        }

        /// <summary>
        /// The station's own built-in drone port. GetOpenPort() may hand back a
        /// player-built pad that is nowhere near the station, so idle drones
        /// must always be seated on this one.
        /// </summary>
        public AlterraDronePortController GetStationPort()
        {
            if (_ports == null || _ports.Count == 0) return null;
            var ports = _ports.Values.OfType<AlterraDronePortController>().ToList();
            return ports.FirstOrDefault(p => p.GetEntryPoint() != null)
                   ?? ports.FirstOrDefault();
        }

        public void ClearCurrentOrder()
        {
            FCSPDAController.Main.RemoveShipment(_currentOrder);
            _currentOrder = new Shipment();
            Mod.GamePlaySettings.CurrentOrder = new Shipment();
        }

        public void CancelOrder(Shipment pendingOrder)
        {
            if (_pendingPurchase.ContainsKey(pendingOrder.OrderNumber))
            {
                _pendingPurchase.Remove(pendingOrder.OrderNumber);
            }
        }

        public float GetOrderCompletionPercentage(string orderNumber)
        {
            if (string.IsNullOrWhiteSpace(_currentOrder.OrderNumber)) return 0f;
            return _currentOrder.OrderNumber.Equals(orderNumber) ? _drones.ElementAt(0).GetCompletionPercentage() : 0f;
        }

        public bool IsCurrentOrder(string orderNumber)
        {

            if (_currentOrder == null ||string.IsNullOrWhiteSpace(_currentOrder?.OrderNumber) || string.IsNullOrWhiteSpace(orderNumber))
                return false;
            return _currentOrder.OrderNumber.Equals(orderNumber);
        }

        public PingInstance GetPing()
        {
            // _ping is only filled by UpdateBeaconState; if the Start coroutine was
            // interrupted (or the beacon has not been created yet) Save() used to
            // throw a NullReferenceException and abort the whole FCS save.
            if (_ping == null)
            {
                _ping = gameObject != null ? gameObject.GetComponentInChildren<PingInstance>(true) : null;
            }

            return _ping;
        }

        public void Save()
        {
            QuickLogger.Info("[FCS] Saving station snapshot");

            // Everything below is filled by the Start coroutine. If any part failed
            // to initialise, saving must not throw: that used to abort the whole FCS
            // save file (and with it every other device's data).
            try
            {
                var ping = GetPing();
                if (ping != null)
                {
                    Mod.GamePlaySettings.FabStationBeaconColorIndex = ping.colorIndex;
                    Mod.GamePlaySettings.FabStationBeaconVisible = ping.visible;
                }

                if (_keyPads != null && _keyPads.Count >= 4)
                {
                    // Persisting the door state must never depend on _progressRestored:
                    // that flag is about the *generator* restore, and when it was
                    // false every door the player had just unlocked was silently
                    // dropped from the save. Match by pad id for the same reason the
                    // restore does - list order != KeyPadN.
                    bool k1 = PadUnlocked(1), k2 = PadUnlocked(2), k3 = PadUnlocked(3);
                    bool k4 = PadUnlocked(4) || PadUnlocked(5);

                    Mod.GamePlaySettings.AlterraHubDepotDoors.KeyPad1 = k1;
                    Mod.GamePlaySettings.AlterraHubDepotDoors.KeyPad2 = k2;
                    Mod.GamePlaySettings.AlterraHubDepotDoors.KeyPad3 = k3;
                    Mod.GamePlaySettings.AlterraHubDepotDoors.KeyPad4 = k4;

                    QuickLogger.Info("[FCS] Saving doors: K1=" + k1 + " K2=" + k2 + " K3=" + k3 + " K4=" + k4);
                }
                else
                {
                    QuickLogger.Warning("[FCS] Door state not saved - key pads missing (" +
                                        (_keyPads?.Count ?? -1) + ")");
                }

                if (_securityGateController != null)
                {
                    Mod.GamePlaySettings.AlterraHubDepotDoors.SecurityDoors = _securityGateController.GetHealth();
                }

                if (_generator != null)
                {
                    var cells = _generator.Save().ToList();
                    if (_progressRestored || cells.Count > 0 ||
                        Mod.GamePlaySettings.AlterraHubDepotPowercellSlot == null ||
                        Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Count == 0)
                    {
                        Mod.GamePlaySettings.AlterraHubDepotPowercellSlot = cells;
                    }
                    else
                    {
                        // The generator never received its restored cells - writing
                        // this empty list would permanently delete the record.
                        QuickLogger.Warning("[FCS] Generator is empty but " +
                                            Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Count +
                                            " power cells are on record - keeping the record");
                    }
                }

                // PDA unlock is a one-way achievement. Re-evaluating it on every
                // save meant that a single missing condition (a security door the
                // player never opened) reset it, and the station demanded every
                // code again after a reload.
                if (!Mod.GamePlaySettings.IsPDAUnlocked)
                {
                    Mod.GamePlaySettings.IsPDAUnlocked = DetermineIfUnlocked();
                }
                Mod.GamePlaySettings.CurrentOrder = _currentOrder;
                if (_progressRestored || _isBaseOn || !Mod.GamePlaySettings.BreakerOn)
                {
                    Mod.GamePlaySettings.BreakerOn = _isBaseOn;
                }

                if (_antenna != null)
                {
                    var boxes = _antenna.Save().ToHashSet();
                    if (_progressRestored || boxes.Count > 0 ||
                        Mod.GamePlaySettings.FixedPowerBoxes == null ||
                        Mod.GamePlaySettings.FixedPowerBoxes.Count == 0)
                    {
                        Mod.GamePlaySettings.FixedPowerBoxes = boxes;
                    }
                    else
                    {
                        QuickLogger.Warning("[FCS] Antenna reports no fixed boxes but " +
                                            Mod.GamePlaySettings.FixedPowerBoxes.Count +
                                            " are on record - keeping the record");
                    }
                }

                Mod.GamePlaySettings.TransDroneSpawned = _drones.Any();
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station save data incomplete: " + ex.Message);
            }

            QuickLogger.Debug("Saving Station Complete");
        }

        /// <summary>
        /// Restores only the generator side of the station (all power cell slots
        /// occupied, breaker closed, base powered) without touching the door /
        /// antenna / PDA progression. Used to recover a save whose power-cell
        /// record was wiped by the old save-path bug.
        /// </summary>
        public void RestorePowerProgress()
        {
            _progressRestored = true;

            try
            {
                _generator?.CompleteObjective();
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Generator restore failed: " + ex.Message);
            }

            if (Mod.GamePlaySettings.AlterraHubDepotPowercellSlot == null)
            {
                Mod.GamePlaySettings.AlterraHubDepotPowercellSlot = new List<string>();
            }

            Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Clear();
            try
            {
                if (_generator != null)
                {
                    Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.AddRange(_generator.Save());
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Power cell record failed: " + ex.Message);
            }

            Mod.GamePlaySettings.BreakerOn = true;
            _isBaseOn = true;
            TurnOnBase();
            QuickLogger.Info("[FCS] Station power progress restored (" +
                             Mod.GamePlaySettings.AlterraHubDepotPowercellSlot.Count + " cells)");
        }

        public void CompleteStation()
        {
            // From here on the runtime state is the authority (the player just
            // completed / restored the station), so saving must persist it even if
            // the original restore never ran.
            _progressRestored = true;
            UpdateBeaconState(false);
            foreach (var keyPadAccessController in _keyPads)
            {
                keyPadAccessController.Unlock();
            }

            _securityGateController.Unlock(true);
            _generator.CompleteObjective();
            _isBaseOn = true;
            _antenna.CompleteObjective();
            TurnOnBase();
            QuickLogger.Debug("Station Object Complete");
        }

        public bool DetermineIfUnlocked()
        {
            return _isBaseOn && _keyPads[0].IsUnlocked() && _keyPads[1].IsUnlocked() && _keyPads[2].IsUnlocked() &&
                   _securityGateController.IsUnlocked() && _antenna.IsAllElectricalBoxesFixed() &&
                   _antenna.IsUnlocked();
        }

        public void MakeStationDirty()
        {
            // The player deliberately locked the station down - persist that.
            _progressRestored = true;
            UpdateBeaconState(true);
            foreach (var keyPadAccessController in _keyPads)
            {
                keyPadAccessController.Lock();
            }

            _securityGateController.Lock();
            _generator.MakeDirty();
            _isBaseOn = false;
            _antenna.MakeDirty();
            QuickLogger.Debug("Station Object UnComplete");
        }
    }

    internal class Shipment
    {
        public string PortPrefabID { get; set; }
        private AlterraDronePortController _port;
        internal AlterraDronePortController Port
        {
            get
            {
                if (_port == null && !string.IsNullOrWhiteSpace(PortPrefabID))
                {
                    _port = BaseManager.FindPort(PortPrefabID);
                }

                return _port;
            }
            set => _port = value;
        }

        public List<CartItemSaveData> CartItems { get; set; }
        public string OrderNumber { get; set; }
    }
}
