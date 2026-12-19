using HarmonyLib;

namespace Rm_HudTweaks;

[HarmonyPatch(typeof(CyclopsFireSuppressionSystemButton))]
internal class CyclopsFireSuppressionSystemButtonPatches
{
	[HarmonyPatch("OnMouseEnter")]
	[HarmonyPostfix]
	private static void OnMouseEnter_Postfix()
	{
		if (Config.CyclopsCrosshairOnlyOnHover_ && Player.main != null && Player.main.GetMode() == Player.Mode.Piloting)
		{
			HandReticlePatches.ShowCyclopsCrosshair = true;
			HandReticlePatches.CyclopsLastSpeedHover = 0f;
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
