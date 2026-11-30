using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace AlienRifle.Patches;

// Mods option captions: Nautilus puts the config Key as label and Description as tooltip verbatim.
// Only strings present in the language file change; every other mod's captions pass through untouched.

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = Localization.Translate(label);
    }
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
internal static class AddToggleOption_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = Localization.Translate(label);
    }
}

// AddSliderOption has two overloads: name the full signature or Harmony throws AmbiguousMatchException.
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
    new[]
    {
        typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
        typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string),
    })]
internal static class AddSliderOption_Localize
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = Localization.Translate(label);
    }
}

// The tooltip ref argument does not reliably write back on this Mono: patch the component field instead.
[HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignTooltip))]
internal static class AssignTooltip_Localize
{
    [HarmonyPostfix]
    private static void Postfix(GameObject instance, string value)
    {
        if (instance == null || string.IsNullOrEmpty(value))
        {
            return;
        }

        string translated = Localization.Translate(value);
        if (ReferenceEquals(translated, value) || string.Equals(translated, value, System.StringComparison.Ordinal))
        {
            return;
        }

        MenuTooltip tip = instance.GetComponentInChildren<MenuTooltip>();
        if (tip != null)
        {
            tip.key = translated;
        }
    }
}
