using System;
using HarmonyLib;

namespace SonarChip;

/// <summary>
/// The Sonar Chip blueprint is granted through the analysis table of the vanilla Map Room
/// (TechType.BaseMapRoom). The game only consults that table at the moment the blueprint is
/// unlocked, so a save that already scanned the Map Room fragments before this mod was installed
/// would never receive the chip blueprint. Grant it quietly on load for those saves.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType chip = SonarChipItem.thisTechType;
			if (chip == TechType.None || KnownTech.Contains(chip))
			{
				return;
			}

			bool mapRoomKnown = PDAScanner.ContainsCompleteEntry(TechType.BaseMapRoomFragment)
				|| PDAScanner.ContainsCompleteEntry(TechType.BaseMapRoom)
				|| KnownTech.Contains(TechType.BaseMapRoom)
				|| KnownTech.Contains(TechType.BaseMapRoomBlueprint);
			if (!mapRoomKnown)
			{
				return;
			}

			KnownTech.Add(chip, false);
			QMod.logger?.LogInfo("Unlocked Sonar Chip blueprint for an existing save.");
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not unlock Sonar Chip blueprint for an existing save: " + ex.Message);
		}
	}
}
