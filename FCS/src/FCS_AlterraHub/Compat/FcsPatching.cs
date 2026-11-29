using System;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

/// <summary>
/// Harmony's PatchAll aborts the whole assembly on the first invalid target.
/// Several FCS patches target methods removed by the current game build, which
/// used to prevent Player.Awake / Player.Update (F2 hotkey and FCS PDA creation)
/// from ever being patched. Apply patch classes one by one instead.
/// </summary>
public static class FcsPatching
{
    public static Harmony PatchAllSafely(Assembly assembly, string id)
    {
        var harmony = new Harmony(id);
        Type[] types;
        try
        {
            types = assembly.GetTypes();
        }
        catch (ReflectionTypeLoadException ex)
        {
            types = ex.Types.Where(t => t != null).ToArray();
        }

        int applied = 0;
        int skipped = 0;
        var appliedNames = new System.Collections.Generic.List<string>();
        foreach (Type type in types)
        {
            bool isPatchClass = type.GetCustomAttributes(typeof(HarmonyPatch), true).Length > 0;
            if (!isPatchClass)
            {
                isPatchClass = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic |
                                               BindingFlags.Static | BindingFlags.Instance |
                                               BindingFlags.DeclaredOnly)
                    .Any(m => m.GetCustomAttributes(typeof(HarmonyPrefix), true).Length > 0 ||
                              m.GetCustomAttributes(typeof(HarmonyPostfix), true).Length > 0 ||
                              m.GetCustomAttributes(typeof(HarmonyTranspiler), true).Length > 0 ||
                              m.GetCustomAttributes(typeof(HarmonyFinalizer), true).Length > 0 ||
                              m.GetCustomAttributes(typeof(HarmonyPatch), true).Length > 0);
            }
            if (!isPatchClass) continue;

            try
            {
                harmony.CreateClassProcessor(type)?.Patch();
                applied++;
                appliedNames.Add(type.Name);
            }
            catch (Exception ex)
            {
                skipped++;
                UnityEngine.Debug.LogWarning($"[FCS] Skipped Harmony patch {type.FullName}: {ex.Message}");
            }
        }

        UnityEngine.Debug.Log($"[FCS] Harmony patches: {applied} applied, {skipped} skipped ({id})");
        UnityEngine.Debug.Log("[FCS] Patched classes: " + string.Join(", ", appliedNames));
        return harmony;
    }
}
