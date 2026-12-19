using HarmonyLib;
using SeamothAirBladder.Mono;
using UnityEngine;

namespace SeamothAirBladder.Patches;

[HarmonyPatch(typeof(SeaMoth), "OnPilotModeBegin")]
public static class SeaMoth_OnPilotModeBegin
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance)
	{
		if (__instance.TryGetComponent<SeamothAirBladderBehavior>(out SeamothAirBladderBehavior behavior))
		{
			behavior.RefreshBarPositionWithRetry();
		}
	}
}
