using Nautilus.Assets;
using Nautilus.Crafting;

namespace DaftAppleGames.MoreAquariums;

public class DoubleAquariumPrefab : AquariumPrefab
{
	private const string ClassId = "DoubleAquarium";

	private const string DisplayName = "Double Aquarium";

	private const string Description = "A double-sized aquarium for use in long rooms.";

	private const string IconAssetName = "DoubleAquariumIcon.png";

	private const string PrefabAssetName = "DoubleAquariumPrefab.prefab";

	private static readonly RecipeData Recipe = new RecipeData((Ingredient[])new Ingredient[3]
	{
		new Ingredient(TechType.Titanium, 2),
		new Ingredient(TechType.CopperWire, 1),
		new Ingredient(TechType.Glass, 4)
	});

	public static PrefabInfo PrefabInfo { get; private set; }

	public static void Register()
	{
		PrefabInfo = AquariumPrefab.RegisterInternal("DoubleAquarium", "Double Aquarium", "A double-sized aquarium for use in long rooms.", "DoubleAquariumIcon.png", "DoubleAquariumPrefab.prefab", Recipe);
	}
}
