using System.Collections.Generic;
using MoreModifiedItems.BasicEquipment;
using MoreModifiedItems.DeathrunRemade;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using UnityEngine;

namespace MoreModifiedItems.WarpStabilizationSuit;

internal static class StabilizedEnhancedStillsuit
{
	internal static CustomPrefab Instance { get; set; }

	internal static void CreateAndRegister()
	{
		TechType val = default(TechType);
		if (TechTypeExtensions.FromString("WarpStabilizationSuit", out val, true))
		{
			Plugin.Log.LogInfo("WarpStabilizationSuit found. Creating new Suits.");
			CraftTreeHandler.RemoveNode(CraftTree.Type.Workbench, new string[2]
			{
				"ModdedWorkbench",
				TechTypeExtensions.AsString(val, false)
			});
			CraftTreeHandler.AddCraftingNode(CraftTree.Type.Workbench, val, "BodyMenu".Split('/'));
			DeathrunCompat.AddSuitCrushDepthMethod(val, new float[2] { 1300f, 800f });
			DeathrunCompat.AddNitrogenModifierMethod(val, new float[2] { 0.25f, 0.2f });
			Instance = new CustomPrefab("stabilizedenhancedstillsuit", "Stabilized Enhanced Water Filtration Suit", "Enhanced Water Filtration Suit, but it protects you from being displaced by teleportation technology.", SpriteManager.Get(val));
			PrefabInfo info = Instance.Info;
			info.WithSizeInInventory(new Vector2int(2, 2));
			GadgetExtensions.SetEquipment(Instance, EquipmentType.Body);
			CustomPrefab instance = Instance;
			RecipeData val2 = new RecipeData
			{
				craftAmount = 1
			};
			List<Ingredient> list = new List<Ingredient>();
			info = EnhancedStillsuit.Instance.Info;
			list.Add(new Ingredient(info.TechType, 1));
			list.Add(new Ingredient(val, 1));
			val2.Ingredients = list;
			GadgetExtensions.SetRecipe(instance, val2).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
				.WithStepsToFabricatorTab("BodyMenu".Split('/'));
			TechGroup val3 = default(TechGroup);
			TechCategory val4 = default(TechCategory);
			int num = default(int);
			if (CraftData.GetBuilderIndex(val, out val3, out val4, out num))
			{
				GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val3, val4, val);
			}
			GadgetExtensions.SetUnlock(Instance, val, 1).WithAnalysisTech(null, null, null);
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
			DeathrunCompat.AddSuitCrushDepthMethod(info.TechType, new float[2] { 1300f, 800f });
			info = Instance.Info;
			DeathrunCompat.AddNitrogenModifierMethod(info.TechType, new float[2] { 0.25f, 0.2f });
			Plugin.Log.LogDebug("Stabilized Enhanced Stillsuit registered");
		}
	}
}
