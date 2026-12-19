using HarmonyLib;
using UnityEngine;

namespace StimulantMod;

[HarmonyPatch(typeof(GhostCrafter), "OnCraftedItemPickup")]
internal static class CraftedPatch
{
	[HarmonyPostfix]
	private static void Postfix(GameObject item)
	{
		if (item == null)
		{
			return;
		}

		TechType techType = CraftData.GetTechType(item);
		if (techType == TechType.None)
		{
			Pickupable component = item.GetComponent<Pickupable>();
			if (component != null)
			{
				techType = component.GetTechType();
			}
		}

		if (techType == TechType.FirstAidKit)
		{
			StimulantPlugin.OnFirstAidCrafted();
		}
	}
}
