using HarmonyLib;

namespace StealthModule;

[HarmonyPatch(typeof(Player))]
internal class PlayerPatcher
{
    [HarmonyPostfix]
    [HarmonyPatch("Start")]
    public static void PlayerStartHarmonyPostfix(Player __instance)
    {
        __instance.gameObject.AddComponent<StealthModuleLogger>();
    }
}
