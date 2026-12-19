using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace NeonStarworLeviathan;

/// <summary>
/// Translations read from language/ next to the DLL. Keys are the English strings used in code
/// (creature name / tooltip / encyclopedia, option labels and tooltips); misses fall back to the key.
/// English.json is only the key table and is never registered into Nautilus' English row.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();

	private static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	public static void Register()
	{
		try
		{
			if (!Directory.Exists(LanguageDir))
			{
				return;
			}

			foreach (string file in Directory.GetFiles(LanguageDir, "*.json"))
			{
				string language = Path.GetFileNameWithoutExtension(file);
				Dictionary<string, string> entries = Read(file);
				if (entries == null || entries.Count == 0)
				{
					continue;
				}

				Cache[language] = entries;
				if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, entries);
			}
		}
		catch (Exception ex)
		{
			Plugin.Log?.LogWarning("Could not register language files: " + ex.Message);
		}
	}

	public static string GetEnglish(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}

		if (Cache.TryGetValue(English, out Dictionary<string, string> entries) && entries.TryGetValue(key, out string value))
		{
			return value;
		}

		return key;
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		Language language = Language.main;
		return language != null ? language.Get(text) : text;
	}

	private static Dictionary<string, string> Read(string file)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
	}
}
