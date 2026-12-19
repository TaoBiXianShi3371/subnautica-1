using HarmonyLib;
using UnityEngine;

namespace BuilderModule.Patches;

[HarmonyPatch(typeof(Vehicle), "Start")]
public static class Vehicle_Start_Patch
{
	[HarmonyPostfix]
	public static void Postfix(Vehicle __instance)
	{
		if (__instance is SeaMoth || __instance is Exosuit)
		{
			__instance.gameObject.AddComponent<BuilderComponent>();
		}
	}
}
