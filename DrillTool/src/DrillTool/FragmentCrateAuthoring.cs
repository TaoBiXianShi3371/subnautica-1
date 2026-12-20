using System;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Utility;
using UnityEngine;

namespace DrillTool;

public static class FragmentCrateAuthoring
{
    private const string PrefabClassIdCrate = "8c3d54c0-4330-4949-91ad-f046cfd67c7c";

    public static PrefabInfo Info { get; private set; }

    private static string PrefabClassIdFragment
    {
        get
        {
            PrefabInfo info = FragmentAuthoring.Info;
            return info.ClassID;
        }
    }

    public static void Register()
    {
        Info = PrefabInfo.WithTechType("DrillToolFragmentCrate", false, null);
        CustomPrefab prefab = new CustomPrefab(Info);
        SetupObj(prefab);
        SetupLootSpawns(prefab);
        prefab.Register();
    }

    private static void SetupObj(CustomPrefab prefab)
    {
        prefab.SetGameObject(MakePrefab);
        static GameObject MakePrefab()
        {
            GameObject root = new GameObject("DrillToolFragment_InCrate");
            // Keep the prefab inactive during Nautilus setup and caching to avoid duplication issues.
            root.SetActive(false);

            GameObject crateObj = new GameObject("Starship_cargo_damaged_opened_01(Placeholder)");
            crateObj.transform.SetParent(root.transform);
            crateObj.transform.localPosition = Vector3.zero;
            crateObj.transform.localRotation = Quaternion.identity;
            crateObj.transform.localScale = new Vector3(0.75f, 0.75f, 0.75f);
            PrefabPlaceholder cratePlaceholder = crateObj.AddComponent<PrefabPlaceholder>();
            cratePlaceholder.prefabClassId = PrefabClassIdCrate;

            GameObject fragmentObj = new GameObject("DrillToolFragment(Placeholder)");
            fragmentObj.transform.SetParent(root.transform);
            fragmentObj.transform.localPosition = new Vector3(0.1f, 0.0769f, -0.04f);
            fragmentObj.transform.localEulerAngles = new Vector3(0f, 325f, 0f);
            fragmentObj.transform.localScale = Vector3.one;
            PrefabPlaceholder fragmentPlaceholder = fragmentObj.AddComponent<PrefabPlaceholder>();
            fragmentPlaceholder.prefabClassId = PrefabClassIdFragment;

            PrefabUtils.AddBasicComponents(root, Info.ClassID, Info.TechType, LargeWorldEntity.CellLevel.Medium);
            root.AddComponent<PrefabPlaceholdersGroup>().prefabPlaceholders = new[] { cratePlaceholder, fragmentPlaceholder };
            return root;
        }
    }

    private static void SetupLootSpawns(CustomPrefab prefab)
    {
        prefab.SetSpawns(
            Fragment(BiomeType.KooshZone_TechSite, 0.17f),
            Fragment(BiomeType.KooshZone_TechSite_Barrier, 0.3f),
            Fragment(BiomeType.MushroomForest_TechSite, 0.2f),
            Fragment(BiomeType.MushroomForest_TechSite_Barrier, 0.3f),
            Fragment(BiomeType.SparseReef_Techsite, 0.17f),
            Fragment(BiomeType.SparseReef_Techsite_Barrier, 0.3f),
            Fragment(BiomeType.CrashZone_Sand, 0.08f),
            Fragment(BiomeType.CrashZone_TrenchSand, 0.06f));
    }

    private static LootDistributionData.BiomeData Fragment(BiomeType biome, float probability)
    {
        return new LootDistributionData.BiomeData
        {
            biome = biome,
            count = 1,
            probability = probability
        };
    }
}
