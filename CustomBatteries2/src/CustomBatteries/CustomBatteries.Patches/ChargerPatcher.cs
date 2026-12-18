using System;
using System.Collections.Generic;
using System.Reflection;
using Common;
using HarmonyLib;
using UnityEngine;
using Object = UnityEngine.Object;

namespace CustomBatteries.Patches;

internal static class ChargerPatcher
{
	internal static void Patch(Harmony harmony)
	{
		MethodInfo methodInfo = AccessTools.Method(typeof(Charger), "OnEquip", (Type[])null, (Type[])null);
		MethodInfo methodInfo2 = AccessTools.Method(typeof(ChargerPatcher), "OnEquipPostfix", (Type[])null, (Type[])null);
		HarmonyMethod val = new HarmonyMethod(methodInfo2);
		harmony.Patch((MethodBase)methodInfo, (HarmonyMethod)null, val, (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
	}

	private static void OnEquipPostfix(Charger __instance, string slot, InventoryItem item, Dictionary<string, Charger.SlotDefinition> ___slots)
	{
		if (___slots == null || item == null || item.item == null || !___slots.TryGetValue(slot, out var value))
		{
			return;
		}
		GameObject battery = value.battery;
		Pickupable item2 = item.item;
		if (!((Object)(object)battery != (Object)null) || !((Object)(object)item2 != (Object)null))
		{
			return;
		}
		Renderer val4 = default(Renderer);
		Renderer val5 = default(Renderer);
		if (!(__instance is BatteryCharger))
		{
			if (__instance is PowerCellCharger)
			{
				GameObject val = Radical.FindChild(((Component)item2).gameObject, "engine_power_cell_01") ?? Radical.FindChild(((Component)item2).gameObject, "engine_power_cell_ion");
				if (val == null)
				{
					return;
				}
				MeshFilter val2 = default(MeshFilter);
				bool flag = val.TryGetComponent<MeshFilter>(out val2);
				MeshFilter val3 = default(MeshFilter);
				bool flag2 = battery.TryGetComponent<MeshFilter>(out val3);
				bool flag3 = val.TryGetComponent<Renderer>(out val4);
				bool flag4 = battery.TryGetComponent<Renderer>(out val5);
				if (flag2 && flag && flag4 && flag3)
				{
					val3.mesh = val2.mesh;
					val5.material.CopyPropertiesFromMaterial(val4.material);
				}
			}
		}
		else
		{
			Transform obj = ((Component)item2).gameObject.transform.Find("model/battery_01");
			object obj2 = ((obj != null) ? ((Component)obj).gameObject : null);
			if (obj2 == null)
			{
				Transform obj3 = ((Component)item2).gameObject.transform.Find("model/battery_ion");
				obj2 = ((obj3 != null) ? ((Component)obj3).gameObject : null);
			}
			GameObject val = (GameObject)obj2;
			if ((Object)(object)val != (Object)null && val.TryGetComponent<Renderer>(out val4) && battery.TryGetComponent<Renderer>(out val5))
			{
				val5.material.CopyPropertiesFromMaterial(val4.material);
			}
		}
	}
}
