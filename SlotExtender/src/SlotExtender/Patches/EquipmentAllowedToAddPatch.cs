using System.Reflection;
using HarmonyLib;

namespace SlotExtender.Patches
{
    /// <summary>
    /// Slot placement restrictions the vanilla code cannot know about:
    /// torpedoes stay in slots 1-4, the Prawn keeps at most four storage modules and a Seamoth
    /// storage module in an extra slot must not shadow a hatch that is already in use.
    /// </summary>
    [HarmonyPatch(typeof(Equipment), "AllowedToAdd", new[] { typeof(string), typeof(Pickupable), typeof(bool) })]
    internal static class EquipmentAllowedToAddPatch
    {
        private const string SeamothPrefix = "SeamothModule";

        private static FieldInfo _hatchState;

        [HarmonyPrefix]
        private static bool Prefix(Equipment __instance, string slot, Pickupable pickupable, bool verbose, ref bool __result)
        {
            if (__instance == null || pickupable == null || string.IsNullOrEmpty(slot))
            {
                return true;
            }

            TechType techType = pickupable.GetTechType();
            int seamothIndex = SeamothSlotIndex(slot);

            if (techType == TechType.SeamothTorpedoModule && seamothIndex >= SlotConfig.VanillaModuleSlots)
            {
                __result = false;
                Notify(verbose, "Slot Extender:\nTorpedo module not allowed for this slot!");
                return false;
            }

            if (techType != TechType.VehicleStorageModule)
            {
                return true;
            }

            var owner = __instance.owner;
            if (owner == null)
            {
                return true;
            }

            var exosuit = owner.GetComponent<Exosuit>();
            if (exosuit != null)
            {
                if (__instance.GetCount(TechType.VehicleStorageModule) >= SlotConfig.ExosuitStorageLimit)
                {
                    __result = false;
                    Notify(verbose, "Slot Extender:\nStorage module limit reached!");
                    return false;
                }

                return true;
            }

            var seamoth = owner.GetComponent<SeaMoth>();
            if (seamoth == null || seamothIndex < 0)
            {
                return true;
            }

            int offset = SlotConfig.SeamothStorageOffset;
            bool vanilla = seamothIndex < SlotConfig.VanillaModuleSlots;
            bool extra = offset > 0
                         && seamothIndex >= SlotConfig.VanillaModuleSlots
                         && seamothIndex < SlotConfig.VanillaModuleSlots + offset;

            if (!vanilla && !extra)
            {
                __result = false;
                Notify(verbose, "Slot Extender:\nStorage module not allowed for this slot!");
                return false;
            }

            InventoryItem current = seamoth.GetSlotItem(seamothIndex);
            if (current != null && current.item.GetTechType() == TechType.VehicleStorageModule)
            {
                __result = false;
                return false;
            }

            // Each of the four hatches serves slot N or slot N+4, never both. The rule is
            // symmetric: a storage module in an extra slot blocks the vanilla slot it mirrors,
            // exactly like the vanilla slot blocks the extra one.
            int hatch = vanilla ? seamothIndex : seamothIndex - SlotConfig.VanillaModuleSlots;
            int pair = vanilla ? seamothIndex + offset : hatch;

            InventoryItem paired = seamoth.GetSlotItem(pair);
            bool pairHasStorage = paired != null && paired.item.GetTechType() == TechType.VehicleStorageModule;
            bool hatchBusy = seamoth.storageInputs != null
                             && hatch >= 0 && hatch < seamoth.storageInputs.Length
                             && IsHatchEnabled(seamoth.storageInputs[hatch]);

            if (pairHasStorage || hatchBusy)
            {
                __result = false;
                if (verbose)
                {
                    int other = pairHasStorage ? pair : (vanilla ? seamothIndex + offset : hatch);
                    ErrorMessage.AddMessage(string.Format(
                        Localization.Get("Slot Extender:\nStorage module is already in the slot {0}"), other + 1));
                }

                return false;
            }

            __result = true;
            return false;
        }

        private static bool IsHatchEnabled(SeamothStorageInput hatch)
        {
            if (_hatchState == null)
            {
                _hatchState = AccessTools.Field(typeof(SeamothStorageInput), "state");
            }

            return _hatchState != null && (bool)_hatchState.GetValue(hatch);
        }

        private static void Notify(bool verbose, string key)
        {
            if (verbose)
            {
                ErrorMessage.AddMessage(Localization.Get(key));
            }
        }

        private static int SeamothSlotIndex(string slot)
        {
            if (!slot.StartsWith(SeamothPrefix))
            {
                return -1;
            }

            return int.TryParse(slot.Substring(SeamothPrefix.Length), out int number) ? number - 1 : -1;
        }
    }
}
