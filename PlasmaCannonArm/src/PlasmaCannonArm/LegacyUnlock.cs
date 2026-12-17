using System;
using HarmonyLib;

namespace PlasmaCannonArm;

/// <summary>
/// The blueprint is granted when the Prawn Suit (Exosuit) blueprint is analysed, and the game only
/// consults the analysis table at that moment. A save that unlocked the Prawn Suit before this mod
/// was installed never triggers that unlock, so grant the blueprint on load for anyone who already
/// knows the suit. Both the known-tech list and the scanner state are restored by the time
/// PDAScanner.Deserialize runs.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            TechType techType = PlasmaCannonArmPrefab.ArmTechType;
            if (techType == TechType.None || KnownTech.Contains(techType) || !KnownTech.Contains(TechType.Exosuit))
            {
                return;
            }

            KnownTech.Add(techType, false);
            PlasmaCannonArm.Log.LogInfo("Unlocked the plasma cannon arm for a save that already had the Prawn Suit.");
        }
        catch (Exception ex)
        {
            PlasmaCannonArm.Log.LogWarning($"Could not unlock the plasma cannon arm for an existing save: {ex.Message}");
        }
    }
}
