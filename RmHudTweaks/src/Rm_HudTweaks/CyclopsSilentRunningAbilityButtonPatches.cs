using HarmonyLib;

namespace Rm_HudTweaks;

[HarmonyPatch(typeof(CyclopsSilentRunningAbilityButton))]
internal class CyclopsSilentRunningAbilityButtonPatches
{
	[HarmonyPatch("OnMouseEnter")]
	[HarmonyPostfix]
	private static void OnMouseEnter_Postfix()
	{
		if (Config.CyclopsCrosshairOnlyOnHover_ && Player.main != null && Player.main.GetMode() == Player.Mode.Piloting)
		{
			HandReticlePatches.CyclopsLastSpeedHover = 0f;
			HandReticlePatches.ShowCyclopsCrosshair = true;
		}
	}

	[HarmonyPatch("OnMouseExit")]
	[HarmonyPostfix]
	private static void OnMouseExit_Postfix()
	{
		if (Config.CyclopsCrosshairOnlyOnHover_)
		{
			HandReticlePatches.ShowCyclopsCrosshair = false;
		}
	}
}
