using HarmonyLib;
using UnityEngine;

namespace TechPistol.Patches;

[HarmonyPatch(typeof(SubRoot), "OnPlayerEntered")]
public static class SubRoot_OnPlayerEntered_Patches
{
    [HarmonyPostfix]
    public static void Postfix(SubRoot __instance)
    {
        if (Player.main == null)
        {
            return;
        }

        GameObject entityRoot = UWE.Utils.GetEntityRoot(__instance.gameObject);
        if (entityRoot == null)
        {
            return;
        }

        Vector3 scale = entityRoot.transform.localScale;
        if (scale.x < Vector3.one.x || scale.y < Vector3.one.y || scale.z < Vector3.one.z)
        {
            Player.main.gameObject.transform.localScale = scale;
        }
    }
}
