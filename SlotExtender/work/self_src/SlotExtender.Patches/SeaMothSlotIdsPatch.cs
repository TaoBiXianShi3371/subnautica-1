using HarmonyLib;

namespace SlotExtender.Patches;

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
