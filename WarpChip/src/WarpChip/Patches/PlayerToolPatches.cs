using HarmonyLib;
using WarpChip.Items;

namespace WarpChip.Patches;

[HarmonyPatch(typeof(PlayerTool))]
internal class PlayerToolPatches
{
	[HarmonyPatch("animToolName", MethodType.Getter)]
	[HarmonyPostfix]
	public static void Postfix(PlayerTool __instance, ref string __result)
	{
		Pickupable pickupable = __instance.pickupable;
		if (pickupable != null && pickupable.GetTechType() == TelePingBeacon.ItemTechType)
		{
			__result = "beacon";
		}
	}
}
