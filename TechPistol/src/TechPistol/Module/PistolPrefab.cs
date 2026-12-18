using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace TechPistol.Module;

internal class PistolPrefab
{
    private const string FriendlyName = "Tech Pistol";

    private static readonly List<TechType> modelsToMake = new List<TechType>
    {
        TechType.Battery,
        TechType.PrecursorIonBattery,
        TechType.PrecursorIonPowerCell,
        TechType.PowerCell
    };

    private static GameObject processedPrefab;

    public PrefabInfo Info { get; init; }

    public CustomPrefab Prefab { get; init; }

    private static List<TechType> CompatibleTech =>
        GameAccess.BatteryChargerCompatibleTech.Concat(GameAccess.PowerCellChargerCompatibleTech).ToList();

    public EquipmentType EquipmentType => EquipmentType.Hand;

    public Vector2int SizeInInventory => new Vector2int(2, 2);

    public TechGroup GroupForPDA => TechGroup.Personal;

    public TechCategory CategoryForPDA => TechCategory.Tools;

    public CraftTree.Type FabricatorType => CraftTree.Type.Fabricator;

    public string[] StepsToFabricatorTab => new string[2] { "Personal", "Tools" };

    public float CraftingTime => 5f;

    public QuickSlotType QuickSlotType => QuickSlotType.Selectable;

    public TechType RequiredForUnlock => Main.PistolFragment.Info.TechType;

    public List<TechType> CompoundTechsForUnlock => GetUnlocks();

    public PistolPrefab()
    {
        PrefabInfo info = PrefabInfo.WithTechType(
            "TechPistol",
            FriendlyName,
            "The Tech Pistol comes with a wide array of functionality including: Explosive Cannon, Laser Pistol, Target Health Detection and the Incredible Resizing Ray",
            "English",
            false,
            null);
        info = info.WithIcon(ImageUtils.LoadSpriteFromTexture(Main.assetBundle.LoadAsset<Texture2D>("Icon")));
        Info = info.WithSizeInInventory(SizeInInventory);
        Prefab = new CustomPrefab(Info);
        Prefab.SetUnlock(RequiredForUnlock, 1)
            .WithAnalysisTech(null, null, null)
            .WithPdaGroupCategory(GroupForPDA, CategoryForPDA);
        Prefab.SetEquipment(EquipmentType).WithQuickSlotType(QuickSlotType);
        Prefab.SetRecipe(GetBlueprintRecipe())
            .WithCraftingTime(CraftingTime)
            .WithFabricatorType(FabricatorType)
            .WithStepsToFabricatorTab(StepsToFabricatorTab);
        Prefab.SetGameObject(GetGameObjectAsync);
    }

    private List<TechType> GetUnlocks()
    {
        List<TechType> list = new List<TechType>();
        foreach (Ingredient ingredient in GetBlueprintRecipe().Ingredients)
        {
            list.Add(ingredient.techType);
        }
        return list;
    }

    public IEnumerator GetGameObjectAsync(IOut<GameObject> pistol)
    {
        if (processedPrefab == null)
        {
            GameObject prefab = Main.assetBundle.LoadAsset<GameObject>("TechPistol.prefab");
            GameObject gameObject = EditorModifications.Instantiate(prefab, Vector3.zero, Quaternion.identity, false);
            MeshRenderer[] meshRenderers = gameObject.GetComponentsInChildren<MeshRenderer>();
            Shader marmo = Shader.Find("MarmosetUBER");
            foreach (MeshRenderer meshRenderer in meshRenderers)
            {
                if (meshRenderer.name.StartsWith("Gun") || meshRenderer.name.StartsWith("Target"))
                {
                    Material material = meshRenderer.material;
                    material.shader = marmo;
                    material.EnableKeyword("MARMO_EMISSION");
                    material.EnableKeyword("MARMO_SPECMAP");
                }
            }

            EnergyMixin energyMixin = gameObject.GetComponent<EnergyMixin>();
            List<EnergyMixin.BatteryModels> batteryModels = new List<EnergyMixin.BatteryModels>();
            foreach (TechType techType in modelsToMake)
            {
                bool isPowerCell = GameAccess.PowerCellChargerCompatibleTech.Contains(techType);
                Vector3 position = isPowerCell ? new Vector3(-0.11f, 0f, 0f) : new Vector3(-0.11f, 0.02f, 0f);
                Vector3 scale = isPowerCell ? new Vector3(0.15f, 0.15f, 0.15f) : new Vector3(0.3f, 0.3f, 0.3f);
                CoroutineTask<GameObject> batteryTask = CraftData.GetPrefabForTechTypeAsync(techType, false);
                yield return batteryTask;
                GameObject batteryPrefab = batteryTask.GetResult();
                GameObject model = EditorModifications.Instantiate(
                    batteryPrefab,
                    gameObject.transform,
                    position,
                    gameObject.transform.rotation,
                    scale,
                    false);
                batteryPrefab.SetActive(false);
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<WorldForces>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<Rigidbody>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<Battery>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<LargeWorldEntity>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<TechTag>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<EntityTag>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<Pickupable>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<Collider>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<SkyApplier>());
                UnityEngine.Object.DestroyImmediate(model.GetComponentInChildren<UniqueIdentifier>());
                model.transform.localEulerAngles = new Vector3(270f, 0f, 0f);
                batteryModels.Add(new EnergyMixin.BatteryModels
                {
                    techType = techType,
                    model = model
                });
            }

            energyMixin.compatibleBatteries = CompatibleTech;
            energyMixin.batteryModels = batteryModels.ToArray();
            gameObject.GetComponent<Rigidbody>().detectCollisions = false;
            foreach (UniqueIdentifier uniqueIdentifier in gameObject.GetComponentsInChildren<UniqueIdentifier>())
            {
                uniqueIdentifier.ClassId = Info.ClassID;
            }
            gameObject.GetComponent<TechTag>().type = Info.TechType;
            gameObject.GetComponent<SkyApplier>().renderers = gameObject.GetComponentsInChildren<Renderer>(true);
            processedPrefab = gameObject;
            UnityEngine.Object.DontDestroyOnLoad(processedPrefab);
            Radical.EnsureComponent<SceneCleanerPreserve>(processedPrefab);
            processedPrefab.SetActive(false);
        }

        GameObject copy = UnityEngine.Object.Instantiate(processedPrefab);
        UnityEngine.Object.DestroyImmediate(copy.GetComponent<SceneCleanerPreserve>());
        copy.SetActive(false);
        pistol.Set(copy);
    }

    protected RecipeData GetBlueprintRecipe()
    {
        return new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.TitaniumIngot, 1),
                new Ingredient(TechType.Lubricant, 1),
                new Ingredient(TechType.AdvancedWiringKit, 1),
                new Ingredient(TechType.EnameledGlass, 1)
            }
        };
    }
}
