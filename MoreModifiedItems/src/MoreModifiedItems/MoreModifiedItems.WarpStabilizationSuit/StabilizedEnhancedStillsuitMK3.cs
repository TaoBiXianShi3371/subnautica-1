using System.Collections.Generic;
using MoreModifiedItems.DeathrunRemade;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.WarpStabilizationSuit;

internal static class StabilizedEnhancedStillsuitMK3
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		TechType val = default(TechType);
		TechType val2 = default(TechType);
		if (DeathrunCompat.DeathrunLoaded() && DeathrunCompat.VersionCheck() && !(!TechTypeExtensions.FromString("WarpStabilizationSuit", out val, true) | !TechTypeExtensions.FromString("deathrunremade_lavalizardscale", out val2, true)))
		{
			Instance = new CustomPrefab("stabilizedenhancedstillsuitmk3", "Stabilized Enhanced Water Filtration Suit Mk3", "An upgraded dive suit capable of protecting the user at all depths and providing heat protection up to 90C while also containing the water recycling feature of the Enhanced Water Filtration Suit and protects you from being displaced by teleportation technology", SpriteManager.Get(val));
			PrefabInfo info = Instance.Info;
			info.WithSizeInInventory(new Vector2int(2, 3));
			GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
			CustomPrefab instance = Instance;
			RecipeData val3 = new RecipeData
			{
				craftAmount = 1
			};
			List<Ingredient> list = new List<Ingredient>();
			info = StabilizedEnhancedStillsuitMK2.Instance.Info;
			list.Add(new Ingredient(info.TechType, 1));
			list.Add(new Ingredient(TechType.AramidFibers, 1));
			list.Add(new Ingredient(TechType.Kyanite, 2));
			list.Add(new Ingredient(val2, 2));
			val3.Ingredients = list;
			GadgetExtensions.SetRecipe(instance, val3).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
				.WithStepsToFabricatorTab("BodyMenu".Split('/'));
			info = StabilizedEnhancedStillsuitMK2.Instance.Info;
			TechGroup val4 = default(TechGroup);
			TechCategory val5 = default(TechCategory);
			int num = default(int);
			if (CraftData.GetBuilderIndex(info.TechType, out val4, out val5, out num))
			{
				CustomPrefab instance2 = Instance;
				TechGroup val6 = val4;
				TechCategory val7 = val5;
				info = StabilizedEnhancedStillsuitMK2.Instance.Info;
				GadgetExtensions.SetPdaGroupCategoryAfter(instance2, val6, val7, info.TechType);
			}
			CustomPrefab instance3 = Instance;
			info = StabilizedEnhancedStillsuitMK2.Instance.Info;
			GadgetExtensions.SetUnlock(instance3, info.TechType, 1).WithAnalysisTech(null, null, null);
			CloneTemplate gameObject = new CloneTemplate(Instance.Info, TechType.WaterFiltrationSuit)
			{
				ModifyPrefab = delegate(GameObject obj)
				{
					Radical.EnsureComponent<ESSBehaviour>(obj);
					Radical.EnsureComponent<AntiWarperBehaviour>(obj);
					obj.SetActive(false);
				}
			};
			Instance.SetGameObject(gameObject);
			Instance.Register();
			info = Instance.Info;
			DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[1] { 10000f });
			info = Instance.Info;
			DeathrunCompat.AddNitrogenModifierMethod(info.TechType, new float[2] { 0.45f, 0.3f });
			Plugin.Log.LogDebug("Stabilized Enhanced Stillsuit Mk3 registered");
		}
	}
}
