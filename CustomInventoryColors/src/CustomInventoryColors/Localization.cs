using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace CustomInventoryColors;

/// <summary>
/// Translations for the game-facing color option names and the Nautilus options screen,
/// read from language/ next to the DLL. Keys are the English strings; misses fall back to the key.
/// The dictionary is loaded lazily because Language.main is not ready during Awake.
/// </summary>
internal static class Localization
{
	private static Dictionary<string, string> _entries = new Dictionary<string, string>();

	private static string _loadedLanguage;

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text) || !EnsureLoaded())
		{
			return text;
		}
		if (_entries.TryGetValue(text, out string value))
		{
			return value == text ? text : value;
		}
		// Rich-text wrapped strings such as "<color=#FF2828>Red</color>" are translated by their visible text,
		// keeping the surrounding tags (nested tags included).
		int start = 0;
		while (start < text.Length && text[start] == '<')
		{
			int end = text.IndexOf('>', start);
			if (end < 0)
			{
				break;
			}
			start = end + 1;
		}
		int close = start < text.Length ? text.IndexOf('<', start) : -1;
		if (start > 0 && close > start)
		{
			string core = text.Substring(start, close - start);
			if (_entries.TryGetValue(core, out string translatedCore) && translatedCore != core)
			{
				return text.Substring(0, start) + translatedCore + text.Substring(close);
			}
		}
		return text;
	}

	private static bool EnsureLoaded()
	{
		if (Language.main == null)
		{
			return false;
		}
		string language = Language.main.GetCurrentLanguage();
		if (_loadedLanguage == language)
		{
			return _entries.Count > 0;
		}
		_loadedLanguage = language;
		_entries = new Dictionary<string, string>();
		try
		{
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return false;
			}
			_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
				?? new Dictionary<string, string>();
			Plugin.Logger?.LogInfo($"Loaded {language} options text ({_entries.Count} entries)");
			return _entries.Count > 0;
		}
		catch (Exception ex)
		{
			Plugin.Logger?.LogWarning("Could not read options language file: " + ex.Message);
			return false;
		}
	}
}
