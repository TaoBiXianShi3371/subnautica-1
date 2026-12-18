using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace CrabsquidModule;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the key table for
/// translators and is deliberately not registered (VehicleFramework already registers the English
/// upgrade name and tooltip via PrefabInfo.WithTechType).
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private static readonly string LanguageDir =
        Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

    public static void Register()
    {
        if (!Directory.Exists(LanguageDir))
        {
            return;
        }

        foreach (string file in Directory.GetFiles(LanguageDir, "*.json"))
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
            }
            catch (Exception)
            {
                // A malformed language file must not take the whole mod down.
            }
        }
    }
}
