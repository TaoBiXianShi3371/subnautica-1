using System.Linq;
using Nautilus.Crafting;

namespace DrillTool;

public static class LogDeathrunSets
{
    public static void EditFragmentsToScan(TechType techType, int fragmentCount)
    {
        Plugin.Logger.LogInfo($"Setting fragments required for {techType}: {fragmentCount}");
    }

    public static void SetRecipeData(TechType techType, RecipeData recipeData)
    {
        if (recipeData != null)
        {
            string arg = string.Join(", ", recipeData.Ingredients.Select(IngredientToString));
            Plugin.Logger.LogInfo($"Setting recipe for {techType}: {arg}");
        }
        else
        {
            Plugin.Logger.LogInfo($"Setting recipe for {techType}: <RecipeData NULL>");
        }
    }

    private static string IngredientToString(Ingredient ing)
    {
        if (ing == null)
        {
            return "NULL";
        }

        return $"{ing.amount} {ing.techType}";
    }
}
