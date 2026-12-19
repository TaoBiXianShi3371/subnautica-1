using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace SonarChip;

internal class SonarChipItem
{
	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("SonarChip", "Sonar Chip", "Allows use of a sonar ping", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.MapRoomHUDChip));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		prefab.SetUnlock(TechType.BaseMapRoom, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Chip);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "SonarChipIcon.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.Magnetite, 2),
				new Ingredient(TechType.SpikePlantSeed, 1),
				new Ingredient(TechType.CopperWire, 1)
			}
		};
		return recipe;
	}
}
