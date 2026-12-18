using System.Collections;
using System.Linq;
using HarmonyLib;
using UWE;
using UnityEngine;
using VehicleFramework.Extensions;

namespace CrabsquidModule;

[HarmonyPatch(typeof(EnergyInterface))]
public static class EnergyInterfacePatcher
{
    public static float energyCost = 5f;

    private static bool mutex = false;

    [HarmonyPrefix]
    [HarmonyPatch("DisableElectronicsForTime")]
    public static bool DisableElectronicsForTimePrefix(EnergyInterface __instance)
    {
        Vehicle component = __instance.GetComponent<Vehicle>();
        if (component == null
            || Player.main == null
            || Player.main.currentMountedVehicle != component
            || !component.GetCurrentUpgrades().Any(x => x != null && x.Contains("CrabsquidModule")))
        {
            return true;
        }

        CoroutineHost.StartCoroutine(MaybeConsumeEnergy(__instance));
        return false;
    }

    public static IEnumerator MaybeConsumeEnergy(EnergyInterface eint)
    {
        if (!mutex)
        {
            mutex = true;
            eint.ConsumeEnergy(energyCost);
            yield return new WaitForSeconds(1f);
            mutex = false;
        }
    }
}
