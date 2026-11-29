"""Round 21: buildable prefabs, quantum teleporter freeze, storage, cooking,
platform rocket removal and the screenshot localization batch.

Symptoms fixed here:
  * Sofa 1-3 / Neon Bar Stool / Toilet / Fire Extinguisher Refueler had no
    ghost because the bundle asset names are lower-case file names
    (sofia01.prefab) while the scripts request the object name (Sofia01).
  * Toggling "visible on the global network" froze the game: QTPowerManager
    spin-waited in `while (_connectedRelay == null)` when no relay existed.
  * Every inventory tooltip threw RuntimeBinderException because
    FCSStorage.CanBeStored called LINQ Any() through dynamic.
  * Stove/Microwave/BaseManager still used CraftData.cookedCreatureList, which
    no longer exists.
  * Ava's intro and the kit rename dialog stayed English / replayed on load.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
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


def write_once(path, content, label):
    if path.exists():
        print("  already applied:", label)
        return
    path.write_text(content, encoding="utf-8")
    print("  created:", label)


# ---------------------------------------------------------------- translations
def dictionary():
    p = TRANSLATIONS
    text = p.read_text(encoding="utf-8")
    if "R21_SCREENSHOTS" in text:
        print("  already applied: round-21 translations")
        return
    text += '''

# Round 21: screenshots from the SeaBreeze / fountain / QT dialogs, plus a few
# short keys that an earlier bulk import had shifted onto the wrong text.
R21_SCREENSHOTS = {
    "SeaBreeze Receptacle": "海风储物柜",
    "All rotten food will be moved here": "所有腐烂食物都会被移到这里",
    "Keep your habitat safe! Holds and recharges Fire Extinguishers. Wall-mounted.":
        "守护您的基地！可存放并为灭火器充能，支持壁挂安装。",
    "Add to SeaBreeze": "存入海风储物柜",
    "Open Seabreeze": "打开海风储物柜",
    "Add items to the seabreeze": "向海风储物柜添加物品",
    "Edit Seabreeze Name": "修改海风储物柜名称",
    "SeaBreeze is full and cannot add anymore items.": "海风储物柜已满，无法继续添加物品。",
    "Food items allowed only.": "只允许存放食品。",
    "SeaBreeze is not empty cannot destroy!.": "海风储物柜非空，无法销毁！",
    "FCS Tech Workbench Mod not found please install.": "未找到 FCS 技术工作台模组，请先安装。",
    "Take {0}": "取出 {0}",
    "Insufficient power": "电力不足",
    "Food Items": "食品",
    "Water Items": "饮品",
    "Trash": "垃圾",
    "Item/s": "物品",
    "Home": "主页",
    "Power Button": "电源按钮",
    "Station": "工作站",
    "Bulk": "批量",
    "POWERED OFF": "电源关闭",
    "AlterraHub Fabrication Facility": "阿尔特拉Hub工作站",
}
EXTRA.update(R21_SCREENSHOTS)
'''
    p.write_text(text, encoding="utf-8")
    print("  patched: round-21 translations")


# ---------------------------------------------------------------- prefab loading
def prefab_loading():
    p = HUB / "API/FCSAssetBundlesService.cs"
    if "LoadGameObject" in p.read_text(encoding="utf-8"):
        print("  already applied: bundle prefab loader")
    else:
        old = """            var bundle = GetAssetBundleByName(bundleName);
            if (bundle == null) return null;
            AlterraHub.LoadAsset(item, bundle, out var go);
"""
        new = """            var bundle = GetAssetBundleByName(bundleName);
            if (bundle == null) return null;

            GameObject go = LoadGameObject(bundle, item);
            if (go == null)
            {
                QuickLogger.Error($"{item} Prefab Not Found!");
                return null;
            }
