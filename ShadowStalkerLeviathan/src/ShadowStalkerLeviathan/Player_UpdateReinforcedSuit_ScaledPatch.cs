using HarmonyLib;
using UnityEngine;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(Player), "UpdateReinforcedSuit")]
public static class Player_UpdateReinforcedSuit_ScaledPatch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance)
	{
		if (!((Object)(object)__instance == (Object)null) && !((Object)(object)__instance.temperatureDamage == (Object)null) && ScaledDiveSuitPrefab.IsWearingScaledDiveSuit(__instance))
		{
			float num = (((Object)(object)Inventory.main != (Object)null && Inventory.main.equipment != null && Inventory.main.equipment.GetCount((TechType)529) > 0) ? 78f : 70f);
			if (__instance.temperatureDamage.minDamageTemperature < num)
			{
				__instance.temperatureDamage.minDamageTemperature = num;
			}
		}
	}
}
