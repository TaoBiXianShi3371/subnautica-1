using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace DrillTool;

/// <summary>Accessors for members that were public only in the publicized Assembly-CSharp.</summary>
internal static class PrivateAccess
{
    private static readonly MethodInfo GetArmPrefabMethod =
        AccessTools.Method(typeof(Exosuit), "GetArmPrefab", new[] { typeof(TechType) });

    private static readonly MethodInfo GetDominantResourceTypeMethod =
        AccessTools.Method(typeof(Drillable), "GetDominantResourceType");

    private static readonly AccessTools.FieldRef<ArmsController, Animator> ArmsAnimator =
        AccessTools.FieldRefAccess<ArmsController, Animator>("animator");

    private static readonly AccessTools.FieldRef<Drillable, Exosuit> DrillingExo =
        AccessTools.FieldRefAccess<Drillable, Exosuit>("drillingExo");

    private static readonly AccessTools.FieldRef<Drillable, List<GameObject>> LootPinataObjects =
        AccessTools.FieldRefAccess<Drillable, List<GameObject>>("lootPinataObjects");

    private static readonly AccessTools.FieldRef<Drillable, MeshRenderer[]> DrillableRenderers =
        AccessTools.FieldRefAccess<Drillable, MeshRenderer[]>("renderers");

    public static GameObject GetArmPrefab(Exosuit exosuit, TechType techType)
    {
        return (GameObject)GetArmPrefabMethod.Invoke(exosuit, new object[] { techType });
    }

    public static Animator GetAnimator(ArmsController armsController)
    {
        return ArmsAnimator(armsController);
    }

    public static bool IsDrillingExo(Drillable drillable)
    {
        return DrillingExo(drillable) != null;
    }

    public static List<GameObject> GetLootPinataObjects(Drillable drillable)
    {
        return LootPinataObjects(drillable);
    }

    public static MeshRenderer[] GetRenderers(Drillable drillable)
    {
        return DrillableRenderers(drillable);
    }

    public static TechType GetDominantResourceType(Drillable drillable)
    {
        return (TechType)GetDominantResourceTypeMethod.Invoke(drillable, null);
    }
}
