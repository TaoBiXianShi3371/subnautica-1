using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace DrillTool;

/// <summary>
/// English lines are registered here from code; language/&lt;language&gt;.json files are registered with
/// Nautilus for every other language. English.json is the key table for translators and is not registered.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private static readonly Dictionary<string, string> EnglishLines = new Dictionary<string, string>
    {
        { "DrillTool.EnergyCostLabel", "Drill Energy Cost" },
        { "DrillTool.EnergyCostTooltip", "Battery drain per hit, whether hitting a resource or creature.\nIt takes up to 320 hits to fully destroy a deposit." },
        { "DrillTool.HitIntervalLabel", "Hit Interval" },
        { "DrillTool.HitIntervalTooltip", "Hit interval on a resource deposit.\nSmaller is faster.\nUse the default value to match the mining speed of a Prawn suit drill arm." },
        { "DrillTool", "Drill tool" },
        { "Drill Tool", "Drill Tool" },
        { "Tooltip_DrillTool", "Handheld mining apparatus for large deposits." },
        { "DrillToolFragment", "Drill tool fragment" },
        { "Tooltip_DrillToolFragment", "~" },
        { "Ency_DrillTool", "Drill Tool" },
        { "EncyDesc_DrillTool", "The drill tool is an industrial instrument capable of extracting mineral formations without the need of a Prawn Suit.\n\n- Reinforced industrial diamond coating enables fracturing the molecular bonds of large mineral veins\n- Rear-facing micro-thrusters prevent the operator from being propelled backward by the drill's resistance\n- Variable torque motor adjusts RPM based on material density to prevent bit binding and wrist-fracture kickback\n\n\"By bypassing the need for heavy vehicular deployment, you have saved Alterra 4.2 credits in fuel cell depreciation. You're welcome.\"" },
        { "DrillTool.AutoCollectLabel", "Auto Collect" },
        { "DrillTool.AutoCollectTooltip", "If enabled, then the mined resources will automatically enter the player's inventory, similar to the behaviour of a Prawn Drill Arm." },
        { "OreBomb", "Ore Bomb" },
        { "Tooltip_OreBomb", "Drop this by a large resource to explode it." },
        { "DrillTool.CreatureDamageLabel", "Creature Damage" },
        { "DrillTool.CreatureDamageTooltip", "Damage dealt to creatures, flora, and habitat." }
    };

    // Nautilus falls back to the C# member name when a LabelLanguageId lookup is unavailable.
    private static readonly Dictionary<string, string> Aliases = new Dictionary<string, string>
    {
        { "DrillToolEnergyCost", "DrillTool.EnergyCostLabel" },
        { "DrillToolHitInterval", "DrillTool.HitIntervalLabel" },
        { "DrillToolCreatureDamage", "DrillTool.CreatureDamageLabel" },
        { "DrillToolAutoCollect", "DrillTool.AutoCollectLabel" }
    };

    private static readonly Dictionary<string, Dictionary<string, string>> Translations =
        new Dictionary<string, Dictionary<string, string>>(StringComparer.OrdinalIgnoreCase);

    public static void Register()
    {
        foreach (KeyValuePair<string, string> line in EnglishLines)
        {
            LanguageHandler.SetLanguageLine(line.Key, line.Value, English);
        }

        string folder = Path.Combine(Plugin.ModPath, "language");
        if (!Directory.Exists(folder))
        {
            Plugin.Logger.LogWarning("Language folder '" + folder + "' not found; only English will be shown.");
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
                Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
                if (lines == null || lines.Count == 0)
                {
                    continue;
                }

                Translations[language] = lines;
                LanguageHandler.RegisterLocalization(language, lines);
                Plugin.Logger.LogInfo("Registered " + lines.Count + " '" + language + "' language lines.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }

    /// <summary>
    /// Translates an option heading / label / tooltip using the active language file
    /// (language/&lt;CurrentLanguage&gt;.json), falling back to the English lines and then to the
    /// input text. Never throws, so a broken language file can only leave English on screen.
    /// </summary>
    public static string Translate(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            return text;
        }

        try
        {
            string key = Aliases.TryGetValue(text, out string alias) ? alias : text;
            string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
            if (!string.IsNullOrEmpty(language) && !string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
            {
                Dictionary<string, string> lines = GetTranslations(language);
                if (lines != null && lines.TryGetValue(key, out string translated) && !string.IsNullOrEmpty(translated))
                {
                    return translated;
                }
            }

            return EnglishLines.TryGetValue(key, out string english) && !string.IsNullOrEmpty(english) ? english : text;
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("Could not translate option text: " + ex.Message);
            return text;
        }
    }

    private static Dictionary<string, string> GetTranslations(string language)
    {
        if (Translations.TryGetValue(language, out Dictionary<string, string> cached))
        {
            return cached;
        }

        Dictionary<string, string> lines = null;
        try
        {
            string file = Path.Combine(Plugin.ModPath, "language", language + ".json");
            if (File.Exists(file))
            {
                lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
            }
        }
        catch (Exception ex)
        {
            Plugin.Logger?.LogWarning("Could not read language file '" + language + "': " + ex.Message);
        }

        Translations[language] = lines;
        return lines;
    }
}
