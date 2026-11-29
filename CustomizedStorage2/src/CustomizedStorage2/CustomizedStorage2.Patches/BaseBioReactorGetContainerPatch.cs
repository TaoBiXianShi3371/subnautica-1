using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(BaseBioReactor), "container", MethodType.Getter)]
internal static class BaseBioReactorGetContainerPatch
{
	[HarmonyPostfix]
	private static void Postfix(BaseBioReactor __instance)
	{
		StorageSizing.ApplyBioReactor(__instance);
	}
}
