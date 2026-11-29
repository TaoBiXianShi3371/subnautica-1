"""Round 10 fixes.

1. Transport drone no longer parked away from the station: re-anchor idle drones
   to the STATION's own docking port (not GetOpenPort(), which can return a
   player-built, half-initialized pad), keep them seated in IdleState, and make
   AlterraDronePortController.Initialize() null-safe (log: NRE on construction).
2. All Chinese text lives in language/*.json. No Chinese literals in C# sources:
   shipped DLL AHB_* dictionary, item names, runtime messages and baked uGUI /
   TextMesh labels all resolve via FcsLocalization. Prefab factories localize
   their whole hierarchy automatically.
3. Glass windows: stop assigning a null material when the aquarium prefab cannot
   be loaded through Resources; resolve it synchronously via PrefabDatabase and
   keep the prefab's own transparent glass as a fallback.
4. Clear remaining "Adding prefab ... while active" warnings by deactivating
   every prefab template at the very end of GetGameObject().
"""
import json
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
INJECT_HUB = ROOT / "work/inject/FCS_AlterraHub"


def patch(path, old, new, label, count=1):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8", errors="replace")
    if new.strip() and new.strip() in text and old.strip() not in text:
        print("  already applied:", label)
        return True
    if old not in text:
        print("  PATTERN NOT FOUND:", label)
        return False
    path.write_text(text.replace(old, new, count), encoding="utf-8")
    print("  patched:", label)
    return True


# ---------------------------------------------------------------- 1. drone
def fix_drone():
    print("[1] transport drone docking")

    port = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    text = port.read_text(encoding="utf-8")
    old_init = """        public override void Initialize()
        {
            BaseTransform = transform;
            _stateHash = Animator.StringToHash("State");
            _animator = GetComponent<Animator>();

            _paths = GameObjectHelpers.FindGameObject(gameObject, "DronePort_DockingPaths").GetChildrenT().ToList();
            
           _entryPoint =  _paths[0].gameObject;

            _spawnPoint = GameObjectHelpers.FindGameObject(gameObject, "SpawnPoint");

            var doors = GameObjectHelpers.FindGameObjects(gameObject, "DockingPadDoor", SearchOption.StartsWith);

            var door1 = doors.ElementAt(0).AddComponent<PortDoorController>();
            door1.OpenPosX = -1.25f;
            _doors.Add(door1);

            var door2 = doors.ElementAt(1).AddComponent<PortDoorController>();
            door2.OpenPosX = 1.25f;
            _doors.Add(door2);

            CreateLadders();

            if (_portManager == null)
            {
                _portManager = gameObject.GetComponentInParent<PortManager>();
                _portManager.RegisterDronePort(this);
            }

            if (_colorManager == null)
            {
                _colorManager = gameObject.AddComponent<ColorManager>();
                _colorManager.Initialize(gameObject, AlterraHub.BasePrimaryCol,AlterraHub.BaseSecondaryCol,AlterraHub.BaseDecalsEmissiveController);
            }

            var antenna = GameObjectHelpers.FindGameObject(gameObject, "AntennaMeshController")?.AddComponent<MotorHandler>();
            antenna?.Initialize(30);

            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseDecalsEmissiveController, gameObject, Color.cyan);
            MaterialHelpers.ChangeEmissionColor(AlterraHub.BaseSecondaryCol, gameObject, ColorList.GetColor(14));
            
            IsInitialized = true;
        }"""
    new_init = """        public override void Initialize()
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
        }"""
    patch(port, old_init, new_init, "port Initialize null-safe")

    # Expose the station's own dock port.
    station = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/AlterraFabricatorStationController.cs"
    marker = """        public AlterraDronePortController GetOpenPort()
        {
            return _portManager?.GetOpenPort();
        }"""
    addition = marker + """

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
        }"""
    patch(station, marker, addition, "station GetStationPort()")

    # Re-anchor to the station port and log the target for verification.
    drone = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/DroneController.cs"
    old_anchor = """                    var anchorPort = departurePort ?? destinationPort
                        ?? AlterraFabricatorStationController.Main?.GetOpenPort();
                    var anchor = anchorPort?.GetEntryPoint();"""
    new_anchor = """                    var station = AlterraFabricatorStationController.Main;
                    var anchorPort = station?.GetStationPort()
                        ?? departurePort ?? destinationPort ?? station?.GetOpenPort();
                    var anchor = anchorPort?.GetEntryPoint();"""
    patch(drone, old_anchor, new_anchor, "re-anchor uses station port")
    patch(drone,
          """                        QuickLogger.Info("[FCS] Re-anchored transport drone to port entry point");""",
          """                        QuickLogger.Info("[FCS] Re-anchored transport drone to station dock at " +
                                          anchor.position.ToString());""",
          "re-anchor diagnostic")

    # Keep idle drones seated. Only correct gross drift (>3 m) so a real order
    # can still switch the state machine out of Idle and fly normally.
    idle = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/StatesMachine/States/IdleState.cs"
    old_tick = """        public override Type Tick()
        {
            //QuickLogger.Debug("Idle Tick",true);
"""
    new_tick = """        public override Type Tick()
        {
            //QuickLogger.Debug("Idle Tick",true);

            // Saved transforms predate the station rotation fix and some pads
            // initialize after the drone loads. Keep an idle drone parked on
            // the station's own dock instead of leaving it beside the base.
            try
            {
                var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetEntryPoint();
                if (dock != null && Vector3.Distance(transform.position, dock.position) > 3f)
                {
                    transform.position = dock.position;
                    transform.rotation = dock.rotation;
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Idle dock correction skipped: " + ex.Message);
            }
"""
    patch(idle, old_tick, new_tick, "IdleState dock correction")


