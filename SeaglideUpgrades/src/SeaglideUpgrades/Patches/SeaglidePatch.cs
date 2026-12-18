using System;
using System.Collections.Generic;
using HarmonyLib;

namespace Ramune.SeaglideUpgrades.Patches;

[HarmonyPatch(typeof(Seaglide))]
public static class SeaglidePatch
{
	public static TechType ActiveSeaglideTechType;

	public static Func<Seaglide, float, float> ModifySpeedMultiplier;

	[HarmonyPatch("OnDraw")]
	[HarmonyPostfix]
	public static void OnDraw(Seaglide __instance)
	{
		Pickupable pickupable = __instance.pickupable;
		TechType techType = pickupable != null ? pickupable.GetTechType() : TechType.None;
		if (!PlayerToolPatch.ModdedSeaglideTechTypes.TryGetValue(techType, out Action<float> apply))
		{
			return;
		}

		ActiveSeaglideTechType = techType;
		float multiplier = 1f;
		Func<Seaglide, float, float> modify = ModifySpeedMultiplier;
		if (modify != null)
		{
			foreach (Func<Seaglide, float, float> item in modify.GetInvocationList())
			{
				multiplier = item(__instance, multiplier);
			}
		}

		apply(multiplier);
	}
}
