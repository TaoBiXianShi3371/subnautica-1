using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace RadialTabs
{
    /// <summary>
    /// Translations for the options screen, read from the external language folder the first time
    /// the panel asks for a string (by then Language.main exists). Keys are the English texts
    /// Nautilus derives from the config entries; misses fall back to those.
    /// </summary>
    internal static class Localization
    {
        private static Dictionary<string, string> _entries = new Dictionary<string, string>();
        private static bool _loaded;

        private static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location), "language");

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
                string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
                string file = Path.Combine(LanguageDir, language + ".json");
                if (!File.Exists(file))
                {
                    return;
                }

                _entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
                           ?? new Dictionary<string, string>();
                Common.Logging.Logger.LogInfo($"Loaded {language} options text ({_entries.Count} entries)");
            }
            catch (Exception ex)
            {
                Common.Logging.Logger.LogWarning($"Could not read options language file: {ex.Message}");
            }
        }
    }
}
