using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches;

[HarmonyPatch(typeof(SeaMoth), "Start")]
internal static class SeaMothControlPatch
{
	[HarmonyPostfix]
	private static void Postfix(SeaMoth __instance)
	{
		Ensure(((Component)__instance).gameObject);
	}

	internal static void Ensure(GameObject target)
	{
		if ((Object)(object)target != (Object)null && (Object)(object)target.GetComponent<VehicleControl>() == (Object)null)
		{
			target.AddComponent<VehicleControl>();
		}
	}
}
