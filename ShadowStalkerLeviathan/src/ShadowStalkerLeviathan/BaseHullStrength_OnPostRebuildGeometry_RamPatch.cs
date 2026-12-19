using HarmonyLib;

namespace ShadowStalkerLeviathanMod;

[HarmonyPatch(typeof(BaseHullStrength), "OnPostRebuildGeometry")]
public static class BaseHullStrength_OnPostRebuildGeometry_RamPatch
{
	[HarmonyPostfix]
	public static void Postfix(BaseHullStrength __instance)
	{
		BaseLeviathanRamTracker.ReapplyPenaltyAfterRebuild(__instance);
	}
}
