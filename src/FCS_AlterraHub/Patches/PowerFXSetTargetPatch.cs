using HarmonyLib;
using UnityEngine;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// PowerFX.SetTarget instantiates vfxPrefab without a null check. FCS
    /// generators copy that reference from the vanilla solar panel, which is
    /// not always available (async prefab database), so the effect can be null
    /// and every connection attempt threw. Skipping the visual keeps the
    /// electrical connection working.
    /// </summary>
    [HarmonyPatch(typeof(PowerFX), "SetTarget")]
    internal static class PowerFX_SetTarget_Patch
    {
        private static bool Prefix(PowerFX __instance, GameObject targetObj)
        {
            return __instance.vfxPrefab != null;
        }
    }
}
