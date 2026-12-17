using System.Collections.Generic;
using MoreModifiedItems.BasicEquipment;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.DeathrunRemade;

internal static class ReinforcedStillsuitMK2
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		// DeathrunRemade is optional: without its suit / scale TechTypes the item still registers,
		// falling back to a vanilla sprite and slot target and dropping the scale ingredient.
		TechType val = TechType.ReinforcedDiveSuit;
		TechType val3 = TechType.None;
		bool hasDrParts = DeathrunCompat.DeathrunLoaded() && DeathrunCompat.VersionCheck() && TechTypeExtensions.FromString("deathrunremade_reinforcedsuit2", out val, true) && TechTypeExtensions.FromString("deathrunremade_spineeelscale", out val3, true);
		if (!hasDrParts)
		{
			val = TechType.ReinforcedDiveSuit;
		}
		Instance = new CustomPrefab("rssuitmk2", "Reinforced Enhanced Water Filtration Suit Mk2", "An upgraded dive suit capable of protecting the user at depths up to 1300m and providing heat protection up to 75C while also containing the water recycling feature of the Enhanced Water Filtration Suit", SpriteManager.Get(val));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(2, 3));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
		CustomPrefab instance = Instance;
		RecipeData val4 = new RecipeData
		{
			craftAmount = 1
		};
		List<Ingredient> list = new List<Ingredient>();
		info = ReinforcedEnhancedStillsuit.Instance.Info;
		list.Add(new Ingredient(info.TechType, 1));
		list.Add(new Ingredient(TechType.AramidFibers, 1));
		list.Add(new Ingredient(TechType.AluminumOxide, 2));
		if (hasDrParts)
		{
			list.Add(new Ingredient(val3, 2));
		}
		val4.Ingredients = list;
		GadgetExtensions.SetRecipe(instance, val4).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("BodyMenu".Split('/'));
		info = ReinforcedEnhancedStillsuit.Instance.Info;
		TechGroup val5 = default(TechGroup);
		TechCategory val6 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(info.TechType, out val5, out val6, out num))
		{
			CustomPrefab instance2 = Instance;
			TechGroup val7 = val5;
			TechCategory val8 = val6;
			info = ReinforcedEnhancedStillsuit.Instance.Info;
			GadgetExtensions.SetPdaGroupCategoryAfter(instance2, val7, val8, info.TechType);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.Workbench, 1).WithAnalysisTech(null, null, null);
		CloneTemplate gameObject = new CloneTemplate(Instance.Info, TechType.WaterFiltrationSuit)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				Radical.EnsureComponent<ESSBehaviour>(obj);
				obj.SetActive(false);
			}
		};
		Instance.SetGameObject(gameObject);
		Instance.Register();
		Dictionary<TechType, TechType> overrideMap = EquipmentPatcher.OverrideMap;
		info = Instance.Info;
		overrideMap.Add(info.TechType, val);
		info = Instance.Info;
		DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[1] { 1300f });
		info = Instance.Info;
		DeathrunCompat.AddNitrogenModifierMethod(info.TechType, new float[2] { 0.25f, 0.2f });
		Plugin.Log.LogDebug("Reinforced Stillsuit MKII registered");
	}
}
