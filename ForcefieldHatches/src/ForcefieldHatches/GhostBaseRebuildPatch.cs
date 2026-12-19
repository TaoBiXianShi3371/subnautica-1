using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(Base), "RebuildGeometry")]
internal static class GhostBaseRebuildPatch
{
	private static void Postfix(Base __instance)
	{
		if (__instance.isGhost)
		{
			ConstructableBase componentInParent = __instance.GetComponentInParent<ConstructableBase>();
			if (!(componentInParent == null) && (componentInParent.techType == ForcefieldHatchPiece.TechType || DeconstructPatch.PendingForcefield))
			{
				BaseGhost component = __instance.GetComponent<BaseGhost>();
				GhostVisuals.Apply(__instance.transform, (component != null) ? component.TargetBase : null, __instance.isPlaced);
			}
		}
	}
}
