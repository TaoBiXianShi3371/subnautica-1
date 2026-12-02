using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace BloopAndBlaza;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. Keys are the English source strings; English.json
/// is the identity table for translators and is deliberately not registered. Creature names and
/// encyclopedia entries are looked up by key (the tech type ClassID and its Ency_/EncyDesc_ variants),
/// which is why the upstream English file carried those keys and every other language file must too.
/// </summary>
internal static class Localization
{
    public const string FolderName = "language";
    private const string English = "English";

    public const string OptionsTitle = "Bloop and Blaza";
    public const string OptionsRestartNote =
        "\u26a0 <size=60%><color=#FFFFFF>These options do not affect creatures that have already spawned.\n" +
        "A game restart is required for changes to take place!</color></size>";
    public const string OptionBlazaSpawns = "Enable blaza spawns";
    public const string OptionShallowBloopSpawns = "Enable shallow bloop spawns";
    public const string OptionDeepBloopSpawns = "Enable deep bloop spawns";
    public const string RestartRequired =
        "Bloop and Blaza mod: You must restart the game in order for configuration changes to apply!";

    private static string ModFolder => Path.GetDirectoryName(typeof(Localization).Assembly.Location);

    public static void Register()
    {
        string folder = Path.Combine(ModFolder, FolderName);
        if (!Directory.Exists(folder))
        {
            Plugin.Logger.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
                Plugin.Logger.LogInfo($"Registered {lines.Count} '{language}' language lines.");
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError($"Could not register language file '{file}': {ex.Message}");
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

        var language = Language.main;
        return language != null ? language.Get(text) : text;
    }
}
