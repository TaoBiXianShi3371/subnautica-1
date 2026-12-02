using System;
using HarmonyLib;

namespace SeamothArms;

/// <summary>
/// The five Seamoth arm blueprints are all granted through the analysis table of the vanilla Seamoth
/// fragment, and the game only consults that table at the moment the fragment is scanned. A save that
/// already unlocked the Seamoth (so its fragment was scanned long ago) would never get the arms. Grant
/// the whole line quietly on load for anyone who already knows the Seamoth.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
    internal static TechType ClawArm = TechType.None;
    internal static TechType DrillArm = TechType.None;
    internal static TechType DrillArmMK2 = TechType.None;
    internal static TechType GrapplingArm = TechType.None;
    internal static TechType PropulsionArm = TechType.None;
    internal static TechType TorpedoArm = TechType.None;

    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            if (!SeamothUnlocked())
            {
                return;
            }

            Grant(ClawArm);
            Grant(DrillArm);
            Grant(DrillArmMK2);
            Grant(GrapplingArm);
            Grant(PropulsionArm);
            Grant(TorpedoArm);
        }
        catch (Exception ex)
        {
            SeamothArms_Main.Log.LogWarning("Could not grant blueprints for an existing save: " + ex.Message);
        }
    }

    /// <summary>
    /// The Seamoth is considered "unlocked" once its fragment was fully scanned, its blueprint is known,
    /// or the vehicle itself is known. Checking only the blueprint misses saves that unlocked the Seamoth
    /// some other way (console commands, older versions), so all three are treated as equivalent.
    /// </summary>
    private static bool SeamothUnlocked()
    {
        return PDAScanner.ContainsCompleteEntry(TechType.SeamothFragment)
            || KnownTech.Contains(TechType.SeamothBlueprint)
            || KnownTech.Contains(TechType.Seamoth);
    }

    private static void Grant(TechType seamothArm)
    {
        if (seamothArm == TechType.None || KnownTech.Contains(seamothArm))
        {
            return;
        }

        KnownTech.Add(seamothArm, false);
        SeamothArms_Main.Log.LogInfo($"Unlocked {seamothArm} for a save that already had the Seamoth.");
    }
}
