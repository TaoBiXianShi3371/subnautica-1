using System;
using HarmonyLib;
using ArmorSuit.Items;

namespace ArmorSuit.Patches;

/// <summary>
/// The Armor Suit blueprint is granted through the analysis entry of the vanilla Reinforced Dive Suit
/// (and Ion Fibers through the Precursor Ion Crystal), which the game only evaluates at the moment
/// that TechType is unlocked. Saves that already unlocked it before this mod was installed never run
/// that lookup again, so grant the blueprints quietly when the save is loaded.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), nameof(PDAScanner.Deserialize))]
internal static class LegacyUnlockPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			if (IonFiber.TType != TechType.None && KnownTech.Contains(TechType.PrecursorIonCrystal))
			{
				Grant(IonFiber.TType);
			}

			bool reinforcedUnlocked = KnownTech.Contains(TechType.ReinforcedDiveSuit)
				|| KnownTech.Contains(TechType.ReinforcedDiveSuitBlueprint)
				|| PDAScanner.ContainsCompleteEntry(TechType.ReinforcedDiveSuitFragment);
			if (reinforcedUnlocked)
			{
				Grant(ArmorSuitItem.thisTechType);
			}
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not unlock Armor Suit blueprints for an existing save: " + ex.Message);
		}
	}

	private static void Grant(TechType techType)
	{
		if (techType != TechType.None && !KnownTech.Contains(techType))
		{
			KnownTech.Add(techType, false);
		}
	}
}
