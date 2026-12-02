using HarmonyLib;
using UnityEngine;

namespace SeamothEnergyShield;

[HarmonyPatch(typeof(SeaMoth))]
[HarmonyPatch("Start")]
public class SeaMoth_Start_Patch
{
	[HarmonyPostfix]
	private static void Postfix(SeaMoth __instance)
	{
		Radical.EnsureComponent<SeamothShieldControl>(((Component)__instance).gameObject);
	}
}
