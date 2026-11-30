using System;
using System.Collections.Generic;
using AlienRifle.Items.Equipment;
using HarmonyLib;

namespace AlienRifle;

/// <summary>
/// Scanning the prison relic unlocks the rifle line. Nautilus' SetUnlock handles unlocking all three
/// blueprints; this patch only points the PDA entry at the rifle and appends a hint to the entry text.
/// </summary>
// "Unlock" is not public in the shipped assembly; the upstream binary reached it through a publicized copy.
[HarmonyPatch(typeof(PDAScanner), "Unlock")]
public static class ScannerPatch
{
    private const string EntryKey = "EncyDesc_PrecursorPrisonArtifact7";
    private const string SuffixKey = "AlienRifle_EncySuffix";

    public static bool Prefix(ref PDAScanner.EntryData entryData, ref bool unlockBlueprint)
    {
        if (entryData == null || entryData.key != TechType.PrecursorPrisonArtifact7)
        {
            return true;
        }

        unlockBlueprint = true;
        entryData.blueprint = RifleVariant.Base.TechType;
        AppendUnlockHint();
        return true;
    }

    /// <summary>
    /// Appends the unlock hint to the relic's PDA text. Upstream did this for English only and
    /// re-appended on every Unlock call (which Nautilus also fires at startup); this version reads
    /// the hint from the language file for whatever language is active and is idempotent.
    /// </summary>
    private static void AppendUnlockHint()
    {
        Language language = Language.main;
        Dictionary<string, string> strings = GameAccess.LanguageStrings(language);
        if (strings == null)
        {
            return;
        }

        string suffix = language.Get(SuffixKey);
        if (string.IsNullOrEmpty(suffix) || string.Equals(suffix, SuffixKey, StringComparison.Ordinal))
        {
            return;
        }

        if (!strings.TryGetValue(EntryKey, out string current) || string.IsNullOrEmpty(current))
        {
            return;
        }

        if (current.Contains(suffix))
        {
            return;
        }

        strings[EntryKey] = current + "\n\n" + suffix;
    }
}
