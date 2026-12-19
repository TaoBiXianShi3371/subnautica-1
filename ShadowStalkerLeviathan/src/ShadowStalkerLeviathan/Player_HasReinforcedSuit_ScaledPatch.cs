using HarmonyLib;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(Player), "HasReinforcedSuit")]
public static class Player_HasReinforcedSuit_ScaledPatch
{
	[HarmonyPostfix]
	public static void Postfix(Player __instance, ref bool __result)
	{
		if (!__result && ScaledDiveSuitPrefab.IsWearingScaledDiveSuit(__instance))
		{
			__result = true;
		}
	}
}
