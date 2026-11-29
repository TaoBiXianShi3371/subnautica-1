using System;
using System.Collections;
using System.Collections.Generic;
using FCSCommon.Utilities;
using UWE;
using UnityEngine;

/// <summary>
/// The current game build resolves prefabs asynchronously: the synchronous
/// PrefabDatabase request only succeeds after the asset finished loading.
/// Several FCS buildables copy the vanilla solar panel's PowerFX while their
/// own prefab is being constructed, which happens before that load ever
/// finished - the lookup returned null and the whole GetGameObject threw, so
/// the blueprint did nothing when clicked. Warming those shared vanilla
/// prefabs as soon as the player is in the world gives the synchronous path a
/// cached object to return.
/// </summary>
public static class FcsPrefabWarmup
{
    private static readonly Dictionary<TechType, GameObject> Cache =
        new Dictionary<TechType, GameObject>();

    private static readonly HashSet<TechType> Requested = new HashSet<TechType>();

    internal static GameObject TryGet(TechType techType)
    {
        if (!Cache.TryGetValue(techType, out var go)) return null;
        // The asset may have been unloaded between sweeps (Unity fake null).
        if (go == null)
        {
            Cache.Remove(techType);
            Requested.Remove(techType);
            return null;
        }
        return go;
    }

    internal static void Request(TechType techType)
    {
        if (Cache.ContainsKey(techType) || !Requested.Add(techType)) return;
        try
        {
            CoroutineHost.StartCoroutine(Warm(techType));
        }
        catch (Exception ex)
        {
            Requested.Remove(techType);
            QuickLogger.Warning("[FCS] Prefab warmup failed (" + techType + "): " + ex.Message);
        }
    }

    private static IEnumerator Warm(TechType techType)
    {
        CoroutineTask<GameObject> task = null;
        try
        {
            task = CraftData.GetPrefabForTechTypeAsync(techType, false);
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Prefab warmup error (" + techType + "): " + ex.Message);
        }

        // yield must live outside the try/catch block.
        if (task != null) yield return task;

        GameObject go = null;
        try
        {
            if (task != null) go = task.GetResult();
        }
        catch (Exception ex)
        {
            QuickLogger.Warning("[FCS] Prefab warmup result error (" + techType + "): " + ex.Message);
        }

        if (go != null)
        {
            Cache[techType] = go;
            QuickLogger.Info("[FCS] Prefab warmed: " + techType);
        }
        else
        {
            // Allow a later retry instead of giving up for the session.
            Requested.Remove(techType);
        }
    }
}
