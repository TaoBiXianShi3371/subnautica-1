using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace MoreModifiedItems.BasicEquipment;

internal static class ScubaManifold
{
	private static Texture2D SpriteTexture { get; } = ImageUtils.LoadTextureFromFile(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + "/Assets/ScubaManifold.png", (TextureFormat)25);


	internal static CustomPrefab Instance { get; private set; }

	internal static void CreateAndRegister()
	{
		PrefabInfo val = PrefabInfo.WithTechType("ScubaManifold", "Scuba Manifold", "Combines the oxygen supply of all carried tanks", "English", false, (Assembly)null);
		if (SpriteTexture != null)
		{
			val.WithIcon(ImageUtils.LoadSpriteFromTexture(SpriteTexture));
		}
		val.WithSizeInInventory(new Vector2int(3, 2));
		Instance = new CustomPrefab(val);
		TechGroup val2 = default(TechGroup);
		TechCategory val3 = default(TechCategory);
		int num = default(int);
		if (CraftData.GetBuilderIndex(TechType.Tank, out val2, out val3, out num))
		{
			GadgetExtensions.SetPdaGroupCategoryBefore(Instance, val2, val3, TechType.Tank);
		}
		else
		{
			GadgetExtensions.SetPdaGroupCategory(Instance, TechGroup.Personal, TechCategory.Equipment);
		}
		GadgetExtensions.SetUnlock(Instance, TechType.Rebreather, 1).WithAnalysisTech(null, null, null);
		GadgetExtensions.SetRecipe(Instance, new RecipeData
		{
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.Silicone, 1),
				new Ingredient(TechType.Titanium, 3),
				new Ingredient(TechType.Lubricant, 2)
			},
			craftAmount = 1
		}).WithStepsToFabricatorTab("Personal/Equipment".Split('/')).WithFabricatorType(CraftTree.Type.Fabricator)
			.WithCraftingTime(5f);
		GadgetExtensions.SetEquipment(Instance, EquipmentType.Tank).WithQuickSlotType(QuickSlotType.Passive);
		CloneTemplate gameObject = new CloneTemplate(val, TechType.Tank)
		{
			ModifyPrefab = delegate(GameObject obj)
			{
				Object.DestroyImmediate(obj.GetComponent<Oxygen>());
				obj.SetActive(false);
			}
		};
		Instance.SetGameObject(gameObject);
		Instance.Register();
		Plugin.Log.LogInfo("Scuba Manifold registered");
	}
}
