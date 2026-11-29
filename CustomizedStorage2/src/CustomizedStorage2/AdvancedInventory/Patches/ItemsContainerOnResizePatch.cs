using HarmonyLib;
using UnityEngine;
using Plugin = CustomizedStorage2.Plugin;

namespace AdvancedInventory.Patches;

[HarmonyPatch(typeof(uGUI_ItemsContainer), "OnResize")]
internal static class ItemsContainerOnResizePatch
{
	[HarmonyPostfix]
	private static void Postfix(uGUI_ItemsContainer __instance, ItemsContainer ___container)
	{
		if (!((Object)(object)__instance == (Object)null) && ___container != null && !((Object)(object)Inventory.main == (Object)null) && !((Object)(object)Player.main == (Object)null) && ___container == Inventory.main.container)
		{
			((MonoBehaviour)Player.main).StartCoroutine(Main.DeferredUpdateScrollView(__instance, ___container));
		}
	}
}
