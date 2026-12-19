using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace ArmorSuit;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the key table for
/// translators and is deliberately never registered with Nautilus: English item names/tooltips come
/// from the prefab constructor and English option text is the label string itself.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private static readonly string LanguageFolder =
        Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

    private static Dictionary<string, string> entries = new Dictionary<string, string>();
    private static string loadedLanguage;

    internal static void Register()
    {
        if (!Directory.Exists(LanguageFolder))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(LanguageFolder, "*.json"))
        {
            string language = Path.GetFileNameWithoutExtension(file);
            if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            try
            {
                Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
                if (lines == null || lines.Count == 0)
                {
                    continue;
                }

                LanguageHandler.RegisterLocalization(language, lines);
            }
            catch (Exception ex)
            {
                QMod.Log?.LogWarning($"Could not register language file '{file}': {ex.Message}");
            }
        }
    }

    /// <summary>
    /// Translates an English option label/tooltip/message using the language file of the active game
    /// language. Missing entries fall back to the key itself (the English text).
    /// </summary>
    internal static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        EnsureLoaded();
        return entries.TryGetValue(text, out string value) ? value : text;
    }

    private static void EnsureLoaded()
    {
        string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
        if (loadedLanguage == language)
        {
            return;
        }

        loadedLanguage = language;
        entries = new Dictionary<string, string>();
        try
        {
            string file = Path.Combine(LanguageFolder, language + ".json");
            if (!File.Exists(file))
            {
                return;
            }

            entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
                ?? new Dictionary<string, string>();
        }
        catch (Exception ex)
        {
            QMod.Log?.LogWarning("Could not read options language file: " + ex.Message);
        }
    }
}
