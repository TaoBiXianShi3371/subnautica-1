using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace BurstFins;

/// <summary>
/// Localization helper. Non-English language files in language/ are registered with Nautilus
/// (item name/tooltip); English.json is only a key table and is never registered, so it cannot
/// overwrite the Chinese TechType lines. Translate() reads the active language file for the
/// Mods options screen and falls back to the key itself when a line is missing.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly Dictionary<string, Dictionary<string, string>> Cache =
		new Dictionary<string, Dictionary<string, string>>();

	private static readonly HashSet<string> Logged = new HashSet<string>();

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	public static void Register()
	{
		if (!Directory.Exists(LanguageDir))
		{
			return;
		}

		foreach (string file in Directory.GetFiles(LanguageDir, "*.json"))
		{
			string language = Path.GetFileNameWithoutExtension(file);
			if (string.IsNullOrEmpty(language) || string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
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
			catch (Exception ex)
			{
				QMod.logger?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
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
				if (entries != null && Logged.Add(language))
				{
					QMod.logger?.LogInfo("Loaded " + language + " options text (" + entries.Count + " entries)");
				}
			}
		}
		catch (Exception ex)
		{
			QMod.logger?.LogWarning("Could not read language file for '" + language + "': " + ex.Message);
		}

		Cache[language] = entries;
		return entries;
	}
}
