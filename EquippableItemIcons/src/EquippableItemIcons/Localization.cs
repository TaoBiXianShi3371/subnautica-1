using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using UnityEngine;

namespace EquippableItemIcons;

// Mods option captions: keys are the English strings in Config attributes, misses fall back to the key.
internal static class Localization
{
	private static readonly Dictionary<string, string> Entries = new Dictionary<string, string>();
	private static bool loaded;
	private static bool loadFailed;

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		EnsureLoaded();
		return Entries.TryGetValue(text, out string value) ? value : text;
	}

	private static void EnsureLoaded()
	{
		if (loaded || loadFailed)
		{
			return;
		}
		loaded = true;
		try
		{
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file) && !string.Equals(language, "English", StringComparison.OrdinalIgnoreCase))
			{
				file = Path.Combine(LanguageDir, "English.json");
			}
			if (!File.Exists(file))
			{
				return;
			}
			Dictionary<string, string> parsed = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
			if (parsed == null)
			{
				return;
			}
			foreach (KeyValuePair<string, string> pair in parsed)
			{
				Entries[pair.Key] = pair.Value;
			}
			if (QMod.Logger != null)
			{
				QMod.Logger.LogInfo("Loaded " + language + " options text (" + Entries.Count + " entries)");
			}
		}
		catch (Exception ex)
		{
			loadFailed = true;
			if (QMod.Logger != null)
			{
				QMod.Logger.LogWarning("Could not read language file: " + ex.Message);
			}
		}
	}
}
