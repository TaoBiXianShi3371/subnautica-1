using System;
using System.Collections;
using System.IO;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UWE;
using UnityEngine;

namespace TrfHabitatBuilder;

/// <summary>
/// New Habitat Builder tool. Reuses the Terraformer model/animations and swaps in a BuilderTool component.
/// ClassID / TechType: TrfBuilder.
/// </summary>
internal static class TrfBuilder
{
    public const string ClassID = "TrfBuilder";

    public static TechType TechType { get; private set; } = TechType.None;

    public static void Register()
    {
        Sprite icon = loadIcon();
        PrefabInfo info = PrefabInfo.WithTechType(
            ClassID,
            "Improved Habitat Builder",
            "Fabricates habitat compartments and appliances from raw materials. Constructs and deconstructs at twice the speed of the vanilla Habitat Builder.",
            "English",
            false,
            null);
        if (icon != null)
        {
            info = info.WithIcon(icon);
        }

        TechType = info.TechType;

        CustomPrefab prefab = new CustomPrefab(info);
        prefab.SetGameObject(GetGameObjectAsync);

        RecipeData recipe = new RecipeData { craftAmount = 1 };
        recipe.Ingredients.Add(new Ingredient(TechType.ComputerChip, 1));
        recipe.Ingredients.Add(new Ingredient(TechType.WiringKit, 1));
        recipe.Ingredients.Add(new Ingredient(TechType.Battery, 1));
        recipe.Ingredients.Add(new Ingredient(TechType.Diamond, 5));
        recipe.Ingredients.Add(new Ingredient(TechType.Builder, 1));

        prefab.SetRecipe(recipe)
            .WithFabricatorType(CraftTree.Type.Fabricator)
            .WithStepsToFabricatorTab("Personal", "Tools")
            .WithCraftingTime(7f);
        prefab.SetEquipment(EquipmentType.Hand);
        prefab.SetPdaGroupCategoryAfter(TechGroup.Personal, TechCategory.Tools, TechType.Flare);

        // Unlocked together with the vanilla Habitat Builder blueprint (not at game start).
        // Existing saves that already unlocked the vanilla Builder are handled by LegacyUnlockPatch.
        prefab.SetUnlock(TechType.Builder, 1);

        prefab.Register();

        if (ModConfig.BigInInventory.Value)
        {
            CraftDataHandler.SetItemSize(TechType, 2, 2);
        }

        if (ModConfig.RemoveVanillaBuilder.Value)
        {
            CraftTreeHandler.RemoveNode(CraftTree.Type.Fabricator, "Personal", "Tools", "Builder");
            CraftDataHandler.RemoveFromGroup(TechGroup.Personal, TechCategory.Tools, TechType.Builder);
        }
    }

    private static Sprite loadIcon()
    {
        string path = Path.Combine(Main.ModFolder, "Assets", "trfbuilder.png");
        if (!File.Exists(path))
        {
            path = Path.Combine(Main.ModFolder, "assets", "trfbuilder.png");
            if (!File.Exists(path))
            {
                return null;
            }
        }

        try
        {
            return ImageUtils.LoadSpriteFromFile(path);
        }
        catch (Exception e)
        {
            Main.Log.LogWarning("Could not load icon: " + e.Message);
            return null;
        }
    }

    private static IEnumerator GetGameObjectAsync(IOut<GameObject> result)
    {
        CoroutineTask<GameObject> terraformerTask = CraftData.GetPrefabForTechTypeAsync(TechType.Terraformer, false);
        yield return terraformerTask;
        GameObject terraformerPrefab = terraformerTask.GetResult();
        if (terraformerPrefab == null)
        {
            Main.Log.LogError("Could not load the Terraformer prefab.");
            result.Set(null);
            yield break;
        }

        CoroutineTask<GameObject> builderTask = CraftData.GetPrefabForTechTypeAsync(TechType.Builder, false);
        yield return builderTask;
        GameObject builderPrefab = builderTask.GetResult();

        GameObject prefab = UnityEngine.Object.Instantiate(terraformerPrefab);
        prefab.name = ClassID;
        // Keep the prefab inactive so BuilderTool.Awake runs only after the fields below are copied.
        prefab.SetActive(false);

        Terraformer terraformer = prefab.GetComponent<Terraformer>();
        BuilderTool builderTool = prefab.AddComponent<BuilderTool>();
        if (terraformer != null)
        {
            builderTool.rightHandIKTarget = terraformer.rightHandIKTarget;
            builderTool.leftHandIKTarget = terraformer.leftHandIKTarget;
            builderTool.ikAimRightArm = terraformer.ikAimRightArm;
            builderTool.ikAimLeftArm = terraformer.ikAimLeftArm;
            builderTool.mainCollider = terraformer.mainCollider;
            builderTool.pickupable = terraformer.pickupable;
            builderTool.useLeftAimTargetOnPlayer = terraformer.useLeftAimTargetOnPlayer;
            builderTool.drawSound = terraformer.drawSound;
            builderTool.buildSound = terraformer.placeLoopSound;
            UnityEngine.Object.DestroyImmediate(terraformer);
        }
        else
        {
            Main.Log.LogWarning("Terraformer component not found on the Terraformer prefab.");
        }

        if (builderPrefab != null)
        {
            BuilderTool sourceBuilder = builderPrefab.GetComponent<BuilderTool>() ??
                                        builderPrefab.GetComponentInChildren<BuilderTool>(true);
            if (sourceBuilder != null)
            {
                builderTool.completeSound = sourceBuilder.completeSound;
            }
        }
        else
        {
            Main.Log.LogWarning("Could not load the vanilla Builder prefab for the completion sound.");
        }

        Transform animTransform = prefab.transform.Find("terraformer_anim");
        if (animTransform == null)
        {
            animTransform = GameAccess.FindChild(prefab.transform, "terraformer_anim");
        }
        builderTool.animator = animTransform != null
            ? animTransform.GetComponent<Animator>()
            : prefab.GetComponentInChildren<Animator>(true);
        if (builderTool.animator == null)
        {
            Main.Log.LogWarning("Animator not found on the Terraformer prefab.");
        }

        builderTool.powerConsumptionConstruct = builderTool.powerConsumptionDeconstruct = ModConfig.PowerConsumption.Value;

        prefab.AddComponent<TrfBuilderControl>();

        VFXFabricating vfx = prefab.GetComponentInChildren<VFXFabricating>(true);
        if (vfx != null)
        {
            vfx.eulerOffset = new Vector3(-10f, 90f, 0f);
            vfx.posOffset = new Vector3(-0.4f, 0.11f, 0f);
            vfx.localMaxY = 0.24f;
        }
        else
        {
            Main.Log.LogWarning("VFXFabricating not found on the Terraformer prefab.");
        }

        result.Set(prefab);
    }
}
