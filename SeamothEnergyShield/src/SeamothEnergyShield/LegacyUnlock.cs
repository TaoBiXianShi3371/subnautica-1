using System;
using HarmonyLib;

namespace SeamothEnergyShield;

/// <summary>
/// The shield blueprint is granted through the analysis table of the vanilla Seamoth, and the game only
/// consults that table at the moment the Seamoth (or its blueprint) is unlocked. A save that already had
/// the Seamoth would never get the shield, so grant it quietly on load for anyone who already knows the
/// vehicle.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType shield = SeamothShieldPrefab.TechTypeID;

			if (shield == TechType.None || KnownTech.Contains(shield) || !SeamothUnlocked())
			{
				return;
			}

			KnownTech.Add(shield, false);
			SeamothEnergyShield.Log.LogInfo("Unlocked " + shield + " for a save that already had the Seamoth.");
		}
		catch (Exception ex)
		{
			SeamothEnergyShield.Log.LogWarning("Could not grant the energy shield blueprint for an existing save: " + ex.Message);
		}
	}

	/// <summary>
	/// The Seamoth counts as unlocked once its fragment was fully scanned, its blueprint is known, or the
	/// vehicle itself is known. Checking a single one of those misses saves that unlocked it another way.
	/// </summary>
	private static bool SeamothUnlocked()
	{
		return PDAScanner.ContainsCompleteEntry(TechType.SeamothFragment)
			|| KnownTech.Contains(TechType.SeamothBlueprint)
			|| KnownTech.Contains(TechType.Seamoth);
	}
}
