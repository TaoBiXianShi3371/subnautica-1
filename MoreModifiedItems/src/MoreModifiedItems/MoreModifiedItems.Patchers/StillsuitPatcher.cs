using HarmonyLib;
using UnityEngine;

namespace MoreModifiedItems.Patchers;

[HarmonyPatch(typeof(Stillsuit))]
internal static class StillsuitPatcher
{
	[HarmonyPatch("IEquippable.UpdateEquipped")]
	[HarmonyPrefix]
	public static bool Stillsuit_UpdateEquipped_Prefix(Stillsuit __instance)
	{
		if (__instance.GetComponent<ESSBehaviour>() == null)
		{
			return true;
		}
		Survival component = Player.main.GetComponent<Survival>();
		if (!component.freezeStats)
		{
			__instance.waterCaptured += Time.deltaTime / 18f * 0.75f;
			if (__instance.waterCaptured >= 1f)
			{
				component.water += __instance.waterCaptured;
				__instance.waterCaptured = 0f;
			}
		}
		return false;
	}
}
