using HarmonyLib;
using LightSaberModN.Items.Equipment;

namespace LightSaberModN.Patches;

[HarmonyPatch(typeof(LightSaber))]
internal class LightSaberPatch
{
	[HarmonyPatch("Awake")]
	[HarmonyPostfix]
	public static void ModifyPrefab(LightSaber __instance)
	{
		__instance.damage = Plugin.BaseDamage * Plugin.fSaberDamageMultiplier.Value;
		__instance.attackDist = Plugin.BaseAttackDistance * Plugin.fSaberDistanceMultiplier.Value;
	}
}
