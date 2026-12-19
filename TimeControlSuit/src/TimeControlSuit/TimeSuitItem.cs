using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace TimeControlSuit;

internal class TimeSuitItem
{
	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("TimeSuitItem", "Time Suit", "suit that allows use of a short lasting, but quick charging, personal Time", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.ReinforcedDiveSuit));
		PrefabInfo info = prefab.Info;
		info.WithSizeInInventory(new Vector2int(2, 2));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		prefab.SetUnlock(TechType.StasisRifle, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Body);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "TimeSuitItem.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.StasisRifle, 1),
				new Ingredient(TechType.FiberMesh, 2),
				new Ingredient(TechType.PrecursorIonPowerCell, 1)
			}
		};
		return recipe;
	}
}
