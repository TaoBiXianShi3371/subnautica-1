using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace WarpStabilizationSuit;

/// <summary>
/// Translations read from language/ next to the DLL. Keys are the English strings used in code
/// (item names / tooltips for Nautilus, encyclopedia title/description, option labels and tooltips);
/// misses fall back to the key. The active language is only known after the game has loaded its
/// preferences, so the current language file is resolved lazily.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();

	private static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	/// <summary>
	/// Registers every language file except English.json with Nautilus. English is deliberately
	/// skipped: the prefab info already owns the English lines and registering English.json again
	/// would overwrite the Chinese TechType name back to its class ID.
	/// </summary>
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
				if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				Dictionary<string, string> entries = Read(file);
				if (entries == null || entries.Count == 0)
				{
					continue;
				}

				Cache[language] = entries;
				LanguageHandler.RegisterLocalization(language, entries);
			}
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning("Could not register language files: " + ex.Message);
		}
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
		if (string.IsNullOrEmpty(language) || string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
		{
			return text;
		}

		Dictionary<string, string> entries = Get(language);
		return entries != null && entries.TryGetValue(text, out string value) ? value : text;
	}

	private static Dictionary<string, string> Get(string language)
	{
		if (Cache.TryGetValue(language, out Dictionary<string, string> cached))
		{
			return cached;
		}

		Dictionary<string, string> entries = null;
		try
		{
			string file = Path.Combine(LanguageDir, language + ".json");
			if (File.Exists(file))
			{
				entries = Read(file);
			}
		}
		catch (Exception)
		{
			// A missing or malformed language file must never break the options screen.
			entries = null;
		}

		Cache[language] = entries;
		return entries;
	}

	private static Dictionary<string, string> Read(string file)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
	}
}
