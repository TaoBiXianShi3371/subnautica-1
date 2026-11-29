"""Create the FCS_EnergySolutions Nautilus/BepInEx project from upstream master.

Same recipe as the pilot (setup_fcs_project.py): the GitHub sources are the
compile baseline, copied into src/FCS_EnergySolutions with a small set of
mechanical compatibility rewrites; all SMLHelper/QModManager/FCSCommon types
come from the compatibility layer inside FCS_AlterraHub (shipped as a
referenced assembly). The factory DLL in work/fcs_release/FCS_EnergySolutions
is the behavioural baseline (decompiled to decompiled/fcs_energy).

Idempotent: only touches src/FCS_EnergySolutions, never the pilot projects.
"""
import re
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1")
UP = ROOT / "work/fcs_github/FCStudios_SubnauticaMods-master"
SRC = ROOT / "src"
DEST = SRC / "FCS_EnergySolutions"
GAME = r"D:\game\steam\steamapps\common\Subnautica"
VERSION = "1.0.2.1"

REWRITES = [
    (re.compile(r"Oculus\.Newtonsoft\.Json"), "Newtonsoft.Json"),
    (re.compile(r"using Sprite = Atlas\.Sprite;"), "using Sprite = UnityEngine.Sprite;"),
    (re.compile(r"Atlas\.Sprite"), "UnityEngine.Sprite"),
    (re.compile(r"\[QModCore\]"), ""),
    (re.compile(r"\[QModPatch\]"), ""),
    # The synchronous CraftData.GetPrefabForTechType was removed by the new game build.
    (re.compile(r"CraftData\.GetPrefabForTechType\("), "FCSCompat.GetPrefabForTechType("),
    # The SMLHelper JSON save extensions are unused; the namespace does not exist
    # in the compatibility layer.
    (re.compile(r"^[ \t]*using SMLHelper\.V2\.Json\.ExtensionMethods;[ \t]*\r?\n", re.M), ""),
    # The new game build added a static global TechData; unqualified references
    # in recipe declarations resolve to it instead of the SMLHelper type.
    (re.compile(r"internal static TechData AlterraGenIngredients => new TechData"),
     "internal static SMLHelper.V2.Crafting.TechData AlterraGenIngredients => new SMLHelper.V2.Crafting.TechData"),
    # Ocean.GetDepthOf became static; the unique member is the lowercase id field
    # renamed to the Id property, and ChildObjectIdentifier.classId is now ClassId.
    (re.compile(r"Ocean\.main\.GetDepthOf\("), "Ocean.GetDepthOf("),
    (re.compile(r"GetComponent<PrefabIdentifier>\(\)\?\.id\b"), "GetComponent<PrefabIdentifier>()?.Id"),
    (re.compile(r"EnsureComponent<ChildObjectIdentifier>\(\)\.classId\b"),
     "EnsureComponent<ChildObjectIdentifier>().ClassId"),
    # Unloading the borrowed component can drop the warmed vanilla prefab from
    # memory; a component is not an unloadable asset anyway.
    (re.compile(r"^[ \t]*Resources\.UnloadAsset\(solarPowerRelay\);[ \t]*\r?\n", re.M), ""),
    # GetGameObject must never depend on the vanilla solar panel prefab being
    # available synchronously: during a save load the prefab database is still
    # warm-up only, the lookup returned null and the NRE made the factory return
    # null. Nautilus then waited forever for that prefab and the game hung on
    # "loading world". Copy the effect when available, otherwise skip it.
    (re.compile(r"PowerRelay solarPowerRelay = FCSCompat\.GetPrefabForTechType\(TechType\.SolarPanel\)\.GetComponent<PowerRelay>\(\);"),
     "var solarPrefab = FCSCompat.GetPrefabForTechType(TechType.SolarPanel);\n"
     "            PowerRelay solarPowerRelay = solarPrefab != null ? solarPrefab.GetComponentInChildren<PowerRelay>(true) : null;"),
    (re.compile(r"pFX\.vfxPrefab = solarPowerRelay\.powerFX\.vfxPrefab;"),
     "if (solarPowerRelay != null && solarPowerRelay.powerFX != null && solarPowerRelay.powerFX.vfxPrefab != null)\n"
     "                pFX.vfxPrefab = solarPowerRelay.powerFX.vfxPrefab;"),
    # Keep the full stack in the log; Message alone hides which member failed.
    (re.compile(r"QuickLogger\.Error\(e\.Message\);"), "QuickLogger.Error(e.ToString());"),
    # The prefab factory localises before instantiation and some panels still
    # shipped English; re-run the dictionary pass on the live device as soon as
    # its controller starts.
    (re.compile(r"^([ \t]*)FCSAlterraHubService\.PublicAPI\.RegisterDevice\(this,", re.M),
     r"\1FcsLocalization.LocalizeChildText(gameObject);\n"
     r"\1FCSAlterraHubService.PublicAPI.RegisterDevice(this,"),
    # The game's TempSave folder is discarded after its own save pass; writing
    # there lost every device state on reload. Resolve the real slot instead.
    (re.compile(r"internal static string GetSaveFileDirectory\(\)\s*\{\s*"
                r"return Path\.Combine\(SaveUtils\.GetCurrentSaveDataDir\(\), ModPackID\);\s*\}"),
     "internal static string GetSaveFileDirectory()\n"
     "        {\n"
     "            try\n"
     "            {\n"
     "                string slot = SaveLoadManager.main != null ? SaveLoadManager.main.GetCurrentSlot() : null;\n"
     "                if (!string.IsNullOrEmpty(slot))\n"
     "                {\n"
     "                    string gameRoot = Path.GetDirectoryName(UnityEngine.Application.dataPath);\n"
     "                    if (!string.IsNullOrEmpty(gameRoot))\n"
     "                    {\n"
     "                        return Path.Combine(gameRoot, \"SNAppData\", \"SavedGames\", slot, ModPackID);\n"
     "                    }\n"
     "                }\n"
     "            }\n"
     "            catch (Exception ex)\n"
     "            {\n"
     "                QuickLogger.Warning(\"[FCS] Direct save slot lookup failed: \" + ex.Message);\n"
     "            }\n"
     "\n"
     "            return Path.Combine(SaveUtils.GetCurrentSaveDataDir(), ModPackID);\n"
     "        }"),
]

