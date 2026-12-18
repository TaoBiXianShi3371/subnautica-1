using HarmonyLib;
using UnityEngine;

namespace TechPistol.Patches;

[HarmonyPatch(typeof(Vehicle), "OnPilotModeEnd")]
public static class Vehicle_OnPilotModeEnd_Patches
{
    [HarmonyPostfix]
    public static void Postfix()
    {
        if (Player.main != null)
        {
            Player.main.transform.localScale = Vector3.one;
        }
    }
}
