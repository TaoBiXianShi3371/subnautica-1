using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace MoonHarvestLeviathan.Localization;

internal static class LocalizationRegistrar
{
    private const string LocalizationFolderName = "Localization";

    private const string EnglishFileName = "English.json";

    private const string EnglishLanguageName = "English";

    private static readonly string[] RequiredKeys = new string[4]
    {
        "MoonHarvestLeviathan",
        "Tooltip_MoonHarvestLeviathan",
        "Ency_MoonHarvestLeviathan",
        "EncyDesc_MoonHarvestLeviathan"
    };

    private static readonly Dictionary<string, string> EnglishFallback = new Dictionary<string, string>(StringComparer.Ordinal);

    public static string GetEnglish(string key)
    {
        return EnglishFallback.TryGetValue(key, out string value) ? value : key;
    }

    public static string Translate(string key)
    {
        if (string.IsNullOrEmpty(key))
        {
            return key;
        }
        Language language = Language.main;
        return language != null ? language.Get(key) : key;
    }

    public static void Register()
    {
        string location = typeof(Plugin).Assembly.Location;
        string directoryName = Path.GetDirectoryName(location);
        if (string.IsNullOrWhiteSpace(directoryName))
        {
            throw new InvalidOperationException("Could not resolve the installation directory for '" + location + "'.");
        }
        string folder = Path.Combine(directoryName, LocalizationFolderName);
        string englishPath = Path.Combine(folder, EnglishFileName);
        if (!File.Exists(englishPath))
        {
            throw new FileNotFoundException("Required localization file was not found at '" + englishPath + "'.", englishPath);
        }
        string[] files = Directory.GetFiles(folder, "*.json", SearchOption.TopDirectoryOnly);
        Array.Sort(files, StringComparer.OrdinalIgnoreCase);
        if (!Array.Exists(files, file => string.Equals(Path.GetFileName(file), EnglishFileName, StringComparison.Ordinal)))
        {
            throw new InvalidDataException("The required localization filename must use exact casing: 'English.json'.");
        }
        foreach (string file in files)
        {
            string language = Path.GetFileNameWithoutExtension(file);
            if (string.IsNullOrWhiteSpace(language))
            {
                throw new InvalidDataException("Localization file has no language name: '" + file + "'.");
            }
            Dictionary<string, string> dictionary = LoadAndValidate(file);
            if (string.Equals(language, EnglishLanguageName, StringComparison.Ordinal))
            {
                // English.json stays the English fallback table; the English display name, tooltip and
                // encyclopedia lines are registered through Nautilus' prefab/encyclopedia APIs instead
                // of being pushed into Nautilus' English language row from this file.
                EnglishFallback.Clear();
                foreach (KeyValuePair<string, string> pair in dictionary)
                {
                    EnglishFallback[pair.Key] = pair.Value;
                }
                continue;
            }
            LanguageHandler.RegisterLocalization(language, dictionary);
        }
    }

    private static Dictionary<string, string> LoadAndValidate(string localizationFile)
    {
        string json = File.ReadAllText(localizationFile, Encoding.UTF8);
        JObject root;
        try
        {
            using StringReader stringReader = new StringReader(json);
            using JsonTextReader reader = new JsonTextReader(stringReader)
            {
                DateParseHandling = DateParseHandling.None
            };
            JsonLoadSettings loadSettings = new JsonLoadSettings
            {
                CommentHandling = CommentHandling.Ignore,
                DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error,
                LineInfoHandling = LineInfoHandling.Load
            };
            root = JObject.Load(reader, loadSettings);
            if (reader.Read())
            {
                throw new JsonReaderException("Unexpected content follows the localization object.");
            }
        }
        catch (JsonException ex)
        {
            throw new InvalidDataException("Localization file is not valid JSON: '" + localizationFile + "'.", ex);
        }
        Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (JProperty property in root.Properties())
        {
            if (property.Value.Type != JTokenType.String)
            {
                throw new InvalidDataException("Localization value '" + property.Name + "' in '" + localizationFile + "' must be a string.");
            }
            string value = property.Value.Value<string>();
            if (string.IsNullOrWhiteSpace(property.Name) || string.IsNullOrWhiteSpace(value))
            {
                throw new InvalidDataException("Localization keys and values must be non-empty strings in '" + localizationFile + "'.");
            }
            dictionary.Add(property.Name, value);
        }
        foreach (string required in RequiredKeys)
        {
            if (!dictionary.ContainsKey(required))
            {
                throw new InvalidDataException("Localization file '" + localizationFile + "' is missing exact key '" + required + "'.");
            }
        }
        return dictionary;
    }
}
