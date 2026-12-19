using HarmonyLib;
using UnityEngine;

namespace Rm_HudTweaks;

[HarmonyPatch(typeof(CyclopsMotorModeButton))]
internal class CyclopsLastSpeedHoverPatches
{
	[HarmonyPatch("OnMouseOver")]
	[HarmonyPostfix]
	private static void OnMouseOver_Postfix()
	{
		if (Config.CyclopsCrosshairOnlyOnHover_ && Player.main != null && Player.main.GetMode() == Player.Mode.Piloting)
		{
			HandReticlePatches.CyclopsLastSpeedHover = Time.realtimeSinceStartup;
			HandReticlePatches.ShowCyclopsCrosshair = true;
		}
	}
}
