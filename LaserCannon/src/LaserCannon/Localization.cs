using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace LaserCannon;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. Keys are the English source strings; English.json
/// is the identity table for translators and is deliberately not registered. The only keys that are not
/// English sentences are the TechType name, its tooltip and the eleven beam colour names: the game looks
/// the TechType up by key (fabricator title, PDA) and Nautilus registers those in English only.
/// </summary>
internal static class Localization
{
    public const string FolderName = "language";
    private const string English = "English";

    public const string OptionsTitle = "Laser Cannon Module Options";
    public const string OptionOnlyHostile = "Damage hostile target only";
    public const string OptionBeamColor = "Laser beam color";
    public const string LowPowerTitle = "Warning! Low Power!";
    public const string LowPowerMessage = "Laser Cannon Disabled!";

    public static void Register(string modFolder)
    {
        string folder = Path.Combine(modFolder, FolderName);
        if (!Directory.Exists(folder))
        {
            LaserCannon.Log.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
                LaserCannon.Log.LogInfo($"Registered {lines.Count} '{language}' language lines.");
            }
            catch (Exception ex)
            {
                LaserCannon.Log.LogError($"Could not register language file '{file}': {ex.Message}");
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
