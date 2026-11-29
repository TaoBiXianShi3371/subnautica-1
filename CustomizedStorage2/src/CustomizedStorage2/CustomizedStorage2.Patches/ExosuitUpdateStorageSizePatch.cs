using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(Exosuit), "UpdateStorageSize")]
internal static class ExosuitUpdateStorageSizePatch
{
	[HarmonyPostfix]
	private static void Postfix(Exosuit __instance)
	{
		StorageSizing.ApplyExosuit(__instance);
	}
}
