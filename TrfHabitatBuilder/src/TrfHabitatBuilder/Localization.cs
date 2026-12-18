using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace TrfHabitatBuilder;

/// <summary>
/// Registers the mod's language/*.json files with Nautilus. English.json is only the key reference
/// and is deliberately never registered (the English TechType lines come from PrefabInfo).
/// </summary>
internal static class Localization
{
    private const string English = "English";

    public static void Register()
    {
        string folder = Path.Combine(Main.ModFolder, "language");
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
                Dictionary<string, string> lines =
                    JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
                if (lines == null || lines.Count == 0)
                {
                    continue;
                }

                LanguageHandler.RegisterLocalization(language, lines);
                Main.Log.LogInfo($"Registered {lines.Count} '{language}' language lines.");
            }
            catch (Exception e)
            {
                Main.Log.LogWarning($"Could not register language file '{file}': {e.Message}");
            }
        }
    }

    public static string Translate(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }

        Language language = Language.main;
        return language != null ? language.Get(key) : key;
    }
}
