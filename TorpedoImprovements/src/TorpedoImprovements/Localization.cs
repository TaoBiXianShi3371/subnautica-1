using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace TorpedoImprovements;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity table for
/// translators and is deliberately not registered: English strings are the keys themselves, and
/// registering the file over the English row would overwrite Chinese TechType names with class ids.
/// </summary>
internal static class Localization
{
    private const string English = "English";

    private static readonly string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

    public static void Register()
    {
        string folder = Path.Combine(ModFolder, "language");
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
                var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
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

    public static string Translate(string key)
    {
        return Language.main != null ? Language.main.Get(key) : key;
    }
}
