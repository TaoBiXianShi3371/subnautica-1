using System.Collections.Generic;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.DeathrunRemade;

internal static class ReinforcedStillsuitMK3
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		TechType val2 = ReinforcedStillsuitMK2.Instance != null ? ReinforcedStillsuitMK2.Instance.Info.TechType : TechType.None;
		if (val2 == TechType.None)
		{
			Plugin.Log.LogError("Failed to load Reinforced Water Filtration Suit Mk3 - Reinforced Stillsuit MK2 is not registered");
			return;
		}
		// DeathrunRemade is optional: without its suit / scale TechTypes the item still registers,
		// falling back to a vanilla sprite and slot target and dropping the scale ingredient.
		TechType val = TechType.ReinforcedDiveSuit;
		TechType val3 = TechType.None;
		bool hasDrParts = DeathrunCompat.DeathrunLoaded() && DeathrunCompat.VersionCheck() && TechTypeExtensions.FromString("deathrunremade_reinforcedsuit3", out val, true) && TechTypeExtensions.FromString("deathrunremade_lavalizardscale", out val3, true);
		if (!hasDrParts)
		{
			val = TechType.ReinforcedDiveSuit;
		}
		Instance = new CustomPrefab("rssuitmk3", "Reinforced Enhanced Water Filtration Suit Mk3", "An upgraded dive suit capable of protecting the user at all depths and providing heat protection up to 90C while also containing the water recycling feature of the Enhanced Water Filtration Suit", SpriteManager.Get(val));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(2, 3));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
		List<Ingredient> ingredients = new List<Ingredient>
		{
			new Ingredient(val2, 1),
			new Ingredient(TechType.AramidFibers, 1),
			new Ingredient(TechType.Kyanite, 2)
		};
		if (hasDrParts)
		{
			ingredients.Add(new Ingredient(val3, 2));
		}
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			craftAmount = 1,
			Ingredients = ingredients
		}).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("BodyMenu".Split('/'));
		TechGroup val4 = default(TechGroup);
		TechCategory val5 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(val2, out val4, out val5, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val4, val5, val2);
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
		DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[1] { 10000f });
		info = Instance.Info;
		DeathrunCompat.AddNitrogenModifierMethod(info.TechType, new float[2] { 0.45f, 0.3f });
		Plugin.Log.LogDebug("Reinforced Stillsuit MKII registered");
	}
}
