using HarmonyLib;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// PingInstance.Start() is where a restored ping registers itself with the ping
    /// manager (and where the HUD therefore reads its icon and label). Applying the
    /// FCS type/label right after that is the only moment that is guaranteed to
    /// happen, no matter if the owning device's own Start coroutine ever completes.
    /// </summary>
    [HarmonyPatch(typeof(PingInstance), "Start")]
    internal static class PingInstance_Start_Patch
    {
        private static void Postfix(PingInstance __instance)
        {
            FcsPingRepair.TryApply(__instance, true);
        }
    }
}
