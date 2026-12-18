using System.Reflection;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace IceDragon;

/// <summary>
/// Accessors for game members that are private in the real Assembly-CSharp and were only
/// directly visible in the upstream build because it compiled against a publicized assembly.
/// </summary>
internal static class GameAccess
{
    private static readonly AccessTools.FieldRef<FruitPlant, bool> FruitPlantInitialized =
        AccessTools.FieldRefAccess<FruitPlant, bool>("initialized");

    private static readonly MethodInfo FruitPlantInitializeMethod =
        AccessTools.Method(typeof(FruitPlant), "Initialize");

    private static readonly AccessTools.FieldRef<GrowingPlant, TechType> GrowingPlantTechType =
        AccessTools.FieldRefAccess<GrowingPlant, TechType>("plantTechType");

    private static readonly AccessTools.FieldRef<GrowingPlant, AssetReferenceGameObject> GrowingPlantGrownModelPrefab =
        AccessTools.FieldRefAccess<GrowingPlant, AssetReferenceGameObject>("grownModelPrefab");

    private static readonly AccessTools.FieldRef<AggressiveWhenSeeTarget, Creature> AggressiveWhenSeeTargetCreature =
        AccessTools.FieldRefAccess<AggressiveWhenSeeTarget, Creature>("creature");

    private static readonly AccessTools.FieldRef<CreatureAction, Creature> CreatureActionCreature =
        AccessTools.FieldRefAccess<CreatureAction, Creature>("creature");

    private static readonly AccessTools.FieldRef<CreatureAction, float> CreatureActionMinCheckInterval =
        AccessTools.FieldRefAccess<CreatureAction, float>("minActionCheckInterval");

    public static bool IsFruitPlantInitialized(FruitPlant plant) => FruitPlantInitialized(plant);

    public static void InitializeFruitPlant(FruitPlant plant)
    {
        if (plant == null || FruitPlantInitializeMethod == null)
        {
            return;
        }

        FruitPlantInitializeMethod.Invoke(plant, null);
    }

    public static TechType GetGrowingPlantTechType(GrowingPlant plant) => GrowingPlantTechType(plant);

    public static void SetGrowingPlantTechType(GrowingPlant plant, TechType techType) =>
        GrowingPlantTechType(plant) = techType;

    public static void SetGrowingPlantGrownModelPrefab(GrowingPlant plant, AssetReferenceGameObject prefab) =>
        GrowingPlantGrownModelPrefab(plant) = prefab;

    public static void SetAggressiveWhenSeeTargetCreature(AggressiveWhenSeeTarget behaviour, Creature creature) =>
        AggressiveWhenSeeTargetCreature(behaviour) = creature;

    public static void SetCreatureActionCreature(CreatureAction action, Creature creature) =>
        CreatureActionCreature(action) = creature;

    public static void SetCreatureActionMinCheckInterval(CreatureAction action, float interval) =>
        CreatureActionMinCheckInterval(action) = interval;
}
