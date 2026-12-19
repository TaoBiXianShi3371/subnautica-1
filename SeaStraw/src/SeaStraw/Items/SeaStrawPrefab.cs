using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace SeaStraw.Items;

public class SeaStrawPrefab
{
	public static PrefabInfo Info { get; } = PrefabInfo
		.WithTechType("seastraw", "SeaStraw", "Purifies water around you for consumption.")
		.WithIcon(SpriteManager.Get(TechType.DisinfectedWater));

	public static void Register()
	{
		CustomPrefab prefab = new CustomPrefab(Info);
		CloneTemplate template = new CloneTemplate(Info, TechType.DisinfectedWater);
		template.ModifyPrefab += delegate(GameObject obj)
		{
			PlayerTool playerTool = default;
			if (obj.TryGetComponent<PlayerTool>(out playerTool))
			{
				Object.DestroyImmediate(playerTool);
			}
			Radical.EnsureComponent<Straw>(obj);
			Radical.EnsureComponent<StrawTool>(obj);
		};
		prefab.SetRecipe(new RecipeData
		{
			craftAmount = 1,
			Ingredients =
			{
				new Ingredient(TechType.DisinfectedWater, 1),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.WiringKit, 1)
			}
		}).WithStepsToFabricatorTab("Survival", "Water").WithFabricatorType(CraftTree.Type.Fabricator)
			.WithCraftingTime(1.5f);
		prefab.SetUnlock(TechType.ComputerChip, 1).WithPdaGroupCategory(TechGroup.Survival, TechCategory.Water);
		prefab.SetEquipment(EquipmentType.Hand).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.SetGameObject(template);
		prefab.Register();
	}
}
