using System;
using HarmonyLib;

namespace BuilderModule;

/// <summary>
/// The blueprint is unlocked through the analysis entry attached to TechType.Seamoth. Saves that
/// already know the Seamoth never trigger that lookup for a newly added TechType, so grant it on load.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PdaScannerDeserializePatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType moduleTechType = Plugin.BuilderModuleTechType;
			if (moduleTechType == TechType.None || KnownTech.Contains(moduleTechType))
			{
				return;
			}

			if (KnownTech.Contains(TechType.Seamoth))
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
