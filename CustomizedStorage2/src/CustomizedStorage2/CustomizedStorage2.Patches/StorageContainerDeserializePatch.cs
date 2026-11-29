using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(StorageContainer), "OnProtoDeserializeObjectTree")]
internal static class StorageContainerDeserializePatch
{
	[HarmonyPostfix]
	private static void Postfix(StorageContainer __instance)
	{
		StorageSizing.ApplyStorageContainer(__instance);
	}
}
