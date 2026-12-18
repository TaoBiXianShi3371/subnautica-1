using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;
using Nautilus.Utility;

namespace Night_Vision_Update;

public class NightVisionChip
{
	public static PrefabInfo Info { get; private set; }

	static NightVisionChip()
	{
		Info = PrefabInfo.WithTechType(
				"NightVisionChip",
				"Night Vision HUD",
				"Adds night vision capabilities to your scuba HUD.")
			.WithIcon(ImageUtils.LoadSpriteFromFile(NightVisionChipMain.AssetsFolder + "/NightVisionChip.png"));
	}

	public static void Register()
	{
		var prefab = new CustomPrefab(Info);
		prefab.SetGameObject(new CloneTemplate(Info, TechType.Compass));
		prefab.SetRecipe(new RecipeData
			{
				craftAmount = 1,
				Ingredients =
				{
					new Ingredient(TechType.AdvancedWiringKit, 1),
					new Ingredient(TechType.Magnetite, 1)
				}
			})
			.WithFabricatorType(CraftTree.Type.Fabricator)
			.WithStepsToFabricatorTab("Personal", "Equipment");
		prefab.SetEquipment(EquipmentType.Chip);
		prefab.SetPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.Register();
	}
}
