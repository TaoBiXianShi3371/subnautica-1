using HarmonyLib;

namespace BurstFins.Patches;

[HarmonyPatch(typeof(GroundMotor))]
internal class GroundMotorPatches
{
	[HarmonyPatch("MaxSpeedInDirection")]
	[HarmonyPostfix]
	public static void Postfix(ref float __result)
	{
		if (BurstFinsMono.Instance == null || BurstFinsMono.hudItemIcon == null)
		{
			return;
		}

		if (BurstFinsMono.hudItemIcon.active)
		{
			__result *= 2f;
		}
		else if (BurstFinsMono.hudItemIcon.equipped)
		{
			__result += 2.5f;
		}
	}
}
