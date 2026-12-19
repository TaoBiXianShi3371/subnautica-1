using HarmonyLib;
using UnityEngine;

namespace StimulantMod;

[HarmonyPatch(typeof(Inventory), "GetAllItemActions")]
internal static class InventoryActionsPatch
{
	[HarmonyPostfix]
	private static void Postfix(InventoryItem item, ref ItemAction __result)
	{
		if (item == null)
		{
			return;
		}

		Pickupable pickupable = item.item;
		if (pickupable != null && pickupable.GetTechType() == StimulantPlugin.StimulantTech && (__result & ItemAction.Use) == ItemAction.None)
		{
			__result |= ItemAction.Use;
		}
	}
}
