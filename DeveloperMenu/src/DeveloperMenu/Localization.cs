using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;

namespace DeveloperMenu;

/// <summary>
/// Reads language/&lt;current language&gt;.json next to the DLL. English keys are the source strings,
/// so a missing table or missing entry simply falls back to English. English.json is a key table for
/// translators and is never loaded at runtime.
/// </summary>
internal static class Localization
{
    private static Dictionary<string, string> _table;
    private static bool _loaded;

    public static string Translate(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }

        EnsureLoaded();

        if (_table != null && _table.TryGetValue(key, out string value) && !string.IsNullOrEmpty(value))
        {
            return value;
        }

        return key;
    }

    private static void EnsureLoaded()
    {
        if (_loaded)
        {
            return;
        }

        Language language = Language.main;
        if (language == null)
        {
            // Language files are not ready yet; retry on the next call.
            return;
        }

        _loaded = true;

        string current = language.GetCurrentLanguage();
        if (string.IsNullOrEmpty(current))
        {
            _loaded = false;
            return;
        }

        if (string.Equals(current, "English", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        try
        {
            string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrEmpty(folder))
            {
                return;
            }

            string file = Path.Combine(folder, "language", current + ".json");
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
}
