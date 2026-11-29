using System;
using System.Text;
using HarmonyLib;
using UnityEngine;

/// <summary>
/// Nautilus' TooltipPatcher appends the owning assembly name (FCS_AlterraHub)
/// directly to the tooltip StringBuilder, bypassing the language system. Patch
/// the vanilla tooltip builders and substitute the caption from the external
/// language files. No Chinese literal lives in this source.
/// </summary>
internal static class FcsTooltipLocalizer
{
    public static void Replace(StringBuilder sb)
    {
        if (sb == null) return;
        try
        {
            string label = FcsLocalization.Localize("FCS_AlterraHub");
            if (string.Equals(label, "FCS_AlterraHub", StringComparison.Ordinal)) return;

            if (sb.ToString().IndexOf("FCS_AlterraHub", StringComparison.Ordinal) >= 0)
            {
                sb.Replace("FCS_AlterraHub", label);
            }

            // Nautilus writes the caption once from ItemCommons and once from
            // BuildTech / CraftRecipe (TechTypePostfix), both into the same
            // builder. Collapse an identical pair if the prefix guard below ever
            // misses one.
            string caption = "\n<size=23><color=#00ffffff>" + label + "</color></size>";
            while (sb.ToString().IndexOf(caption + caption, StringComparison.Ordinal) >= 0)
            {
                sb.Replace(caption + caption, caption);
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Tooltip caption localization failed: " + ex.Message);
        }
    }
}

[HarmonyPatch(typeof(TooltipFactory), "BuildTech",
    new Type[] { typeof(TechType), typeof(bool), typeof(TooltipData) })]
internal static class FcsTooltipBuildTechPatch
{
    private static void Postfix(TooltipData data)
    {
        if (data != null) FcsTooltipLocalizer.Replace(data.prefix);
    }
}

[HarmonyPatch(typeof(TooltipFactory), "ItemCommons",
    new Type[] { typeof(StringBuilder), typeof(TechType), typeof(GameObject) })]
internal static class FcsTooltipItemCommonsPatch
{
    private static void Postfix(StringBuilder sb)
    {
        FcsTooltipLocalizer.Replace(sb);
    }
}

/// <summary>
/// Nautilus writes the owning assembly name into every modded item's tooltip
/// through this internal helper, bypassing the language system entirely.
/// Intercept it and emit the caption from the external dictionary instead.
/// Assemblies without a translation fall through to the original behaviour,
/// so other mods are unaffected.
/// </summary>
[HarmonyPatch]
internal static class FcsNautilusModNamePatch
{
    private static System.Reflection.MethodBase TargetMethod()
    {
        foreach (var asm in AppDomain.CurrentDomain.GetAssemblies())
        {
            var type = asm.GetType("Nautilus.Patchers.TooltipPatcher");
            if (type == null) continue;
            var method = type.GetMethod("WriteModNameFromAssembly",
                System.Reflection.BindingFlags.Static |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.NonPublic);
            if (method != null) return method;
        }
        return null;
    }

    private static bool Prefix(StringBuilder sb, System.Reflection.Assembly assembly)
    {
        if (sb == null || assembly == null) return true;
        try
        {
            string name = assembly.GetName().Name;
            string label = FcsLocalization.Localize(name);
            if (string.Equals(label, name, StringComparison.Ordinal)) return true;

            // TooltipFactory builds the prefix through ItemCommons (caption #1),
            // then Nautilus' TechTypePostfix appends the same caption again for
            // BuildTech/CraftRecipe. Both write the same StringBuilder, so the
            // second call used to render as a duplicated line.
            if (sb.ToString().IndexOf(label, StringComparison.Ordinal) >= 0) return false;

            sb.AppendFormat("\n<size=23><color=#00ffffff>{0}</color></size>", label);
            return false;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Mod name caption failed: " + ex.Message);
            return true;
        }
    }
}
