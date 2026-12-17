using System;
using System.Collections.Generic;
using HarmonyLib;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;

namespace MoreModifiedItems.DeathrunRemade;

internal static class LightweightUltraHighCapacityPhotosynthesisTank
{
	private static TechType photosynthesistank;

	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		// DeathrunRemade is optional: when its photosynthesis tank isn't installed the item still
		// registers, only the DeathrunRemade-only ingredient is dropped.
		bool hasDrTank = EnumHandler.TryGetValue<TechType>("photosynthesistank", out photosynthesistank) || EnumHandler.TryGetValue<TechType>("deathrunremade_photosynthesistank", out photosynthesistank);
		Instance = new CustomPrefab("lwuhcptank", "Lightweight Ultra High Capacity Photosynthesis Tank", "Has all the benefits of the Lightweight Ultra High Capacity and the 4x oxygen production of the Photosynthesis Tank", SpriteManager.Get(TechType.HighCapacityTank));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(3, 4));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Tank);
		List<Ingredient> ingredients = new List<Ingredient>
		{
			new Ingredient(TechType.HighCapacityTank, 1)
		};
		if (hasDrTank)
		{
			ingredients.Add(new Ingredient(photosynthesistank, 1));
		}
		ingredients.Add(new Ingredient(TechType.Lubricant, 2));
		ingredients.Add(new Ingredient(TechType.HydrochloricAcid, 1));
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			craftAmount = 1,
			Ingredients = ingredients
		}).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("TankMenu".Split('/'));
		TechGroup val = default(TechGroup);
		TechCategory val2 = default(TechCategory);
		int num = default(int);
		TechType pdaAnchor = hasDrTank ? photosynthesistank : TechType.HighCapacityTank;
		if (CraftData.GetBuilderIndex(pdaAnchor, out val, out val2, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val, val2, pdaAnchor);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.Workbench, 1).WithAnalysisTech(null, null, null);
		CloneTemplate gameObject = new CloneTemplate(Instance.Info, TechType.HighCapacityTank)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				foreach (Oxygen o in TransformExtensions.GetAllComponentsInChildren<Oxygen>(obj))
				{
					o.oxygenCapacity = 180f;
				}
				obj.SetActive(false);
			}
		};
		Instance.SetGameObject(gameObject);
		Dictionary<TechType, TechType> overrideMap = EquipmentPatcher.OverrideMap;
		info = Instance.Info;
		overrideMap.Add(info.TechType, hasDrTank ? photosynthesistank : TechType.PlasteelTank);
		Instance.Register();
		Plugin.Log.LogInfo("Lightweight Ultra High Capacity Photosynthesis Tank registered");
	}
}
