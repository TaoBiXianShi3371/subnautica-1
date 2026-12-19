using HarmonyLib;

namespace SubnauticaFadeSlots;

[HarmonyPatch(typeof(QuickSlots))]
public static class QuickSlots_Patch
{
	[HarmonyPatch("NotifySelect")]
	[HarmonyPostfix]
	public static void Postfix()
	{
		uGUI_QuickSlots_Patch.ShowSlots();
	}
}
