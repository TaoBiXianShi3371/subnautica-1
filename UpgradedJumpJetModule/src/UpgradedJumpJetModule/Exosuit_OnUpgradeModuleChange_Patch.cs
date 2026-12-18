using HarmonyLib;

namespace UpgradedJumpJetModule;

[HarmonyPatch(typeof(Exosuit))]
internal static class Exosuit_OnUpgradeModuleChange_Patch
{
	[HarmonyPatch("OnUpgradeModuleChange")]
	[HarmonyPostfix]
	private static void Patch(Exosuit __instance)
	{
		if (__instance == null)
		{
			return;
		}

		Equipment modules = __instance.modules;
		if (modules == null)
		{
			return;
		}

		// jumpJetsUpgraded drives the vanilla branch that was transpiled to call our config getters,
		// so it must stay true while either the modded or the vanilla jump jet module is installed.
		ExosuitAccess.JumpJetsUpgraded(__instance) =
			modules.GetCount(UpgradedJetsModule.techType) > 0
			|| modules.GetCount(TechType.ExosuitJetUpgradeModule) > 0;
	}
}
