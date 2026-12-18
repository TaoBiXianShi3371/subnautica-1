using System;
using System.Collections.Generic;
using System.Reflection;
using DeepEngineMod.BO.Patch;
using HarmonyLib;

namespace DeepEngineMod.Patch;

/// <summary>
/// The blueprint is unlocked through the analysis table of Wiring Kit. Saves created before this mod was
/// installed already analysed that item, so the analysis event never fires again; grant the blueprint
/// quietly once per load when the saved analyzed set already contains Wiring Kit.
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
            TechType deepEngine = DeepEnginePatch.TechTypeID;
            if (deepEngine == TechType.None || KnownTech.Contains(deepEngine))
            {
                return;
            }

            HashSet<TechType> analyzed = AnalyzedTechField != null
                ? AnalyzedTechField.GetValue(null) as HashSet<TechType>
                : null;
            if (analyzed != null && analyzed.Contains(TechType.WiringKit))
            {
                KnownTech.Add(deepEngine, false);
            }
        }
        catch (Exception ex)
        {
            QPatch.Log?.LogWarning("Could not apply legacy unlock for existing saves: " + ex.Message);
        }
    }
}
