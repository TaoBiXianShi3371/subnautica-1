using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SlotExtender
{
    /// <summary>
    /// Player facing strings are English keys resolved through language/*.json, exactly like the
    /// other mods in this repository: no translated text is compiled into the assembly.
    /// </summary>
    internal static class Localization
    {
        private const string LanguageFolder = "language";

        private static Dictionary<string, string> _table;

        internal static void Load(string assemblyPath)
        {
            try
            {
                string folder = Path.GetDirectoryName(assemblyPath);
                if (string.IsNullOrEmpty(folder))
                {
                    return;
                }

                string file = Path.Combine(folder, LanguageFolder, "Chinese (Simplified).json");
                if (!File.Exists(file))
                {
                    return;
                }

                _table = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
            }
            catch
            {
                _table = null;
            }
        }

        internal static string Get(string key)
        {
            if (_table != null && _table.TryGetValue(key, out string value) && !string.IsNullOrEmpty(value))
            {
                return value;
            }

            return key;
        }
    }
}
