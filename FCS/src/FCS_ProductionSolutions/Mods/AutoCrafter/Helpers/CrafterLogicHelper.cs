using System.Collections.Generic;
using QModManager.API;
using SMLHelper.V2.Crafting;
using SMLHelper.V2.Handlers;
#if SUBNAUTICA
using RecipeData = SMLHelper.V2.Crafting.TechData;
#endif
namespace FCS_ProductionSolutions.Mods.AutoCrafter.Helpers
{
    public static class CrafterLogicHelper
    {
        public static List<TechType> BlackList = new List<TechType>() { TechType.Titanium, TechType.Copper };

        public static bool IsItemUnlocked(TechType techType, bool useDefault = false)
        {
#if DEBUG
            QuickLogger.Debug($"Checking if {Language.main.Get(techType)} is unlocked");
#endif
            if (useDefault)
            {
                return CrafterLogic.IsCraftRecipeUnlocked(techType);
            }


            if (GameModeUtils.RequiresBlueprints())
            {
                // CraftData.techData / CraftData.TechData no longer exist; the recipe
                // data now comes solely from CraftDataHandler (same source the
                // UI-tweaks branch already used).
                RecipeData data = GetData(techType);
                int ingredientCount = data?.ingredientCount ?? 0;
                for (int i = 0; i < ingredientCount; i++)
                {
                    Ingredient ingredient = data.Ingredients[i];
                    if (!BlackList.Contains(techType) && !CrafterLogic.IsCraftRecipeUnlocked(ingredient.techType))
                    {
#if DEBUG
                        QuickLogger.Debug($"{Language.main.Get(ingredient.techType)} is locked");
#endif
                        return false;
                    }
                }
            }

#if DEBUG
            QuickLogger.Debug($"{Language.main.Get(techType)} is unlocked");
#endif
            return true;
        }

        internal static RecipeData GetData(TechType techType)
        {
            return CraftDataHandler.GetTechData(techType);
        }

        public static void Inc<T>(this Dictionary<T, int> dictionary, T key, int value = 1)
        {
            int num;
            dictionary.TryGetValue(key, out num);
            dictionary[key] = num + value;
        }
    }
}
