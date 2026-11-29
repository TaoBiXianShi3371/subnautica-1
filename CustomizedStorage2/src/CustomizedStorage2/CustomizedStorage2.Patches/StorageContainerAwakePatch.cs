using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(StorageContainer), "Awake")]
internal static class StorageContainerAwakePatch
{
	[HarmonyPostfix]
	private static void Postfix(StorageContainer __instance)
	{
		StorageSizing.ApplyStorageContainer(__instance);
	}
}
