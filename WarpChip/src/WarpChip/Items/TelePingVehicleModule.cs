using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace WarpChip.Items;

internal class TelePingVehicleModule
{
	public static TechType techType;

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("TelePingVehicleModule", "Teleping Vehicle Module", "A vehicle upgrade module, used to modify the vehicle's internal beacon into a teleping beacon and allow instant teleportation through the use of a warp chip", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.VehicleStorageModule));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.SeamothUpgrades)
			.WithStepsToFabricatorTab("Root", "CommonModules");
		prefab.SetUnlock(TelePingBeacon.ItemTechType, 1)
			.WithPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
		prefab.SetEquipment(EquipmentType.VehicleModule).WithQuickSlotType(QuickSlotType.Passive);
		prefab.Register();
		techType = prefab.Info.TechType;
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TelePingBeacon.ItemTechType, 1),
				new Ingredient(TechType.AdvancedWiringKit, 1)
			}
		};
	}

	public static Sprite GetItemSprite()
	{
		return SpriteManager.Get(TechType.VehicleStorageModule);
	}
}
