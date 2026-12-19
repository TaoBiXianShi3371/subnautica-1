using System.Collections.Generic;
using HarmonyLib;
using SeamothAirBladder.Items;
using UnityEngine;

namespace SeamothAirBladder.Patches;

[HarmonyPatch(typeof(Equipment), "AddItem")]
public class Equipment_AddItem
{
	[HarmonyPrefix]
	public static bool Prefix(Equipment __instance, string slot, InventoryItem newItem, ref bool __result)
	{
		if (newItem == null || newItem.item == null)
		{
			return true;
		}

		if (newItem.item.GetTechType() != SeamothAirBladderModule.TechType)
		{
			return true;
		}

		GameObject owner = __instance.owner;
		if (owner == null || !owner.TryGetComponent(out Vehicle _))
		{
			return true;
		}

		List<string> slots = new List<string>();
		__instance.GetSlots(EquipmentType.VehicleModule, slots);

		foreach (string vehicleSlot in slots)
		{
			if (__instance.GetItemInSlot(vehicleSlot) == newItem)
			{
				return true;
			}
		}

		foreach (string vehicleSlot in slots)
		{
			InventoryItem itemInSlot = __instance.GetItemInSlot(vehicleSlot);
			if (itemInSlot != null && itemInSlot.item != null &&
				itemInSlot.item.GetTechType() == SeamothAirBladderModule.TechType)
			{
				ErrorMessage.AddMessage(Language.main.Get("SeamothAirBladderModule_MaxOneInstalled"));
				__result = false;
				return false;
			}
		}

		return true;
	}
}
