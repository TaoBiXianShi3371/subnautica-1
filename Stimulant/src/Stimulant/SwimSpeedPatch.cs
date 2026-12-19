using HarmonyLib;
using UnityEngine;

namespace StimulantMod;

[HarmonyPatch(typeof(UnderwaterMotor), "AlterMaxSpeed")]
internal static class SwimSpeedPatch
{
	[HarmonyPostfix]
	private static void Postfix(ref float __result)
	{
		if (!StimulantPlugin.IsEffectActive)
		{
			return;
		}

		Player main = Player.main;
		if (main != null && main.motorMode == Player.MotorMode.Dive)
		{
			__result *= StimulantPlugin.SpeedMultiplier;
		}
	}
}
