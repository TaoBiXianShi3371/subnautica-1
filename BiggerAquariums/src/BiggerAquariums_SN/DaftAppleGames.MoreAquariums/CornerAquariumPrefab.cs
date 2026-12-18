using Nautilus.Assets;
using Nautilus.Crafting;

namespace DaftAppleGames.MoreAquariums;

public class CornerAquariumPrefab : AquariumPrefab
{
	private const string ClassId = "CornerAquarium";

	private const string DisplayName = "Corner Aquarium";

	private const string Description = "A double-sized, corner aquarium.";

	private const string IconAssetName = "CornerAquariumIcon.png";

	private const string PrefabAssetName = "CornerAquariumPrefab.prefab";

	private static readonly RecipeData Recipe = new RecipeData((Ingredient[])new Ingredient[3]
	{
		new Ingredient(TechType.Titanium, 2),
		new Ingredient(TechType.CopperWire, 1),
		new Ingredient(TechType.Glass, 5)
	});

	public static PrefabInfo PrefabInfo { get; private set; }

	public static void Register()
	{
		PrefabInfo = AquariumPrefab.RegisterInternal("CornerAquarium", "Corner Aquarium", "A double-sized, corner aquarium.", "CornerAquariumIcon.png", "CornerAquariumPrefab.prefab", Recipe);
	}
}
