using HarmonyLib;
using System;
using System.Collections.Generic;

namespace Tobey.SnapBuilder.Patches;
internal static class ConstructablePatch
{
    public static Dictionary<Constructable, Tuple<float, float>> constructableDistances = new();

    [HarmonyPatch(typeof(Constructable), nameof(Constructable.Awake))]
    [HarmonyPostfix, HarmonyWrapSafe]
    public static void Awake_Postfix(Constructable __instance)
    {
        if (!constructableDistances.ContainsKey(__instance))
        {
            constructableDistances.Add(__instance, new(__instance.placeDefaultDistance, __instance.placeMaxDistance));
            BuildRange.Apply(__instance);
        }
    }

    [HarmonyPatch(typeof(Constructable), "OnDestroy")]
    [HarmonyPrefix, HarmonyWrapSafe]
    public static void OnDestroy_Prefix(Constructable __instance)
    {
        if (constructableDistances.ContainsKey(__instance))
        {
            constructableDistances.Remove(__instance);
        }
    }
}
