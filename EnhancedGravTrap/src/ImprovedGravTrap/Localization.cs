using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace ImprovedGravTrap;

/// <summary>
/// Registers the mod's language files with Nautilus. English.json is only the key reference for translators
/// and is deliberately never registered (otherwise it would overwrite the Chinese TechType names).
/// </summary>
internal static class Localization
{
    private const string English = "English";

    public static void Register(string modFolder)
    {
        string folder = Path.Combine(modFolder, "language");
        if (!Directory.Exists(folder))
        {
            return;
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
                Main_Plugin.logger?.LogError($"Could not register language file '{file}': {ex.Message}");
            }
        }
    }

    /// <summary>Returns the active-language text for an English key, falling back to the key itself.</summary>
    public static string Translate(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }

        Language language = Language.main;
        return language != null ? language.Get(key) : key;
    }

    /// <summary>Same as Translate, but falls back to the supplied text when the key is not in the language pack.</summary>
    public static string Translate(string key, string fallback)
    {
        Language language = Language.main;
        if (language == null)
        {
            return fallback;
        }

        string result = language.Get(key);
        return result == key ? fallback : result;
    }

    public static string Format(string key, params object[] args)
    {
        string format = Translate(key);
        try
        {
            return string.Format(format, args);
        }
        catch (FormatException)
        {
            return format;
        }
    }
}
