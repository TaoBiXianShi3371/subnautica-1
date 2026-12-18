using HarmonyLib;
using UnityEngine;

namespace TechPistol.Patches;

[HarmonyPatch(typeof(Vehicle), "OnPilotModeBegin")]
public static class Vehicle_OnPilotModeBegin_Patches
{
    [HarmonyPostfix]
    public static void Postfix(Vehicle __instance)
    {
        if (Player.main == null)
        {
            return;
        }

        Vector3 scale = __instance.transform.localScale;
        if (scale.x < Vector3.one.x || scale.y < Vector3.one.y || scale.z < Vector3.one.z)
        {
            Player.main.gameObject.transform.localScale = scale;
        }
    }
}
