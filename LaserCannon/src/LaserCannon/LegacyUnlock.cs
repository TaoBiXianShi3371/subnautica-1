using System;
using HarmonyLib;

namespace LaserCannon;

/// <summary>
/// Upstream unlocks the blueprint through the analysis table of BaseUpgradeConsole, and the game only
/// consults that table at the moment the console is analysed. Every save already has the console, so the
/// cannon blueprint was never granted ("the module and its blueprint vanished"). Grant the whole line
/// quietly on load for anyone who already knows the console.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            // Upstream gates the recipe on the (vehicle) upgrade console through the analysis table, so
            // this mirrors its intent: console known -> cannon known.
            if (!KnownTech.Contains(TechType.BaseUpgradeConsole))
            {
                LaserCannon.Log.LogDebug("Blueprints not granted: the upgrade console is not known yet.");
                return;
            }

            foreach (LaserVariant variant in LaserVariant.All)
            {
                if (variant.TechType == TechType.None || KnownTech.Contains(variant.TechType))
                {
                    continue;
                }

                KnownTech.Add(variant.TechType, false);
                LaserCannon.Log.LogInfo($"Unlocked {variant.ClassId} for a save that already had the upgrade console.");
            }
        }
        catch (Exception ex)
        {
            LaserCannon.Log.LogWarning($"Could not unlock the blueprints for an existing save: {ex.Message}");
        }
    }
}
