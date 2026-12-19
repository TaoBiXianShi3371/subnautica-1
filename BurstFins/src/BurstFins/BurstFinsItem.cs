using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace BurstFins;

internal class BurstFinsItem
{
	public static TechType thisTechType;

	public static Sprite sprite = SpriteManager.Get(TechType.UltraGlideFins);

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("BurstFinsItem", "Burst Fins", "Allows a short burst of speed before going on cooldown", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.UltraGlideFins));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		prefab.SetUnlock(TechType.UltraGlideFins, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Foots);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		if (sprite == null)
		{
			sprite = SpriteManager.Get(TechType.UltraGlideFins);
		}
		return sprite;
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.UraniniteCrystal, 3),
				new Ingredient(TechType.ToyCar, 1),
				new Ingredient(TechType.UltraGlideFins, 1)
			}
		};
	}
}
