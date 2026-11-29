using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(Inventory), "UnlockDefaultEquipmentSlots")]
internal static class InventoryChipSlotsPatch
{
	[HarmonyPostfix]
	private static void Postfix(Inventory __instance)
	{
		if (!((Object)(object)__instance == (Object)null) && __instance.equipment != null)
		{
			__instance.equipment.AddSlots(SlotHelper.ChipExtraSlotIds);
		}
	}
}
