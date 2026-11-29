using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;
using Plugin = CustomizedStorage2.Plugin;

namespace AdvancedInventory.Patches;

[HarmonyPatch(typeof(Inventory), "ExecuteItemAction", new Type[]
{
	typeof(InventoryItem),
	typeof(int)
})]
internal static class InventoryExecuteItemActionPatch
{
	[HarmonyPrefix]
	private static bool Prefix(Inventory __instance, InventoryItem item, int button)
	{
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)__instance == (Object)null || (Object)(object)((item != null) ? item.item : null) == (Object)null)
		{
			return true;
		}
		bool flag = Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303);
		bool flag2 = Input.GetKey((KeyCode)306) || Input.GetKey((KeyCode)305);
		if (!flag && !flag2)
		{
			return true;
		}
		if ((int)__instance.GetItemAction(item, button) != 32)
		{
			return true;
		}
		IItemsContainer container = item.container;
		ItemsContainer val = (ItemsContainer)(object)((container is ItemsContainer) ? container : null);
		if (val == null)
		{
			return true;
		}
		List<InventoryItem> list = new List<InventoryItem>();
		if (flag)
		{
			foreach (TechType itemType in val.GetItemTypes())
			{
				val.GetItems(itemType, list);
			}
		}
		else if (flag2)
		{
			val.GetItems(item.item.GetTechType(), list);
		}
		if (list.Count == 0)
		{
			return true;
		}
		foreach (InventoryItem item2 in list)
		{
			if (!((Object)(object)((item2 != null) ? item2.item : null) == (Object)null) && item2.CanDrag(false))
			{
				IItemsContainer oppositeContainer = __instance.GetOppositeContainer(item2);
				if (oppositeContainer != null && !(oppositeContainer is Equipment))
				{
					Inventory.AddOrSwap(item2, oppositeContainer);
				}
			}
		}
		return false;
	}
}
