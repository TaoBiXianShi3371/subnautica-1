using System;
using HarmonyLib;

namespace WarpChip;

/// <summary>
/// The Warp Chip blueprint is granted when a Warper analysis entry is unlocked. The game only
/// runs PDAScanner.Unlock at the moment a scan completes, so a save that had already scanned a
/// Warper before this mod was installed would never receive the blueprint. Grant it quietly on
/// load for those saves.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType chip = WarpChipItem.thisTechType;
			if (chip == TechType.None || KnownTech.Contains(chip))
			{
				return;
			}

			if (!PDAScanner.ContainsCompleteEntry(TechType.Warper))
			{
				return;
			}

			KnownTech.Add(chip, false);
			QMod.logger?.LogInfo("Unlocked Warp Chip blueprint for an existing save.");
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not unlock Warp Chip blueprint for an existing save: " + ex.Message);
		}
	}
}
