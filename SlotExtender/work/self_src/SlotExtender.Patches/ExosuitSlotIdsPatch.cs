using HarmonyLib;

namespace SlotExtender.Patches;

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
