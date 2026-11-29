using System;
using System.Collections;
using System.Collections.Generic;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;
using UWE;

/// <summary>
/// Keeps the FCS blueprint list in sync with KnownTech.
///
/// The original SMLHelper PdaItem made an item "unlocked at start" whenever it
/// had no RequiredForUnlock. Nautilus instead needs that flag on PrefabInfo;
/// passing false left every FCS TechType in LockedWithNoUnlocks, so the habitat
/// builder never listed any FCS device. Existing saves also need a runtime
/// refresh because their KnownTech set was saved before this was fixed.
/// </summary>
public static class FcsBlueprints
{
    private static readonly HashSet<TechType> UnlockAtStart = new HashSet<TechType>();
    private static bool _refreshStarted;

    public static void Register(TechType techType, bool unlockAtStart)
    {
        if (techType == TechType.None) return;
        // Everything FCS ships is unlocked on purpose: the original mod hid three
        // devices behind the station data box, which leaves buyers of a kit unable
        // to build it.
        UnlockAtStart.Add(techType);
    }

    /// <summary>
    /// Runs the unlock pass right after a save loads, with retries for TechTypes
    /// that were not registered yet when the first pass ran. Idempotent.
    /// </summary>
    public static void RequestRefresh()
    {
        if (_refreshStarted) return;
        _refreshStarted = true;
        try
        {
            CoroutineHost.StartCoroutine(RefreshPasses());
        }
        catch (Exception ex)
        {
            _refreshStarted = false;
            QuickLogger.Warning("[FCS] Blueprint refresh scheduling failed: " + ex.Message);
        }
    }

    private static IEnumerator RefreshPasses()
    {
        float[] delays = { 1f, 4f, 12f };
        foreach (float delay in delays)
        {
            yield return new WaitForSecondsRealtime(delay);
            EnsureUnlocked();
        }
    }

    /// <summary>Adds every registered FCS blueprint to KnownTech without popups.</summary>
    public static int EnsureUnlocked()
    {
        int added = 0;
        try
        {
            foreach (TechType techType in UnlockAtStart)
            {
                try
                {
                    // KnownTech is null before PDAData has loaded; load order is
                    // covered by the postfix below, so failures are harmless.
                    if (!KnownTech.Contains(techType) && KnownTech.Add(techType, false))
                    {
                        added++;
                    }
                }
                catch (Exception)
                {
                    // KnownTech not initialized yet.
                }
            }
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Blueprint refresh skipped: " + ex.Message);
        }

        if (added > 0)
        {
            QuickLogger.Info($"[FCS] Blueprints unlocked: {added} (registered {UnlockAtStart.Count})");
        }

        return added;
    }
}

/// <summary>
/// Existing saves deserialize their old KnownTech set after PDAData loads;
/// refresh it once so FCS blueprints show up without starting a new game.
/// </summary>
[HarmonyPatch(typeof(KnownTech), nameof(KnownTech.Deserialize))]
internal static class FcsBlueprints_KnownTechDeserialize_Patch
{
    [HarmonyPostfix]
    private static void Postfix()
    {
        FcsBlueprints.EnsureUnlocked();
    }
}
