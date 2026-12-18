using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Ungeziefi.Creature_Healthbars;

/// <summary>
/// Translations for the Nautilus-generated options screen and the few player-visible strings,
/// read from language/ next to the DLL. Keys are the English strings used in code; misses fall
/// back to the key. The language is only known after the game has loaded its preferences, so
/// files are read lazily on first use and cached per language.
/// </summary>
internal static class Localization
{
	private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
		return TranslateForLanguage(language, text);
	}

	public static string TranslateForLanguage(string language, string text)
	{
		if (string.IsNullOrEmpty(language) || string.IsNullOrEmpty(text))
		{
			return text;
		}

		Dictionary<string, string> entries = Load(language);
		return entries != null && entries.TryGetValue(text, out string value) ? value : text;
	}

	private static Dictionary<string, string> Load(string language)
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
				entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
			}
		}
		catch (Exception)
		{
			// A missing or malformed language file must never break the options screen or gameplay.
			entries = null;
		}

		Cache[language] = entries;
		return entries;
	}
}
