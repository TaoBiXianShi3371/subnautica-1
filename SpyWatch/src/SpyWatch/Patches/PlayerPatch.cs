using HarmonyLib;

namespace SpyWatch.Patches;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatch
{
    [HarmonyPatch("Awake")]
    public static void Postfix(Player __instance)
    {
        if (__instance != null)
        {
            Radical.EnsureComponent<SpyWatchMono>(__instance.gameObject);
        }
    }

    [HarmonyPatch("CanBeAttacked")]
    public static bool Prefix(Player __instance, ref bool __result)
    {
        if (__instance != null
            && SpyWatchMono.itemIcon != null
            && SpyWatchMono.itemIcon.active
            && QMod.CloakMaterial != null
            && __instance.GetComponent<SpyWatchMono>() != null)
        {
            __result = false;
            return false;
        }
        return true;
    }
}
