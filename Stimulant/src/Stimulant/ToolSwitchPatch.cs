using HarmonyLib;

namespace StimulantMod;

[HarmonyPatch(typeof(QuickSlots), "GetTransitionTime")]
internal static class ToolSwitchPatch
{
	[HarmonyPostfix]
	private static void Postfix(ref float __result)
	{
		if (StimulantPlugin.IsEffectActive && __result > 0.01f)
		{
			__result *= StimulantPlugin.SwitchTimeFactor;
		}
	}
}
