using System;
using HarmonyLib;
using HullReinforcementFix.Craftables;

namespace HullReinforcementFix.Patches;

/// <summary>
/// The Mk 2 / Mk 3 blueprints are tied to the Seamoth blueprint via the AnalysisTech table, which the
/// game only consults when the Seamoth is unlocked. A save that already unlocked the Seamoth before
/// this mod was installed never triggers that unlock, so grant the blueprints there, quietly.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), nameof(PDAScanner.Deserialize))]
internal static class SeamothUnlockPatch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            if (!KnownTech.Contains(TechType.Seamoth))
            {
                return;
            }

            if (UpgradedHullReinforcement.Mk2TechType != TechType.None && !KnownTech.Contains(UpgradedHullReinforcement.Mk2TechType))
            {
                KnownTech.Add(UpgradedHullReinforcement.Mk2TechType, false);
                MainPlugin.Log.LogInfo("Unlocked Hull Reinforcement MK2 for an existing save.");
            }

            if (UpgradedHullReinforcement.Mk3TechType != TechType.None && !KnownTech.Contains(UpgradedHullReinforcement.Mk3TechType))
            {
                KnownTech.Add(UpgradedHullReinforcement.Mk3TechType, false);
                MainPlugin.Log.LogInfo("Unlocked Hull Reinforcement MK3 for an existing save.");
            }
        }
        catch (Exception ex)
        {
            MainPlugin.Log.LogWarning($"Could not unlock Hull Reinforcement upgrades for an existing save: {ex.Message}");
        }
    }
}
