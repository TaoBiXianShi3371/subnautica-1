using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace CyclopsLaserCannonModule;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. Keys are the English source strings; English.json
/// is the identity table for translators and is deliberately not registered. The only keys that are not
/// English sentences are the TechType name and tooltip: the game looks those up by key (fabricator title,
/// PDA) and Nautilus registers them in English only, so every other language file carries them too.
/// </summary>
internal static class Localization
{
    public const string FolderName = "language";
    private const string English = "English";

    public const string TechTypeNameKey = "CyclopsLaserCannonModule";
    public const string TechTypeTooltipKey = "Tooltip_" + TechTypeNameKey;

    public const string ItemName = "Cyclops Laser Cannon";
    public const string ItemDescription = "This Cannon using Precursor technology. Combined with Cyclops control system.";
    public const string OptionsTitle = "Cyclops Laser Cannon Module Options";
    public const string OptionOnlyHostile = "Damage hostile target only";
    public const string OptionDamage = "Laser beam damage";
    public const string OptionSfxVolume = "Sound effect volume";
    public const string LowPowerTitle = "Warning! Low Power!";
    public const string LowPowerMessage = "Cyclops Laser Cannon Disabled!";
    public const string UnlockMessage = "Added blueprint for Cyclops Laser Cannon to database";

    public static void Register(string modFolder)
    {
        string folder = Path.Combine(modFolder, FolderName);
        if (!Directory.Exists(folder))
        {
            CyclopsLaserCannon.Log.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
                CyclopsLaserCannon.Log.LogInfo($"Registered {lines.Count} '{language}' language lines.");
            }
            catch (Exception ex)
            {
                CyclopsLaserCannon.Log.LogError($"Could not register language file '{file}': {ex.Message}");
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
