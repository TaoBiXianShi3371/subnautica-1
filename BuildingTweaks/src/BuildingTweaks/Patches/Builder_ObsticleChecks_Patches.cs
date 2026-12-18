using System;
using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace BuildingTweaks.Patches;

[HarmonyPatch]
public static class Builder_ObsticleChecks_Patches
{
	[HarmonyPatch(typeof(Builder), "CheckSpace", new[] { typeof(Vector3), typeof(Quaternion), typeof(List<OrientedBounds>), typeof(int), typeof(Collider) })]
	[HarmonyPrefix]
	public static bool CheckSpace_Postfix(ref bool __result)
	{
		try
		{
			if (Main.Config.FullOverride || Main.Config.AttachToTarget)
			{
				__result = true;
				return false;
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_ObsticleChecks_Patches.CheckSpace", ex);
		}

		return true;
	}

	[HarmonyPatch(typeof(Builder), "GetObstacles")]
	[HarmonyPostfix]
	public static void GetObstacles_Postfix(ref List<GameObject> results)
	{
		try
		{
			if ((Main.Config.FullOverride || Main.Config.AttachToTarget) && results != null)
			{
				results.Clear();
			}
		}
		catch (Exception ex)
		{
			Main.LogErrorOnce("Builder_ObsticleChecks_Patches.GetObstacles", ex);
		}
	}
}
