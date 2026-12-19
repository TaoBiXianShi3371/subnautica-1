using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseDeconstructable), "Deconstruct")]
internal static class DeconstructPatch
{
	internal static bool PendingForcefield;

	internal static ConstructableBase PendingGhost;

	private static void Prefix(BaseDeconstructable __instance)
	{
		PendingGhost = null;
		PendingForcefield = __instance.face.HasValue && __instance.faceType == Base.FaceType.Hatch && (Plugin.ApplyToAllHatches.Value || ForcefieldRegistry.IsForcefield(__instance));
	}

	private static void Finalizer()
	{
		if (PendingForcefield && PendingGhost != null)
		{
			PendingGhost.techType = ForcefieldHatchPiece.TechType;
		}
		PendingForcefield = false;
		PendingGhost = null;
	}
}
