using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace StasisSuit;

internal class StasisSuitItem
{
	public const string ClassId = "StasisSuitItem";

	public const string DisplayName = "Stasis Suit";

	public const string Description = "suit that allows you to temporarily pause all internal bodily functions, including thirst and hunger.";

	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab customPrefab = new CustomPrefab(ClassId, DisplayName, Description, GetItemSprite());
		// The upstream mod clones UltraGlideFins (not ReinforcedDiveSuit); kept as-is for behaviour parity.
		customPrefab.SetGameObject(new CloneTemplate(customPrefab.Info, TechType.UltraGlideFins));
		customPrefab.Info.WithSizeInInventory(new Vector2int(2, 2));
		customPrefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.StepsToFabricatorTab = new[] { "Personal", "Equipment" };
		customPrefab.SetUnlock(TechType.StasisRifle, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		customPrefab.SetEquipment(EquipmentType.Body);
		customPrefab.Register();
		thisTechType = customPrefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "stasissuititem.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.AdvancedWiringKit, 1),
				new Ingredient(TechType.Magnetite, 2),
				new Ingredient(TechType.FiberMesh, 2)
			}
		};
	}
}