# The current game build made these base class members protected (Charger and
# uGUI_InputGroup); the upstream sources still declare public overrides.
FILE_REWRITES = {
    "Mods/UniversalCharger/Mono/BatteryCharger.cs": [
        (re.compile(r"public override (HashSet<TechType> allowedTech|bool Initialize\(\)|string label\w+)"),
         r"protected override \1"),
        # Charger.Update writes uiUnpoweredText.text every frame; a null TMP
        # reference (the prefab still uses a legacy uGUI Text) logged thousands
        # of NREs per session. Keep a disabled TMP as a safe target.
        (re.compile(r"^(?P<ind>[ \t]*)this\.uiUnpoweredText = uiUnpowered\.GetComponentInChildren<Text>\(\);[ \t]*$", re.M),
         r"\g<ind>this.uiUnpoweredText = uiUnpowered.GetComponentInChildren<TMPro.TextMeshProUGUI>();\n"
         r"\g<ind>\n"
         r"\g<ind>if (this.uiUnpoweredText == null)\n"
         r"\g<ind>{\n"
         r"\g<ind>    // The prefab still carries a legacy uGUI Text; the current Charger\n"
         r"\g<ind>    // base class expects TMP and writes to it every frame.\n"
         r"\g<ind>    this.uiUnpoweredText = uiUnpowered.AddComponent<TMPro.TextMeshProUGUI>();\n"
         r"\g<ind>    this.uiUnpoweredText.enabled = false;\n"
         r"\g<ind>}"),
        # Charger's UI fields moved to TextMeshPro.
        (re.compile(r"GetComponentInChildren<Text>\(\)"), "GetComponentInChildren<TMPro.TextMeshProUGUI>()"),
        # Charger.Start is private in the current build; re-run it by reflection
        # after restoring serializedSlots.
        (re.compile(r"^\s*Start\(\);[ \t]*$", re.M),
         "typeof(Charger).GetMethod(\"Start\", System.Reflection.BindingFlags.Instance | "
         "System.Reflection.BindingFlags.NonPublic)?.Invoke(this, null);"),
    ],
    "Mods/UniversalCharger/Mono/PowercellCharger.cs": [
        (re.compile(r"public override (HashSet<TechType> allowedTech|bool Initialize\(\)|string label\w+)"),
         r"protected override \1"),
        (re.compile(r"^(?P<ind>[ \t]*)this\.uiUnpoweredText = uiUnpowered\.GetComponentInChildren<Text>\(\);[ \t]*$", re.M),
         r"\g<ind>this.uiUnpoweredText = uiUnpowered.GetComponentInChildren<TMPro.TextMeshProUGUI>();\n"
         r"\g<ind>\n"
         r"\g<ind>if (this.uiUnpoweredText == null)\n"
         r"\g<ind>{\n"
         r"\g<ind>    // The prefab still carries a legacy uGUI Text; the current Charger\n"
         r"\g<ind>    // base class expects TMP and writes to it every frame.\n"
         r"\g<ind>    this.uiUnpoweredText = uiUnpowered.AddComponent<TMPro.TextMeshProUGUI>();\n"
         r"\g<ind>    this.uiUnpoweredText.enabled = false;\n"
         r"\g<ind>}"),
        (re.compile(r"GetComponentInChildren<Text>\(\)"), "GetComponentInChildren<TMPro.TextMeshProUGUI>()"),
        (re.compile(r"^\s*Start\(\);[ \t]*$", re.M),
         "typeof(Charger).GetMethod(\"Start\", System.Reflection.BindingFlags.Instance | "
         "System.Reflection.BindingFlags.NonPublic)?.Invoke(this, null);"),
    ],
    "Mods/WindSurfer/Mono/ScreenTrigger.cs": [
        (re.compile(r"public override (void (?:Awake|Update)\(\))"), r"protected override \1"),
        # The rt field is only declared for !SUBNAUTICA_STABLE but used
        # unconditionally below - declare and assign it always.
        (re.compile(r"#if !SUBNAUTICA_STABLE\r?\n(\s*)private RectTransform rt;\r?\n#endif"),
         r"\1private RectTransform rt;"),
        (re.compile(r"#if !SUBNAUTICA_STABLE\r?\n(\s*)rt = GetComponent<RectTransform>\(\);\r?\n#endif"),
         r"\1rt = GetComponent<RectTransform>();"),
        # HandReticle.SetInteractText was replaced by SetTextRaw.
        (re.compile(r"HandReticle\.main\.SetInteractText\(\"Use Terminal\"\);"),
         "HandReticle.main.SetTextRaw(HandReticle.TextType.Hand, \"Use Terminal\");\n"
         "                HandReticle.main.SetTextRaw(HandReticle.TextType.HandSubscript, string.Empty);"),
    ],
    "Mods/WindSurfer/Mono/WindSurferPowerController.cs": [
        (re.compile(r"main\.SetInteractTextRaw\(mainString, subString\);"),
         "main.SetTextRaw(HandReticle.TextType.Hand, mainString);\n"
         "            main.SetTextRaw(HandReticle.TextType.HandSubscript, subString);"),
    ],
    "Mods/WindSurfer/Mono/WindSurferOperatorController.cs": [
        # GetPrefabForTechTypeAsync lost its IOut overload.
        (re.compile(r"var prefabTask = new TaskResult<GameObject>\(\);\r?\n(\s*)yield return "
                    r"CraftData\.GetPrefabForTechTypeAsync\(platformType, false, prefabTask\);"),
         r"var prefabTask = CraftData.GetPrefabForTechTypeAsync(platformType, false);\n"
         r"\1yield return prefabTask;"),
        (re.compile(r"prefabTask\.Get\(\)"), "prefabTask.GetResult()"),
    ],
    "Mods/WindSurfer/Buildables/WindSurferOperatorPatcher.cs": [
        # VFXConstructing lost rBody and the splash fields.
        (re.compile(r"^\s*vfxConstructing\.(?:surfaceSplashSound|surfaceSplashFX|rBody) = [^;]+;[ \t]*\r?\n", re.M),
         ""),
        # The shipped bundle has no Buildbot_BeamPoints / BuildBotPaths /
        # LightsParent / InternalStorage / InteriorTrigger objects, so building
        # the Operator always threw inside GetGameObject (blueprint did nothing
        # when clicked). Create the missing holders instead of dereferencing null.
        (re.compile(r"Transform beamPointsParent = GameObjectHelpers\.FindGameObject\(prefab, \"Buildbot_BeamPoints\"\)\.transform;"),
         "Transform beamPointsParent = GameObjectHelpers.FindGameObject(prefab, \"Buildbot_BeamPoints\")?.transform;\n"
         "            if (beamPointsParent == null)\n"
         "            {\n"
         "                var beamHolder = new GameObject(\"Buildbot_BeamPoints\");\n"
         "                beamHolder.transform.SetParent(prefab.transform, false);\n"
         "                beamPointsParent = beamHolder.transform;\n"
         "            }"),
        (re.compile(r"Transform pathsParent = GameObjectHelpers\.FindGameObject\(prefab, \"BuildBotPaths\"\)\.transform;"),
         "Transform pathsParent = GameObjectHelpers.FindGameObject(prefab, \"BuildBotPaths\")?.transform;\n"
         "            if (pathsParent == null || pathsParent.childCount < 4)\n"
         "            {\n"
         "                var pathHolder = new GameObject(\"BuildBotPaths\");\n"
         "                pathHolder.transform.SetParent(prefab.transform, false);\n"
         "                for (int i = 0; i < 4; i++)\n"
         "                {\n"
         "                    var point = new GameObject(\"Path\" + i);\n"
         "                    point.transform.SetParent(pathHolder.transform, false);\n"
         "                }\n"
         "                pathsParent = pathHolder.transform;\n"
         "            }"),
        (re.compile(r"var rocketPlatformVfx = rocketPlatformReference\.GetComponentInChildren<VFXConstructing>\(\);"),
         "var rocketPlatformVfx = rocketPlatformReference != null ? rocketPlatformReference.GetComponentInChildren<VFXConstructing>() : null;"),
        (re.compile(r"vfxConstructing\.ghostMaterial = rocketPlatformVfx\.ghostMaterial;"),
         "if (rocketPlatformVfx != null) vfxConstructing.ghostMaterial = rocketPlatformVfx.ghostMaterial;"),
        (re.compile(r"var lights = prefab\.FindChild\(\"LightsParent\"\)\.AddComponent<LightingController>\(\);"),
         "var lightsParent = prefab.FindChild(\"LightsParent\");\n"
         "            if (lightsParent == null)\n"
         "            {\n"
         "                lightsParent = new GameObject(\"LightsParent\");\n"
         "                lightsParent.transform.SetParent(prefab.transform, false);\n"
         "            }\n"
         "            var lights = lightsParent.AddComponent<LightingController>();"),
        (re.compile(r"UWEHelpers\.CreateStorageContainer\(prefab\.FindChild\(\"InternalStorage\"\), prefab\.FindChild\(\"StorageRoot\"\), ClassID, \"Storage Locker\", 6, 8\);"),
         "var internalStorage = prefab.FindChild(\"InternalStorage\");\n"
         "            if (internalStorage == null)\n"
         "            {\n"
         "                internalStorage = new GameObject(\"InternalStorage\");\n"
         "                internalStorage.transform.SetParent(prefab.transform, false);\n"
         "            }\n"
         "            UWEHelpers.CreateStorageContainer(internalStorage, prefab.FindChild(\"StorageRoot\"), ClassID, \"Storage Locker\", 6, 8);"),
        (re.compile(r"var interiorTrigger = gameObject\.FindChild\(\"InteriorTrigger\"\)\.EnsureComponent<InteriorTrigger>\(\);"),
         "var triggerGo = gameObject.FindChild(\"InteriorTrigger\");\n"
         "            if (triggerGo == null)\n"
         "            {\n"
         "                triggerGo = new GameObject(\"InteriorTrigger\");\n"
         "                triggerGo.transform.SetParent(gameObject.transform, false);\n"
         "            }\n"
         "            var interiorTrigger = triggerGo.EnsureComponent<InteriorTrigger>();"),
    ],
    "Mods/AlterraGen/Mono/AlterraGenPowerManager.cs": [
        # CraftData.GetItemSize is gone; the static game TechData class kept it.
        (re.compile(r"CraftData\.GetItemSize\(techType\)"), "TechData.GetItemSize(techType)"),
    ],
    "Mods/AlterraSolarCluster/Mono/AlterraSolarClusterPowerManager.cs": [
        # PowerRelay.inboundPowerSources became private.
        (re.compile(r"_mono\.Manager\.Habitat\.powerRelay\.inboundPowerSources"),
         "FcsLegacy.GetAs<System.Collections.Generic.List<IPowerInterface>>("
         "_mono.Manager.Habitat.powerRelay, \"inboundPowerSources\")"),
    ],
    "Mods/PowerStorage/Mono/PowerStorageController.cs": [
        (re.compile(r"Manager\.GetPowerRelay\(\)\.inboundPowerSources"),
         "FcsLegacy.GetAs<System.Collections.Generic.List<IPowerInterface>>("
         "Manager.GetPowerRelay(), \"inboundPowerSources\")"),
        (re.compile(r'\$"Is Charging: \{IsCharging\(\)\}",'),
         'string.Format(FcsLocalization.Localize("Is Charging: {0}"), IsCharging()),'),
        (re.compile(r'\$"Storage: \{Mathf\.FloorToInt\(PowerSource\.power\)\} / \{Mathf\.FloorToInt\(PowerSource\.maxPower\)\} \| Percentage: \{PowerSource\.power / PowerSource\.maxPower:P0\}"'),
         'string.Format(FcsLocalization.Localize("Storage: {0} / {1} | Percentage: {2}"), '
         'Mathf.FloorToInt(PowerSource.power), Mathf.FloorToInt(PowerSource.maxPower), (PowerSource.power / PowerSource.maxPower).ToString("P0"))'),
        # The prefab has no information screen; add a small charge readout so the
        # black front panel is not mistaken for a broken display.
        (re.compile(
            r"InvokeRepeating\(nameof\(UpdateVisuals\),1f,1f\);\r?\n"
            r"\s*InvokeRepeating\(nameof\(TakePower\),1f,1f\);\r?\n"
            r"\s*\r?\n"
            r"\s*IsInitialized = true;"),
         "InvokeRepeating(nameof(UpdateVisuals),1f,1f);\n"
         "            InvokeRepeating(nameof(TakePower),1f,1f);\n"
         "\n"
         "            if (GetComponent<PowerStorageDisplay>() == null)\n"
         "            {\n"
         "                var barAnchor = GameObjectHelpers.FindGameObject(gameObject, \"BarFill\");\n"
         "                var display = gameObject.AddComponent<PowerStorageDisplay>();\n"
         "                display.Initialize(this, barAnchor != null ? barAnchor.transform : transform);\n"
         "            }\n"
         "\n"
         "            IsInitialized = true;"),
    ],
    # The solar cluster is a ground fixture; blocking constructables meant it
    # could not be placed on foundations or platform decks at all.
    "Mods/AlterraSolarCluster/Buildable/AlterraSolarClusterPatcher.cs": [
        (re.compile(r"constructable\.allowedOnConstructables = false;"),
         "constructable.allowedOnConstructables = true;"),
    ],
    "Mods/JetStreamT242/Mono/JetStreamT242Controller.cs": [
        # Fall back to a sane rpm when the biome has no configured speed.
        (re.compile(r"_motor\?\.SpeedByPass\(_powerManager\.GetBiomeData\(\)\);"),
         "var biomeSpeed = _powerManager != null ? _powerManager.GetBiomeData() : 0f;\n"
         "            if (biomeSpeed <= 0f) biomeSpeed = 250f;\n"
         "            _motor?.SpeedByPass(biomeSpeed);"),

        (re.compile(r"_unitID\.text = \$?\"UnitID: \{UnitID\}\";"),
         "if (_unitID != null) _unitID.text = string.Format(FcsLocalization.Localize(\"UnitID: {0}\"), UnitID);"),
        # The shipped bundle no longer has "Rotor" / "Blades" objects; the old
        # code NREd on FindGameObject(...).AddComponent and aborted Initialize,
        # so the turbine never got a power manager and never produced power.
        (re.compile(
            r"if \(IsUnderWater\(\) && IsUpright\(\)\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*_tilter = GameObjectHelpers\.FindGameObject\(gameObject, \"Tilter\"\)\.AddComponent<RotorHandler>\(\);\r?\n"
            r"\s*_tilter\.SetTargetAxis\(TargetAxis\.Y\);\r?\n"
            r"\r?\n"
            r"\s*_rotor = GameObjectHelpers\.FindGameObject\(gameObject, \"Rotor\"\)\.AddComponent<RotorHandler>\(\);\r?\n"
            r"\s*_rotor\.SetTargetAxis\(TargetAxis\.Y\);\r?\n"
            r"\s*\r?\n"
            r"\s*_motor = GameObjectHelpers\.FindGameObject\(gameObject, \"Blades\"\)\.AddComponent<MotorHandler>\(\);\r?\n"
            r"\s*_motor\.Initialize\(\);\r?\n"
            r"\s*\}"),
         "if (IsUnderWater() && IsUpright())\n"
         "            {\n"
         "                var tilterGo = GameObjectHelpers.FindGameObject(gameObject, \"Tilter\");\n"
         "                if (tilterGo != null)\n"
         "                {\n"
         "                    _tilter = tilterGo.AddComponent<RotorHandler>();\n"
         "                    _tilter.SetTargetAxis(TargetAxis.Y);\n"
         "                }\n"
         "\n"
         "                // The bundle merged rotor and blades into the LOD meshes;\n"
         "                // fall back to the tilt head so the turbine still runs.\n"
         "                var rotorGo = GameObjectHelpers.FindGameObject(gameObject, \"Rotor\") ?? tilterGo;\n"
         "                if (rotorGo != null && rotorGo != tilterGo)\n"
         "                {\n"
         "                    _rotor = rotorGo.AddComponent<RotorHandler>();\n"
         "                    _rotor.SetTargetAxis(TargetAxis.Y);\n"
         "                }\n"
         "\n"
         "                var bladesGo = GameObjectHelpers.FindGameObject(gameObject, \"Blades\") ?? rotorGo ?? tilterGo;\n"
         "                if (bladesGo != null)\n"
         "                {\n"
         "                    _motor = bladesGo.AddComponent<MotorHandler>();\n"
         "                    _motor.Initialize();\n"
         "                }\n"
         "            }"),
        # Old saves restore the turbine as tripped; it must run on load too.
        (re.compile(
            r"(\s*else\r?\n\s*\{\r?\n\s*DeActivateTurbine\(\);\r?\n\s*\}\r?\n)"
            r"(\s*\}\r?\n\s*\r?\n\s*_runStartUpOnEnable = false;)"),
         "\\1\n"
         "                    if (IsUnderWater() && IsUpright() && _powerManager != null)\n"
         "                    {\n"
         "                        ActivateTurbine();\n"
         "                    }\n"
         "\\2"),
        # A freshly built turbine used to start tripped and needed an
        # undiscoverable key press; start it automatically when the placement is
        # valid. Saved state still wins on load.
        (re.compile(
            r"DeActivateTurbine\(\);\r?\n"
            r"(\s*)MaterialHelpers\.ChangeEmissionStrength\(AlterraHub\.BaseBeaconLightEmissiveController, gameObject,5\);"),
         "DeActivateTurbine();\n"
         "\n"
         "            if (_savedData == null && LargeWorld.main != null && IsUnderWater() && IsUpright())\n"
         "            {\n"
         "                ActivateTurbine();\n"
         "            }\n"
         "\n"
         r"\1MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseBeaconLightEmissiveController, gameObject,5);"),
    ],
    "Mods/JetStreamT242/Mono/JetStreamT242PowerManager.cs": [
        # LargeWorld.main.GetBiome returns null while the global root is still
        # loading; biome.Trim() then threw and aborted ActivateTurbine, leaving
        # the motor at 0 rpm (blades raised but never spinning).
        (re.compile(r"if \(QPatch\.Configuration\.JetStreamT242BiomeSpeeds == null\) return 0;"),
         "if (string.IsNullOrEmpty(biome) || QPatch.Configuration.JetStreamT242BiomeSpeeds == null) return 0;"),

        # The hint hard-coded "E" while the code listens for GameInput.Button.Exit
        # (F by default), so pressing the advertised key did nothing.
        (re.compile(r'AuxPatchers\.JetStreamOnHoverInteractionFormatted\("E", _powerState\.ToString\(\)\)'),
         'AuxPatchers.JetStreamOnHoverInteractionFormatted('
         'GameInputHelpers.GetBindingName(GameInput.Button.Exit), _powerState.ToString())'),
    ],
    "Mods/AlterraSolarCluster/Mono/AlterraSolarClusterMovementManager.cs": [
        (re.compile(
            r"_rotator = GameObjectHelpers\.FindGameObject\(gameObject, \"RotorMesh\"\)\.transform;\r?\n"
            r"\s*_elevator = GameObjectHelpers\.FindGameObject\(gameObject, \"HingeMesh\"\)\.transform;"),
         "var rotatorGo = GameObjectHelpers.FindGameObject(gameObject, \"RotorMesh\")\n"
         "                            ?? GameObjectHelpers.FindGameObject(gameObject, \"meshes\")\n"
         "                            ?? gameObject;\n"
         "            _rotator = rotatorGo.transform;\n"
         "            var elevatorGo = GameObjectHelpers.FindGameObject(gameObject, \"HingeMesh\") ?? rotatorGo;\n"
         "            _elevator = elevatorGo.transform;"),
    ],
    # A Fallback manager (platform build) has no habitat; the per-second
    # connection update threw on every tick.
    "Mods/TelepowerPylon/Model/BaseTelepowerPylonManager.cs": [
        (re.compile(
            r"if \(_connectedPowerSource == null\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*_connectedPowerSource = _manager\.Habitat\.powerRelay;\r?\n"
            r"\s*\}"),
         "if (_connectedPowerSource == null && _manager.Habitat != null)\n"
         "                {\n"
         "                    _connectedPowerSource = _manager.Habitat.powerRelay;\n"
         "                }\n"
         "                if (_connectedPowerSource == null) return;"),
    ],
    "Mods/AlterraGen/Mono/AlterraGenDisplayManager.cs": [
        (re.compile(r"_unitID\.text =\$?\"UnitID: \{ ?_mono\.UnitID\}\";"),
         "_unitID.text = string.Format(FcsLocalization.Localize(\"UnitID: {0}\"), _mono.UnitID);"),
    ],
    # The shipped TelepowerPylon prefab has no "Canvas" object and no
    # "CameraPosition" marker: FindCanvas NREd (leaving every screen field null)
    # and OnHandClick locked the input before it could move the camera, which
    # left the player stuck in front of the panel with no way back.
    "Mods/TelepowerPylon/Mono/TelepowerPylonController.cs": [
        (re.compile(
            r"if \(_canvas == null\)\r?\n\s*\{\r?\n\s*_canvas = GameObjectHelpers\.FindGameObject\(gameObject, \"Canvas\"\);\r?\n\s*_canvas\?\.SetActive\(IsConstructed\);\r?\n\s*\}\r?\n\r?\n\s*var canvas = gameObject\.GetComponentInChildren<Canvas>\(\);\r?\n\s*_interactionHelper = canvas\.gameObject\.AddComponent<InterfaceInteraction>\(\);"),
         "if (_canvas == null)\n"
         "            {\n"
         "                _canvas = GameObjectHelpers.FindGameObject(gameObject, \"Canvas\")\n"
         "                          ?? GameObjectHelpers.FindGameObject(gameObject, \"Background\");\n"
         "                _canvas?.SetActive(IsConstructed);\n"
         "            }\n"
         "\n"
         "            // Do NOT synthesise a Canvas here: a Canvas covering the screen\n"
         "            // makes InterfaceInteraction.IsInRange permanently true and the\n"
         "            // panel can never be hovered / clicked.\n"
         "            var canvas = gameObject.GetComponentInChildren<Canvas>();\n"
         "            if (canvas != null)\n"
         "            {\n"
         "                _interactionHelper = canvas.gameObject.AddComponent<InterfaceInteraction>();\n"
         "            }"),
        # InterfaceInteraction may be missing when the prefab has no Canvas.
        (re.compile(r"if \(!IsInitialized \|\| !IsConstructed \|\| _interactionHelper\.IsInRange\)"),
         "if (!IsInitialized || !IsConstructed || (_interactionHelper != null && _interactionHelper.IsInRange))"),
        (re.compile(
            r"_canvas\.gameObject\.SetActive\(Manager != null\);\r?\n\s*\r?\n\s*\r?\n\s*if \(Input\.GetKeyDown\(KeyCode\.Escape\) && _isInRange\)"),
         "if (_canvas != null)\n"
         "            {\n"
         "                _canvas.gameObject.SetActive(Manager != null);\n"
         "            }\n"
         "\n"
         "            if (_telepowerPylonTrigger == null && Player.main != null)\n"
         "            {\n"
         "                // The bundle has no trigger volume; use a distance check so\n"
         "                // the panel stays usable.\n"
         "                _isInRange = (Player.main.transform.position - transform.position).sqrMagnitude <= 12.25f;\n"
         "            }\n"
         "\n"
         "            if (_isInUse && Input.GetKeyDown(KeyCode.Escape))"),
        (re.compile(
            r"_isInUse = false;\r?\n\s*SNCameraRoot\.main\.transform\.localPosition = Vector3\.zero;\r?\n\s*SNCameraRoot\.main\.transform\.localRotation = Quaternion\.identity;\r?\n\s*ExitLockedMode\(\);\r?\n\s*_playerBody\.SetActive\(true\);"),
         "_isInUse = false;\n"
         "            if (SNCameraRoot.main != null)\n"
         "            {\n"
         "                SNCameraRoot.main.transform.localPosition = Vector3.zero;\n"
         "                SNCameraRoot.main.transform.localRotation = Quaternion.identity;\n"
         "            }\n"
         "            ExitLockedMode();\n"
         "            if (MainCameraControl.main != null) MainCameraControl.main.enabled = true;\n"
         "            if (_playerBody != null) _playerBody.SetActive(true);"),
        (re.compile(
            r"if \(state\)\r?\n\s*\{\r?\n\s*_screenBlock\.SetActive\(false\);\r?\n\s*MainCameraControl\.main\.enabled = false;"),
         "if (state)\n"
         "            {\n"
         "                _screenBlock?.SetActive(false);\n"
         "                if (MainCameraControl.main != null) MainCameraControl.main.enabled = false;"),
        (re.compile(
            r"MainCameraControl\.main\.enabled = true;\r?\n\s*_screenBlock\.SetActive\(true\);"),
         "if (MainCameraControl.main != null) MainCameraControl.main.enabled = true;\n"
         "            _screenBlock?.SetActive(true);"),
        (re.compile(
            r"InterceptInput\(true\);\r?\n\s*_isInUse = true;\r?\n\s*var hudCameraPos = _cameraPosition\.transform\.position;\r?\n\s*var hudCameraRot = _cameraPosition\.transform\.rotation;"),
         "var anchor = _cameraPosition != null ? _cameraPosition.transform : transform;\n"
         "            InterceptInput(true);\n"
         "            _isInUse = true;\n"
         "            var hudCameraPos = anchor.position;\n"
         "            var hudCameraRot = anchor.rotation;"),
        (re.compile(
            r"_status\.text = \$\"Mark: \{upgrade\} \| Frequency Slots: \{checkedAmount\}/\{_baseTelepowerPylonManager\.GetMaxConnectionLimit\(\)\}\";"),
         "_status.text = string.Format(FcsLocalization.Localize(\"Mark: {0} | Frequency Slots: {1}/{2}\"),\n"
         "                upgrade, checkedAmount, _baseTelepowerPylonManager.GetMaxConnectionLimit());"),
        # The bundle has no "Pull/Push Scroll View" objects, so the content
        # references stay null and RefreshUI (called from the 0.2 s timer and at
        # the end of Initialize) threw before IsInitialized could be set - the
        # panel then never accepted a click.
        (re.compile(
            r"private void ClearPullGrid\(\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*foreach \(Transform item in _pullGridContent\.transform\)"),
         "private void ClearPullGrid()\n"
         "        {\n"
         "            if (_pullGridContent == null) { _trackedPullFrequencyItem.Clear(); return; }\n"
         "            foreach (Transform item in _pullGridContent.transform)"),
        (re.compile(
            r"private void ClearPushGrid\(\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*foreach \(Transform item in _pushGridContent\.transform\)"),
         "private void ClearPushGrid()\n"
         "        {\n"
         "            if (_pushGridContent == null) { _trackedPushFrequencyItem.Clear(); return; }\n"
         "            foreach (Transform item in _pushGridContent.transform)"),
        (re.compile(r"^\s*prefab\.transform\.SetParent\(_pullGridContent\.transform, false\);[ \t]*$", re.M),
         "            if (_pullGridContent != null) prefab.transform.SetParent(_pullGridContent.transform, false);"),
        (re.compile(r"^\s*prefab\.transform\.SetParent\(_pushGridContent\.transform, false\);[ \t]*$", re.M),
         "            if (_pushGridContent != null) prefab.transform.SetParent(_pushGridContent.transform, false);"),
        # Devices on third-party platforms have no habitat, so no manager was
        # ever attached; Start NREd on RegisterPylon and the pylon stayed inert.
        (re.compile(
            r"InvokeRepeating\(nameof\(CheckTeleportationComplete\), 0\.2f, 0\.2f\);\r?\n"
            r"\s*InvokeRepeating\(nameof\(UpdateStatus\), 1f, 1f\);\r?\n"
            r"\s*_baseTelepowerPylonManager\.RegisterPylon\(this\);\r?\n"
            r"\s*Manager\.NotifyByID\(TelepowerPylonBuildable\.TelepowerPylonTabID, \"PylonBuilt\"\);"),
         "if (_baseTelepowerPylonManager == null)\n"
         "            {\n"
         "                // No habitat manager (platform build): run this pylon from\n"
         "                // its own manager so the panel and frequency grids work.\n"
         "                _baseTelepowerPylonManager = gameObject.AddComponent<BaseTelepowerPylonManager>();\n"
         "                BaseTelepowerPylonManager.RegisterPylonManager(_baseTelepowerPylonManager);\n"
         "            }\n"
         "\n"
         "            InvokeRepeating(nameof(CheckTeleportationComplete), 0.2f, 0.2f);\n"
         "            InvokeRepeating(nameof(UpdateStatus), 1f, 1f);\n"
         "            _baseTelepowerPylonManager.RegisterPylon(this);\n"
         "            Manager?.NotifyByID(TelepowerPylonBuildable.TelepowerPylonTabID, \"PylonBuilt\");"),
        # The bundle has no "Trigger" object; the NRE aborted Initialize and
        # left every screen reference null.
        (re.compile(r"^(\s*)InitializePylonTrigger\(\);[ \t]*$", re.M),
         r"\1try { InitializePylonTrigger(); }\n"
         r'\1catch (System.Exception e) { QuickLogger.Warning("[FCS] Pylon trigger: " + e.Message); }'),
        # GoToPage ran from Start before Initialize had created the toggles.
        (re.compile(
            r"if \(mode == TelepowerPylonMode\.PUSH\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*_pushToggle\.isOn = true;\r?\n"
            r"\s*\}"),
         "if (mode == TelepowerPylonMode.PUSH && _pushToggle != null)\n"
         "            {\n"
         "                _pushToggle.isOn = true;\n"
         "            }"),
        (re.compile(
            r"if \(mode == TelepowerPylonMode\.PULL\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*_pullToggle\.isOn = true;\r?\n"
            r"\s*\}"),
         "if (mode == TelepowerPylonMode.PULL && _pullToggle != null)\n"
         "            {\n"
         "                _pullToggle.isOn = true;\n"
         "            }"),
        # Start ran with a null _particles array (Initialize aborted) and a
        # Fallback manager without a habitat.
        (re.compile(
            r"if \(Manager == null\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*foreach \(ParticleSystem particle in _particles\)\r?\n"
            r"\s*\{\r?\n"
            r"\s*particle\.Stop\(\);\r?\n"
            r"\s*\}\r?\n"
            r"\s*\}\r?\n"
            r"\s*else\r?\n"
            r"\s*\{\r?\n"
            r"\s*_baseTelepowerPylonManager =\s*Manager\.Habitat\.gameObject\.GetComponentInChildren<BaseTelepowerPylonManager>\(\);\r?\n"
            r"\s*\}"),
         "if (_particles != null)\n"
         "            {\n"
         "                foreach (ParticleSystem particle in _particles)\n"
         "                {\n"
         "                    particle?.Stop();\n"
         "                }\n"
         "            }\n"
         "\n"
         "            if (Manager != null && Manager.Habitat != null)\n"
         "            {\n"
         "                _baseTelepowerPylonManager = Manager.Habitat.gameObject.GetComponentInChildren<BaseTelepowerPylonManager>();\n"
         "            }"),
    ],
}

