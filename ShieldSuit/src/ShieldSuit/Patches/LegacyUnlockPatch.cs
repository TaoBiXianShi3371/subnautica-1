using System;
using HarmonyLib;

namespace ShieldSuit.Patches;

/// <summary>
/// The Shield Suit blueprint is granted through the analysis entry of the Cyclops Shield Module,
/// which the game only evaluates at the moment that module is unlocked. Saves that already
/// unlocked the module before this mod was installed never run that lookup, so grant the
/// blueprint quietly when the save is loaded.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), nameof(PDAScanner.Deserialize))]
internal static class LegacyUnlockPatch
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			TechType shieldSuit = ShieldSuitItem.thisTechType;
			if (shieldSuit == TechType.None)
			{
				return;
			}

			if (!KnownTech.Contains(TechType.CyclopsShieldModule) || KnownTech.Contains(shieldSuit))
			{
				return;
			}

			KnownTech.Add(shieldSuit, false);
			QMod.Log?.LogDebug("Granted Shield Suit blueprint for an existing save.");
		}
		catch (Exception ex)
		{
			QMod.Log?.LogWarning("Could not grant Shield Suit blueprint for an existing save: " + ex.Message);
		}
	}
}
