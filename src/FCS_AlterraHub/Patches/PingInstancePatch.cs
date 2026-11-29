using HarmonyLib;
using UnityEngine;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// A ping whose "origin" transform was not restored (old save data, a device
    /// destroyed while its ping survived, ...) makes PingInstance.GetPosition
    /// throw a NullReferenceException from uGUI_Pings.UpdatePings on every frame.
    /// That flooded the log with 100k+ stack traces per session. Fall back to the
    /// component's own transform instead of letting the exception escape.
    /// </summary>
    [HarmonyPatch(typeof(PingInstance), nameof(PingInstance.GetPosition))]
    internal static class PingInstance_GetPosition_Patch
    {
        [HarmonyPrefix]
        private static bool Prefix(PingInstance __instance, ref Vector3 __result)
        {
            if (__instance == null)
            {
                __result = Vector3.zero;
                return false;
            }

            if (__instance.origin != null) return true;

            __result = __instance.transform != null ? __instance.transform.position : Vector3.zero;
            return false;
        }
    }
}
