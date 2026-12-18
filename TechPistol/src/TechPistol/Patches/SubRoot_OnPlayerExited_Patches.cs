using HarmonyLib;
using UnityEngine;

namespace TechPistol.Patches;

[HarmonyPatch(typeof(SubRoot), "OnPlayerExited")]
public static class SubRoot_OnPlayerExited_Patches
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
