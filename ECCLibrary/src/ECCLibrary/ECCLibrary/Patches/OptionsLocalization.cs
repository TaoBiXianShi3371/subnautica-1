using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ECCLibrary.Patches
{
    /// <summary>
    /// Nautilus passes the [Menu]/[Toggle]/[Choice] attribute strings straight into the options
    /// panel with no localisation hook. Labels are rewritten before the control is built; tooltips
    /// are rewritten afterwards on the MenuTooltip component, because that is where the game reads
    /// the text from (Language.main.Get(key)) and the by-ref argument did not reliably reach it.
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

        [HarmonyPostfix]
        private static void Postfix(Toggle __result)
        {
            if (__result == null)
            {
                return;
            }

            // AssignTooltip puts the text on a MenuTooltip on the option row; look both up and
            // down from the toggle so it is found wherever the prefab keeps it.
            MenuTooltip onRow = __result.GetComponentInParent<MenuTooltip>();
            if (onRow != null)
            {
                TranslateTooltip(onRow);
            }

            foreach (MenuTooltip tip in __result.GetComponentsInChildren<MenuTooltip>(true))
            {
                TranslateTooltip(tip);
            }
        }

        private static void TranslateTooltip(MenuTooltip tip)
        {
            string translated = Localization.Translate(tip.key);
            if (!ReferenceEquals(translated, tip.key))
            {
                tip.key = translated;
            }
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
        new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityAction<int>), typeof(string) })]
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
