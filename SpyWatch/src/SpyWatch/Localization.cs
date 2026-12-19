using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace SpyWatch;

/// <summary>
/// Reads language/&lt;language&gt;.json next to the DLL. English.json is only the key list and is
/// never registered with Nautilus, so it cannot override the English lines created by the prefab.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();

    private static string LanguageDir =>
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

    public static void Register()
    {
        if (!Directory.Exists(LanguageDir))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(LanguageDir, "*.json"))
        {
            string language = Path.GetFileNameWithoutExtension(file);
            if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
            {
                continue;
            }

            Dictionary<string, string> lines = Load(language, file);
            if (lines == null || lines.Count == 0)
            {
                continue;
            }

            try
            {
                LanguageHandler.RegisterLocalization(language, lines);
            }
            catch (Exception ex)
            {
                QMod.Log?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }

    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
        if (string.IsNullOrEmpty(language) || string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
        {
            return text;
        }

        Dictionary<string, string> entries = Load(language, Path.Combine(LanguageDir, language + ".json"));
        return entries != null && entries.TryGetValue(text, out string value) ? value : text;
    }

    private static Dictionary<string, string> Load(string language, string file)
    {
        if (Cache.TryGetValue(language, out Dictionary<string, string> cached))
        {
            return cached;
        }

        Dictionary<string, string> entries = null;
        try
        {
            if (File.Exists(file))
            {
                entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
            }
        }
        catch (Exception ex)
        {
            QMod.Log?.LogWarning("Could not read language file '" + file + "': " + ex.Message);
            entries = null;
        }

        Cache[language] = entries;
        return entries;
    }
}
