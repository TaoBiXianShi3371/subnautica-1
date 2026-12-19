using System.Collections.Generic;
using System.IO;
using ArmorSuit.Items;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace ArmorSuit;

internal static class ArmorSuitItem
{
	public static TechType thisTechType;

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("ArmorSuitItem", "Armor Suit", "A high tech adaptive suit which gives high damage reduction to a specific damage type", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.ReinforcedDiveSuit));
		prefab.Info.WithSizeInInventory(new Vector2int(2, 2));
		prefab.SetRecipe(GetBlueprintRecipe()).WithFabricatorType(CraftTree.Type.Fabricator).StepsToFabricatorTab = new[] { "Personal", "Equipment" };
		prefab.SetUnlock(TechType.ReinforcedDiveSuit, 1).WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Body);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(ArmorSuitMono.AssetsFolder, "armorsuit.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(IonFiber.TType, 2),
				new Ingredient(TechType.ReinforcedGloves, 1),
				new Ingredient(TechType.ReinforcedDiveSuit, 1)
			},
			LinkedItems = new List<TechType> { ArmorGlovesItem.techType }
		};
	}
}
