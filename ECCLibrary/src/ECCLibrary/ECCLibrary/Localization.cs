using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace ECCLibrary
{
    /// <summary>
    /// Translations for the options screen, loaded from the external language folder.
    /// Keys are the English strings the upstream attributes carry; misses fall back to them.
    /// </summary>
    internal static class Localization
    {
        private static Dictionary<string, string> _entries = new Dictionary<string, string>();

        public static bool Loaded { get; private set; }

        public static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location), "language");

        public static void Load()
        {
            string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
            string file = Path.Combine(LanguageDir, language + ".json");
            if (!File.Exists(file))
            {
                return;
            }

            try
            {
                _entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
                           ?? new Dictionary<string, string>();
                Loaded = true;
                ECCPlugin.logger.LogInfo($"Loaded {language} options text ({_entries.Count} entries)");
            }
            catch (Exception ex)
            {
                ECCPlugin.logger.LogWarning($"Failed to read {file}: {ex.Message}");
            }
        }

        public static string Translate(string text)
        {
            if (string.IsNullOrEmpty(text) || !_entries.TryGetValue(text, out string value))
            {
                return text;
            }

            return value;
        }

        public static string[] TranslateAll(string[] items)
        {
            if (items == null)
            {
                return null;
            }

            var result = new string[items.Length];
            for (int i = 0; i < items.Length; i++)
            {
                result[i] = Translate(items[i]);
            }

            return result;
        }
    }
}
