using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseGhost), "Place")]
internal static class GhostPlacePatch
{
	private static void Postfix(BaseGhost __instance)
	{
		if (GhostVisuals.IsForcefield(__instance))
		{
			GhostVisuals.Apply(__instance.transform, __instance.TargetBase, placed: true);
		}
	}
}
