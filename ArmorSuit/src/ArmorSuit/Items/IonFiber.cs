using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;

namespace ArmorSuit.Items;

internal static class IonFiber
{
	public static TechType TType { get; private set; }

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("IonFiber", "Ion Fibers", "Special fibers made using precursor energy sources which have a miraculous ability to adapt", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.AramidFibers));
		prefab.SetRecipe(GetBlueprintRecipe()).WithFabricatorType(CraftTree.Type.Fabricator).StepsToFabricatorTab = new[] { "Resources", "AdvancedMaterials" };
		prefab.SetUnlock(TechType.PrecursorIonCrystal, 1).WithPdaGroupCategory(TechGroup.Resources, TechCategory.AdvancedMaterials);
		prefab.Register();
		TType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.AramidFibers);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.AramidFibers, 2),
				new Ingredient(TechType.PrecursorIonCrystal, 1)
			},
			craftAmount = 1
		};
	}
}
