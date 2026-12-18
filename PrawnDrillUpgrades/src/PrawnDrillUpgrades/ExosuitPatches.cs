using HarmonyLib;
using UnityEngine;

namespace PrawnDrillArmUpgrades;

[HarmonyPatch(typeof(Exosuit))]
internal static class ExosuitPatches
{
	[HarmonyPatch("HasDrill")]
	[HarmonyPostfix]
	private static void HasDrillPostfix(Exosuit __instance, ref bool __result)
	{
		if (__result || __instance == null)
		{
			return;
		}
		if (PrawnDrillArmUpgrades.IsUpgradedDrill(__instance.leftArmType) || PrawnDrillArmUpgrades.IsUpgradedDrill(__instance.rightArmType))
		{
			__result = true;
		}
	}

	[HarmonyPatch("GetArmPrefab")]
	[HarmonyPostfix]
	private static void GetArmPrefabPostfix(Exosuit __instance, TechType techType, ref GameObject __result)
	{
		if (__instance == null || !PrawnDrillArmUpgrades.IsUpgradedDrill(techType))
		{
			return;
		}
		Exosuit.ExosuitArmPrefab[] armPrefabs = __instance.armPrefabs;
		if (armPrefabs == null)
		{
			return;
		}
		for (int i = 0; i < armPrefabs.Length; i++)
		{
			if (armPrefabs[i].techType == TechType.ExosuitDrillArmModule)
			{
				if (armPrefabs[i].prefab != null)
				{
					__result = armPrefabs[i].prefab;
				}
				return;
			}
		}
	}
}
