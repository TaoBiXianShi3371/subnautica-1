using HarmonyLib;
using UnityEngine;

namespace BurstFins.Patches;

[HarmonyPatch(typeof(UnderwaterMotor))]
internal class UnderWaterMotorPatches
{
	[HarmonyPatch("AlterMaxSpeed")]
	[HarmonyPostfix]
	public static void Postfix(ref float __result)
	{
		if (BurstFinsMono.Instance == null || BurstFinsMono.hudItemIcon == null)
		{
			return;
		}

		if (BurstFinsMono.hudItemIcon.active)
		{
			__result = (__result + 2.5f) * 2f;
		}
		else if (BurstFinsMono.hudItemIcon.equipped)
		{
			__result += 2.5f;
		}
	}

	[HarmonyPatch("UpdateMove")]
	[HarmonyPostfix]
	public static void MotorPostfix(UnderwaterMotor __instance, ref Vector3 __result)
	{
		if (BurstFinsMono.Instance == null || BurstFinsMono.hudItemIcon == null || !BurstFinsMono.hudItemIcon.active)
		{
			return;
		}

		Vector3 boosted = __result * 1.025f;
		if (__instance.rb != null)
		{
			__instance.rb.velocity = boosted;
		}
		__instance.vel = boosted;
		__result = boosted;
	}
}
