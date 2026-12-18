using System.Collections.Generic;
using GrapplingArmUpgrade_BepInEx.Monobehaviours;
using HarmonyLib;
using UnityEngine;

namespace GrapplingArmUpgrade_BepInEx.Patches;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_Patches
{
	[HarmonyPatch("GetArmPrefab")]
	[HarmonyPostfix]
	private static void GetArmPrefab_Patch(TechType techType, Exosuit __instance, ref GameObject __result)
	{
		if (techType != UpgradedArm_Craftable.TechType || __instance == null)
		{
			return;
		}

		GameObject prefab = null;
		Exosuit.ExosuitArmPrefab[] armPrefabs = __instance.armPrefabs;
		if (armPrefabs != null)
		{
			for (int i = 0; i < armPrefabs.Length; i++)
			{
				if (armPrefabs[i].techType == TechType.ExosuitGrapplingArmModule)
				{
					prefab = armPrefabs[i].prefab;
					break;
				}
			}
		}

		if (prefab == null)
		{
			return;
		}

		Radical.EnsureComponent<ExosuitGrapplingArm>(prefab);
		__result = prefab;
	}

	[HarmonyPatch("OnUpgradeModuleChange")]
	[HarmonyPrefix]
	private static bool OnModuleChanged_Patch(Exosuit __instance, TechType techType)
	{
		if (techType != UpgradedArm_Craftable.TechType || __instance == null)
		{
			return true;
		}

		__instance.MarkArmsDirty();
		return false;
	}

	[HarmonyPatch("SpawnArm")]
	[HarmonyPostfix]
	private static void SpawnArm_Patch(TechType techType, ref IExosuitArm __result)
	{
		if (techType != UpgradedArm_Craftable.TechType || __result == null)
		{
			return;
		}

		GameObject armObject = __result.GetGameObject();
		if (armObject != null)
		{
			Radical.EnsureComponent<UpgradedArm_Identifier>(armObject);
		}
	}

	[HarmonyPatch("UpdateExosuitArms")]
	[HarmonyPostfix]
	private static void UpdateArms_Patch(Exosuit __instance)
	{
		if (__instance == null)
		{
			return;
		}

		List<ExosuitGrapplingArm> grapplingArms = ExosuitAccess.GrapplingArms(__instance);
		if (grapplingArms == null)
		{
			return;
		}

		TechType leftBinding = __instance.GetSlotBinding(__instance.GetSlotIndex("ExosuitArmLeft"));
		TechType rightBinding = __instance.GetSlotBinding(__instance.GetSlotIndex("ExosuitArmRight"));

		if (leftBinding == UpgradedArm_Craftable.TechType && ExosuitAccess.LeftArm(__instance) is ExosuitGrapplingArm leftArm)
		{
			grapplingArms.Add(leftArm);
		}

		if (rightBinding == UpgradedArm_Craftable.TechType && ExosuitAccess.RightArm(__instance) is ExosuitGrapplingArm rightArm)
		{
			grapplingArms.Add(rightArm);
		}
	}
}
