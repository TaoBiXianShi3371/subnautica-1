using System;
using System.Collections;
using EquippableItemIcons.API;
using HarmonyLib;
using UWE;
using UnityEngine;

namespace EquippableItemIcons.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatches
{
	[HarmonyPatch("Start")]
	public static void Postfix(Player __instance)
	{
		__instance.gameObject.AddComponent<HudItemIconManager>();
		if (Inventory.main == null || Inventory.main.equipment == null)
		{
			CoroutineHost.StartCoroutine(WaitForEquipment());
			return;
		}
		Inventory.main.equipment.onEquip += HudItemIconManager.main.OnEquipmentChanged;
		Inventory.main.equipment.onUnequip += HudItemIconManager.main.OnEquipmentChanged;
	}

	internal static IEnumerator WaitForEquipment()
	{
		yield return new WaitUntil(() => Inventory.main != null);
		yield return new WaitUntil(() => Inventory.main.equipment != null);
		HudItemIconManager manager = HudItemIconManager.main;
		if (Inventory.main == null || Inventory.main.equipment == null || manager == null)
		{
			yield break;
		}
		Inventory.main.equipment.onEquip += manager.OnEquipmentChanged;
		Inventory.main.equipment.onUnequip += manager.OnEquipmentChanged;
		foreach (HudItemIcon hudItemIcon in Registries.hudItemIcons)
		{
			if (hudItemIcon != null && hudItemIcon.AutomaticSetup)
			{
				hudItemIcon.UpdateEquipped();
			}
		}
	}
}
