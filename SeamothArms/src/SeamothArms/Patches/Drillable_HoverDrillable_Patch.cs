using HarmonyLib;
using ModdedArmsHelper.API;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Drillable))]
[HarmonyPatch("HoverDrillable")]
internal class Drillable_HoverDrillable_Patch
{
	[HarmonyPrefix]
	private static bool Prefix(Drillable __instance)
	{
		if (Player.main.inSeamoth)
		{
			((Component)__instance).GetComponent<SeamothDrillable>().HoverDrillable();
			return false;
		}
		return true;
	}
}
