using HarmonyLib;
using UnityEngine;
using UpgradesLIB;

namespace AirBladderUpgrades;

[HarmonyPatch(typeof(AirBladder))]
public class AirBladderPatches
{
    [HarmonyPatch("Update")]
    [HarmonyPostfix]
    public static void Update_Postfix(AirBladder __instance)
    {
        if (__instance == null)
        {
            return;
        }
        ModdedUpgradeConsoleInput panel = UpgradeData.GetPanel(__instance);
        if (panel != null && GameInput.GetButtonDown(Plugin.OpenUpgradesButton))
        {
            panel.OpenPDA();
        }
    }

    [HarmonyPatch("UpdateInflateState")]
    [HarmonyPrefix]
    public static void UpdateInflateState_Prefix(AirBladder __instance)
    {
        if (__instance == null)
        {
            return;
        }
        if (!UpgradeData.StartingData.TryGetValue(__instance, out UpgradeData upgradeData))
        {
            upgradeData = new UpgradeData(GameAccess.OxygenCapacity(__instance), GameAccess.BuoyancyForce(__instance));
            UpgradeData.StartingData.Add(__instance, upgradeData);
        }
        if (UpgradeData.TryGetHighestUpgrade(__instance, out float capacityMultiplier, out float forceMultiplier, out bool isBleach))
        {
            GameAccess.BuoyancyForce(__instance) = upgradeData.ForceMultiplier * forceMultiplier;
            if (isBleach)
            {
                GameAccess.OxygenCapacity(__instance) = 0f;
                if (!upgradeData.BleachWarned)
                {
                    upgradeData.BleachWarned = true;
                    ErrorMessage.AddWarning(Localization.Get("The Air Bladder's ability to do work has been removed to protect you. And the environment"));
                }
            }
            else
            {
                GameAccess.OxygenCapacity(__instance) = upgradeData.CapacityMultiplier * capacityMultiplier;
                upgradeData.BleachWarned = false;
            }
        }
        if (GameAccess.Oxygen(__instance) > GameAccess.OxygenCapacity(__instance))
        {
            GameAccess.Oxygen(__instance) = GameAccess.OxygenCapacity(__instance);
        }
    }

    [HarmonyPatch("OnDestroy")]
    [HarmonyPostfix]
    public static void OnDestroy_Postfix(AirBladder __instance)
    {
        if (__instance == null)
        {
            return;
        }
        GameAccess.OxygenCapacity(__instance) = 5f;
        UpgradeData.Remove(__instance);
    }
}
