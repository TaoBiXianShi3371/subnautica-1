#if SUBNAUTICA
using DeExtinction.Mono;
using HarmonyLib;

namespace DeExtinction.Patches;

[HarmonyPatch(typeof(EscapePod))]
public static class EscapePodPatches
{
    [HarmonyPatch("Awake")]  // private on the real assembly; the body below is disabled upstream
    [HarmonyPostfix]
    public static void EscapePodAwakePatch(EscapePod __instance)
    {
        // __instance.gameObject.AddComponent<SpawnDragonfliesAroundEscapePod>();
    }
}
#endif