using HarmonyLib;
using UnityEngine.Events;

namespace ECCLibrary.Patches
{
    /// <summary>
    /// Nautilus passes the [Menu]/[Toggle]/[Choice] attribute strings straight into the options
    /// panel with no localisation hook. Rewriting the arguments before the panel builds the
    /// controls keeps the config file (which stores member names, not labels) untouched.
    /// </summary>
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
        private static void Prefix(ref string label, ref string tooltip)
        {
            label = Localization.Translate(label);
            tooltip = Localization.Translate(tooltip);
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption))]
    internal static class AddChoiceOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label, ref string[] items, ref string tooltip)
        {
            label = Localization.Translate(label);
            items = Localization.TranslateAll(items);
            tooltip = Localization.Translate(tooltip);
        }
    }
}
