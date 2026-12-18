using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums.Patches;

[HarmonyPatch(typeof(Builder))]
internal static class BuilderPatches
{
	[HarmonyPatch("GetObstacles")]
	[HarmonyPostfix]
	private static void GetObstacles_Postfix(List<GameObject> results)
	{
		if (results == null)
		{
			return;
		}
		for (int num = results.Count - 1; num >= 0; num--)
		{
			GameObject val = results[num];
			if ((val != null) && (val.GetComponentInParent<BuilderIgnoreCollider>() != null))
			{
				results.RemoveAt(num);
			}
		}
	}
}
