using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(SeamothStorageContainer), "Init")]
internal static class SeamothStorageContainerInitPatch
{
	[HarmonyPrefix]
	private static void Prefix(SeamothStorageContainer __instance)
	{
		StorageSizing.ApplySeamoth(__instance);
	}
}
