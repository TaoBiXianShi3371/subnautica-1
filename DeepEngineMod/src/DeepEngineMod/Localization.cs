using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace DeepEngineMod;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the identity key list
/// for translators and is deliberately not registered so it can never override the English lines.
/// </summary>
internal static class Localization
{
    private const string English = "English";
    private const string EncyclopediaDescriptionKey = "EncyDesc_DeepEngine";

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

                string description;
                if (lines.TryGetValue(EncyclopediaDescriptionKey, out description))
                {
                    int maxPower = Helper.Config != null ? Helper.Config.MaxPowerAllowed : 750;
                    lines[EncyclopediaDescriptionKey] = string.Format(description, maxPower);
                }

                LanguageHandler.RegisterLocalization(language, lines);
                QPatch.Log?.LogInfo("Registered " + lines.Count + " '" + language + "' language lines.");
            }
            catch (Exception ex)
            {
                QPatch.Log?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }

    public static string Translate(string text)
    {
        var language = Language.main;
        return language != null ? language.Get(text) : text;
    }
}
