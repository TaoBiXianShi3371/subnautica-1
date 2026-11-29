using System;
using HarmonyLib;

namespace EasyCraft
{
    /// <summary>Fabricator crafting with ingredients from nearby lockers plus automatic sub-crafts.</summary>
    [HarmonyPatch(typeof(GhostCrafter), "Craft", new Type[] { typeof(TechType), typeof(float) })]
    internal class GhostCrafter_Craft_Patch
    {
        private static bool Prefix(GhostCrafter __instance, TechType techType, float duration)
        {
            // Trees we do not auto-craft for (constructor, centrifuge, rocket) keep vanilla behaviour.
            if (!Main.ReflectionReady || !Main.IsAutoCraftTree(__instance.craftTree))
            {
                return true;
            }

            try
            {
                Main.GhostCraft(__instance, techType, duration);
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
