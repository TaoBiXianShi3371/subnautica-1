using HarmonyLib;
using MoreModifiedItems.WarpStabilizationSuit;
using UnityEngine;

namespace MoreModifiedItems.Patchers;

[HarmonyPatch(typeof(WarpBall))]
internal static class WarpBallPatcher
{
	[HarmonyPatch("Warp")]
	[HarmonyPrefix]
	public static bool WarpBall_Warp_Prefix(WarpBall __instance, GameObject target)
	{
		Player val = default(Player);
		if (!target.TryGetComponent<Player>(out val))
		{
			return true;
		}
		TechType val2 = default(TechType);
		if (!TechTypeExtensions.FromString("WarpStabilizationGloves", out val2, true))
		{
			Plugin.Log.LogError("Failed to get TechType of WarpStabilizationGloves.... This really should never happen.... please report");
			return true;
		}
		if (Inventory.main.equipment.GetTechTypeInSlot("Gloves") != val2)
		{
			return true;
		}
		InventoryItem itemInSlot = Inventory.main.equipment.GetItemInSlot("Body");
		if (itemInSlot == null)
		{
			return true;
		}
		AntiWarperBehaviour antiWarperBehaviour = default(AntiWarperBehaviour);
		if (!itemInSlot.item.TryGetComponent<AntiWarperBehaviour>(out antiWarperBehaviour))
		{
			return true;
		}
		return false;
	}
}
