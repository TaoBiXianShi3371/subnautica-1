using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace IncreasedChunkDrops;

/// <summary>
/// Translations for the Mods options screen, read from the external language folder the first
/// time the panel asks for a string (by then Language.main exists). Keys are the English texts
/// Nautilus derives from the option attributes; misses fall back to those.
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
			Main.logSource?.LogInfo($"Loaded {language} options text ({entries.Count} entries)");
		}
		catch (Exception ex)
		{
			Main.logSource?.LogWarning($"Could not read options language file: {ex.Message}");
		}
	}
}
