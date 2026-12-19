using HarmonyLib;

namespace ForcefieldHatches;

[HarmonyPatch(typeof(BaseAddFaceGhost), "Finish")]
internal static class HatchFinishPatch
{
	private static void Prefix(BaseAddFaceGhost __instance)
	{
		if (__instance.faceType == Base.FaceType.Hatch && __instance.anchoredFace.HasValue)
		{
			Base targetBase = __instance.TargetBase;
			if (!(targetBase == null))
			{
				ConstructableBase componentInParent = __instance.GetComponentInParent<ConstructableBase>();
				bool flag = componentInParent != null && componentInParent.techType == ForcefieldHatchPiece.TechType;
				ForcefieldRegistry.Set(targetBase, __instance.anchoredFace.Value, flag);
			}
		}
	}
}
