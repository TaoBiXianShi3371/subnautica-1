using HarmonyLib;

namespace SlotExtender.Patches
{
    /// <summary>
    /// The current game exposes slotIDs as a protected *instance* property on each vehicle
    /// (the old mod patched a static property that no longer exists). Returning a longer
    /// array here makes Vehicle.LazyInitialize build the quickslot arrays, the slot index
    /// map and the module Equipment with the extra slots in one go.
    /// </summary>
    [HarmonyPatch(typeof(SeaMoth), "get_slotIDs")]
    internal static class SeaMothSlotIdsPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ref string[] __result)
        {
            __result = SlotHelper.SeamothSlotIds;
            return false;
        }
    }

    [HarmonyPatch(typeof(Exosuit), "get_slotIDs")]
    internal static class ExosuitSlotIdsPatch
    {
        [HarmonyPrefix]
        private static bool Prefix(ref string[] __result)
        {
            __result = SlotHelper.ExosuitSlotIds;
            return false;
        }
    }
}
