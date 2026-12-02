using System.Collections.Generic;
using MoreModifiedItems.DeathrunRemade;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.BasicEquipment;

internal static class EnhancedStillsuit
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		Instance = new CustomPrefab("enhancedstillsuit", "Enhanced Water Filtration Suit", "Just like a normal Water Filtration Suit, but it automatically injects the reclaimed water into your system.", SpriteManager.Get(TechType.WaterFiltrationSuit));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(2, 2));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.WaterFiltrationSuit, 1),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.CopperWire, 2),
				new Ingredient(TechType.Silver, 1)
			}
		}).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("BodyMenu".Split('/'));
		TechGroup val = default(TechGroup);
		TechCategory val2 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(TechType.WaterFiltrationSuit, out val, out val2, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val, val2, TechType.WaterFiltrationSuit);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.WaterFiltrationSuit, 1).WithAnalysisTech(null, null, null);
		CloneTemplate gameObject = new CloneTemplate(Instance.Info, TechType.WaterFiltrationSuit)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				obj.AddComponent<ESSBehaviour>();
				obj.SetActive(false);
			}
		};
		Instance.SetGameObject(gameObject);
		Instance.Register();
		Dictionary<TechType, TechType> overrideMap = EquipmentPatcher.OverrideMap;
		info = Instance.Info;
		overrideMap.Add(info.TechType, TechType.WaterFiltrationSuit);
		info = Instance.Info;
		DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[2] { 500f, 500f });
		Plugin.Log.LogDebug("Enhanced Stillsuit registered");
	}
}
