using System;
using HarmonyLib;

namespace Cyclone.Patches;

[HarmonyPatch(typeof(KnownTech))]
public static class KnownTechUnlockPatch
{
	[HarmonyPatch("Initialize")]
	[HarmonyPostfix]
	public static void Postfix()
	{
		if (!WeatherScannerItem.Registered)
		{
			return;
		}
		try
		{
			TechType techType = WeatherScannerItem.TechType;
			if ((int)techType != 0)
			{
				KnownTech.Add(techType, false);
			}
		}
		catch (Exception ex)
		{
			CyclonePlugin.Log.LogError((object)("[KnownTechPatch] " + ex.Message));
		}
	}
}
