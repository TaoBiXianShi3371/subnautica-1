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

internal class UltimateWarpChip
{
	public static TechType thisTechType;

	public static string AssetsFolder => Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "Assets");

	public static void Patch()
	{
		CustomPrefab prefab = new CustomPrefab("UltimateWarpChip", "Ultimate Warp Chip", "Allows for much faster short range teleportation with little cooldown", GetItemSprite());
		prefab.SetGameObject(new CloneTemplate(prefab.Info, TechType.MapRoomHUDChip));
		prefab.SetRecipe(GetBlueprintRecipe())
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		prefab.SetUnlock(TechType.HatchingEnzymes, 1)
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
				new Ingredient(TechType.PrecursorIonCrystal, 5),
				new Ingredient(TechType.PrecursorIonPowerCell, 1),
				new Ingredient(TechType.HatchingEnzymes, 1),
				new Ingredient(WarpChipItem.thisTechType, 1)
			}
		};
	}
}
