using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace SpyWatch;

internal class SpyWatchItem
{
    public static TechType thisTechType;

    public static Sprite sprite = ImageUtils.LoadSpriteFromFile(
        Path.Combine(Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets"), "SpyWatchItem.png"),
        TextureFormat.BC7);

    public static void Patch()
    {
        CustomPrefab prefab = new CustomPrefab("SpyWatchItem", "Spy Watch", "Allows short length invisibility using membrain dna", sprite);
        prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.UltraGlideFins));
        prefab.SetRecipe(GetBlueprintRecipe())
            .WithFabricatorType(CraftTree.Type.Fabricator)
            .WithStepsToFabricatorTab("Personal", "Equipment");
        prefab.SetUnlock(TechType.AdvancedWiringKit, 1)
            .WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
        prefab.SetEquipment(EquipmentType.Chip);
        prefab.Register();
        thisTechType = prefab.Info.TechType;
    }

    public static RecipeData GetBlueprintRecipe()
    {
        return new RecipeData
        {
            craftAmount = 1,
            Ingredients = new List<Ingredient>
            {
                new Ingredient(TechType.Glass, 1),
                new Ingredient(TechType.MembrainTreeSeed, 1),
                new Ingredient(TechType.AdvancedWiringKit, 1),
                new Ingredient(TechType.Battery, 1)
            }
        };
    }
}
