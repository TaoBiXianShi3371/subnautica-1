using DaftAppleGames.SubnauticaPets.Pets;
using HarmonyLib;
using UnityEngine;

namespace DaftAppleGames.SubnauticaPets.Patches;

[HarmonyPatch(typeof(GroundMotor))]
internal class GroundMotorPatches
{
	[HarmonyPatch("IsValidPlatform")]
	[HarmonyPostfix]
	public static void IsValidPlatform_Postfix(GroundMotor __instance, GameObject go, ref bool __result)
	{
		if ((object)go == null)
		{
			return;
		}
		if ((go.transform.parent) != null && ((Component)go.transform.parent).TryGetComponent<Pet>(out Pet pet))
		{
			__result = false;
		}
	}
}
