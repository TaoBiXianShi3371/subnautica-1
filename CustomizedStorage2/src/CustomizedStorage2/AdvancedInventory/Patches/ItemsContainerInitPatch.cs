using HarmonyLib;
using UnityEngine;
using Plugin = CustomizedStorage2.Plugin;

namespace AdvancedInventory.Patches;

[HarmonyPatch(typeof(uGUI_ItemsContainer), "Init")]
internal static class ItemsContainerInitPatch
{
	[HarmonyPostfix]
	private static void Postfix(uGUI_ItemsContainer __instance, ItemsContainer container)
	{
		if (!((Object)(object)__instance?.inventory == (Object)null) && (!((Object)(object)__instance != (Object)(object)__instance.inventory.inventory) || !((Object)(object)__instance != (Object)(object)__instance.inventory.storage)))
		{
			Main.EnableScrollView(__instance, container);
		}
	}
}
