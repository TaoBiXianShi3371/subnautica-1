using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_IsUnderwater_Patch
{
	[HarmonyPatch("IsUnderwater")]
	[HarmonyPostfix]
	private static void Patch(Exosuit __instance, ref bool __result)
	{
		if (__result || __instance == null)
		{
			return;
		}

		Equipment modules = __instance.modules;
		if (modules != null && modules.GetCount(UpgradedJetsModule.techType) > 0)
		{
			__result = true;
		}
	}
}
