using System;
using HarmonyLib;
using UnityEngine;

namespace SeaStraw.Items;

[HarmonyPatch]
public class SeaStrawPatches
{
	[HarmonyPatch(typeof(Survival), "Eat")]
	[HarmonyPrefix]
	private static bool SurvivalEatPrefix(Survival __instance, GameObject useObj)
	{
		try
		{
			if (useObj == null)
			{
				return true;
			}
			Straw straw = default;
			if (!useObj.TryGetComponent<Straw>(out straw))
			{
				return true;
			}
			float waterToDrink = straw.GetWaterToDrink();
			float num = ((waterToDrink + __instance.water >= 100f) ? (100f - __instance.water) : waterToDrink);
			straw.waterValue -= num;
			straw.Refresh();
			if (__instance.water < 20f)
			{
				__instance.vitalsOkNotification.Play();
			}
			__instance.water = Mathf.Clamp(__instance.water + waterToDrink, 0f, 100f);
			__instance.onDrink.Trigger(waterToDrink);
			GoalManager.main.OnCustomGoalEvent("Drink_Something");
			return false;
		}
		catch (Exception ex)
		{
			SeaStraw.Logger?.LogWarning("Survival.Eat patch failed, falling back to vanilla: " + ex.Message);
			return true;
		}
	}

	[HarmonyPatch(typeof(TooltipFactory), "GetBarValue")]
	[HarmonyPatch(new Type[] { typeof(Pickupable) })]
	[HarmonyPostfix]
	private static void TooltipFactoryGetBarValuePostfix(ref float __result, Pickupable pickupable)
	{
		try
		{
			if (pickupable == null)
			{
				return;
			}
			Straw straw = default;
			if (pickupable.TryGetComponent<Straw>(out straw))
			{
				straw.Refresh();
				__result = straw.waterPercentage;
			}
		}
		catch (Exception ex)
		{
			SeaStraw.Logger?.LogWarning("TooltipFactory.GetBarValue patch failed: " + ex.Message);
		}
	}
}
