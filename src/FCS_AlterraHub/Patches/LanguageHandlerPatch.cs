using System;
using HarmonyLib;
using Nautilus.Handlers;

namespace FCS_AlterraHub.Patches
{
    /// <summary>
    /// Many FCS modules register their labels with the two-argument
    /// LanguageHandler.SetLanguageLine(key, english). That only fills the default
    /// (English) row, so the text stayed English even though the external
    /// dictionary has a Chinese translation. Mirroring the registration into the
    /// Chinese row keeps every legacy call site localized without editing them.
    /// </summary>
    [HarmonyPatch(typeof(LanguageHandler), nameof(LanguageHandler.SetLanguageLine))]
    internal static class LanguageHandler_Localize_Patch
    {
        private static bool _busy;

        [HarmonyPostfix]
        private static void Postfix(string lineId, string text, string language)
        {
            if (_busy || string.IsNullOrEmpty(lineId) || string.IsNullOrEmpty(text)) return;

            // Only mirror the default/English registration; explicit rows win.
            if (!string.IsNullOrEmpty(language) &&
                !language.StartsWith("English", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            string chinese = FcsLocalization.Translate(FcsLocalization.DefaultLanguage, text);
            if (string.IsNullOrEmpty(chinese) ||
                string.Equals(chinese, text, StringComparison.Ordinal))
            {
                return;
            }

            try
            {
                _busy = true;
                LanguageHandler.SetLanguageLine(lineId, chinese, FcsLocalization.DefaultLanguage);
            }
            catch (Exception)
            {
                // A missing language row must not break registration.
            }
            finally
            {
                _busy = false;
            }
        }
    }
}
