using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;
using WarpChip.Monobehaviours;

namespace WarpChip.Items;

internal class TelePingBeacon
{
	public static TechType ItemTechType { get; private set; }

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("telepingbeacon", "Teleping beacon", "A beacon combined with precursor technology to allow for teleportation when combined with the warp chip", GetItemSprite());
		CloneTemplate template = new CloneTemplate(prefab.Info, TechType.Beacon);
		template.ModifyPrefab += delegate(GameObject go)
		{
			go.AddComponent<TelePingBeaconInstance>();
		};
		prefab.SetGameObject(template);
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Machines");
		prefab.SetUnlock(WarpChipItem.thisTechType, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Hand).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.Register();
		ItemTechType = prefab.Info.TechType;
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.Beacon, 1),
				new Ingredient(TechType.PrecursorIonCrystal, 1)
			}
		};
	}

	public static Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.Beacon);
	}
}
