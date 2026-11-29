using System;
using FCSCommon.Utilities;
using HarmonyLib;
using UnityEngine;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// PowerRelay.Start() instantiates the power-system preview prefab, which is
    /// configured on the vanilla prefabs but is null on every PowerRelay that a
    /// mod adds with AddComponent (all FCS generators). The missing reference
    /// threw ArgumentException inside Start, aborting the rest of the method -
    /// UpdatePowerState never ran, so the device produced no power at all.
    /// Copy the reference from the warmed solar panel relay, and fall back to an
    /// empty preview object so the method can never fail again.
    /// </summary>
    [HarmonyPatch(typeof(PowerRelay), "Start")]
    internal static class PowerRelay_Start_Patch
    {
        private static void Prefix(PowerRelay __instance)
        {
            try
            {
                if (__instance.powerSystemPreviewPrefab != null) return;

                GameObject donor = FcsPrefabWarmup.TryGet(TechType.SolarPanel);
                PowerRelay donorRelay = donor != null ? donor.GetComponent<PowerRelay>() : null;
                if (donorRelay != null && donorRelay.powerSystemPreviewPrefab != null)
                {
                    __instance.powerSystemPreviewPrefab = donorRelay.powerSystemPreviewPrefab;
                    return;
                }

                var stub = new GameObject("FCS_PowerPreview");
                stub.SetActive(false);
                __instance.powerSystemPreviewPrefab = stub;
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] PowerRelay preview patch failed: " + ex.Message);
            }
        }
    }
}
