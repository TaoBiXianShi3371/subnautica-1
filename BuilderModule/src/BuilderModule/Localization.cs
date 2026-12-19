using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace BuilderModule;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus (English.json is the key table and is
/// deliberately not registered), and translates Nautilus-generated Mods option labels/tooltips.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly string LanguageDir =
		Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

	private static Dictionary<string, string> _entries = new Dictionary<string, string>();

	private static string _loadedLanguage;

	public static void Register()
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
				Plugin.Log?.LogWarning($"Could not register localization '{language}': {ex.Message}");
			}
		}
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		EnsureLoaded();
		return _entries.TryGetValue(text, out string value) ? value : text;
	}

	private static void EnsureLoaded()
	{
		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
		if (_loadedLanguage == language)
		{
			return;
		}

		_loadedLanguage = language;
		_entries = new Dictionary<string, string>();
		if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}

		try
		{
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(
				File.ReadAllText(file, Encoding.UTF8)) ?? new Dictionary<string, string>();
		}
		catch (Exception ex)
		{
			Plugin.Log?.LogWarning($"Could not read options language file: {ex.Message}");
		}
	}
}