CSPROJ = """<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <TargetFramework>net472</TargetFramework>
    <AssemblyName>FCS_EnergySolutions</AssemblyName>
    <RootNamespace>FCS_EnergySolutions</RootNamespace>
    <LangVersion>11.0</LangVersion>
    <AllowUnsafeBlocks>true</AllowUnsafeBlocks>
    <GenerateAssemblyInfo>true</GenerateAssemblyInfo>
    <Version>{version}</Version>
    <AssemblyVersion>{version}</AssemblyVersion>
    <FileVersion>{version}</FileVersion>
    <AppendTargetFrameworkToOutputPath>false</AppendTargetFrameworkToOutputPath>
    <OutputPath>bin\\Build\\</OutputPath>
    <DebugType>none</DebugType>
    <DefineConstants>SUBNAUTICA;SUBNAUTICA_STABLE</DefineConstants>
    <NoWarn>CS0618;CS0108;CS0649;CS0169;CS0414;CS0472;CS0436;CS1998;CS4014</NoWarn>
    <GameDir>{game}</GameDir>
    <ManagedDir>$(GameDir)\\Subnautica_Data\\Managed</ManagedDir>
  </PropertyGroup>
  <ItemGroup>
    <Reference Include="Microsoft.CSharp" />
    <Reference Include="BepInEx"><HintPath>$(GameDir)\\BepInEx\\core\\BepInEx.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="0Harmony"><HintPath>$(GameDir)\\BepInEx\\core\\0Harmony.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="Nautilus"><HintPath>$(GameDir)\\BepInEx\\plugins\\Nautilus\\Nautilus.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="FCS_AlterraHub"><HintPath>..\\FCS_AlterraHub\\bin\\Build\\FCS_AlterraHub.dll</HintPath><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Assembly-CSharp.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Assembly-CSharp-firstpass.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\UnityEngine.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\UnityEngine.*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Unity.*.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\FMODUnity.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\Newtonsoft.Json.dll"><Private>false</Private></Reference>
    <Reference Include="$(ManagedDir)\\LitJson.dll"><Private>false</Private></Reference>
  </ItemGroup>
</Project>
"""

