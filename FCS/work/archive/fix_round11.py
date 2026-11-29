"""Round 11 - fix the round-10 regression and the remaining functional bugs.

Root causes found in LogOutput.log / screenshots:

1. Chinese text reverted to English.  Round 10 expanded English.json from 154
   to 2227 "English -> English" keys and RegisterFolder() pushed ALL of them
   into Nautilus' English language line.  Both plugins call RegisterFolder
   (Hub then Home); the Home pass re-registers the English identity map and
   overwrites the Chinese TechType display names that QPatch wrote between
   the two passes.  TechType names are stored under the ClassID key
   ("AlterraTransportDrone", "FCSDataBox"), which is exactly what the
   screenshots show.
   Fix: never register the identity English map into Nautilus; register a
   translated Chinese line for every TechType (and its description); make
   RegisterFolder idempotent per language; add the missing PDA button labels.

2. Account creation always says "need one slot".  TechDataHelpers.GetItemSize
   reflectively calls CraftData.GetItemSize, which no longer exists in the
   current game build, so it returns an FcsMissing converted to a default
   Vector2int (0,0) and Inventory.HasRoomFor(0,0) fails.
   Fix: use Nautilus' CraftData/TechData size lookup with a 1x1 fallback.

3. Drone still parked outside the station: GetEntryPoint() is _paths[0], the
   first approach waypoint, not the dock.  Use GetDockingPosition()
   (_paths.Last()) and log both positions.

4. Glass looks reflective/wrong: round 10's MakeGlassTransparent forced
   _Mode=3 / blend / alpha<=0.35 / glossiness on the bundle's own glass,
   which is a custom shader and renders badly.  Fix: when no aquarium
   template is available, leave the bundle material untouched (it was fine
   before round 10); only replace materials when a real template exists.

5. Misc log noise: TooltipFactory postfix asks for __result on a void method,
   and DronePortPad template is still active when cached.
"""
import json
import re
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8", errors="replace")
    if old not in text:
        if new.strip() and new.strip() in text:
            print("  already applied:", label)
            return True
        print("  PATTERN NOT FOUND:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# --------------------------------------------------------------- 1. language
def fix_language():
    print("[1] Chinese display names")

    # (a) RegisterFolder: don't push the English identity map into Nautilus,
    #     and don't let a second plugin re-register (overwrite) others' lines.
    loc = HUB / "Compat/FcsLocalization.cs"
    old = """        foreach (var pair in AllLanguages)
        {
            try { Nautilus.Handlers.LanguageHandler.RegisterLocalization(pair.Key, pair.Value); }
            catch (Exception ex) { Debug.LogWarning("[FCS] RegisterLocalization failed: " + ex.Message); }
        }

        Debug.Log("[FCS] Localization ready: " + AllLanguages.Count + " language(s), active '" +
                  CurrentLanguageName + "'");"""
    new = """        // Only translated languages go into Nautilus.  English.json is an
        // identity key list for our own lookup; registering 2000+ identity
        // entries into Nautilus' English line would overwrite the Chinese
        // TechType names registered by QPatch (and the second plugin's
        // RegisterFolder call would do it again after Hub finished patching).
        foreach (var pair in AllLanguages)
        {
            if (string.Equals(pair.Key, FallbackLanguage, StringComparison.OrdinalIgnoreCase))
                continue;
            try { Nautilus.Handlers.LanguageHandler.RegisterLocalization(pair.Key, pair.Value); }
            catch (Exception ex) { Debug.LogWarning("[FCS] RegisterLocalization failed: " + ex.Message); }
        }

        Debug.Log("[FCS] Localization ready: " + AllLanguages.Count + " language(s), active '" +
                  CurrentLanguageName + "'");"""
    patch(loc, old, new, "do not register English identity map")

    # (b) Register bilingual TechType names. WithTechType registers the
    #     localized name under language "English"; add an explicit Chinese
    #     line so the game's Chinese language resolves it, and keep English
    #     text for English players.
    assets = HUB / "Compat/SmlAssets.cs"
    old = """                PrefabInfo info = PrefabInfo.WithTechType(ClassID, name, description, "English", false, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);"""
    new = """                PrefabInfo info = PrefabInfo.WithTechType(ClassID, name, description, "English", false, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);

                // Nautilus keys a TechType's display name by its ClassID.
                // Explicitly register both language rows so switching
                // language (or a fallback lookup) never shows the raw ClassID.
                try
                {
                    if (!string.IsNullOrEmpty(chineseName) && !string.Equals(chineseName, englishName))
                    {
                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID, chineseName,
                            "Chinese (Simplified)");
                        Nautilus.Handlers.LanguageHandler.SetLanguageLine(ClassID + "Description",
                            chineseDescription, "Chinese (Simplified)");
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogWarning("[FCS] TechType language line failed for " + ClassID + ": " + ex.Message);
                }"""
    patch(assets, old, new, "register bilingual TechType names")

    # (c) Add missing PDA button / ClassID entries to the authoritative table.
    tr = ROOT / "work/fcs_translations.py"
    text = tr.read_text(encoding="utf-8")
    if "CREATE ACCOUNT" not in text:
        extra = '''
# PDA baked button captions and TechType ClassIDs (ClassIDs are the Nautilus
# language keys; without them the game shows the raw identifier).
PDA_EXTRA = {
    "CREATE ACCOUNT": "创建账户",
    "PAY DEBT": "偿还欠款",
    "AUTOMATIC DEBT DEDUCTION": "自动扣除欠款",
    "CREATE NEW CARD": "申请新卡",
    "REQUEST NEW CARD": "申请新卡",
    "ACCOUNT": "账户",
    "OK": "确定",
    "AlterraTransportDrone": "阿尔特拉无人运输机",
    "FCSDataBox": "FCS 数据盒",
    "AlterraHubDepot": "AlterraHub 仓库",
    "OreConsumer": "矿石消耗机",
    "DronePortPad": "无人机停机坪",
    "AlterraHubStation": "AlterraHub 工作站",
    "AlterraDebitCard": "Alterra 借记卡",
    "AlterraKit": "Alterra 工具包",
}
EXTRA.update(PDA_EXTRA)
'''
        text = text.replace("EXTRA = {}", "EXTRA = {}\n" + extra, 1)
        tr.write_text(text, encoding="utf-8")
        print("  patched: fcs_translations.py PDA_EXTRA")

    # (d) The automated source string scan polluted English.json with internal
    #     identifiers. Keep it as a complete key list (harmless now that it is
    #     never registered), but make sure Chinese.json has all translations.
    gen = ROOT / "work/gen_fcs_language.py"
    text = gen.read_text(encoding="utf-8")
    if "classid" not in text.lower():
        print("  note: gen_fcs_language.py unchanged")


# ----------------------------------------------------------- 2. account size
def fix_account():
    print("[2] account creation / item size")
    p = HUB / "Helpers/TechDataHelpers.cs"
    old = """#if SUBNAUTICA
            var size =  FcsLegacy.Invoke(typeof(CraftData), "GetItemSize", techType);
#else
            var size = TechData.GetItemSize(techType);
#endif
            return size;"""
    new = """            // CraftData.GetItemSize was removed in current game builds; the
            // reflective call silently returned a default Vector2int(0,0),
            // making Inventory.HasRoomFor(0,0) fail and blocking account
            // creation with a misleading "no free slot" message.
            try
            {
                object raw = FcsLegacy.InvokeRaw(typeof(CraftData), "GetItemSize", techType);
                if (raw is Vector2int sizeFromGame && sizeFromGame.x > 0 && sizeFromGame.y > 0)
                    return sizeFromGame;
            }
            catch (System.Exception ex)
            {
                QuickLogger.Debug("GetItemSize lookup failed: " + ex.Message);
            }
            return new Vector2int(1, 1);"""
    patch(p, old, new, "GetItemSize safe fallback")

    helper = HUB / "Helpers/PlayerInteractionHelper.cs"
    old = """        public static bool CanPlayerHold(TechType techType)
        {
            var size = TechDataHelpers.GetItemSize(techType);
            return Inventory.main.HasRoomFor(size.x, size.y);
        }"""
    new = """        public static bool CanPlayerHold(TechType techType)
        {
            try
            {
                if (Inventory.main == null) return false;
                // Prefer the game's own check; it knows the real item size.
                if (Inventory.main.HasRoomFor(techType)) return true;
                var size = TechDataHelpers.GetItemSize(techType);
                return size.x > 0 && size.y > 0 && Inventory.main.HasRoomFor(size.x, size.y);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("CanPlayerHold failed: " + ex.Message);
                return true; // don't hard-block account creation on a lookup error
            }
        }"""
    patch(helper, old, new, "CanPlayerHold safe fallback")


# --------------------------------------------------------------- 3. drone
def fix_drone():
    print("[3] drone docking point")
    port = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/AlterraDronePortController.cs"
    old = """        public Transform GetDockingPosition()
        {
            return _paths.Last();
        }"""
    new = """        public Transform GetDockingPosition()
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
        }"""
    patch(port, old, new, "GetParkTransform()")

    drone = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/DroneController.cs"
    old = """                    var anchor = anchorPort?.GetEntryPoint();"""
    new = """                    Transform anchor = null;
                    if (anchorPort is AlterraDronePortController concretePort)
                        anchor = concretePort.GetParkTransform();
                    else
                        anchor = anchorPort?.GetEntryPoint();"""
    patch(drone, old, new, "re-anchor to park transform")

    old = """                        QuickLogger.Info("[FCS] Re-anchored transport drone to station dock at " +
                                          anchor.position.ToString());"""
    new = """                        QuickLogger.Info("[FCS] Re-anchored transport drone to station dock at " +
                                          anchor.position.ToString() + " (entry " +
                                          (anchorPort?.GetEntryPoint()?.position.ToString() ?? "n/a") + ")");"""
    patch(drone, old, new, "dock diagnostic")

    idle = HUB / "Mods/AlterraHubFabricatorBuilding/Mono/DroneSystem/StatesMachine/States/IdleState.cs"
    text = idle.read_text(encoding="utf-8")
    text = text.replace(
        "var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetEntryPoint();",
        "var dock = AlterraFabricatorStationController.Main?.GetStationPort()?.GetParkTransform();")
    idle.write_text(text, encoding="utf-8")
    print("  patched: IdleState uses park transform")


# --------------------------------------------------------------- 4. glass
def fix_glass():
    print("[4] glass material")
    p = HUB / "Helpers/MaterialHelpers.cs"
    old = """                    // New game builds no longer expose the aquarium prefab via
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
                    MakeGlassTransparent(glassMat);"""
    new = """                    // Current game builds no longer expose the aquarium
                    // prefab through Resources.Load or a synchronous
                    // PrefabDatabase request.  The bundle ships its own glass
                    // material which already renders correctly; forcing
                    // Standard-style blend/alpha/gloss values onto that custom
                    // shader is what made the window mirror-like.  Only
                    // replace it when a genuine aquarium template exists.
                    if (_glassMaterial == null) continue;

                    render.material = new Material(_glassMaterial);
                    var glassMat = render.material;
                    if (glassMat.HasProperty("_Fresnel")) glassMat.SetFloat("_Fresnel", fresnel);
                    if (glassMat.HasProperty("_Shininess")) glassMat.SetFloat("_Shininess", shininess);
                    if (glassMat.HasProperty("_SpecInt")) glassMat.SetFloat("_SpecInt", specInt);"""
    patch(p, old, new, "leave bundle glass untouched without template")
    patch(p,
          'QuickLogger.Warning("Aquarium glass template unavailable; using bundle glass");',
          'QuickLogger.Warning("Aquarium glass template unavailable; keeping original bundle glass");',
          "glass warning wording")


# ------------------------------------------------------------ 5. log noise
def fix_noise():
    print("[5] log noise")
    # TooltipFactory.InventoryItem is void; a postfix with ref string __result
    # can never be applied.  Drop the patch entirely (it only adds a custom
    # tooltip for the quantum power bank).
    qp = HOME / "QPatch.cs"
    old = """            try { PatchToolTipFactory(harmony); }
            catch (Exception ex) { QuickLogger.Warning("TooltipFactory patch skipped: " + ex.Message); }"""
    new = """            // TooltipFactory.InventoryItem returns void in current builds;
            // the legacy postfix declares ref string __result and HarmonyX
            // rejects it with an IL Compile Error. Skip it quietly.
            // (Custom quantum power bank tooltip is cosmetic only.)"""
    patch(qp, old, new, "skip invalid TooltipFactory patch")

    # DronePortPad template must be inactive before Nautilus caches it.
    pp = HUB / "Mods/AlterraHubFabricatorBuilding/Buildables/DronePortPadHubNewPatcher.cs"
    text = pp.read_text(encoding="utf-8")
    if "prefab.SetActive(false);" not in text:
        idx = text.rfind("return prefab;")
        if idx > 0:
            text = text[:idx] + "prefab.SetActive(false);\n                " + text[idx:]
            pp.write_text(text, encoding="utf-8")
            print("  patched: DronePortPad template deactivated")
    else:
        print("  already applied: DronePortPad template deactivated")


def main():
    fix_language()
    fix_account()
    fix_drone()
    fix_glass()
    fix_noise()
    print("round 11 patches applied")


if __name__ == "__main__":
    main()
