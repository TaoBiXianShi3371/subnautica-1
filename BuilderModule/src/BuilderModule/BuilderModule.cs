using System.Collections.Generic;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace BuilderModule;

internal class BuilderModule
{
	public static PrefabInfo Info { get; private set; }

	internal static void Register()
	{
		PrefabInfo info = PrefabInfo.WithTechType("BuilderModule", "Builder Module", "Allows to build a base using Seamoth or Prawn without leaving them", "English")
			.WithIcon(ImageUtils.LoadSpriteFromFile(Plugin.AssetsFolder + "/BuilderModule.png", TextureFormat.RGBA32));
		Info = info;
		CustomPrefab prefab = new CustomPrefab(info);
		prefab.SetGameObject(new CloneTemplate(info, TechType.SeamothSonarModule));
		prefab.SetRecipe(new RecipeData
			{
				craftAmount = 1,
				Ingredients = new List<Ingredient>
				{
					new Ingredient(TechType.Builder, 1),
					new Ingredient(TechType.ComputerChip, 1),
					new Ingredient(TechType.Titanium, 2)
				}
			})
			.WithFabricatorType(CraftTree.Type.SeamothUpgrades)
			.WithStepsToFabricatorTab("CommonModules")
			.WithCraftingTime(5f);
		prefab.SetUnlock(TechType.Seamoth, 1);
		prefab.SetPdaGroupCategory(TechGroup.VehicleUpgrades, TechCategory.VehicleUpgrades);
		prefab.SetEquipment(EquipmentType.VehicleModule).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.Register();

		Plugin.BuilderModuleTechType = Info.TechType;
	}
}
