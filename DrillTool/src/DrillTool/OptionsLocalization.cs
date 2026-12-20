using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace DrillTool;

// Nautilus builds the options screen from the Config attributes. Labels and tooltips resolve their
// LanguageIds through Language.main, but the section heading is passed through with the Menu name
// verbatim, so "Drill Tool" is translated here. Nautilus (1.0.0-pre.57) also leaves the tooltip
// parameter empty for [Toggle] and for [Slider] that only sets TooltipLanguageId, so the label/tooltip
// prefixes fill in the language key for the standard MenuTooltip as a fallback. Only strings present
// in our language files change and every patch keeps the original English text if anything fails.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
    // Must run before Nautilus' own collapsible-heading prefix (default priority), which consumes the label.
    [HarmonyPrefix]
    [HarmonyPriority(Priority.High)]
    private static void Prefix(ref string label)
    {
        try
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            label = Localization.Translate(label);
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("AddHeading localization failed: " + ex.Message);
        }
    }
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
internal static class AddToggleOption_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label, ref string tooltip)
    {
        try
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            OptionTextLocalizer.Localize(ref label, ref tooltip);
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("AddToggleOption localization failed: " + ex.Message);
        }
    }
}

// AddSliderOption has two overloads; name the full 11-parameter signature so Harmony picks the right one.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
    new[] { typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
            typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string) })]
internal static class AddSliderOption_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label, ref string tooltip)
    {
        try
        {
            if (string.IsNullOrEmpty(label))
            {
                return;
            }

            OptionTextLocalizer.Localize(ref label, ref tooltip);
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("AddSliderOption localization failed: " + ex.Message);
        }
    }
}

[HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignTooltip))]
internal static class AssignTooltip_Localize
{
    [HarmonyPostfix]
    private static void Postfix(GameObject instance, string value)
    {
        try
        {
            if (instance == null || string.IsNullOrEmpty(value))
            {
                return;
            }

            string translated = Localization.Translate(value);
            if (ReferenceEquals(translated, value))
            {
                return;
            }

            MenuTooltip tip = instance.GetComponentInChildren<MenuTooltip>();
            if (tip != null)
            {
                tip.key = translated;
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("AssignTooltip localization failed: " + ex.Message);
        }
    }
}

internal static class OptionTextLocalizer
{
    private static readonly string[][] Options =
    {
        new[] { "DrillToolEnergyCost", "DrillTool.EnergyCostLabel", "DrillTool.EnergyCostTooltip" },
        new[] { "DrillToolHitInterval", "DrillTool.HitIntervalLabel", "DrillTool.HitIntervalTooltip" },
        new[] { "DrillToolCreatureDamage", "DrillTool.CreatureDamageLabel", "DrillTool.CreatureDamageTooltip" },
        new[] { "DrillToolAutoCollect", "DrillTool.AutoCollectLabel", "DrillTool.AutoCollectTooltip" }
    };

    public static void Localize(ref string label, ref string tooltip)
    {
        string labelKey = FindLabelKey(label);
        if (labelKey == null)
        {
            label = Localization.Translate(label);
            if (!string.IsNullOrEmpty(tooltip))
            {
                tooltip = Localization.Translate(tooltip);
            }

            return;
        }

        label = Localization.Translate(labelKey);
        tooltip = string.IsNullOrEmpty(tooltip) ? FindTooltipKey(labelKey) : Localization.Translate(tooltip);
    }

    private static string FindLabelKey(string label)
    {
        foreach (string[] option in Options)
        {
            if (label == option[0] || label == option[1])
            {
                return option[1];
            }
        }

        // Nautilus resolves LabelLanguageId before calling the panel; recognise that translated
        // text too so the tooltip key can still be supplied to the standard MenuTooltip.
        foreach (string[] option in Options)
        {
            if (label == Localization.Translate(option[1]))
            {
                return option[1];
            }
        }

        return null;
    }

    private static string FindTooltipKey(string labelKey)
    {
        foreach (string[] option in Options)
        {
            if (option[1] == labelKey)
            {
                return option[2];
            }
        }

        return null;
    }
}
