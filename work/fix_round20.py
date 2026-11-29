"""Round 20: restore FCS blueprints, localize kit tooltips, and clean up the
remaining obsolete Harmony targets.

Symptoms fixed here:
  * No FCS blueprint appeared in the habitat builder / PDA, so a purchased
    "Trash Receptacle Kit" could never be turned into a buildable device.
    Cause: SmlAssets hard-coded UnlockedAtStart=false and passed
    WithTechType(..., unlockAtStart: false). Nautilus then put every FCS
    TechType into LockedWithNoUnlocks. The original SMLHelper default is
    "unlocked when there is no RequiredForUnlock".
  * Kit tooltips ("Trash Receptacle Kit" / "A kit that allows you to build one
    ... Unit") are composed at runtime from the device name, so exact keys
    alone cannot cover them. A {0} template in the external dictionary does.
  * Two Harmony patches still targeted methods removed in current builds
    (Constructable.Deconstruct, Builder.CheckSpace with Vector3 extents).
  * Depot pickup used the legacy CraftData.InstantiateFromPrefab reflection,
    which no longer resolves; use CraftData.AddToInventory via GivePlayerItem.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
COMPAT = HUB / "Compat"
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
    if "R20_KITS" in text:
        print("  already applied: round-20 translations")
        return
    block = '''

# Round 20: kit tooltips are composed at runtime from the device name.
R20_KITS = {
    "Trash Receptacle Kit": "垃圾桶组件",
    "A kit that allows you to build one Trash Receptacle Unit": "用于建造一台「垃圾桶」的组件",
    # Templates used by FcsLocalization.LocalizeKit for every other kit.
    "{0} Kit": "{0}组件",
    "A kit that allows you to build one {0} Unit": "用于建造一台「{0}」的组件",
}
EXTRA.update(R20_KITS)
'''
    p.write_text(text + block, encoding="utf-8")
    print("  patched: round-20 translations")


# ---------------------------------------------------------------- 2. localization
def localization():
    p = COMPAT / "FcsLocalization.cs"
    old = "    private static string ReplaceIgnoreCase(string source, string find, string replacement)"
    new = '''    /// <summary>
    /// Kit labels are composed at runtime from the owning device name, e.g.
    /// "Trash Receptacle Kit" and
    /// "A kit that allows you to build one Trash Receptacle Unit".
    /// An exact dictionary entry wins; otherwise a {0} template from the
    /// external dictionary is used, so no Chinese text lives in the sources.
    /// </summary>
    public static string LocalizeKit(string english, string itemName)
    {
        return LocalizeKit(CurrentLanguageName, english, itemName);
    }

    public static string LocalizeKit(string language, string english, string itemName)
    {
        if (string.IsNullOrEmpty(english)) return english;

        string source = english.Trim();
        string exact = Translate(language, source);
        if (!string.Equals(exact, source, StringComparison.Ordinal)) return exact;

        string item = itemName?.Trim();
        if (string.IsNullOrEmpty(item) || source.IndexOf(item, StringComparison.OrdinalIgnoreCase) < 0)
            return english;

        string patternKey = ReplaceIgnoreCase(source, item, "{0}");
        string pattern = Translate(language, patternKey);
        if (string.Equals(pattern, patternKey, StringComparison.Ordinal)) return english;

        return pattern.Replace("{0}", Translate(language, item));
    }

    private static string ReplaceIgnoreCase(string source, string find, string replacement)'''
    patch(p, "LocalizeKit(string english", old, new, "kit template localization")


# ---------------------------------------------------------------- 3. blueprint unlock
def blueprints_file():
    p = COMPAT / "FcsBlueprints.cs"
    if p.exists():
        print("  already applied: FcsBlueprints.cs")
        return
    p.write_text('''using System;
using System.Collections.Generic;
using FCSCommon.Utilities;
using HarmonyLib;

/// <summary>
/// Keeps the FCS blueprint list in sync with KnownTech.
///
/// The original SMLHelper PdaItem made an item "unlocked at start" whenever it
/// had no RequiredForUnlock. Nautilus instead needs that flag on PrefabInfo;
/// passing false left every FCS TechType in LockedWithNoUnlocks, so the habitat
/// builder never listed any FCS device. Existing saves also need a runtime
/// refresh because their KnownTech set was saved before this was fixed.
/// </summary>
public static class FcsBlueprints
{
    private static readonly HashSet<TechType> UnlockAtStart = new HashSet<TechType>();

    public static void Register(TechType techType, bool unlockAtStart)
    {
        if (techType == TechType.None) return;
        if (unlockAtStart) UnlockAtStart.Add(techType);
    }

    /// <summary>Adds every registered FCS blueprint to KnownTech without popups.</summary>
    public static int EnsureUnlocked()
    {
        int added = 0;
        try
        {
            foreach (TechType techType in UnlockAtStart)
            {
                try
                {
                    // KnownTech is null before PDAData has loaded; load order is
                    // covered by the postfix below, so failures are harmless.
                    if (!KnownTech.Contains(techType) && KnownTech.Add(techType, false))
                    {
                        added++;
                    }
                }
                catch (Exception)
                {
                    // KnownTech not initialized yet.
                }
            }
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Blueprint refresh skipped: " + ex.Message);
        }

        if (added > 0)
        {
            QuickLogger.Info($"[FCS] Blueprints unlocked: {added} (registered {UnlockAtStart.Count})");
        }

        return added;
    }
}

/// <summary>
/// Existing saves deserialize their old KnownTech set after PDAData loads;
/// refresh it once so FCS blueprints show up without starting a new game.
/// </summary>
[HarmonyPatch(typeof(KnownTech), nameof(KnownTech.Deserialize))]
internal static class FcsBlueprints_KnownTechDeserialize_Patch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        FcsBlueprints.EnsureUnlocked();
    }
}
''', encoding="utf-8")
    print("  created: FcsBlueprints.cs")


def sml_assets():
    p = COMPAT / "SmlAssets.cs"
    old = '''        public virtual bool UnlockedAtStart => false;
        public virtual string DiscoverMessage => null;
        public virtual PDAEncyclopedia.EntryData EncyclopediaEntryData => null;'''
    new = '''        // Matches the original SMLHelper.PdaItem default: an item with no
        // prerequisite is known from the start. Hard-coding false here put
        // every FCS TechType into Nautilus' "LockedWithNoUnlocks" set, so no
        // FCS blueprint ever appeared in the builder or the PDA.
        public virtual bool UnlockedAtStart =>
            RequiredForUnlock == TechType.None && CompoundTechsForUnlock == null;
        public virtual string DiscoverMessage => null;
        public virtual PDAEncyclopedia.EntryData EncyclopediaEntryData => null;

        /// <summary>
        /// For a kit, the English device name that its label was built from.
        /// Lets FcsLocalization resolve "{0} Kit"-style templates.
        /// </summary>
        public virtual string KitItemName => null;'''
    patch(p, "RequiredForUnlock == TechType.None && CompoundTechsForUnlock == null",
          old, new, "unlock-at-start default + kit item name")

    old = '''                string chineseName = FcsLocalization.Translate("Chinese (Simplified)", FriendlyName.Trim());
                string chineseDescription = FcsLocalization.Translate("Chinese (Simplified)", Description.Trim());

                PrefabInfo info = PrefabInfo.WithTechType(ClassID, englishName, englishDescription, "English", false, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);'''
    new = '''                string chineseName = FcsLocalization.LocalizeKit("Chinese (Simplified)", FriendlyName.Trim(), KitItemName);
                string chineseDescription = FcsLocalization.LocalizeKit("Chinese (Simplified)", Description.Trim(), KitItemName);

                bool unlockAtStart = UnlockedAtStart;
                PrefabInfo info = PrefabInfo.WithTechType(ClassID, englishName, englishDescription,
                    "English", unlockAtStart, null);
                TechType = info.TechType;
                SMLHelper.V2.Handlers.TechTypeHandler.Remember(ClassID, TechType);
                FcsBlueprints.Register(TechType, unlockAtStart);'''
    patch(p, "FcsBlueprints.Register(TechType, unlockAtStart)",
          old, new, "PrefabInfo unlock flag + kit localization")


def kit():
    p = HUB / "Mods/Global/Spawnables/FCSKit.cs"
    old = '''        private readonly string _iconPath;

        public FCSKit(string classId, string friendlyName,string iconPath) : base(classId, $"{friendlyName} Kit", $"A kit that allows you to build one {friendlyName} Unit")
        {
            _iconPath = iconPath;'''
    new = '''        private readonly string _iconPath;
        private readonly string _itemFriendlyName;

        public override string KitItemName => _itemFriendlyName;

        public FCSKit(string classId, string friendlyName,string iconPath) : base(classId, $"{friendlyName} Kit", $"A kit that allows you to build one {friendlyName} Unit")
        {
            _iconPath = iconPath;
            _itemFriendlyName = friendlyName;'''
    patch(p, "KitItemName => _itemFriendlyName", old, new, "kit item name exposed")

    old = '''            prefab.GetComponentInChildren<Text>().text = FriendlyName;'''
    new = '''            var label = prefab.GetComponentInChildren<Text>();
            if (label != null)
            {
                label.text = FcsLocalization.LocalizeKit(FriendlyName, _itemFriendlyName);
            }'''
    patch(p, "LocalizeKit(FriendlyName", old, new, "kit world label localized")


def account():
    p = HUB / "Systems/CardSystem.cs"
    old = '''                    VoiceNotificationSystem.main.Play("PDA_Account_Created_key");
                    return true;'''
    new = '''                    VoiceNotificationSystem.main.Play("PDA_Account_Created_key");

                    // Creating the account is when FCS devices become buildable.
                    // Refresh KnownTech here as well as on save load so a brand
                    // new game shows the blueprints immediately.
                    FcsBlueprints.EnsureUnlocked();
                    return true;'''
    patch(p, "FcsBlueprints.EnsureUnlocked()", old, new, "account creation unlocks blueprints")


# ---------------------------------------------------------------- 4. depot pickup
def depot_pickup():
    p = HUB / "Mods/AlterraHubDepot/Mono/AlterraHubDepotController.cs"
    old = '''                case "InventoryBTN":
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
    new = '''                case "InventoryBTN":
                    TechType techType = (TechType) arg2;
                    // CraftData.GetItemSize is no longer public in current
                    // builds. GivePlayerItem(TechType) uses the game's own
                    // AddToInventory path instead of a hand-built Pickupable.
                    if (!Inventory.main.HasRoomFor(techType))
                    {
                        QuickLogger.Info($"[FCS] Depot {UnitID}: no inventory space for {techType}");
                        break;
                    }

                    if (!RemoveOneFromStorage(techType)) break;

                    QuickLogger.Info($"[FCS] Depot {UnitID}: picking up {techType}");
                    if (!PlayerInteractionHelper.GivePlayerItem(techType))
                    {
                        // Never lose a delivered item if the inventory changed
                        // between the two checks.
                        AddItemToStorage(techType);
                        QuickLogger.Info($"[FCS] Depot {UnitID}: pickup failed, {techType} restored");
                    }
                    break;'''
    patch(p, "GivePlayerItem(techType)", old, new, "depot pickup via AddToInventory")

    old = '''#if SUBNAUTICA_STABLE
        public override Pickupable RemoveItemFromContainer(TechType techType)'''
    new = '''        private bool RemoveOneFromStorage(TechType techType)
        {
            if (!_storage.ContainsKey(techType)) return false;
            _storage[techType] -= 1;
            if (_storage[techType] <= 0)
            {
                _storage.Remove(techType);
            }

            _inventoryGrid?.DrawPage();
            RefreshUI();
            return true;
        }


#if SUBNAUTICA_STABLE
        public override Pickupable RemoveItemFromContainer(TechType techType)'''
    patch(p, "private bool RemoveOneFromStorage", old, new, "depot storage decrement")


# ---------------------------------------------------------------- 5. obsolete patches
def constructable():
    p = HUB / "Patches/ConstructablePatch.cs"
    text = p.read_text(encoding="utf-8")
    if 'HarmonyPatch("DeconstructAsync")' in text and "#if SUBNAUTICA_STABLE" not in text:
        print("  already applied: DeconstructAsync patch")
        return
    start = text.find("#if SUBNAUTICA_STABLE")
    if start < 0:
        print("  PATTERN MISS: Deconstruct patch block")
        return
    new_block = '''    // Current game builds only expose DeconstructAsync; patching the removed
    // Constructable.Deconstruct made Harmony skip this class entirely.
    [HarmonyPatch(typeof(Constructable))]
    [HarmonyPatch("DeconstructAsync")]
    internal static class Constructable_Deconstruct_Patch
    {
        private static void Postfix(Constructable __instance)
        {
            if (__instance.constructedAmount <= 0f)
            {
                FCSAlterraHubService.PublicAPI.RemoveBuiltTech(__instance.techType);
            }
        }
    }
'''
    end = text.find("#endif", start) + len("#endif")
    p.write_text(text[:start] + new_block + text[end:], encoding="utf-8")
    print("  patched: DeconstructAsync patch")


def builder():
    p = HOME / "Patches/Builder_Patches.cs"
    text = p.read_text(encoding="utf-8")
    if "GetAs<TechType>" in text and "#if SUBNAUTICA_STABLE" not in text:
        print("  already applied: modern CheckSpace patch")
        return
    p.write_text('''using System;
using System.Collections.Generic;
using FCS_HomeSolutions.Configuration;
using HarmonyLib;
using UnityEngine;

namespace FCS_HomeSolutions.Patches
{
    internal class Builder_Patches
    {
        public static List<TechType> acceptableColliders = new List<TechType>() { TechType.BaseRoom, TechType.BaseMoonpool, TechType.BaseReinforcement, TechType.BaseCorridor, TechType.BaseCorridorGlass };

        // Current game builds replaced the Vector3 extents overload with
        // List<OrientedBounds> localBounds. Patching the removed signature made
        // Harmony skip this class, so curtains could not be placed on windows.
        [HarmonyPatch(typeof(Builder), nameof(Builder.CheckSpace), new Type[]
        {
            typeof(Vector3), typeof(Quaternion), typeof(List<OrientedBounds>), typeof(int), typeof(Collider)
        })]
        internal class Builder_CheckSpace_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(List<OrientedBounds> localBounds, Collider allowedCollider, ref bool __result)
            {
                if (__result || FcsLegacy.GetAs<TechType>(typeof(Builder), "constructableTechType") != Mod.CurtainTechType)
                    return;
                if (localBounds == null || localBounds.Count == 0 || allowedCollider == null)
                    return;

                var allowedDeconstructable = allowedCollider.gameObject.GetComponentInParent<BaseDeconstructable>();
                if (allowedDeconstructable == null
                    || FcsLegacy.GetAs<TechType>(allowedDeconstructable, "recipe") != TechType.BaseWindow)
                    return;

                var colliders = FcsLegacy.Get(typeof(Builder), "sColliders") as Array;
                if (colliders == null || colliders.Length == 0) return;

                var deconstructables = new List<BaseDeconstructable>();
                foreach (object raw in colliders)
                {
                    Collider collider = raw as Collider;
                    if (collider == null) continue;
                    var found = collider.gameObject.GetComponentInParent<BaseDeconstructable>();
                    if (found != null && !deconstructables.Contains(found))
                    {
                        deconstructables.Add(found);
                    }
                }

                if (deconstructables.Count == 1
                    && !deconstructables.Contains(allowedDeconstructable)
                    && acceptableColliders.Contains(FcsLegacy.GetAs<TechType>(deconstructables[0], "recipe")))
                {
                    __result = true;
                }
            }
        }

        [HarmonyPatch(typeof(Builder), "CheckTag")]
        internal class Builder_CheckTag_Patch
        {
            [HarmonyPostfix]
            public static void Postfix(Collider c, ref bool __result)
            {
                if (FcsLegacy.GetAs<TechType>(typeof(Builder), "constructableTechType") == Mod.CurtainTechType
                    && FcsLegacy.GetAs<TechType>(c?.gameObject?.GetComponentInParent<BaseDeconstructable>(), "recipe") == TechType.BaseWindow)
                {
                    __result = true;
                }
            }
        }
    }
}
''', encoding="utf-8")
    print("  patched: modern CheckSpace patch")


def main():
    dictionary()
    localization()
    blueprints_file()
    sml_assets()
    kit()
    account()
    depot_pickup()
    constructable()
    builder()
    print("round 20 patches applied")


if __name__ == "__main__":
    main()
