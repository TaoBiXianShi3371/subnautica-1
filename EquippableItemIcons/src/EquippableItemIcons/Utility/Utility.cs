using System.Collections.Generic;
using UnityEngine;

namespace UtilityStuffs;

public static class Utility
{
	public static bool EquipmentHasItem(TechType techtype, EquipmentType equipmentType = EquipmentType.Chip, Equipment equipment = null)
	{
		if (equipment == null)
		{
			equipment = Inventory.main != null ? Inventory.main.equipment : null;
		}
		if (equipment == null)
		{
			return false;
		}
		List<string> list = new List<string>();
		equipment.GetSlots(equipmentType, list);
		foreach (string item in list)
		{
			if (equipment.GetTechTypeInSlot(item) == techtype)
			{
				return true;
			}
		}
		return false;
	}

	public static FMODAsset GetFmodAsset(string audioPath)
	{
		FMODAsset obj = ScriptableObject.CreateInstance<FMODAsset>();
		obj.path = audioPath;
		return obj;
	}
}
