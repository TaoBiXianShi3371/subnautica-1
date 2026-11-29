using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Nautilus registers custom prefabs under ClassIDs that the old synchronous
/// CraftData.GetPrefabForTechType no longer resolves. Cache the factory of every
/// FCS prefab so SpawnHelper (and the Alterra station data boxes) can still
/// create them synchronously.
/// </summary>
public static class FcsPrefabRegistry
{
    private static readonly Dictionary<TechType, Func<GameObject>> ByTechType =
        new Dictionary<TechType, Func<GameObject>>();
    private static readonly Dictionary<string, Func<GameObject>> ByClassId =
        new Dictionary<string, Func<GameObject>>(StringComparer.OrdinalIgnoreCase);

    public static void Register(string classId, TechType techType, Func<GameObject> factory)
    {
        if (factory == null) return;
        if (!string.IsNullOrEmpty(classId)) ByClassId[classId] = factory;
        ByTechType[techType] = factory;
    }

    public static GameObject Create(TechType techType)
    {
        if (!ByTechType.TryGetValue(techType, out var factory)) return null;
        try
        {
            return factory();
        }
        catch (Exception ex)
        {
            UnityEngine.Debug.LogWarning("[FCS] Prefab factory failed for " + techType + ": " + ex.Message);
            return null;
        }
    }

    public static GameObject Create(string classId)
    {
        if (string.IsNullOrEmpty(classId) || !ByClassId.TryGetValue(classId, out var factory)) return null;
        try
        {
            return factory();
        }
        catch
        {
            return null;
        }
    }
}
