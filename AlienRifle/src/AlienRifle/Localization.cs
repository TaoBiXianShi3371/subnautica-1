using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace AlienRifle;

/// <summary>
/// Registers language/<language>.json with Nautilus. English lines come from the code
/// (PrefabInfo display names and tooltips), so English.json is the key list for translators and is
/// deliberately not registered.
/// </summary>
internal static class Localization
{
    public const string FolderName = "language";
    private const string English = "English";

    public static void Register(string modFolder)
    {
        string folder = Path.Combine(modFolder, FolderName);
        if (!Directory.Exists(folder))
        {
            Plugin.Logger.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
                Plugin.Logger.LogInfo($"Registered {lines.Count} '{language}' language lines.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"Could not register language file '{file}': {ex.Message}");
            }
        }
    }

    /// <summary>Returns the active-language text for an English string, or the string itself.</summary>
    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        Language language = Language.main;
        return language != null ? language.Get(text) : text;
    }
}
