using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace SlotExtender.Patches
{
    /// <summary>Two extra chip sockets on the player doll.</summary>
    [HarmonyPatch(typeof(Inventory), "UnlockDefaultEquipmentSlots")]
    internal static class InventoryChipSlotsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Inventory __instance)
        {
            if (__instance == null || __instance.equipment == null)
            {
                return;
            }

            __instance.equipment.AddSlots(SlotHelper.ChipExtraSlotIds);
        }
    }

    /// <summary>Extra sockets on the Cyclops upgrade console.</summary>
    [HarmonyPatch(typeof(UpgradeConsole), "UnlockDefaultModuleSlots")]
    internal static class UpgradeConsoleSlotsPatch
    {
        [HarmonyPostfix]
        private static void Postfix(UpgradeConsole __instance)
        {
            if (!SlotConfig.CyclopsExtraSlots || __instance == null || __instance.modules == null)
            {
                return;
            }

            __instance.modules.AddSlots(SlotHelper.CyclopsExtraSlotIds);
        }
    }

    /// <summary>Attach the hotkey controller to every vehicle.</summary>
    [HarmonyPatch(typeof(SeaMoth), "Start")]
    internal static class SeaMothControlPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SeaMoth __instance)
        {
            Ensure(__instance.gameObject);
        }

        internal static void Ensure(GameObject target)
        {
            if (target != null && target.GetComponent<VehicleControl>() == null)
            {
                target.AddComponent<VehicleControl>();
            }
        }
    }

    [HarmonyPatch(typeof(Exosuit), "Awake")]
    internal static class ExosuitControlPatch
    {
        [HarmonyPostfix]
        private static void Postfix(Exosuit __instance)
        {
            SeaMothControlPatch.Ensure(__instance.gameObject);
        }
    }

    [HarmonyPatch(typeof(DevConsole), "SetState")]
    internal static class DevConsoleStatePatch
    {
        [HarmonyPrefix]
        private static void Prefix(bool value)
        {
            DevConsoleState.Active = value;
        }
    }
}