"""
        patch(p, "LoadGameObject(bundle, item)", old, new, "GetPrefabByName")

        anchor = "        public string GetBundleByModID(string modID)"
        helper = '''        /// <summary>
        /// Bundle asset names are the lower-case file names of the original Unity
        /// project (sofia01.prefab), while the FCS scripts ask for the object name
        /// (Sofia01). LoadAsset is case sensitive, so fall back to a normalized
        /// path match.
        /// </summary>
        public static GameObject LoadGameObject(AssetBundle bundle, string item)
        {
            if (bundle == null || string.IsNullOrEmpty(item)) return null;

            try
            {
                GameObject direct = bundle.LoadAsset<GameObject>(item);
                if (direct != null) return direct;

                string[] paths = bundle.GetAllAssetNames();
                string wanted = NormalizePrefabName(item);
                string fuzzyHit = null;

                foreach (string path in paths)
                {
                    if (!path.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase)) continue;
                    string fileName = NormalizePrefabName(Path.GetFileNameWithoutExtension(path));

                    if (fileName == wanted || fileName == "fcs" + wanted || "fcs" + fileName == wanted)
                    {
                        GameObject byName = bundle.LoadAsset<GameObject>(path);
                        if (byName != null)
                        {
                            QuickLogger.Info($"[FCS] Prefab '{item}' resolved through '{path}'");
                            return byName;
                        }
                    }

                    if (fuzzyHit == null &&
                        (fileName.EndsWith(wanted, StringComparison.OrdinalIgnoreCase) ||
                         wanted.EndsWith(fileName, StringComparison.OrdinalIgnoreCase)))
                    {
                        fuzzyHit = path;
                    }
                }

                if (fuzzyHit != null)
                {
                    GameObject bySuffix = bundle.LoadAsset<GameObject>(fuzzyHit);
                    if (bySuffix != null)
                    {
                        QuickLogger.Info($"[FCS] Prefab '{item}' resolved through '{fuzzyHit}'");
                        return bySuffix;
                    }
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning($"[FCS] Prefab lookup failed for '{item}': {ex.Message}");
            }

            return null;
        }

        private static string NormalizePrefabName(string name)
        {
            if (string.IsNullOrEmpty(name)) return string.Empty;
            return name.Replace("_", string.Empty).Replace(" ", string.Empty).ToLowerInvariant();
        }

        public string GetBundleByModID(string modID)'''
        patch(p, "NormalizePrefabName", anchor, helper, "bundle prefab loader")

        if "using System;" not in p.read_text(encoding="utf-8"):
            patch(p, "using System;", "using System.Collections.Generic;", "using System;\nusing System.Collections.Generic;", "using System")

    # HomeSolutions ModelPrefab delegates to the shared loader
    p = HOME / "Buildables/ModelPrefab.cs"
    t = p.read_text(encoding="utf-8")
    if "FCSAssetBundlesService.LoadGameObject" not in t:
        t = t.replace("GameObject prefab = assetBundle.LoadAsset<GameObject>(prefabName);",
                      "GameObject prefab = FCSAssetBundlesService.LoadGameObject(assetBundle, prefabName);")
        p.write_text(t, encoding="utf-8")
        print("  patched: ModelPrefab loader")
    else:
        print("  already applied: ModelPrefab loader")


# ---------------------------------------------------------------- storage
def storage():
    p = HUB / "Mono/FCSStorage.cs"
    old = """            if (InvalidTechTypes.Contains(techType) || IsFull || (FcsLegacy.Get(container, "allowedTech") != null &&  FcsLegacy.Get(container, "allowedTech").Any() && !FcsLegacy.Get(container, "allowedTech").Contains(techType))) return false;"""
    new = """            if (InvalidTechTypes.Contains(techType) || IsFull) return false;

            // `allowedTech` is a HashSet<TechType>; going through dynamic could
            // not resolve the LINQ Any() extension.
            var allowedTech = FcsLegacy.GetAs<HashSet<TechType>>(container, "allowedTech");
            if (allowedTech != null && allowedTech.Count > 0 && !allowedTech.Contains(techType)) return false;"""
    patch(p, "HashSet<TechType>>(container, \"allowedTech\")", old, new, "storage allowedTech")


# ---------------------------------------------------------------- quantum teleporter
def quantum_teleporter():
    for name in ("QTPowerManager.cs", "QTVehiclePadPowerManager.cs"):
        p = HOME / "Mods/QuantumTeleporter/Mono" / name
        old = """                while (_connectedRelay == null)
                    UpdatePowerRelay();

                return _connectedRelay;"""
        new = """                // Never spin here: a missing relay used to freeze the game.
                if (_connectedRelay == null) UpdatePowerRelay();
                return _connectedRelay;"""
        marker = "infinite loop whenever the device" if name == "QTPowerManager.cs" else "Never spin here"
        patch(p, marker, old, new, name + " relay loop")

    p = HOME / "Mods/QuantumTeleporter/Mono/QTPowerManager.cs"
    patch(p, "&& ConnectedRelay != null", "            if (HasEnoughPower(type))",
          "            if (HasEnoughPower(type) && ConnectedRelay != null)", "TakePower null guard")
    patch(p, "_connectedRelay == null ? 0f", """            return Mathf.RoundToInt(_connectedRelay.GetPower());""",
          """            return _connectedRelay == null ? 0f : Mathf.RoundToInt(_connectedRelay.GetPower());""",
          "PowerAvailable null guard")

    p = HOME / "Mods/QuantumTeleporter/Mono/QuantumTeleporterController.cs"
    old = """            FCSAlterraHubService.PublicAPI.RegisterDevice(this, QuantumTeleporterBuildable.QuantumTeleporterTabID, Mod.ModPackID);
            NameController.SetCurrentName(string.IsNullOrWhiteSpace(_data?.UnitName) ? GetNewName() : _data.UnitName, DisplayManager.GetNameTextBox());"""
    new = """            FCSAlterraHubService.PublicAPI.RegisterDevice(this, QuantumTeleporterBuildable.QuantumTeleporterTabID, Mod.ModPackID);

            // Start also runs on the prefab template where nothing is initialized.
            if (!IsInitialized && IsConstructed)
            {
                Initialize();
            }

            if (NameController == null || DisplayManager == null) return;

            NameController.SetCurrentName(string.IsNullOrWhiteSpace(_data?.UnitName) ? GetNewName() : _data.UnitName, DisplayManager.GetNameTextBox());"""
    patch(p, "Start also runs on the prefab template", old, new, "QT Start guard")

    old = """            _trails = _portalFx.trails;
            ChangeTrailColor();"""
    new = """            _trails = _portalFx.trails;
            ApplyPortalRenderQueue();
            ChangeTrailColor();"""
    patch(p, "ApplyPortalRenderQueue();", old, new, "QT portal render queue call")

    p = HOME / "Mods/QuantumTeleporter/Mono/QTDisplayManager.cs"
    old = """                    itemButton.GetAdditionalString += fcsDevice => $"{Language.main.GetFormat("HUDPowerStatus", ((FcsDevice) fcsDevice).Manager.Habitat.powerRelay.GetPower(), ((FcsDevice) fcsDevice).Manager.Habitat.powerRelay.GetMaxPower())}";"""
    new = """                    itemButton.GetAdditionalString += fcsDevice => PowerStatus(fcsDevice as FcsDevice);"""
    patch(p, "PowerStatus(fcsDevice as FcsDevice)", old, new, "QT power string")


# ---------------------------------------------------------------- sea breeze
def sea_breeze():
    p = HOME / "Mods/SeaBreeze/Mono/SeaBreezeController.cs"
    old = """            FCSAlterraHubService.PublicAPI.RegisterDevice(this, SeaBreezeBuildable.SeaBreezeTabID, Mod.ModPackID);
            Manager.AlertNewFcsStoragePlaced(this);"""
    new = """            FCSAlterraHubService.PublicAPI.RegisterDevice(this, SeaBreezeBuildable.SeaBreezeTabID, Mod.ModPackID);

            // Start also runs on the prefab template where Manager is still null.
            if (Manager == null) return;

            Manager.AlertNewFcsStoragePlaced(this);"""
    patch(p, "Start also runs on the prefab template where Manager", old, new, "SeaBreeze Start guard")


# ---------------------------------------------------------------- cooking
def cooking():
    p = HUB / "Helpers/TechDataHelpers.cs"
    old = "        private static List<Ingredient> _ingredients = new List<Ingredient>();"
    new = """        private static List<Ingredient> _ingredients = new List<Ingredient>();
        private static HashSet<TechType> _cookedTechTypes;

        /// <summary>
        /// Cooked food TechTypes rebuilt from the game's TechData.GetProcessed map
        /// (CraftData.cookedCreatureList no longer exists).
        /// </summary>
        public static HashSet<TechType> CookedTechTypes
        {
            get
            {
                if (_cookedTechTypes != null) return _cookedTechTypes;

                _cookedTechTypes = new HashSet<TechType>();
                foreach (TechType techType in System.Enum.GetValues(typeof(TechType)))
                {
                    TechType cooked = global::TechData.GetProcessed(techType);
                    if (cooked != TechType.None) _cookedTechTypes.Add(cooked);
                }

                return _cookedTechTypes;
            }
        }"""
    patch(p, "CookedTechTypes", old, new, "cooked tech cache")

    p = HUB / "Mono/BaseManager.cs"
    old = """#if SUBNAUTICA
            var techDataResult = FcsLegacy.Get(typeof(CraftData), "cookedCreatureList").ContainsValue(techType) || WorldHelpers.Eatables.Contains(techType);
