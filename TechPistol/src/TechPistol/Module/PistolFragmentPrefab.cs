using System;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace TechPistol.Module;

internal class PistolFragmentPrefab
{
    private static GameObject processedPrefab;

    public bool AddScannerEntry => true;

    public int FragmentsToScan => 3;

    public float TimeToScanFragment => 5f;

    public bool DestroyFragmentOnScan => true;

    public TechType RequiredForUnlock => Info.TechType;

    public bool UnlockedAtStart => false;

    public PrefabInfo Info { get; init; }

    public CustomPrefab Prefab { get; init; }

    public LootDistributionData.BiomeData[] BiomesToSpawnIn => GetBiomeDistribution();

    public WorldEntityInfo EntityInfo
    {
        get
        {
            WorldEntityInfo info = new WorldEntityInfo
            {
                cellLevel = LargeWorldEntity.CellLevel.Near,
                classId = Info.ClassID,
                localScale = Vector3.one,
                prefabZUp = false,
                slotType = EntitySlot.Type.Small,
                techType = Info.TechType
            };
            return info;
        }
    }

    public PistolFragmentPrefab()
    {
        PrefabInfo info = PrefabInfo.WithTechType(
            "TechPistolFragment",
            "Tech Pistol",
            "Incomplete or Broken fragment of an advanced pistol of unknown origins.",
            "English",
            false,
            null);
        Info = info.WithIcon(ImageUtils.LoadSpriteFromTexture(Main.assetBundle.LoadAsset<Texture2D>("Icon")));
        Prefab = new CustomPrefab(Info);
        Prefab.SetGameObject(GetGameObject);
        Prefab.SetUnlock(RequiredForUnlock, FragmentsToScan)
            .WithAnalysisTech(null, null, null)
            .WithScannerEntry(RequiredForUnlock, TimeToScanFragment, true, null, true);
        Prefab.SetSpawns(EntityInfo, BiomesToSpawnIn);
    }

    private static LootDistributionData.BiomeData[] GetBiomeDistribution()
    {
        return new LootDistributionData.BiomeData[11]
        {
            new LootDistributionData.BiomeData { biome = BiomeType.DeepGrandReef_AbandonedBase_Interior, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.DeepGrandReef_AbandonedBase_Exterior, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.FloatingIslands_AbandonedBase_Inside, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.FloatingIslands_AbandonedBase_Outside, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.JellyShroomCaves_AbandonedBase_Inside, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.JellyshroomCaves_CaveFloor, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.JellyshroomCaves_CaveSand, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.LostRiverJunction_Ground, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.LostRiverCorridor_Ground, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.LostRiverCorridor_LakeFloor, count = 1, probability = 0.05f },
            new LootDistributionData.BiomeData { biome = BiomeType.LostRiverJunction_LakeFloor, count = 1, probability = 0.05f }
        };
    }

    public GameObject GetGameObject()
    {
        if (processedPrefab != null)
        {
            return processedPrefab;
        }

        GameObject prefab = Main.assetBundle.LoadAsset<GameObject>("TechPistol.prefab");
        GameObject gameObject = EditorModifications.Instantiate(prefab, Vector3.zero, Quaternion.identity, false);
        Renderer[] renderers = gameObject.GetComponentsInChildren<Renderer>();
        Shader shader = Shader.Find("MarmosetUBER");
        foreach (Renderer renderer in renderers)
        {
            if (renderer.name.StartsWith("Gun") || renderer.name.StartsWith("Target"))
            {
                Material material = renderer.material;
                material.shader = shader;
                material.EnableKeyword("MARMO_EMISSION");
                material.EnableKeyword("MARMO_SPECMAP");
            }
        }

        foreach (TextMesh textMesh in gameObject.GetComponentsInChildren<TextMesh>())
        {
            UnityEngine.Object.Destroy(textMesh);
        }

        ChildObjectIdentifier childObjectIdentifier = gameObject.GetComponentInChildren<ChildObjectIdentifier>();
        if (childObjectIdentifier != null)
        {
            UnityEngine.Object.Destroy(childObjectIdentifier.gameObject);
        }

        UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<PistolBehaviour>());
        UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<EnergyMixin>());
        UnityEngine.Object.DestroyImmediate(gameObject.GetComponent<VFXFabricating>());
        PrefabIdentifier prefabIdentifier = gameObject.GetComponent<PrefabIdentifier>();
        prefabIdentifier.ClassId = Info.ClassID;
        gameObject.GetComponent<LargeWorldEntity>().cellLevel = LargeWorldEntity.CellLevel.Near;
        TechTag techTag = gameObject.GetComponent<TechTag>();
        techTag.type = Info.TechType;
        Pickupable pickupable = gameObject.GetComponent<Pickupable>();
        pickupable.isPickupable = false;
        ResourceTracker resourceTracker = Radical.EnsureComponent<ResourceTracker>(gameObject);
        resourceTracker.prefabIdentifier = prefabIdentifier;
        resourceTracker.overrideTechType = TechType.Fragment;
        resourceTracker.rb = gameObject.GetComponent<Rigidbody>();
        resourceTracker.pickupable = pickupable;
        processedPrefab = gameObject;
        processedPrefab.SetActive(false);
        return processedPrefab;
    }
}
