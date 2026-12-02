using HarmonyLib;
using ModdedArmsHelper.API;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ModdedArmsHelper.Patches;

[HarmonyPatch(typeof(Drillable))]
[HarmonyPatch("Start")]
internal class Drillable_Start_Patch
{
	[HarmonyPostfix]
	private static void Postfix(Drillable __instance)
	{
		Radical.EnsureComponent<SeamothDrillable>(((Component)__instance).gameObject);
	}
}
