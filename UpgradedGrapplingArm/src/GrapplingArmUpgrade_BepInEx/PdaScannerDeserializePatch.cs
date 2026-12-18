using System;
using HarmonyLib;

namespace GrapplingArmUpgrade_BepInEx;

/// <summary>
/// The blueprint is unlocked through the analysis entry attached to TechType.ExosuitGrapplingArmModule.
/// Saves that already know the vanilla grappling arm module never trigger that lookup for a newly added
/// TechType, so grant it on load.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PdaScannerDeserializePatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType moduleTechType = UpgradedArm_Craftable.TechType;
			if (moduleTechType == TechType.None || KnownTech.Contains(moduleTechType))
			{
				return;
			}

			if (KnownTech.Contains(TechType.ExosuitGrapplingArmModule))
			{
				KnownTech.Add(moduleTechType, false);
			}
		}
		catch (Exception)
		{
			// Never break save loading because of a blueprint grant.
		}
	}
}
