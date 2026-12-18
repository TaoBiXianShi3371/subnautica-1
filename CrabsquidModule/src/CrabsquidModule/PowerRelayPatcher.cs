using System.Collections;
using System.Linq;
using HarmonyLib;
using UWE;
using UnityEngine;
using VehicleFramework.Extensions;

namespace CrabsquidModule;

[HarmonyPatch(typeof(PowerRelay))]
public static class PowerRelayPatcher
{
    public static float energyCost = 5f;

    private static bool mutex = false;

    [HarmonyPrefix]
    [HarmonyPatch("DisableElectronicsForTime")]
    public static bool DisableElectronicsForTimePrefix(PowerRelay __instance)
    {
        SubRoot component = __instance.GetComponent<SubRoot>();
        if (component == null
            || Player.main == null
            || !Player.main.IsInCyclops()
            || Player.main.currentSub != component
            || !component.GetCurrentUpgrades().Any(x => x != null && x.Contains("CrabsquidModule")))
        {
            return true;
        }

        CoroutineHost.StartCoroutine(MaybeConsumeEnergy(__instance));
        return false;
    }

    public static IEnumerator MaybeConsumeEnergy(PowerRelay eint)
    {
        if (!mutex)
        {
            mutex = true;
            PowerSystem.ConsumeEnergy(eint, energyCost, out _);
            yield return new WaitForSeconds(1f);
            mutex = false;
        }
    }
}
