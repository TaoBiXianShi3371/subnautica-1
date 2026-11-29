using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(/*Could not decode attribute arguments.*/)]
internal static class BaseBioReactorGetContainerPatch
{
	[HarmonyPostfix]
	private static void Postfix(BaseBioReactor __instance)
	{
		StorageSizing.ApplyBioReactor(__instance);
	}
}
