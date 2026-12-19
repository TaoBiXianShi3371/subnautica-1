using HarmonyLib;
using SeamothAirBladder.Mono;
using UnityEngine;

namespace SeamothAirBladder.Patches;

[HarmonyPatch(typeof(SeaMoth), "OnPilotModeEnd")]
public static class SeaMoth_OnPilotModeEnd
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance)
	{
		if (__instance.TryGetComponent<SeamothAirBladderBehavior>(out SeamothAirBladderBehavior behavior))
		{
			behavior.HideBar();
		}
	}
}
