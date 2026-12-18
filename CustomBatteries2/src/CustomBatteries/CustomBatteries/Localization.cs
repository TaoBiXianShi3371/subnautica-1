using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Common;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace CustomBatteries;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity key table
/// and is deliberately not registered; the English item names and tooltips come from the pack files.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    public static void Register()
    {
        string modFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        if (string.IsNullOrEmpty(modFolder))
        {
            return;
        }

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

                LanguageHandler.RegisterLocalization(language, lines);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("Could not register language file '" + file + "': " + ex.Message);
            }
        }
    }
}
