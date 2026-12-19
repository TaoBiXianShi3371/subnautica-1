using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace StasisSuit.Patches;

/// <summary>
/// The Stasis Suit blueprint is granted through the analysis table of the vanilla Stasis Rifle
/// (TechType.StasisRifle). The game only consults that table at the moment the blueprint is
/// unlocked, so a save that already unlocked the Stasis Rifle before this mod was installed
/// would never receive the suit blueprint. Grant it quietly on load for those saves.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class LegacyUnlock
{
	private static readonly FieldInfo AnalyzedTechField = AccessTools.Field(typeof(KnownTech), "analyzedTech");

	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType suit = StasisSuitItem.thisTechType;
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
			QMod.Log?.LogInfo("Unlocked Stasis Suit blueprint for an existing save.");
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not unlock Stasis Suit blueprint for an existing save: " + ex.Message);
		}
	}
}
