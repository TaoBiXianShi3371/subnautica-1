using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace TessopatherioIsReal;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only read as the English
/// fallback table and is deliberately not registered into Nautilus' English language row.
/// </summary>
internal static class Localization
{
    private const string English = "English";
    private const string FolderName = "language";

    private static readonly Dictionary<string, string> EnglishFallback = new Dictionary<string, string>();
    private static readonly string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
    private static bool registered;

    public static void Register()
    {
        if (registered)
        {
            return;
        }
        registered = true;

        string folder = Path.Combine(ModFolder, FolderName);
        if (!Directory.Exists(folder))
        {
            return;
        }

        string englishFile = Path.Combine(folder, English + ".json");
        if (File.Exists(englishFile))
        {
            try
            {
                var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(englishFile, Encoding.UTF8));
                if (lines != null)
                {
                    foreach (KeyValuePair<string, string> pair in lines)
                    {
                        EnglishFallback[pair.Key] = pair.Value;
                    }
                }
            }
            catch (Exception ex)
            {
                Plugin.logger?.LogWarning("Could not read English fallback file '" + englishFile + "': " + ex.Message);
            }
        }

        foreach (string file in Directory.GetFiles(folder, "*.json"))
        {
            string language = Path.GetFileNameWithoutExtension(file);
            if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
                if (lines == null || lines.Count == 0)
                {
                    continue;
                }
                LanguageHandler.RegisterLocalization(language, lines);
            }
            catch (Exception ex)
            {
                Plugin.logger?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Returns the active-language entry for an English key, then the English.json value, then the key.
    /// </summary>
    public static string Translate(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }

        if (Language.main != null)
        {
            string value = Language.main.Get(key);
            if (!string.Equals(value, key, StringComparison.Ordinal))
            {
                return value;
            }
        }

        if (EnglishFallback.TryGetValue(key, out string fallback))
        {
            return fallback;
        }

        return key;
    }
}