PLUGIN = """using System;
using System.IO;
using System.Reflection;
using BepInEx;

namespace FCS_EnergySolutions
{
    /// <summary>
    /// BepInEx entry point for the Energy Solutions catalog.
    /// </summary>
    [BepInPlugin("com.fcstudios.energysolutions", "FCS Energy Solutions (Nautilus Edition)", "1.0.2.1")]
    [BepInDependency("com.fcstudios.alterrahub", "1.0.1.91")]
    [BepInDependency("com.snmodding.nautilus", "1.0.0.47")]
    [BepInIncompatibility("com.ahk1221.smlhelper")]
    [BepInProcess("Subnautica.exe")]
    public class Plugin : BaseUnityPlugin
    {
        private void Awake()
        {
            string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            FcsLocalization.RegisterFolder(Path.Combine(folder, "language"));

            try
            {
                new QPatch().Patch();
                Logger.LogInfo("[FCS] Energy Solutions started");
            }
            catch (Exception ex)
            {
                Logger.LogError("[FCS] Energy Solutions failed to initialize: " + ex);
            }
        }
    }
}
"""


def rewrite(text):
    for pattern, replacement in REWRITES:
        text = pattern.sub(replacement, text)
    return text


def copy_sources(source_dir, dest_dir):
    """Copy only the files the original (non-SDK) csproj actually compiled."""
    csproj = source_dir / (source_dir.name + ".csproj")
    includes = re.findall(r'<Compile Include="([^"]+)"',
                          csproj.read_text(encoding="utf-8-sig", errors="replace"))
    count = 0
    for item in includes:
        rel = Path(item.replace("\\", "/"))
        # SDK projects auto-generate assembly info; the original AssemblyInfo
        # attributes would collide with it.
        if rel.parts[0] == "Properties":
            continue
        path = source_dir / rel
        if not path.exists():
            print("  WARN missing source:", item)
            continue
        target = dest_dir / rel
        target.parent.mkdir(parents=True, exist_ok=True)
        text = path.read_text(encoding="utf-8-sig", errors="replace")
        text = rewrite(text)
        extra = FILE_REWRITES.get(str(rel).replace("\\", "/"))
        if extra:
            for pattern, replacement in extra:
                text = pattern.sub(replacement, text)
        target.write_text(text, encoding="utf-8")
        count += 1
    return count


