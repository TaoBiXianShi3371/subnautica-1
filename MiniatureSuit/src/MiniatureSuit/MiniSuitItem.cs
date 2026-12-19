using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace MiniatureSuit;

internal class MiniSuitItem
{
	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("MiniSuitItem", "Miniature Suit", "suit that allows you to shrink down to half size", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.ReinforcedDiveSuit));
		prefab.Info.WithSizeInInventory(new Vector2int(2, 2));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.StepsToFabricatorTab = new string[2] { "Personal", "Equipment" };
		prefab.SetUnlock(TechType.PrecursorIonCrystal, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Body);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "MiniSuitItem.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.AdvancedWiringKit, 1),
				new Ingredient(TechType.FiberMesh, 2),
				new Ingredient(TechType.PrecursorIonCrystal, 1)
			}
		};
	}
}
