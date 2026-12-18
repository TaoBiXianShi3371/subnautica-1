using HarmonyLib;
using IceDragon.Registration.Prefabs;
using UnityEngine;

namespace IceDragon.Patches;

[HarmonyPatch(typeof(GrowingPlant))]
internal class GrowingPlantPatches
{
	private const float failedGrowthPlantPercent = 0.4f;

	private const int maxGrowthTemperature = 10;

	[HarmonyPatch("GetProgress")]
	[HarmonyPrefix]
	private static bool GetProgress_PreFix(GrowingPlant __instance, ref float __result)
	{
		if (!isIceFruitTree(__instance) || WaterTemperatureSimulation.main == null)
		{
			return true;
		}
		if (WaterTemperatureSimulation.main.GetTemperature(__instance.transform.position) > 10f)
		{
			__instance.SetProgress(0.4f);
			__result = 0.4f;
			return false;
		}
		return true;
	}

	[HarmonyPatch("OnHandHover")]
	[HarmonyPrefix]
	private static bool OnHandHover_PreFix(GrowingPlant __instance)
	{
		if (!isIceFruitTree(__instance))
		{
			return true;
		}
		if (!__instance.enabled)
		{
			return false;
		}
		if (WaterTemperatureSimulation.main == null)
		{
			return true;
		}
		float temperature = WaterTemperatureSimulation.main.GetTemperature(__instance.transform.position);
		if (temperature < 10f)
		{
			return true;
		}
		string text = Language.main.Get("IceFruitTreeTooHot").Replace("%temp%", temperature.ToString("F0"));
		HandReticle.main.SetText(HandReticle.TextType.Hand, text, false, GameInput.Button.None);
		HandReticle.main.SetIcon(HandReticle.IconType.HandDeny, 1.5f);
		return false;
	}

	private static bool isIceFruitTree(GrowingPlant __instance)
	{
		return GameAccess.GetGrowingPlantTechType(__instance) == IceFruitTree.TechType;
	}
}
