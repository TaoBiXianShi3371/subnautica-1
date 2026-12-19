using System;
using System.Collections.Generic;
using System.IO;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace MiniatureSuit;

/// <summary>
/// Loads language/*.json next to the DLL. Non-English files are registered with Nautilus
/// (English.json is only a key table and is never registered, otherwise Nautilus would
/// overwrite localized TechType names). Translate() lazily reads the active language for
/// the Nautilus-generated options screen and falls back to the English key.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();
	private static readonly HashSet<string> Registered = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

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
				if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
				{
					continue;
				}

				if (!Registered.Add(language))
				{
					continue;
				}

				Dictionary<string, string> lines = Read(file);
				if (lines != null && lines.Count > 0)
				{
					LanguageHandler.RegisterLocalization(language, lines);
					Cache[language] = lines;
				}
			}
		}
		catch (Exception)
		{
			// A missing or malformed language folder must never break the mod.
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
				entries = Read(file);
			}
		}
		catch (Exception)
		{
			entries = null;
		}

		Cache[language] = entries;
		return entries;
	}

	private static Dictionary<string, string> Read(string file)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
	}
}
