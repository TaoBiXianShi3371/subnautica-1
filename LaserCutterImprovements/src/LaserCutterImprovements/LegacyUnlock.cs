using System;
using HarmonyLib;

namespace LaserCutterImprovements;

/// <summary>
/// Nautilus only adds the Mk2/Mk3 TechTypes to the AnalysisTech table of the base Laser Cutter.
/// The game consults that table when the scan completes, so saves that already unlocked the
/// Laser Cutter before this mod was installed never receive the upgrades. Both TechTypes exist
/// and the known-tech list is restored by the time PDAScanner.Deserialize runs, so grant them
/// quietly once per load when the base blueprint is already known.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
	[HarmonyPostfix]
	private static void Postfix()
	{
		try
		{
			if (!KnownTech.Contains(TechType.LaserCutter))
			{
				return;
			}

			TechType mk2 = LaserCutterMk2Prefab.laserCutterMk2TechType;
			if (mk2 != TechType.None && !KnownTech.Contains(mk2))
			{
				KnownTech.Add(mk2, false);
				Main_Plugin.Log?.LogInfo("Unlocked Laser Cutter Mk2 for an existing save.");
			}

			TechType mk3 = LaserCutterMk3Prefab.laserCutterMk3TechType;
			if (mk3 != TechType.None && !KnownTech.Contains(mk3))
			{
				KnownTech.Add(mk3, false);
				Main_Plugin.Log?.LogInfo("Unlocked Laser Cutter Mk3 for an existing save.");
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.Log?.LogWarning("Could not unlock Laser Cutter upgrades for an existing save: " + ex.Message);
		}
	}
}
