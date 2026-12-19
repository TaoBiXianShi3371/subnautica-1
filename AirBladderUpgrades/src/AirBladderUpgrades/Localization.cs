using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;
using UpgradesLIB.Items.Equipment;

namespace AirBladderUpgrades;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the key table for
/// translators and is deliberately never registered with Nautilus.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private const string TabLabelKey = "AirBladderTabLabel";

    private static readonly string LanguageFolder = Path.Combine(
        Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

    public static void Register()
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
                Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(
                    File.ReadAllText(file, Encoding.UTF8));
                if (lines == null || lines.Count == 0)
                {
                    continue;
                }

                LanguageHandler.RegisterLocalization(language, lines);

                // Nautilus keys craft tab titles as "<craftTreeType>Menu_<tabId>". The holdable
                // fabricator tree belongs to UpgradesLIB, so its enum name is only known at runtime.
                if (lines.TryGetValue(TabLabelKey, out string tabLabel) && !string.IsNullOrEmpty(tabLabel))
                {
                    LanguageHandler.SetLanguageLine(Handheldprefab.HandheldfabTreeType + "Menu_AirBladderTab", tabLabel, language);
                }
            }
            catch (Exception ex)
            {
                Plugin.Logger?.LogWarning($"Could not register language file '{Path.GetFileName(file)}': {ex.Message}");
            }
        }
    }

    public static string Get(string key)
    {
        return Language.main != null ? Language.main.Get(key) : key;
    }
}
