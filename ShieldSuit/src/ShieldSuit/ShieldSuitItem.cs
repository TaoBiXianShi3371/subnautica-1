using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace ShieldSuit;

internal class ShieldSuitItem
{
	public const string ClassId = "ShieldSuitItem";

	public const string DisplayName = "Shield Suit";

	public const string Description = "suit that allows use of a short lasting, but quick charging, personal shield";

	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab customPrefab = new CustomPrefab(ClassId, DisplayName, Description, GetItemSprite());
		customPrefab.SetGameObject(new CloneTemplate(customPrefab.Info, TechType.ReinforcedDiveSuit));
		customPrefab.Info.WithSizeInInventory(new Vector2int(2, 2));
		customPrefab.SetRecipe(GetBlueprintRecipe()).WithFabricatorType(CraftTree.Type.Fabricator).StepsToFabricatorTab = new[] { "Personal", "Equipment" };
		customPrefab.SetUnlock(TechType.CyclopsShieldModule).WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		customPrefab.SetEquipment(EquipmentType.Body);
		customPrefab.Register();
		thisTechType = customPrefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "ShieldSuitItem.png"));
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
				new Ingredient(TechType.Polyaniline, 1),
				new Ingredient(TechType.PrecursorIonPowerCell, 1)
			}
		};
	}
}
