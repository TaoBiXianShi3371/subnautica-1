using HarmonyLib;
using UnityEngine;
using UpgradesLIB.Items.Equipment;

namespace UpgradesLIB;

[HarmonyPatch(typeof(GhostCrafter))]
public class GhostCrafterPatches
{
    [HarmonyPatch("OnHandHover")]
    [HarmonyPrefix]
    public static bool OnHandHover_Patches(GhostCrafter __instance, GUIHand hand)
    {
        if (!__instance.gameObject.TryGetComponent(out HandHeldFabricator handHeldFabricator))
        {
            return true;
        }
        handHeldFabricator.pickupable.OnHandHover(hand);
        return false;
    }

    [HarmonyPatch("OnHandClick")]
    [HarmonyPrefix]
    public static bool OnHandClick_Patches(GhostCrafter __instance, GUIHand hand)
    {
        if (!__instance.gameObject.TryGetComponent(out HandHeldFabricator handHeldFabricator))
        {
            return true;
        }
        handHeldFabricator.pickupable.OnHandClick(hand);
        return false;
    }
}
