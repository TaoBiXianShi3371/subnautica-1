using System;
using System.Collections.Generic;
using HarmonyLib;

namespace EasyCraft
{
    /// <summary>Ingredient tooltip counts items in nearby lockers, not only in the inventory.</summary>
    [HarmonyPatch(typeof(TooltipFactory), "WriteIngredients", new Type[] { typeof(IList<Ingredient>), typeof(List<TooltipIcon>) })]
    internal class TooltipFactory_WriteIngredients_Patch
    {
        private static bool Prefix(IList<Ingredient> ingredients, List<TooltipIcon> icons)
        {
            if (!Main.ReflectionReady)
            {
                return true;
            }

            try
            {
                Main.WriteIngredients(ingredients, icons);
                return false;
            }
            catch (Exception ex)
            {
                QMod.Log.LogError(ex);
                return true;
            }
        }
    }
}