# ------------------------------------------------------------ 2. localization
def fix_localization():
    print("[2] all Chinese text external")

    # (a) AHB_* dictionary resolves straight from the external files instead of
    #     depending on the game language system's registration timing.
    aux = HUB / "Buildables/AlterraHubAuxPatcher.cs"
    old_get = """        private static string GetLanguage(string key)
        {
            var newKey = $"{ModKey}_{key}";
            return LanguageDictionary.ContainsKey(newKey) ? Language.main.Get(newKey) : string.Empty;
        }"""
    new_get = """        private static string GetLanguage(string key)
        {
            var newKey = $"{ModKey}_{key}";
            // Single source of truth: language/Chinese (Simplified).json.
            // The English value below is only the lookup key.
            return LanguageDictionary.TryGetValue(newKey, out string english)
                ? FcsLocalization.Localize(english)
                : string.Empty;
        }"""
    patch(aux, old_get, new_get, "GetLanguage reads external dictionary")

    # (b) LocalizeChildText: also cover TextMesh and case/whitespace variants.
    loc = HUB / "Compat/FcsLocalization.cs"
    old_child = """    public static int LocalizeChildText(GameObject root)
    {
        if (root == null) return 0;
        int changed = 0;
        try
        {
            foreach (var label in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
            {
                if (label == null || string.IsNullOrEmpty(label.text)) continue;
                string source = label.text;
                string translated = Localize(source);
                if (string.Equals(translated, source, StringComparison.Ordinal))
                {
                    var trimmed = source.Trim();
                    if (!string.Equals(trimmed, source, StringComparison.Ordinal))
                        translated = Localize(trimmed);
                }
                if (!string.Equals(translated, source, StringComparison.Ordinal))
                {
                    label.text = translated;
                    changed++;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] UI text localization failed: " + ex.Message);
        }
        return changed;
    }"""
    new_child = """    public static int LocalizeChildText(GameObject root)
    {
        if (root == null) return 0;
        int changed = 0;
        try
        {
            foreach (var label in root.GetComponentsInChildren<UnityEngine.UI.Text>(true))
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

            // World-space screens store their captions in TextMesh, not uGUI.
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
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] UI text localization failed: " + ex.Message);
        }
        return changed;
    }

    /// <summary>Exact, trimmed and case-insensitive lookup against the active language.</summary>
    private static string Lookup(string source)
    {
        string translated = Localize(source);
        if (!string.Equals(translated, source, StringComparison.Ordinal)) return translated;

        string trimmed = source.Trim();
        if (!string.Equals(trimmed, source, StringComparison.Ordinal))
        {
            translated = Localize(trimmed);
            if (!string.Equals(translated, trimmed, StringComparison.Ordinal)) return translated;
        }

        if (!string.IsNullOrEmpty(CurrentLanguageName)
            && AllLanguages.TryGetValue(CurrentLanguageName, out var lines))
        {
            foreach (var pair in lines)
            {
                if (string.Equals(pair.Key.Trim(), trimmed, StringComparison.OrdinalIgnoreCase)
                    && !string.IsNullOrEmpty(pair.Value))
                {
                    return pair.Value;
                }
            }
        }
        return source;
    }"""
    patch(loc, old_child, new_child, "LocalizeChildText covers TextMesh")

    # (c) Localize every prefab hierarchy once, at the factory level.
    assets = HUB / "Compat/SmlAssets.cs"
    old_factory = """                var prefab = new CustomPrefab(info);
                prefab.SetGameObject((Func<GameObject>)(() => GetGameObject()));"""
    new_factory = """                var prefab = new CustomPrefab(info);
                Func<GameObject> factory = () =>
                {
                    GameObject go = GetGameObject();
                    FcsLocalization.LocalizeChildText(go);
                    return go;
                };
                prefab.SetGameObject(factory);"""
    patch(assets, old_factory, new_factory, "prefab factory localizes hierarchy")
    patch(assets,
          """                FcsPrefabRegistry.Register(ClassID, TechType, () => GetGameObject());""",
          """                FcsPrefabRegistry.Register(ClassID, TechType, factory);""",
          "sync registry reuses localized factory")
    # make a copy for reproducible rebuilds
    shutil.copy2(assets, INJECT_HUB / "Compat/SmlAssets.cs")

    # (d) Runtime hard-coded English -> external keys.
    replacements = {
        HUB / "Mods/AlterraHubFabricatorBuilding/Mono/AntennaController.cs": [
            ('_numberField.HoverMessage = "Enter Passcode";',
             '_numberField.HoverMessage = FcsLocalization.Localize("Enter Passcode");'),
            ('_information.text = $"Error: Please repair all electrical boxes {fixedBoxes}/{_electricalBoxes.Count} and enter 4 digit pin";',
             '_information.text = FcsLocalization.LocalizeFormat("Error: Please repair all electrical boxes {0}/{1} and enter 4 digit pin", fixedBoxes, _electricalBoxes.Count);'),
            ('_information.text = "Connected";',
             '_information.text = FcsLocalization.Localize("Connected");'),
            ('''$"Further electrical boxes in need of repair {_electricalBoxes.Count(x => x.IsRepaired)}/{_electricalBoxes.Count}");''',
             '''FcsLocalization.LocalizeFormat("Further electrical boxes in need of repair {0}/{1}", _electricalBoxes.Count(x => x.IsRepaired), _electricalBoxes.Count));'''),
        ],
        HUB / "Mods/FCSPDA/Mono/Dialogs/CheckOutPopupDialogWindow.cs": [
            ('_destinationText.text = "Destination:";',
             '_destinationText.text = FcsLocalization.Localize("Destination:");'),
        ],
        HUB / "Mods/FCSPDA/Mono/FCSPDAController.cs": [
            ('_storeLabel.text = "Home Solutions";', '_storeLabel.text = FcsLocalization.Localize("Home Solutions");'),
            ('_storeLabel.text = "Life Solutions";', '_storeLabel.text = FcsLocalization.Localize("Life Solutions");'),
            ('_storeLabel.text = "Energy Solutions";', '_storeLabel.text = FcsLocalization.Localize("Energy Solutions");'),
            ('_storeLabel.text = "Production Solutions";', '_storeLabel.text = FcsLocalization.Localize("Production Solutions");'),
            ('_storeLabel.text = "Storage Solutions";', '_storeLabel.text = FcsLocalization.Localize("Storage Solutions");'),
            ('_storeLabel.text = "Vehicle Solutions";', '_storeLabel.text = FcsLocalization.Localize("Vehicle Solutions");'),
            ('_storeLabel.text = "Misc";', '_storeLabel.text = FcsLocalization.Localize("Misc");'),
        ],
        HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs": [
            ('return Manager?.GetBaseName() ?? "Station Port";',
             'return Manager?.GetBaseName() ?? FcsLocalization.Localize("Station Port");'),
            ('reason = "Port has a transport inbound please wait until delivery is complete";',
             'reason = FcsLocalization.Localize("Port has a transport inbound please wait until delivery is complete");'),
            ('QuickLogger.ModMessage($"Failed to find any Hub Depots giving a refund.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Failed to find any Hub Depots giving a refund."));'),
            ('VoiceNotificationSystem.main.DisplayMessage($"Your order has been refunded. Please report to FCStudios");',
             'VoiceNotificationSystem.main.DisplayMessage(FcsLocalization.Localize("Your order has been refunded. Please report to FCStudios"));'),
            ('return !HasDepot() ? "Depot Not Built At Base" : "Ready";',
             'return !HasDepot() ? FcsLocalization.Localize("Depot Not Built At Base") : FcsLocalization.Localize("Ready");'),
        ],
        HUB / "Mods/FCSPDA/Mono/FCSPDAController.cs": [
            ('QuickLogger.ModMessage("The FCSStation cannot be found please contact FCSStudios for help with this issue. Order will be sent to your inventory");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("The FCSStation cannot be found please contact FCSStudios for help with this issue. Order will be sent to your inventory"));'),
        ],
        HUB / "Mono/FCSDevice.cs": [
            ('QuickLogger.ModMessage("I don\'t have any color changing abilities");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("I don\'t have any color changing abilities"));'),
        ],
        HUB / "Systems/CardSystem.cs": [
            ('QuickLogger.ModMessage("Account has been reset");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Account has been reset"));'),
        ],
        HUB / "Configuration/DebugCommands.cs": [
            ('QuickLogger.Message($"Changed Processing speed",true);',
             'QuickLogger.Message(FcsLocalization.Localize("Changed Processing speed"),true);'),
            ('QuickLogger.Message($"FCS PDA Unlocked", true);',
             'QuickLogger.Message(FcsLocalization.Localize("FCS PDA Unlocked"), true);'),
            ('QuickLogger.Message($"FCS PDA locked", true);',
             'QuickLogger.Message(FcsLocalization.Localize("FCS PDA locked"), true);'),
        ],
        HUB / "Mods/FCSPDA/Mono/FCSPDAController.StoreLabels": [
            ('_storeLabel.text = "Home Solutions";', '_storeLabel.text = FcsLocalization.Localize("Home Solutions");'),
            ('_storeLabel.text = "Life Solutions";', '_storeLabel.text = FcsLocalization.Localize("Life Solutions");'),
            ('_storeLabel.text = "Energy Solutions";', '_storeLabel.text = FcsLocalization.Localize("Energy Solutions");'),
            ('_storeLabel.text = "Production Solutions";', '_storeLabel.text = FcsLocalization.Localize("Production Solutions");'),
            ('_storeLabel.text = "Storage Solutions";', '_storeLabel.text = FcsLocalization.Localize("Storage Solutions");'),
            ('_storeLabel.text = "Vehicle Solutions";', '_storeLabel.text = FcsLocalization.Localize("Vehicle Solutions");'),
            ('_storeLabel.text = "Misc";', '_storeLabel.text = FcsLocalization.Localize("Misc");'),
        ],
        HOME / "Mods/LedLights/Mono/LedLightController.cs": [
            ('QuickLogger.ModMessage("Please disable Night Sensor.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Please disable Night Sensor."));'),
        ],
        HOME / "Mods/Microwave/Mono/CookerController.cs": [
            ('QuickLogger.ModMessage("Please add a raw fish to process.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Please add a raw fish to process."));'),
            ('QuickLogger.ModMessage("Please add more salt to start curing.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Please add more salt to start curing."));'),
        ],
        HOME / "Mods/PeeperLoungeBar/Mono/PeeperLoungeBarController.cs": [
            ('QuickLogger.ModMessage("Not enough credit");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Not enough credit"));'),
        ],
        HOME / "Mods/QuantumTeleporter/Spawnables/QuantumPowerBankSpawnable.cs": [
            ('QuickLogger.ModMessage("This teleporter is not Operational.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("This teleporter is not Operational."));'),
            ('QuickLogger.ModMessage("Cannot teleport to the same base.");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Cannot teleport to the same base."));'),
            ('QuickLogger.ModMessage("Teleport SuccessFull");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Teleport SuccessFull"));'),
            ('QuickLogger.ModMessage("Power bank doesn\'t have enough power for teleporting");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Power bank doesn\'t have enough power for teleporting"));'),
            ('QuickLogger.ModMessage("Requires a Quantum Power Bank on person");',
             'QuickLogger.ModMessage(FcsLocalization.Localize("Requires a Quantum Power Bank on person"));'),
        ],
    }
    for path, pairs in replacements.items():
        if str(path).endswith("FCSPDAController.StoreLabels"):
            path = HUB / "Mods/FCSPDA/Mono/FCSPDAController.cs"
        for old, new in pairs:
            patch(path, old, new, f"localize {path.name}: {old[:46]}")

    # (e) Remove the last hard-coded Chinese literals from recovered sources.
    juke = HOME / "Recovered/FCS_HomeSolutions.Mods.JukeBox.Mono/JukeBoxSubwooferController.cs"
    patch(juke,
          '''		string text = (FcsLegacy.Get(this, "_audio").mute ? "解除禁用" : "禁用");''',
          '''		string text = FcsLocalization.Localize(FcsLegacy.Get(this, "_audio").mute ? "Unmute" : "Mute");''',
          "jukebox no hard-coded Chinese (label)")
    patch(juke,
          '''			$"音量级别: {Mathf.RoundToInt(FcsLegacy.Get(this, "_audio").volume * 100f)}%",
			"点击: " + text''',
          '''			FcsLocalization.LocalizeFormat("Volume Level: {0}%", Mathf.RoundToInt(FcsLegacy.Get(this, "_audio").volume * 100f)),
			FcsLocalization.LocalizeFormat("Click: {0}", text)''',
          "jukebox no hard-coded Chinese (lines)")


