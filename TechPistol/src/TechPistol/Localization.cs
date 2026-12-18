using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace TechPistol;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus and provides lookups for the
/// option captions and HUD strings that Nautilus does not resolve through Language.main.
/// English.json is the identity key list for translators and is never registered.
/// </summary>
internal static class Localization
{
    private const string English = "English";
    private const string FolderName = "language";

    private static readonly string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

    private static Dictionary<string, string> entries;
    private static bool loaded;

    public static void Register()
    {
        string folder = Path.Combine(ModFolder, FolderName);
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
                Main.Log?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }

    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        EnsureLoaded();
        return entries != null && entries.TryGetValue(text, out string value) ? value : text;
    }

    private static void EnsureLoaded()
    {
        if (loaded)
        {
            return;
        }

        loaded = true;
        try
        {
            string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
            string file = Path.Combine(ModFolder, FolderName, language + ".json");
            if (!File.Exists(file))
            {
                return;
            }

            entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
                      ?? new Dictionary<string, string>();
        }
        catch (Exception ex)
        {
            Main.Log?.LogWarning("Could not read language file: " + ex.Message);
        }
    }
}
