using HarmonyLib;
using SeamothAirBladder.Mono;
using UnityEngine;

namespace SeamothAirBladder.Patches;

[HarmonyPatch(typeof(SeaMoth), "OnDockedChanged")]
public static class SeaMoth_OnDockedChanged
{
	[HarmonyPostfix]
	public static void Postfix(SeaMoth __instance, bool docked)
	{
		if (__instance.TryGetComponent<SeamothAirBladderBehavior>(out SeamothAirBladderBehavior behavior) && docked)
		{
			behavior.StartDockedRecharge();
		}
	}
}
