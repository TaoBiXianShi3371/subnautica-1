using System.Collections.Generic;
using HarmonyLib;
using UnityEngine;

namespace StealthModule;

[HarmonyPatch(typeof(Creature))]
internal class CreaturePatcher
{
    private static readonly List<string> violentActionNames = new List<string> { "Attack", "Aggressive", "Grab" };

    public static void Output(Creature creat, string message, float distance)
    {
        StealthModuleLogger component = Player.main.GetComponent<StealthModuleLogger>();
        component.Add(creat, message, distance);
    }

    public static StealthQuality CheckHasStealth()
    {
        StealthQuality result = StealthQuality.None;
        if (Player.main.currentMountedVehicle != null)
        {
            if (Player.main.currentMountedVehicle.GetComponent<StealthModule>() != null)
            {
                result = Player.main.currentMountedVehicle.GetComponent<StealthModule>().quality;
            }
        }
        else if (Player.main.currentSub != null && Player.main.currentSub.GetComponent<StealthModule>() != null)
        {
            result = Player.main.currentSub.GetComponent<StealthModule>().quality;
        }
        return result;
    }

    [HarmonyPostfix]
    [HarmonyPatch("ScheduledUpdate")]
    public static void CreatureScheduledUpdateHarmonyPostfix(Creature __instance)
    {
        if (CheckHasStealth() == StealthQuality.None)
        {
            return;
        }
        float num = Vector3.Distance(Player.main.transform.position, __instance.transform.position);
        if (MainPatcher.config.isDistanceIndicatorEnabled && num < 150f)
        {
            if (__instance.name.Contains("GhostLeviathan"))
            {
                Output(__instance, Language.main.Get("Ghost Leviathan") + ": ", num);
            }
            else if (__instance.name.Contains("ReaperLeviathan"))
            {
                Output(__instance, Language.main.Get("Reaper Leviathan") + ": ", num);
            }
            else if (__instance.name.Contains("SeaDragon"))
            {
                Output(__instance, Language.main.Get("Sea Dragon Leviathan") + ": ", num);
            }
            else if (__instance.name.ToLower().Contains("gulper"))
            {
                Output(__instance, Language.main.Get("Gulper") + ": ", num);
            }
            else if (__instance.name.ToLower().Contains("bloop"))
            {
                Output(__instance, Language.main.Get("Bloop") + ": ", num);
            }
            else if (__instance.name.ToLower().Contains("blaza"))
            {
                Output(__instance, Language.main.Get("Blaza") + ": ", num);
            }
            else if (__instance.name.ToLower().Contains("silence"))
            {
                Output(__instance, Language.main.Get("Silence") + ": ", num);
            }
            else if (__instance.name.ToLower().Contains("mrteeth"))
            {
                Output(__instance, Language.main.Get("MrTeeth") + ": ", num);
            }
        }
    }

    [HarmonyPostfix]
    [HarmonyPatch("ChooseBestAction")]
    public static void CreatureChooseBestActionPostfix(Creature __instance, ref CreatureAction __result)
    {
        if (__result == null || __instance == null)
        {
            return;
        }
        string text = __result.GetType().ToString();
        bool flag = true;
        foreach (string violentActionName in violentActionNames)
        {
            if (text.Contains(violentActionName))
            {
                flag = false;
                break;
            }
        }
        if (flag)
        {
            return;
        }
        LastTarget component = __instance.GetComponent<LastTarget>();
        if (component == null || component.target == null)
        {
            return;
        }
        StealthModule component2 = component.target.GetComponent<StealthModule>();
        if (component2 == null || component2.quality == StealthQuality.None)
        {
            return;
        }
        float maxRange = StealthModule.GetMaxRange(component2.quality);
        float num = Vector3.Distance(component.target.transform.position, __instance.transform.position);
        if (!(num < maxRange))
        {
            if (MainPatcher.config.isEffectLogging)
            {
                MainPatcher.logger.LogInfo("Creature " + __instance.name + " is replacing action " + text + " against target " + component.target.name + " with action SwimRandom");
            }
            __result = new SwimRandom();
        }
    }
}
