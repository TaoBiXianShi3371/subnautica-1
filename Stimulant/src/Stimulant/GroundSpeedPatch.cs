using HarmonyLib;
using UnityEngine;

namespace StimulantMod;

[HarmonyPatch(typeof(GroundMotor), "MaxSpeedInDirection")]
internal static class GroundSpeedPatch
{
	[HarmonyPostfix]
	private static void Postfix(ref float __result)
	{
		if (!StimulantPlugin.IsEffectActive)
		{
			return;
		}

		Player main = Player.main;
		if (main == null || main.IsInSubmarine() || main.currentMountedVehicle != null)
		{
			return;
		}

		if (main.motorMode != Player.MotorMode.Vehicle && main.motorMode != Player.MotorMode.Mech && main.motorMode != Player.MotorMode.Seaglide)
		{
			__result *= StimulantPlugin.SpeedMultiplier;
		}
	}
}
