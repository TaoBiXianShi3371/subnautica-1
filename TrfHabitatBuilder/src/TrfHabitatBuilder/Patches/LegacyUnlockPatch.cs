using System;
using HarmonyLib;

namespace TrfHabitatBuilder;

/// <summary>
/// TrfBuilder is unlocked through the analysis entry attached to TechType.Builder. The game only runs
/// that lookup when the vanilla Builder blueprint is unlocked, so saves that already unlocked it before
/// this mod was installed never receive the TrfBuilder blueprint. Grant it quietly when the save loads.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), nameof(PDAScanner.Deserialize))]
internal static class LegacyUnlockPatch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            TechType trfBuilder = TrfBuilder.TechType;
            if (trfBuilder == TechType.None || KnownTech.Contains(trfBuilder))
            {
                return;
            }

            if (KnownTech.Contains(TechType.Builder))
            {
                KnownTech.Add(trfBuilder, false);
            }
        }
        catch (Exception e)
        {
            Main.Log?.LogWarning("Could not grant TrfBuilder blueprint for an existing save: " + e.Message);
        }
    }
}
