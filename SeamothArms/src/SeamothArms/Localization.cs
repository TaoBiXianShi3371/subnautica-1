using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace SeamothArms;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity table for
/// translators and is deliberately not registered. Item names are looked up by their TechType name
/// (the class id passed to CraftableModdedArm), tooltips by "Tooltip_" + class id; Nautilus only
/// registers those in English, so the per-language files carry the translated values.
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
}
