using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;
using UnityEngine;

namespace WarpChip;

internal class WarpChipItem
{
	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("WarpChip", "Warp Chip", "Allows short range teleportation", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.MapRoomHUDChip));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		// Upstream bound the analysis-tech entry to (TechType)4242 = PrecursorPrisonIonGenerator;
		// the actual scan unlock is granted by PDAScannerUnlockPatch when a Warper is analyzed.
		prefab.SetUnlock(TechType.PrecursorPrisonIonGenerator, 1)
			.WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Chip);
		prefab.Register();
		thisTechType = prefab.Info.TechType;
	}

	public static Sprite GetItemSprite()
	{
		return ImageUtils.LoadSpriteFromFile(Path.Combine(AssetsFolder, "WarpChipIcon.png"), TextureFormat.BC7);
	}

	public static RecipeData GetBlueprintRecipe()
	{
		return new RecipeData
		{
			craftAmount = 1,
			Ingredients = new List<Ingredient>
			{
				new Ingredient(TechType.PrecursorIonCrystal, 2),
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.PrecursorIonBattery, 1)
			}
		};
	}
}
