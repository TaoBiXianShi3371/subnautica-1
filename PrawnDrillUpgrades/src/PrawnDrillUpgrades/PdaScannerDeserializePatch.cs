using System;
using HarmonyLib;

namespace PrawnDrillArmUpgrades;

[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PdaScannerDeserializePatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType mk2 = PrawnDrillArmUpgrades.DrillMk2TechType;
			TechType mk3 = PrawnDrillArmUpgrades.DrillMk3TechType;
			if (mk2 == TechType.None || mk3 == TechType.None)
			{
				return;
			}

			if (!KnownTech.Contains(mk2) && KnownTech.Contains(TechType.ExosuitDrillArmModule))
			{
				KnownTech.Add(mk2, false);
			}
			if (!KnownTech.Contains(mk3) && KnownTech.Contains(mk2))
			{
				KnownTech.Add(mk3, false);
			}
		}
		catch (Exception)
		{
			// Never break save loading because of a blueprint grant.
		}
	}
}
