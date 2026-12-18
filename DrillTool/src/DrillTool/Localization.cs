using System;
using System.Collections.Generic;
using System.IO;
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

                LanguageHandler.RegisterLocalization(language, lines);
                Plugin.Logger.LogInfo("Registered " + lines.Count + " '" + language + "' language lines.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }
}
