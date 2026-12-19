using Nautilus.Assets;
using Nautilus.Assets.Gadgets;
using Nautilus.Assets.PrefabTemplates;
using Nautilus.Crafting;

namespace SeaStraw.Items;

public class RefillerChipPrefab
{
	public static PrefabInfo Info { get; } = PrefabInfo
		.WithTechType("refillerchip", "Refiller Chip", "Automatically fills every SeaStraw in your inventory.")
		.WithIcon(SpriteManager.Get(TechType.ComputerChip));

	public static void Register()
	{
		CustomPrefab prefab = new CustomPrefab(Info);
		CloneTemplate gameObject = new CloneTemplate(Info, TechType.MapRoomHUDChip);
		prefab.SetRecipe(new RecipeData
		{
			craftAmount = 1,
			Ingredients =
			{
				new Ingredient(TechType.ComputerChip, 1),
				new Ingredient(TechType.AdvancedWiringKit, 1),
				new Ingredient(TechType.Titanium, 3),
				new Ingredient(TechType.Gold, 3)
			}
		}).WithStepsToFabricatorTab("Personal", "Equipment").WithFabricatorType(CraftTree.Type.Fabricator)
			.WithCraftingTime(1.1f);
		prefab.SetUnlock(TechType.ComputerChip, 1).WithPdaGroupCategory(TechGroup.Personal, TechCategory.Equipment);
		prefab.SetEquipment(EquipmentType.Chip);
		prefab.SetGameObject(gameObject);
		prefab.Register();
	}
}
