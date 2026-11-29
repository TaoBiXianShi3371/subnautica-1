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
            if (seamoth == null || seamothIndex < 0 || seamothIndex < SlotConfig.VanillaModuleSlots)
            {
                return true;
            }

            int offset = SlotConfig.SeamothStorageOffset;
            if (offset <= 0 || seamothIndex >= SlotConfig.VanillaModuleSlots + offset)
            {
                __result = false;
                Notify(verbose, "Slot Extender:\nStorage module not allowed for this slot!");
                return false;
            }

            if (seamoth.GetSlotItem(seamothIndex) != null)
            {
                __result = false;
                return false;
            }

            int hatch = seamothIndex % offset;
            if (seamoth.storageInputs != null
                && hatch < seamoth.storageInputs.Length
                && IsHatchEnabled(seamoth.storageInputs[hatch]))
            {
                __result = false;
                if (verbose)
                {
                    int other = seamothIndex >= offset ? seamothIndex - offset : seamothIndex + offset;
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
