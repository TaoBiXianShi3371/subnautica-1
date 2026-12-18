using Nautilus.Assets;
using Nautilus.Crafting;

namespace DaftAppleGames.MoreAquariums;

public class SphericalAquariumPrefab : AquariumPrefab
{
	private const string ClassId = "SphericalAquarium";

	private const string DisplayName = "Spherical Aquarium";

	private const string Description = "A spherical aquarium with capacity for 16 fish.";

	private const string IconAssetName = "SphericalAquariumIcon.png";

	private const string PrefabAssetName = "SphericalAquariumPrefab.prefab";

	private static readonly RecipeData Recipe = new RecipeData((Ingredient[])new Ingredient[3]
	{
		new Ingredient(TechType.Titanium, 2),
		new Ingredient(TechType.CopperWire, 1),
		new Ingredient(TechType.Glass, 5)
	});

	public static PrefabInfo PrefabInfo { get; private set; }

	public static void Register()
	{
		PrefabInfo = AquariumPrefab.RegisterInternal("SphericalAquarium", "Spherical Aquarium", "A spherical aquarium with capacity for 16 fish.", "SphericalAquariumIcon.png", "SphericalAquariumPrefab.prefab", Recipe);
	}
}
