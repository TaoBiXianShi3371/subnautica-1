using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseGhost), "Deconstruct")]
internal static class GhostDeconstructPatch
{
	private static void Postfix(BaseGhost __instance, Base targetBase)
	{
		if (DeconstructPatch.PendingForcefield)
		{
			DeconstructPatch.PendingGhost = __instance.GetComponentInParent<ConstructableBase>();
			GhostVisuals.Apply(__instance.transform, targetBase, placed: true);
		}
	}
}
