using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace RadialTabs
{
    /// <summary>
    /// Nautilus builds the options screen from the config entry keys/descriptions verbatim.
    /// Labels are rewritten before the control is built; tooltip text is set on the MenuTooltip
    /// component in a postfix (the by-ref argument did not reach it on the game's Mono).
    /// Only strings present in the language file change, so other mods are untouched.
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

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddSliderOption),
        new[] { typeof(int), typeof(string), typeof(float), typeof(float), typeof(float), typeof(float), typeof(float),
                typeof(UnityAction<float>), typeof(SliderLabelMode), typeof(string), typeof(string) })]
    internal static class AddSliderOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = Localization.Translate(label);
        }
    }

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
    }
}
