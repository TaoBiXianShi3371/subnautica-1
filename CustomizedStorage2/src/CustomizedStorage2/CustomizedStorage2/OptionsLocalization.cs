using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace CustomizedStorage2
{
    /// <summary>
    /// Chinese labels for the Mods page. The option labels are English strings handed to
    /// uGUI_TabbedControlsPanel, so they are swapped in prefixes; only strings present in the
    /// language file change, which leaves Russian and any other language untouched.
    /// </summary>
    internal static class OptionsLocalization
    {
        private static Dictionary<string, string> _entries = new Dictionary<string, string>();
        private static bool _loaded;

        private static string LanguageDir =>
            Path.Combine(Path.GetDirectoryName(typeof(OptionsLocalization).Assembly.Location), "language");

        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return text;
            }

            EnsureLoaded();
            return _entries.TryGetValue(text, out string value) ? value : text;
        }

        private static void EnsureLoaded()
        {
            if (_loaded)
            {
                return;
            }

            _loaded = true;
            try
            {
                if (Language.main == null || Language.main.GetCurrentLanguage() != "Chinese (Simplified)")
                {
                    return;
                }

                string file = Path.Combine(LanguageDir, "Chinese (Simplified).json");
                if (!File.Exists(file))
                {
                    return;
                }

                _entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
                           ?? new Dictionary<string, string>();
                Plugin.Logger.LogInfo($"Loaded Chinese options text ({_entries.Count} entries)");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"Could not read options language file: {ex.Message}");
            }
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
    internal static class AddHeading_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = OptionsLocalization.Translate(label);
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
            label = OptionsLocalization.Translate(label);
        }
    }

    [HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddToggleOption))]
    internal static class AddToggleOption_Localize
    {
        [HarmonyPrefix]
        private static void Prefix(ref string label)
        {
            label = OptionsLocalization.Translate(label);
        }
    }
}
