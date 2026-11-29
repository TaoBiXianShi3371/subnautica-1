using HarmonyLib;
using UnityEngine;

namespace ECCLibrary.Patches
{
    /// <summary>
    /// Nautilus passes the [Menu]/[Toggle]/[Choice] attribute strings straight into the options
    /// panel with no localisation hook. Labels are rewritten before the control is built, and
    /// tooltip text is rewritten in AssignTooltip, which every option goes through regardless of
    /// how the control tree is laid out (the by-ref argument on AddToggleOption did not reach it).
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
        private static void Prefix(ref string label)
        {
            label = Localization.Translate(label);
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddChoiceOption),
        new[] { typeof(int), typeof(string), typeof(string[]), typeof(int), typeof(UnityEngine.Events.UnityAction<int>), typeof(string) })]
    internal static class AddChoiceOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label, ref string[] items)
        {
            label = Localization.Translate(label);
            items = Localization.TranslateAll(items);
        }
    }

    [HarmonyPatch(typeof(uGUI_Controls), nameof(uGUI_Controls.AssignTooltip))]
    internal static class AssignTooltip_Localize
    {
        // Postfix, not Prefix: by-ref argument write-back did not reach this method on the
        // game's Mono, so the MenuTooltip component is edited directly after the original
        // method has put the English text on it. Same lookup the original uses.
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
                ECCPlugin.logger.LogInfo($"[options] tooltip -> '{translated}'");
            }
        }
    }
}
