using System;
using HarmonyLib;

namespace EasyCraft
{
    /// <summary>Takes over building so missing materials may be pulled from lockers or crafted.</summary>
    [HarmonyPatch(typeof(Constructable), "Construct", new Type[] { })]
    internal class Constructable_Construct_Patch
    {
        private static bool Prefix(Constructable __instance, ref bool __result)
        {
            // This runs every frame while something is being built. Any failure here must fall back to
            // the vanilla method, otherwise the building would never finish.
            if (!Main.ReflectionReady)
            {
                return true;
            }

            try
            {
                __result = Main.Construct(__instance);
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
