using System;
using System.Collections.Generic;
using HarmonyLib;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.BasicEquipment;

internal static class LightweightUltraHighCapacityTank
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		Instance = new CustomPrefab("lwuhtank", "Lightweight Ultra High Capacity Tank", "Has the same amount of oxygen as the Ultra High Capacity Tank, but has the no speed penalty bonus of the Lightweight High Capacity Tank.", SpriteManager.Get(TechType.HighCapacityTank));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(3, 4));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Tank);
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.HighCapacityTank, 1),
				new Ingredient(TechType.PlasteelTank, 1),
				new Ingredient(TechType.Lubricant, 2),
				new Ingredient(TechType.HydrochloricAcid, 1)
			}
		}).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("TankMenu".Split('/'));
		TechGroup val = default(TechGroup);
		TechCategory val2 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(TechType.HighCapacityTank, out val, out val2, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val, val2, TechType.HighCapacityTank);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.HighCapacityTank, 1).WithAnalysisTech(null, null, null);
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
		Instance.Register();
		Dictionary<TechType, TechType> overrideMap = EquipmentPatcher.OverrideMap;
		info = Instance.Info;
		overrideMap.Add(info.TechType, TechType.PlasteelTank);
		Plugin.Log.LogInfo("Lightweight Ultra High Capacity Tank registered");
	}
}
