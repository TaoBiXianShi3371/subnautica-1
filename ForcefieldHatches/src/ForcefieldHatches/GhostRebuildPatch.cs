using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseGhost), "RebuildGhostGeometry")]
internal static class GhostRebuildPatch
{
	private static void Postfix(BaseGhost __instance)
	{
		if (GhostVisuals.IsForcefield(__instance))
		{
			GhostVisuals.Apply(__instance.transform, __instance.TargetBase);
		}
	}
}
