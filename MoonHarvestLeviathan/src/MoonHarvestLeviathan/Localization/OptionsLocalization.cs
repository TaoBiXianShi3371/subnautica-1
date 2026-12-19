using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace MoonHarvestLeviathan.Localization;

/// <summary>
/// Nautilus generates the Mods options page from the [Menu]/[Toggle]/[Slider] attribute text.
/// The labels are translated through the registered language lines; strings that have no
/// translation fall back to the original English label.
/// </summary>
[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeadingLocalizePatch
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = LocalizationRegistrar.Translate(label);
    }
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
internal static class AddToggleOptionLocalizePatch
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = LocalizationRegistrar.Translate(label);
    }
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
    new[] { typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
            typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string) })]
internal static class AddSliderOptionLocalizePatch
{
    [HarmonyPrefix]
    private static void Prefix(ref string label)
    {
        label = LocalizationRegistrar.Translate(label);
    }
}
