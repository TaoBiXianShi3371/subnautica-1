using System;
using System.Collections.Generic;
using System.Reflection;
using CustomBatteries.Items;
using HarmonyLib;

namespace CustomBatteries.Patches;

/// <summary>
/// Custom items unlock through the analysis table of vanilla TechTypes (White Mushroom / Hatching Enzymes).
/// Saves created before this mod was installed already analysed those items, so the analysis event never
/// fires again; quietly grant the blueprints after loading when the analysis set already has the prerequisite.
/// </summary>
[HarmonyPatch(typeof(PDAScanner), "Deserialize")]
internal static class LegacyUnlockPatch
{
    private static readonly FieldInfo AnalyzedTechField = AccessTools.Field(typeof(KnownTech), "analyzedTech");

    internal static void Patch(Harmony harmony)
    {
        harmony.CreateClassProcessor(typeof(LegacyUnlockPatch)).Patch();
    }

    [HarmonyPostfix]
    private static void Postfix()
    {
        try
        {
            HashSet<TechType> analyzed = AnalyzedTechField != null
                ? AnalyzedTechField.GetValue(null) as HashSet<TechType>
                : null;
            GrantLegacyUnlocks(CbDatabase.BatteryItems, analyzed);
            GrantLegacyUnlocks(CbDatabase.PowerCellItems, analyzed);
        }
        catch (Exception)
        {
            // Never break save loading because of a blueprint grant.
        }
    }

    private static void GrantLegacyUnlocks(List<CbCore> items, HashSet<TechType> analyzed)
    {
        for (int i = 0; i < items.Count; i++)
        {
            CbCore item = items[i];
            TechType required = item.RequiredForUnlock;
            if (required == TechType.None)
            {
                continue;
            }
            bool prerequisiteUnlocked = (analyzed != null && analyzed.Contains(required))
                || KnownTech.Contains(required);
            if (!prerequisiteUnlocked)
            {
                continue;
            }
            TechType techType = item.Info.TechType;
            if (techType != TechType.None && !KnownTech.Contains(techType))
            {
                KnownTech.Add(techType, false);
            }
        }
    }
}
