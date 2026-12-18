using System;
using System.Collections.Generic;
using System.Linq;
using DeepEngineMod.BO.Patch.DeepEngine;
using DeepEngineMod.Patch;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UWE;
using UnityEngine;
using Object = UnityEngine.Object;

namespace DeepEngineMod.BO.Patch;

public class DeepEnginePatch
{
    public const string _classId = "DeepEngine";

    public const string _friendlyName = "Deep Engine MK1";

    public const string _description = "High efficiency electric generator that runs in deep water.";

    public static PrefabInfo Info { get; private set; }

    public static TechType TechTypeID { get; private set; } = TechType.None;

    private static bool _registered;

    public void Patch()
    {
        if (_registered)
        {
            return;
        }
        _registered = true;

        Info = PrefabInfo.WithTechType(_classId, _friendlyName, _description);
        TechTypeID = Info.TechType;

        Sprite icon = Helper.GetImageFromBundle("Icon");
        if (icon != null)
        {
            Info = Info.WithIcon(icon);
        }

        var prefab = new CustomPrefab(Info);
        prefab.SetGameObject((Func<GameObject>)GetGameObject);

        ScanningGadget scanning = prefab.SetUnlock(TechType.WiringKit, 1);
        scanning.WithPdaGroupCategory(TechGroup.ExteriorModules, TechCategory.ExteriorModule);
        scanning.SetBuildable(true);

        PDAHandler.AddEncyclopediaEntry(new PDAEncyclopedia.EntryData
        {
            key = Constant.PDAKey,
            path = "Tech/Power",
            nodes = new string[2] { "Tech", "Power" },
            unlocked = false
        });

        CraftDataHandler.SetRecipeData(TechTypeID, GetBlueprintRecipe());
        WorldEntityDatabaseHandler.AddCustomInfo(_classId, TechTypeID, Vector3.one, false,
            LargeWorldEntity.CellLevel.Global, EntitySlot.Type.Small);

        prefab.Register();
    }

    private static RecipeData GetBlueprintRecipe()
    {
        return new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.Titanium, 2),
                new Ingredient(TechType.Lubricant, 1),
                new Ingredient(TechType.WiringKit, 1)
            }
        };
    }

    public static GameObject GetGameObject()
    {
        AssetBundle bundle = Helper.Bundle;
        GameObject prefabAsset = bundle != null ? bundle.LoadAsset<GameObject>("DeepEngine.prefab") : null;
        if (prefabAsset == null)
        {
            QPatch.Log?.LogError("Asset 'DeepEngine.prefab' was not found in the bundle.");
            return null;
        }

        GameObject gameObject = Object.Instantiate(prefabAsset);
        gameObject.name = _classId;
        gameObject.SetActive(false);

        TechTag techTag = gameObject.AddComponent<TechTag>();
        techTag.type = TechTypeID;

        LargeWorldEntity largeWorldEntity = Radical.EnsureComponent<LargeWorldEntity>(gameObject);
        largeWorldEntity.cellLevel = LargeWorldEntity.CellLevel.Global;

        PrefabIdentifier prefabIdentifier = Radical.EnsureComponent<PrefabIdentifier>(gameObject);
        prefabIdentifier.ClassId = _classId;

        BoxCollider boxCollider = gameObject.AddComponent<BoxCollider>();
        boxCollider.center = new Vector3(-0.1f, 1.2f, 0f);
        boxCollider.size = new Vector3(3f, 2.35f, 2f);

        ApplySubnauticaShaders(gameObject);

        Constructable constructable = gameObject.AddComponent<Constructable>();
        constructable.constructedAmount = 1f;
        constructable.allowedInBase = false;
        constructable.allowedInSub = false;
        constructable.allowedOutside = true;
        constructable.allowedOnCeiling = false;
        constructable.allowedOnGround = true;
        constructable.allowedOnWall = false;
        constructable.allowedOnConstructables = false;
        constructable.techType = TechTypeID;
        constructable.rotationEnabled = true;
        constructable.placeDefaultDistance = 6f;
        constructable.placeMinDistance = 0.5f;
        constructable.placeMaxDistance = 15f;
        constructable.surfaceType = VFXSurfaceTypes.metal;
        constructable.model = gameObject.transform.GetChild(0).gameObject;
        constructable.forceUpright = true;

        gameObject.AddComponent<DeepEngineAnim>();
        gameObject.AddComponent<DeepEngineAction>();
        return gameObject;
    }

    private static void ApplySubnauticaShaders(GameObject gameObject)
    {
        Shader shader = Shader.Find("MarmosetUBER");
        List<Renderer> renderers = gameObject.GetComponentsInChildren<Renderer>(true).ToList();
        foreach (Renderer renderer in renderers)
        {
            Material[] materials = renderer.materials;
            foreach (Material material in materials)
            {
                Texture emissionMap = material.GetTexture("_EmissionMap");
                material.shader = shader;
                material.EnableKeyword("MARMO_EMISSION");
                material.SetFloat(ShaderPropertyID._EnableGlow, 1f);
                material.SetTexture(ShaderPropertyID._Illum, emissionMap);
                material.SetColor(ShaderPropertyID._GlowColor, new Color(1f, 1f, 1f, 1f));
            }
        }

        SkyApplier skyApplier = Radical.EnsureComponent<SkyApplier>(gameObject);
        skyApplier.renderers = renderers.ToArray();
        skyApplier.anchorSky = Skies.Auto;
    }
}
