using System.Collections.Generic;
using MoreModifiedItems.Patchers;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using UnityEngine;

namespace MoreModifiedItems.BasicEquipment;

internal static class UltraGlideSwimChargeFins
{
	internal static CustomPrefab Instance { get; set; }

	public static TechType TechType { get; private set; }

	internal static void CreateAndRegister()
	{
		Instance = new CustomPrefab("ugscfins", "Ultra Glide Swim Charge Fins", "Has the same speed increase as the Ultra Glide Fins, but also has the tool recharge ability of the Swim Charge Fins.", SpriteManager.Get(TechType.SwimChargeFins));
		PrefabInfo info = Instance.Info;
		info.WithSizeInInventory(new Vector2int(2, 3));
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Foots);
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.UltraGlideFins, 1),
				new Ingredient(TechType.SwimChargeFins, 1),
				new Ingredient(TechType.Lubricant, 2),
				new Ingredient(TechType.HydrochloricAcid, 1)
			}
		}).WithCraftingTime(5f).WithFabricatorType(CraftTree.Type.Workbench)
			.WithStepsToFabricatorTab("FinsMenu".Split('/'));
		TechGroup val = default(TechGroup);
		TechCategory val2 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(TechType.UltraGlideFins, out val, out val2, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryAfter(Instance, val, val2, TechType.UltraGlideFins);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.UltraGlideFins, 1).WithAnalysisTech(null, null, null);
		CloneTemplate gameObject = new CloneTemplate(Instance.Info, TechType.UltraGlideFins)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				obj.SetActive(false);
			}
		};
		Instance.SetGameObject(gameObject);
		Instance.Register();
		Dictionary<TechType, TechType> overrideMap = EquipmentPatcher.OverrideMap;
		info = Instance.Info;
		overrideMap.Add(info.TechType, TechType.UltraGlideFins);
		info = Instance.Info;
		TechType = info.TechType;
		Plugin.Log.LogInfo("Ultra Glide Swim Charge Fins registered");
	}
}
