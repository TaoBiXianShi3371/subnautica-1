using System;
using HarmonyLib;

namespace UpgradedJumpJetModule;

/// <summary>
/// The blueprint is unlocked through the analysis entry attached to TechType.Exosuit. Saves that
/// already know the Prawn Suit never trigger that lookup for a newly added TechType, so grant it on load.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PdaScannerDeserializePatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType moduleTechType = UpgradedJetsModule.techType;
			if (moduleTechType == TechType.None || KnownTech.Contains(moduleTechType))
			{
				return;
			}

			if (KnownTech.Contains(TechType.Exosuit))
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
