using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace TimeControlSuit.Patches;

/// <summary>
/// The Time Suit blueprint is granted through the analysis table of the vanilla Stasis Rifle
/// (TechType.StasisRifle). KnownTech.Deserialize normally replays Analyze for every saved
/// known tech, but keep an idempotent safety net after PDAScanner.Deserialize: if a save already
/// has the Stasis Rifle unlocked (known or analyzed) and the suit blueprint is still missing,
/// grant it quietly on load.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	private static readonly FieldInfo AnalyzedTechField = AccessTools.Field(typeof(KnownTech), "analyzedTech");

	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType suit = TimeSuitItem.thisTechType;
			if (suit == TechType.None || KnownTech.Contains(suit))
			{
				return;
			}

			bool stasisRifleKnown = KnownTech.Contains(TechType.StasisRifle);
			if (!stasisRifleKnown)
			{
				HashSet<TechType> analyzed = AnalyzedTechField != null
					? AnalyzedTechField.GetValue(null) as HashSet<TechType>
					: null;
				stasisRifleKnown = analyzed != null && analyzed.Contains(TechType.StasisRifle);
			}

			if (!stasisRifleKnown)
			{
				return;
			}

			KnownTech.Add(suit, false);
			QMod.logger?.LogInfo("Unlocked Time Suit blueprint for an existing save.");
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not unlock Time Suit blueprint for an existing save: " + ex.Message);
		}
	}
}
