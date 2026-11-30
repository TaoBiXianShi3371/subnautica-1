using System;
using HarmonyLib;

namespace AlienRifle.Patches;

/// <summary>
/// The game only consults the AnalysisTech table when a scan completes, so a save that predates
/// MK2/MK3 has the base rifle but never sees the upgrades (an Expand node with no visible craft child
/// is hidden). Both the known-tech list and the scanner state are fully restored by the time
/// PDAScanner.Deserialize runs during load, so unlock the upgrades there, quietly, for anyone who
/// already scanned the relic or unlocked the base rifle.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_UpgradeUnlock
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            bool relicScanned = PDAScanner.ContainsCompleteEntry(TechType.PrecursorPrisonArtifact7);
            bool baseKnown = KnownTech.Contains(RifleVariant.Base.TechType);
            if (!relicScanned && !baseKnown)
            {
                return;
            }

            foreach (RifleVariant variant in RifleVariant.All)
            {
                if (variant != RifleVariant.Base && !KnownTech.Contains(variant.TechType))
                {
                    KnownTech.Add(variant.TechType, false);
                    Plugin.Logger.LogInfo($"Unlocked upgrade blueprint {variant.ClassId} for an existing save.");
                }
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not unlock upgrade blueprints: {ex.Message}");
        }
    }
}
