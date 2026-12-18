using System.Collections.Generic;
using GrapplingArmUpgrade_BepInEx.Monobehaviours;
using IndigocoderLib;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;

namespace GrapplingArmUpgrade_BepInEx;

internal static class UpgradedArm_Craftable
{
	public static TechType TechType { get; private set; }

	public static void RegisterModule()
	{
		Sprite icon = ImageHelper.GetSpriteFromAssetsFolder("exosuitgrapplingarmmodule_Upgraded.png");
		PrefabInfo info = PrefabInfo.WithTechType(
				"GrapplingArmUpgradeModule",
				"Prawn suit upgraded grappling arm",
				"With this upgrade module all grappling arms on your Prawn will have enhanced capabilities!",
				"English")
			.WithIcon(icon);
		TechType = info.TechType;

		CustomPrefab prefab = new CustomPrefab(info);
		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.ExosuitGrapplingArmModule, 1),
				new Ingredient(TechType.Polyaniline, 2),
				new Ingredient(TechType.Lithium, 2),
				new Ingredient(TechType.AramidFibers, 1),
				new Ingredient(TechType.AluminumOxide, 1)
			}
		};

		prefab.SetRecipe(recipe)
			.WithFabricatorType(CraftTree.Type.Workbench)
			.WithCraftingTime(5f);
		CraftDataHandler.SetBackgroundType(TechType, CraftData.BackgroundType.ExosuitArm);
		prefab.SetUnlock(TechType.ExosuitGrapplingArmModule, 1);

		CloneTemplate template = new CloneTemplate(info, TechType.ExosuitGrapplingArmModule);
		template.ModifyPrefab += delegate(GameObject gameObject)
		{
			Radical.EnsureComponent<UpgradedArm_Identifier>(gameObject);
		};
		prefab.SetGameObject(template);
		prefab.SetEquipment(EquipmentType.ExosuitArm).WithQuickSlotType(QuickSlotType.Selectable);
		prefab.Register();

		CraftDataHandler.RemoveFromGroup(TechGroup.Resources, TechCategory.BasicMaterials, TechType);
		CraftDataHandler.AddToGroup(TechGroup.Workbench, TechCategory.Workbench, TechType);
	}
}