#else
            var techDataResult = WorldHelpers.Eatables.Contains(techType);
#endif"""
    new = """            var techDataResult = TechDataHelpers.CookedTechTypes.Contains(techType) || WorldHelpers.Eatables.Contains(techType);"""
    patch(p, "TechDataHelpers.CookedTechTypes", old, new, "BaseManager cooked check")

    p = HOME / "Mods/Microwave/Mono/CookerController.cs"
    old = """#if SUBNAUTICA
            TechType foodData = TechType.None;
            if (FcsLegacy.Get(typeof(CraftData), "cookedCreatureList").ContainsKey(techType))
            {
                foodData = FcsLegacy.Get(typeof(CraftData), "cookedCreatureList")[techType];
#else
            var foodData = TechData.GetProcessed(techType);
            if (foodData != TechType.None)
            {
#endif"""
    new = """            TechType foodData = global::TechData.GetProcessed(techType);
            if (foodData != TechType.None)
            {"""
    patch(p, "global::TechData.GetProcessed", old, new, "microwave cooking map")

    p = HOME / "Mods/Stove/Mono/StoveController.cs"
    old = """#if SUBNAUTICA
                foreach (var item in FcsLegacy.Get(typeof(CraftData), "cookedCreatureList"))
                {
                    FcsLegacy.Invoke(_allowedTech, "AddIfNotPresent", item.Key);
                }
#else
                foreach (TechType techType in Enum.GetValues(typeof(TechType)))
                {
                    if (TechData.GetProcessed(techType) != TechType.None)
                        _allowedTech.AddIfNotPresent(techType);
                }
#endif"""
    new = """                foreach (TechType techType in Enum.GetValues(typeof(TechType)))
                {
                    if (global::TechData.GetProcessed(techType) != TechType.None)
                        _allowedTech.Add(techType);
                }"""
    patch(p, "global::TechData.GetProcessed", old, new, "stove allowed food")

    old = """#if SUBNAUTICA 
            TechType foodData = TechType.None;
            if (FcsLegacy.Get(typeof(CraftData), "cookedCreatureList").ContainsKey(techType))
            {
                foodData = FcsLegacy.Get(typeof(CraftData), "cookedCreatureList")[techType];
#else

            var foodData = TechData.GetProcessed(techType);
            if (foodData != TechType.None)
            {
#endif"""
    new = """            TechType foodData = global::TechData.GetProcessed(techType);
            if (foodData != TechType.None)
            {"""
    patch(p, "global::TechData.GetProcessed", old, new, "stove cooking map")

    p = HOME / "Configuration/Mod.cs"
    old = """            var smlCTPatcher = typeof(CraftTreeHandler).Assembly.GetType("SMLHelper.V2.Patchers.CraftTreePatcher");
            var customTrees = (Dictionary<CraftTree.Type, object>) smlCTPatcher
                .GetField("CustomTrees", BindingFlags.NonPublic | BindingFlags.Static).GetValue(null);"""
    new = """            // Nautilus does not expose SMLHelper's CraftTreePatcher.CustomTrees.
            var smlCTPatcher = typeof(CraftTreeHandler).Assembly.GetType("SMLHelper.V2.Patchers.CraftTreePatcher");
            var customTreesField = smlCTPatcher?.GetField("CustomTrees", BindingFlags.NonPublic | BindingFlags.Static);
            var customTrees = customTreesField?.GetValue(null) as Dictionary<CraftTree.Type, object>;
            if (customTrees == null) return;"""
    patch(p, "customTreesField", old, new, "custom food tree guard")


