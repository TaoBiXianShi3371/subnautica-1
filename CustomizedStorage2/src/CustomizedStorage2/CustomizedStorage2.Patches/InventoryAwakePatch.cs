using HarmonyLib;

namespace CustomizedStorage2.Patches;

[HarmonyPatch(typeof(Inventory), "Awake")]
internal static class InventoryAwakePatch
{
	[HarmonyPostfix]
	private static void Postfix(Inventory __instance)
	{
		StorageSizing.ApplyInventory(__instance);
	}
}
