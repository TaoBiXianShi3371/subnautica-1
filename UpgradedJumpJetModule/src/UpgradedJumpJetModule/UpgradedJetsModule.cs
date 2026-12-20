using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Handlers;
using Nautilus.Utility;
using UnityEngine;

namespace UpgradedJumpJetModule;

internal static class UpgradedJetsModule
{
	private const string ClassId = "UpgradedJumpJetModule";

	public static TechType techType { get; private set; }

	public static void RegisterModule()
	{
		string pluginDir = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
		Sprite icon = ImageUtils.LoadSpriteFromFile(Path.Combine(pluginDir, "Assets", "upgradedJumpJets.png"));

		PrefabInfo info = PrefabInfo.WithTechType(
				ClassId,
				"Upgraded Prawn jump jet module",
				"With this upgrade module you can jump even more and your jet tank holds more energy! Effects stack: 1 module = the configured value, each extra module adds +20%, 6 modules = 2x the configured value (multiplier = 1 + 0.2 x (module count - 1)).",
				"English")
			.WithIcon(icon);
		techType = info.TechType;

		CustomPrefab prefab = new CustomPrefab(info);

		RecipeData recipe = new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.ExosuitJetUpgradeModule, 1),
				new Ingredient(TechType.Sulphur, 2),
				new Ingredient(TechType.Kyanite, 1),
				new Ingredient(TechType.Titanium, 2)
			}
		};

		prefab.SetRecipe(recipe)
			.WithFabricatorType(CraftTree.Type.Workbench)
			.WithCraftingTime(5f);

		CraftDataHandler.SetBackgroundType(techType, CraftData.BackgroundType.Normal);
		prefab.SetUnlock(TechType.Exosuit, 1);
		prefab.SetGameObject(new CloneTemplate(info, TechType.ExosuitJetUpgradeModule));
		prefab.SetEquipment(EquipmentType.ExosuitModule).WithQuickSlotType(QuickSlotType.Passive);
		prefab.Register();

		CraftDataHandler.RemoveFromGroup(TechGroup.Resources, TechCategory.BasicMaterials, techType);
		CraftDataHandler.AddToGroup(TechGroup.Workbench, TechCategory.Workbench, techType);
	}
}
