using System;
using HarmonyLib;

namespace CyclopsLaserCannonModule;

/// <summary>
/// The blueprint is granted when PrecursorPrisonArtifact7 is analysed, and the game only consults the
/// analysis table at that moment. A save that scanned the relic before this mod was installed never gets
/// the blueprint. Both the known-tech list and the scanner state are restored by the time
/// PDAScanner.Deserialize runs, so grant it there, quietly.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            TechType techType = CannonPrefab.TechTypeID;
            if (techType == TechType.None
                || KnownTech.Contains(techType)
                || !PDAScanner.ContainsCompleteEntry(TechType.PrecursorPrisonArtifact7))
            {
                return;
            }

            KnownTech.Add(techType, false);
            CyclopsLaserCannon.Log.LogInfo("Unlocked the cannon blueprint for a save that had already scanned the relic.");
        }
        catch (Exception ex)
        {
            CyclopsLaserCannon.Log.LogWarning($"Could not unlock the blueprint for an existing save: {ex.Message}");
        }
    }
}
