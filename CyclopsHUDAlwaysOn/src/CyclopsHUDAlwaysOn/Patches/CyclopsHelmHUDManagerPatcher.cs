using HarmonyLib;

namespace VS.Subnautica.CyclopsHUDAlwaysOn.Patches;

[HarmonyPatch(typeof(CyclopsHelmHUDManager))]
internal class CyclopsHelmHUDManagerPatcher
{
	// hudActive is private in the current game assembly; upstream compiled against a publicized one.
	private static readonly AccessTools.FieldRef<CyclopsHelmHUDManager, bool> HudActive =
		AccessTools.FieldRefAccess<CyclopsHelmHUDManager, bool>("hudActive");

	[HarmonyPatch("Start")]
	[HarmonyPostfix]
	private static void Start_Postfix(CyclopsHelmHUDManager __instance)
	{
		if (__instance == null)
		{
			return;
		}

		HudActive(__instance) = true;

		if (__instance.motorMode == null || __instance.engineToggleAnimator == null)
		{
			return;
		}

		if (__instance.motorMode.engineOn)
		{
			__instance.engineToggleAnimator.SetTrigger("EngineOn");
		}
		else
		{
			__instance.engineToggleAnimator.SetTrigger("EngineOff");
		}
	}

	[HarmonyPatch("StopPiloting")]
	[HarmonyPostfix]
	private static void StopPiloting_Postfix(CyclopsHelmHUDManager __instance)
	{
		if (__instance == null)
		{
			return;
		}

		HudActive(__instance) = true;

		if (__instance.hornObject != null)
		{
			__instance.hornObject.SetActive(true);
		}
	}
}
