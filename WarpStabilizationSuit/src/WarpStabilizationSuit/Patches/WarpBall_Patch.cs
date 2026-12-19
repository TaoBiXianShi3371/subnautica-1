using HarmonyLib;
using UnityEngine;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

[HarmonyPatch(typeof(WarpBall))]
internal static class WarpBall_Patch
{
	[HarmonyPatch("Warp")]
	[HarmonyPrefix]
	private static bool Patch(WarpBall __instance, GameObject target)
	{
		if (target == null || __instance == null)
		{
			return true;
		}

		Player component = target.GetComponent<Player>();
		if (component == null)
		{
			return true;
		}

		Inventory inventory = Inventory.main;
		if (inventory == null || inventory.equipment == null)
		{
			return true;
		}

		bool hasSuit = Suit_Craftable.techType != TechType.None && inventory.equipment.GetTechTypeInSlot("Body") == Suit_Craftable.techType;
		bool hasGloves = Gloves_Craftable.techType != TechType.None && inventory.equipment.GetTechTypeInSlot("Gloves") == Gloves_Craftable.techType;

		if (hasSuit && hasGloves)
		{
			UnityEngine.Object.Destroy(__instance);
			return false;
		}

		return true;
	}
}