# ------------------------------------------------------------------ 3. glass
def fix_glass():
    print("[3] transparent glass")
    mat = HUB / "Helpers/MaterialHelpers.cs"

    old_apply = """        public static void ApplyGlassShaderTemplate(GameObject gameObject,string matchName, string newMaterialName = "object",float fresnel= 0.7f,float shininess = 7f,float specInt = 7f)
        {
            GetIngameObjects();

            var models = GameObjectHelpers.FindGameObjects(gameObject, matchName, SearchOption.EndsWith);
            
            foreach (var model in models)
            {
                if (model != null)
                {
                    var render = model.GetComponent<Renderer>();

                    if(render == null) continue;

                    render.material = _glassMaterial;
                    var glassMat = render.material;
                    glassMat.SetFloat("_Fresnel", fresnel);
                    glassMat.SetFloat("_Shininess", shininess);
                    glassMat.SetFloat("_SpecInt", specInt);
                }
                else
                {
                    QuickLogger.Error($"[ApplyGlassShaderTemplate] Model was not found with the matching name {matchName}");
                }
            }
            
        }"""
    new_apply = """        public static void ApplyGlassShaderTemplate(GameObject gameObject,string matchName, string newMaterialName = "object",float fresnel= 0.7f,float shininess = 7f,float specInt = 7f)
        {
            GetIngameObjects();

            var models = GameObjectHelpers.FindGameObjects(gameObject, matchName, SearchOption.EndsWith);

            foreach (var model in models)
            {
                if (model != null)
                {
                    var render = model.GetComponent<Renderer>();

                    if(render == null) continue;

                    // New game builds no longer expose the aquarium prefab via
                    // Resources.Load. Assigning a null material used to turn
                    // the window into an opaque glowing panel. Keep the
                    // bundle's own transparent glass when no template exists.
                    if (_glassMaterial == null)
                    {
                        MakeGlassTransparent(render.material);
                        continue;
                    }

                    render.material = new Material(_glassMaterial);
                    var glassMat = render.material;
                    if (glassMat.HasProperty("_Fresnel")) glassMat.SetFloat("_Fresnel", fresnel);
                    if (glassMat.HasProperty("_Shininess")) glassMat.SetFloat("_Shininess", shininess);
                    if (glassMat.HasProperty("_SpecInt")) glassMat.SetFloat("_SpecInt", specInt);
                    MakeGlassTransparent(glassMat);
                }
                else
                {
                    QuickLogger.Error($"[ApplyGlassShaderTemplate] Model was not found with the matching name {matchName}");
                }
            }
            
        }

        /// <summary>
        /// Force a glass renderer into a see-through state using whatever
        /// shader the bundle shipped (Standard/MarmosetUBER compatible).
        /// </summary>
        private static void MakeGlassTransparent(Material mat)
        {
            if (mat == null) return;
            try
            {
                if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
                mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                mat.SetInt("_ZWrite", 0);
                mat.EnableKeyword("_ALPHAPREMULTIPLY_ON");
                mat.renderQueue = 3000;
                if (mat.HasProperty("_Color"))
                {
                    Color c = mat.color;
                    c.a = Mathf.Min(c.a, 0.35f);
                    mat.color = c;
                }
                if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", 0.85f);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("Glass transparency skipped: " + ex.Message);
            }
        }"""
    patch(mat, old_apply, new_apply, "glass fallback transparency")

    old_get = """        public static void GetIngameObjects()
        {
            if (PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.Aquarium),
                out string filepath))
            {
                var prefab = Resources.Load<GameObject>(filepath);
                if (prefab == null)
                {
                    QuickLogger.Warning("Aquarium prefab not loadable; glass material skipped");
                    return;
                }

                QuickLogger.Debug("In GetIngameObjects");
"""
    new_get = """        public static void GetIngameObjects()
        {
            if (_glassMaterial != null && _laterialBubbles != null) return;
            if (PrefabDatabase.TryGetPrefabFilename(CraftData.GetClassIdForTechType(TechType.Aquarium),
                out string filepath))
            {
                // Resources.Load cannot resolve bundled prefabs in current
                // builds; PrefabDatabase.GetPrefabAsync is synchronous once the
                // asset is resident, which is the case for a vanilla item.
                GameObject prefab = Resources.Load<GameObject>(filepath);
                if (prefab == null)
                {
                    try
                    {
                        string classId = CraftData.GetClassIdForTechType(TechType.Aquarium);
                        if (!string.IsNullOrEmpty(classId))
                        {
                            object request = PrefabDatabase.GetPrefabAsync(classId);
                            var method = request?.GetType().GetMethod("TryGetPrefab");
                            if (method != null)
                            {
                                object[] args = { null };
                                if ((bool)method.Invoke(request, args)) prefab = args[0] as GameObject;
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        QuickLogger.Debug("Aquarium prefab lookup failed: " + ex.Message);
                    }
                }
                if (prefab == null)
                {
                    if (!_glassWarned)
                    {
                        _glassWarned = true;
                        QuickLogger.Warning("Aquarium glass template unavailable; using bundle glass");
                    }
                    return;
                }

                QuickLogger.Debug("In GetIngameObjects");
"""
    patch(mat, old_get, new_get, "aquarium prefab via PrefabDatabase")
    patch(mat,
          """        private static Material _glassMaterial;
        private static GameObject _laterialBubbles;""",
          """        private static Material _glassMaterial;
        private static GameObject _laterialBubbles;
        private static bool _glassWarned;""",
          "glass warning once")


# ------------------------------------------------------------ 4. prefab active
def fix_active_prefabs():
    print("[4] deactivate prefab templates")
    count = 0
    for root in (HUB, HOME):
        for path in root.rglob("*.cs"):
            if "obj" in path.parts:
                continue
            text = path.read_text(encoding="utf-8", errors="replace")
            if "GetGameObject()" not in text or "MaterialHelpers.ApplyGlassShaderTemplate" not in text:
                continue
            if "prefab.SetActive(false);" in text:
                continue
            # Insert immediately before the final `return prefab;` inside
            # GetGameObject(), after every component lookup has completed.
            idx = text.rfind("return prefab;")
            if idx < 0:
                continue
            indent = re.search(r"([ \t]*)return prefab;", text[idx - 40:idx + 20])
            pad = indent.group(1) if indent else "                "
            text = text[:idx] + "prefab.SetActive(false);\n" + pad + text[idx:]
            path.write_text(text, encoding="utf-8")
            count += 1
    print(f"  deactivated {count} prefab templates")


def main():
    fix_drone()
    fix_localization()
    fix_glass()
    fix_active_prefabs()
    print("round 10 patches applied")


if __name__ == "__main__":
    main()
