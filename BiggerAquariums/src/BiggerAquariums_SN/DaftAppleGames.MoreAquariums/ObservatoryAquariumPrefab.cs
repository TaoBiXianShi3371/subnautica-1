using Nautilus.Assets;
using Nautilus.Crafting;
using UnityEngine;

namespace DaftAppleGames.MoreAquariums;

public class ObservatoryAquariumPrefab : BaseAquariumPrefab
{
	private const string ClassId = "ObservatoryAquarium";

	private const string DisplayName = "Observatory Aquarium";

	private const string Description = "A prototype aquarium base piece built from an Observatory.";

	private const string ConfigurationPrefabAssetName = "ObservatoryAquariumPrefab.prefab";

	private const string IconAssetName = "ObservatoryAquariumIcon.png";

	private static readonly RecipeData Recipe = new RecipeData((Ingredient[])new Ingredient[2]
	{
		new Ingredient(TechType.Titanium, 2),
		new Ingredient(TechType.EnameledGlass, 2)
	});

	public static PrefabInfo PrefabInfo { get; private set; }

	public static void Register()
	{
		PrefabInfo = BaseAquariumPrefab.RegisterInternal("ObservatoryAquarium", "Observatory Aquarium", "A prototype aquarium base piece built from an Observatory.", "ObservatoryAquariumIcon.png", Recipe);
	}

	internal static void ConfigureCompletedBasePiece(GameObject basePieceGameObject)
	{
		BaseAquariumConfigurator.ConfigureFromAssetBundle(basePieceGameObject, "ObservatoryAquariumPrefab.prefab");
	}
}