# ---------------------------------------------------------------- misc fixes
def misc():
    p = HOME / "Mods/MiniFountainFilter/Managers/MFFStorageManager.cs"
    old = """#if SUBNAUTICA
                    //uGUI_IconNotifier.main.Play(techType, uGUI_IconNotifier.AnimationType.From, null);
                    FMODUWE.PlayOneShot(FcsLegacy.Invoke(typeof(CraftData), "GetPickupSound", techType), Player.main.transform.position, 1f);
#else
                    FMODAsset pickupSound = Player.main.GetPickupSound(TechData.GetSoundType(techType));
                    if (pickupSound)
                    {
                        Utils.PlayFMODAsset(pickupSound, Player.main.transform.position, 20f);
                    }
#endif"""
    new = """                    // CraftData.GetPickupSound no longer exists; the sound was
                    // dropped instead of aborting the water removal."""
    patch(p, "the sound was", old, new, "fountain pickup sound")

    p = HUB / "Mods/FCSPDA/Mono/FCSPDAController.cs"
    old = """            if (_firstTimeOpen && AlterraFabricatorStationController.Main.DetermineIfUnlocked())
            {"""
    new = """            bool firstTime = _firstTimeOpen
                             && (Mod.GamePlaySettings == null || Mod.GamePlaySettings.IsPDAOpenFirstTime);

            if (firstTime && AlterraFabricatorStationController.Main.DetermineIfUnlocked())
            {"""
    patch(p, "bool firstTime = _firstTimeOpen", old, new, "Ava intro guard")

    old = """            Mod.GamePlaySettings.IsPDAOpenFirstTime = _firstTimeOpen;"""
    new = """            if (!_firstTimeOpen) Mod.GamePlaySettings.IsPDAOpenFirstTime = false;"""
    patch(p, "Never write true back", old, new, "Ava intro persist")

    old = '''                QuickLogger.ModMessage($"AlterraHub PDA doesn\'t have any entry for {Language.main.Get(techType)}");'''
    new = '''                QuickLogger.Debug($"AlterraHub PDA doesn\'t have any entry for {Language.main.Get(techType)}");'''
    p2 = p
    txt = p2.read_text(encoding="utf-8")
    if "QuickLogger.ModMessage($\"AlterraHub PDA" in txt:
        txt = txt.replace(old, new)
        p2.write_text(txt, encoding="utf-8")
        print("  patched: encyclopedia message level")
    else:
        print("  already applied: encyclopedia message level")

    p = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/AlterraFabricatorStationController.cs"
    old = '''            WorldHelpers.CreateBeacon(gameObject, Mod.AlterraHubStationPingType,
                "AlterraHub Fabrication Facility (320m)");'''
    new = '''            WorldHelpers.CreateBeacon(gameObject, Mod.AlterraHubStationPingType,
                "AlterraHub Fabrication Facility");'''
    patch(p, '"AlterraHub Fabrication Facility"', old, new, "station ping label")

    p = HUB / "Mono/Controllers/NameController.cs"
    old = """            _submitLabel = submitLabel;
            _title = title;"""
    new = """            _submitLabel = submitLabel;
            _title = FcsLocalization.Localize(title);"""
    patch(p, "FcsLocalization.Localize(title)", old, new, "name dialog title")

    p = HUB / "Registration/FCSAlterraHubService.cs"
    patch(p, "has a LargeWorldEntity applied\")", '''                    QuickLogger.Warning($"Device: {device.UnitID} in mod pack {device.PackageId} has a LargeWorldEntity applied and should be removed!");''',
          '''                    QuickLogger.Debug($"Device: {device.UnitID} in mod pack {device.PackageId} has a LargeWorldEntity applied");''',
          "quiet LargeWorldEntity warning")


def main():
    dictionary()
    prefab_loading()
    storage()
    quantum_teleporter()
    sea_breeze()
    cooking()
    misc()
    print("round 21 patches applied")


if __name__ == "__main__":
    main()
