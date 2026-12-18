using HarmonyLib;

namespace DaftAppleGames.MoreAquariums;

/// <summary>
/// BaseDeconstructable.recipe is private in the real game assembly.
/// </summary>
internal static class BaseDeconstructableAccess
{
	private static readonly AccessTools.FieldRef<BaseDeconstructable, TechType> RecipeRef =
		AccessTools.FieldRefAccess<BaseDeconstructable, TechType>("recipe");

	public static TechType GetRecipe(BaseDeconstructable deconstructable) => RecipeRef(deconstructable);

	public static void SetRecipe(BaseDeconstructable deconstructable, TechType recipe) => RecipeRef(deconstructable) = recipe;
}
