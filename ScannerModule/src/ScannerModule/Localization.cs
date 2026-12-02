using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Common;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace ScannerModule;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English lines come from the prefab and the code
/// (the "AutoScan"/"Active" reticle strings), so English.json is the identity key list for translators and
/// is deliberately not registered. Every other language file is registered verbatim.
/// </summary>
internal static class Localization
{
    public const string FolderName = "language";
    private const string English = "English";

    public static void Register(string modFolder)
    {
        string folder = Path.Combine(modFolder, FolderName);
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
                SNLogger.Error($"Could not register language file '{file}': {ex.Message}");
            }
        }
    }
}
