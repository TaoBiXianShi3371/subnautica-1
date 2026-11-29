using System;
using HarmonyLib;

namespace EasyCraft
{
    /// <summary>Lets the mobile constructor craft with ingredients from nearby lockers.</summary>
    [HarmonyPatch(typeof(ConstructorInput), "Craft", new Type[] { typeof(TechType), typeof(float) })]
    internal class ConstructorInput_Craft_Patch
    {
        private static bool Prefix(ConstructorInput __instance, TechType techType, float duration)
        {
            if (!Main.ReflectionReady)
            {
                return true;
            }

            try
            {
                Main.ConstructorCraft(__instance, techType, duration);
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
