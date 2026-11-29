using System.Collections.Generic;
using ECCLibrary;
using Nautilus.Assets;
using Nautilus.Handlers;
using UnityEngine;

namespace DeExtinction;

public static partial class CreatureSpawns
{
    public static partial void RegisterLootDistribution();
    public static partial void ModifyBaseGameSpawns();
    public static partial void RegisterCoordinatedSpawns();

    private static void RegisterFishSpawns(CreatureAsset creature, List<LootDistributionData.BiomeData> biomeData)
    {
        if (CreatureSpawnsToggler.GetCanSpawn(creature.PrefabInfo))
            LootDistributionHandler.AddLootDistributionData(creature.PrefabInfo.ClassID, creature.PrefabInfo.PrefabFileName, biomeData);
    }

    /// <summary>
    /// Eggs get their spawn probability scaled by the player's EggSpawnMultiplier option, so a save
    /// drowning in egg clutches can be toned down without disabling the creatures entirely.
    /// </summary>
    private static void RegisterEggSpawns(PrefabInfo eggInfo, List<LootDistributionData.BiomeData> biomeData)
    {
        if (!CreatureSpawnsToggler.GetCanSpawn(eggInfo))
            return;

        float multiplier = CreatureSpawnsToggler.EggSpawnMultiplier.Value / 100f;
        if (multiplier <= 0f)
        {
            Plugin.Logger.LogInfo($"Egg spawns disabled for {eggInfo.ClassID}.");
            return;
        }

        if (Mathf.Approximately(multiplier, 1f))
        {
            LootDistributionHandler.AddLootDistributionData(eggInfo.ClassID, eggInfo.PrefabFileName, biomeData);
            return;
        }

        var scaled = new List<LootDistributionData.BiomeData>(biomeData.Count);
        foreach (var data in biomeData)
        {
            float probability = Mathf.Clamp01(data.probability * multiplier);
            if (probability <= 0f)
                continue;

            scaled.Add(new LootDistributionData.BiomeData
            {
                biome = data.biome,
                count = data.count,
                probability = probability
            });
        }

        if (scaled.Count > 0)
            LootDistributionHandler.AddLootDistributionData(eggInfo.ClassID, eggInfo.PrefabFileName, scaled);
    }

    private static void RegisterCoordinatedSpawn(PrefabInfo prefabInfo, SpawnInfo spawnInfo)
    {
        if (CreatureSpawnsToggler.GetCanSpawn(prefabInfo))
            CoordinatedSpawnsHandler.RegisterCoordinatedSpawn(spawnInfo);
    }
}
