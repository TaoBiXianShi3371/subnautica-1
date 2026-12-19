using System;
using HarmonyLib;
using WarpStabilizationSuit.Items;

namespace WarpStabilizationSuit;

[HarmonyPatch(typeof(Warper))]
internal static class Warper_Patch
{
	private const string EncyKey = "WarpStabilizationSuit";

	[HarmonyPatch("OnKill")]
	[HarmonyPostfix]
	private static void Patch()
	{
		try
		{
			if (Suit_Craftable.techType == TechType.None)
			{
				return;
			}
			if (!KnownTech.Contains(Suit_Craftable.techType))
			{
				KnownTech.Add(Suit_Craftable.techType, true);
			}
			if (!PDAEncyclopedia.ContainsEntry(EncyKey))
			{
				PDAEncyclopedia.Add(EncyKey, true);
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Failed to unlock Warp Stabilization Suit on Warper kill: " + ex.Message);
		}
	}
}
