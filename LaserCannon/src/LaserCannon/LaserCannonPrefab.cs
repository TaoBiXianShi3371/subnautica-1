using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using Nautilus.Assets;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using NautilusExpander;
using UnityEngine;

namespace LaserCannon;

/// <summary>
/// Craftable module prefab, one instance per <see cref="LaserVariant"/>. All three share the upstream
/// template (a Seamoth sonar module), item size and equipment type; only the TechType, recipe and
/// recipe numbers differ.
/// </summary>
internal class LaserCannonPrefab : ModPrefab_Craftable
{
    /// <summary>Tab inside the vehicle upgrade console that holds all three tiers.</summary>
    internal const string TabId = "Laser";

    /// <summary>English tab label; the localized one is the SeamothUpgradesMenu_Laser line.</summary>
    internal const string TabDisplayName = "Laser";

    private static readonly Dictionary<string, Sprite> IconCache = new Dictionary<string, Sprite>();

    private readonly LaserVariant _variant;

    [SetsRequiredMembers]
    private LaserCannonPrefab(LaserVariant variant)
        : base(
            variant.ClassId, variant.DisplayName, variant.Description,
            (TechType)2110, null, (TechType)5522,
            (TechGroup)6, (TechCategory)11, (EquipmentType)13, (QuickSlotType)3,
            (CraftData.BackgroundType)0, new Vector2int(1, 1), null)
    {
        _variant = variant;
    }

    public static LaserCannonOptions Config { get; } = new LaserCannonOptions();

    /// <summary>
    /// All three tiers unlock from the same analysis entry, so the notification names the line rather than
    /// whichever tier happened to register last.
    /// </summary>
    protected override string UnlockMessage => LaserVariant.Base.DisplayName + " blueprint discovered!";

    /// <summary>
    /// Registers the shared tab first, then the tiers in order: MK2 consumes the base module and MK3
    /// consumes MK2. A TechType exists as soon as its prefab is constructed, so all three are built before
    /// any of them registers - that keeps the recipes correct no matter when Patch() runs its coroutine.
    /// </summary>
    internal static void RegisterAll()
    {
        Sprite icon = LoadIcon("LaserCannon.png");
        if (icon != null)
        {
            CraftTreeHandler.AddTabNode(CraftTree.Type.SeamothUpgrades, TabId, TabDisplayName, icon);
        }

        var prefabs = new List<LaserCannonPrefab>();
        foreach (LaserVariant variant in LaserVariant.All)
        {
            var prefab = new LaserCannonPrefab(variant);
            variant.TechType = prefab.Info.TechType;
            prefabs.Add(prefab);
        }

        foreach (LaserCannonPrefab prefab in prefabs)
        {
            prefab.Patch();
        }
    }

    /// <summary>Each icon file is read once and shared; the tiers reuse the same artwork where possible.</summary>
    private static Sprite LoadIcon(string fileName)
    {
        if (IconCache.TryGetValue(fileName, out Sprite sprite))
        {
            return sprite;
        }

        string path = Main.modFolder + "/Assets/" + fileName;
        sprite = ImageUtils.LoadSpriteFromFile(path, (TextureFormat)25);
        if (sprite == null)
        {
            LaserCannon.Log.LogWarning($"Cannot load {path}; the module will have no icon.");
        }

        IconCache[fileName] = sprite;
        return sprite;
    }

    protected override void PrePatch()
    {
        if (_variant == LaserVariant.Base)
        {
            OptionsPanelHandler.RegisterModOptions(Config);
        }
    }

    protected override void PostPatch()
    {
        _variant.TechType = Info.TechType;
    }

    protected override RecipeData GetRecipe()
    {
        var recipe = new RecipeData { craftAmount = 1 };
        foreach ((TechType techType, int count) in _variant.Ingredients())
        {
            if (techType == TechType.None)
            {
                LaserCannon.Log.LogError($"{_variant.ClassId}: ingredient of a tier that is not registered; the recipe is incomplete.");
                continue;
            }

            recipe.Ingredients.Add(new Ingredient(techType, count));
        }

        return recipe;
    }

    protected override EncyData GetEncyclopediaData()
    {
        return null;
    }

    protected override IEnumerator ModifyGameObjectAsync(IOut<bool> success)
    {
        success.Set(true);
        yield break;
    }

    protected override CrafTreeTypesData GetCraftTreeTypesData()
    {
        return new CrafTreeTypesData(new List<CraftTreeType>
        {
            new CraftTreeType(CraftTree.Type.SeamothUpgrades, new[] { TabId }),
        });
    }

    /// <summary>The tab is added once for all three tiers, not per prefab.</summary>
    protected override TabNode GetTabNodeData()
    {
        return null;
    }

    protected override Sprite GetItemSprite()
    {
        return LoadIcon(_variant.IconFile);
    }
}
