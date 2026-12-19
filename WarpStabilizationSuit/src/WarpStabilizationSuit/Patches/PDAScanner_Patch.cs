using System;
using HarmonyLib;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

[HarmonyPatch(typeof(PDAScanner))]
internal static class PDAScanner_Patch
{
	private const string EncyKey = "WarpStabilizationSuit";

	[HarmonyPatch("Unlock")]
	[HarmonyPostfix]
	private static void Patch(PDAScanner.EntryData entryData)
	{
		if (entryData == null || entryData.key != TechType.Warper)
		{
			return;
		}

		try
		{
			if (Suit_Craftable.techType != TechType.None && !KnownTech.Contains(Suit_Craftable.techType))
			{
				KnownTech.Add(Suit_Craftable.techType, true);
			}
			if (!PDAEncyclopedia.ContainsEntry(EncyKey))
			{
				PDAEncyclopedia.Add(EncyKey, true);
			}
			if (!PDAEncyclopedia.ContainsEntry("Warper"))
			{
				PDAEncyclopedia.Add("Warper", true);
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Failed to unlock Warp Stabilization Suit from the Warper scan: " + ex.Message);
		}
	}
}
