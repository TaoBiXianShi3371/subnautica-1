using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace BuildingTweaks;

/// <summary>
/// Translations for the Mods options screen and HUD messages, read from the external language
/// folder the first time a string is requested (by then Language.main exists). Keys are the
/// English source strings; misses fall back to the key itself.
/// </summary>
internal static class Localization
{
	private static Dictionary<string, string> entries = new Dictionary<string, string>();
	private static bool loaded;

	private static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location), "language");

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		EnsureLoaded();
		return entries.TryGetValue(text, out string value) ? value : text;
	}

	public static string Format(string key, params object[] args)
	{
		string format = Translate(key);
		try
		{
			return string.Format(format, args);
		}
		catch (FormatException)
		{
			return key;
		}
	}

	private static void EnsureLoaded()
	{
		if (loaded)
		{
			return;
		}

		loaded = true;
		try
		{
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file))
				?? new Dictionary<string, string>();
			Main.Logger?.LogInfo($"Loaded {language} language text ({entries.Count} entries)");
		}
		catch (Exception ex)
		{
			Main.Logger?.LogWarning($"Could not read language file: {ex.Message}");
		}
	}
}
