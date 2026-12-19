using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using BepInEx.Bootstrap;
using HarmonyLib;
using UnityEngine;

namespace UpgradesLIB;

[HarmonyPatch]
public class ClosestFabricatorsPatches
{
    public static MethodBase TargetMethod()
    {
        Type type = AccessTools.TypeByName("EasyCraft.ClosestFabricators");
        return AccessTools.Method(type, "Find", (Type[])null, (Type[])null);
    }

    public static bool Prepare(MethodBase original)
    {
        return Chainloader.PluginInfos.ContainsKey("sn.easycraft.mod");
    }

    public static GhostCrafter[] PostFix(GhostCrafter[] returnedValues)
    {
        List<GhostCrafter> list = returnedValues != null ? returnedValues.ToList() : new List<GhostCrafter>();
        if (Player.main != null)
        {
            list.AddRange(Player.main.GetComponentsInChildren<GhostCrafter>());
        }
        return list.ToArray();
    }

    [HarmonyPostfix]
    public static void Postfix(ref GhostCrafter[] __result)
    {
        __result = PostFix(__result);
    }
}
