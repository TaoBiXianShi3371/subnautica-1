using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace SpyWatch.Patches;

/// <summary>
/// The blueprint is unlocked through the analysis table of Advanced Wiring Kit. Saves created
/// before this mod was installed already analysed that item, so the analysis event never fires
/// again; grant the blueprint quietly once per load when the saved analyzed set already has it.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class PDAScannerDeserialize_LegacyUnlock
{
    private static readonly FieldInfo AnalyzedTechField = AccessTools.Field(typeof(KnownTech), "analyzedTech");

    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            TechType spyWatch = SpyWatchItem.thisTechType;
            if (spyWatch == TechType.None || KnownTech.Contains(spyWatch))
            {
                return;
            }

            HashSet<TechType> analyzed = AnalyzedTechField != null
                ? AnalyzedTechField.GetValue(null) as HashSet<TechType>
                : null;
            if (analyzed != null && analyzed.Contains(TechType.AdvancedWiringKit))
            {
                KnownTech.Add(spyWatch, false);
            }
        }
        catch (Exception ex)
        {
            QMod.Log?.LogWarning("Could not apply legacy unlock for existing saves: " + ex.Message);
        }
    }
}
