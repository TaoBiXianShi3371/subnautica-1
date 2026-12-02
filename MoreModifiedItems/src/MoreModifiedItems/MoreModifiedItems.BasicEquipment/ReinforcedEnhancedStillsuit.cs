using System.Collections.Generic;
using MoreModifiedItems.DeathrunRemade;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.BasicEquipment;

internal static class ReinforcedEnhancedStillsuit
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		Instance = new CustomPrefab("rssuit", "Reinforced Enhanced Water Filtration Suit", "Offers the same protection as the Reinforced Dive Suit while also containing the water recycling feature of the Enhanced Water Filtration Suit", SpriteManager.Get(TechType.WaterFiltrationSuit));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(2, 3));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
		CustomPrefab instance = Instance;
		RecipeData val = new RecipeData
		{
			craftAmount = 1
		};
		List<Ingredient> obj2 = new List<Ingredient>
		{
			new Ingredient(TechType.ReinforcedDiveSuit, 1)
		};
		info = EnhancedStillsuit.Instance.Info;
		obj2.Add(new Ingredient(info.TechType, 1));
		obj2.Add(new Ingredient(TechType.Lubricant, 2));
		obj2.Add(new Ingredient(TechType.HydrochloricAcid, 1));
		val.Ingredients = obj2;
		GadgetExtensions.SetRecipe(instance, val).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("BodyMenu".Split('/'));
		TechGroup val2 = default(TechGroup);
		TechCategory val3 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(TechType.WaterFiltrationSuit, out val2, out val3, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val2, val3, TechType.WaterFiltrationSuit);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.ReinforcedDiveSuit, 1).WithAnalysisTech(null, null, null);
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
		overrideMap.Add(info.TechType, TechType.ReinforcedDiveSuit);
		info = Instance.Info;
		DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[2] { 1300f, 800f });
		info = Instance.Info;
		DeathrunCompat.AddNitrogenModifierMethod(info.TechType, new float[2] { 0.25f, 0.2f });
		Plugin.Log.LogDebug("Reinforced Stillsuit registered");
	}
}
