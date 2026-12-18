using System;
using HarmonyLib;
using Ramune.SeaglideUpgrades.Prefabs.Deployables;

namespace Ramune.SeaglideUpgrades.Patches;

/// <summary>
/// MK1/MK2/MK3 blueprints are granted through the analysis table of the vanilla Seaglide, which the
/// game only consults at the moment the Seaglide is unlocked. A save that already unlocked the
/// Seaglide before this mod was installed never triggers that lookup, so grant the blueprints quietly
/// when the save is loaded.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), nameof(PDAScanner.Deserialize))]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			if (!SeaglideUnlocked())
			{
				return;
			}

			Grant(SeaglideMK1.Prefab.Info.TechType);
			Grant(SeaglideMK2.Prefab.Info.TechType);
			Grant(SeaglideMK3.Prefab.Info.TechType);
		}
		catch (Exception ex)
		{
			SeaglideUpgrades.logger?.LogWarning("Could not unlock Seaglide upgrade blueprints for an existing save: " + ex.Message);
		}
	}

	private static bool SeaglideUnlocked()
	{
		return PDAScanner.ContainsCompleteEntry(TechType.SeaglideFragment)
			|| KnownTech.Contains(TechType.SeaglideBlueprint)
			|| KnownTech.Contains(TechType.Seaglide);
	}

	private static void Grant(TechType techType)
	{
		if (techType != TechType.None && !KnownTech.Contains(techType))
		{
			KnownTech.Add(techType, false);
			SeaglideUpgrades.logger?.LogDebug($"Unlocked blueprint {techType} for an existing save.");
		}
	}
}