def copy_common(dest_dir):
    target_root = dest_dir / "FCSCommon" / "Utilities"
    target_root.mkdir(parents=True, exist_ok=True)
    for name in ("QuickLogger.cs", "CouroutineManager.cs"):
        text = (UP / "FCSCommon" / "Utilities" / name).read_text(encoding="utf-8-sig", errors="replace")
        (target_root / name).write_text(
            rewrite(text).replace("QModServices.Main.GetMyMod().DisplayName", '"FCS"'),
            encoding="utf-8")


def inject(dest_dir):
    source = ROOT / "work" / "inject" / dest_dir.name
    if not source.exists():
        return
    for path in source.rglob("*"):
        if not path.is_file():
            continue
        target = dest_dir / path.relative_to(source)
        target.parent.mkdir(parents=True, exist_ok=True)
        shutil.copy2(path, target)
        print("  injected:", path.relative_to(source))


def main():
    if DEST.exists():
        shutil.rmtree(DEST)
    DEST.mkdir(parents=True)

    n = copy_sources(UP / "FCS_EnergySolutions", DEST)
    copy_common(DEST)
    inject(DEST)

    (DEST / "FCS_EnergySolutions.csproj").write_text(
        CSPROJ.format(version=VERSION, game=GAME), encoding="utf-8")
    (DEST / "Plugin.cs").write_text(PLUGIN, encoding="utf-8")
    (DEST / "language").mkdir(exist_ok=True)
    print("copied:", n, "Energy .cs into", DEST)


if __name__ == "__main__":
    main()
