using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace GrapplingArmUpgrade_BepInEx;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus (English.json is the key table and is
/// deliberately not registered), and supplies translations for the Nautilus-generated Mods options.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly string LanguageDir =
		Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

	private static Dictionary<string, string> _entries = new Dictionary<string, string>();

	private static bool _loaded;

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
				Main_Plugin.logger?.LogWarning($"Could not register localization '{language}': {ex.Message}");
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
		if (_loaded)
		{
			return;
		}

		_loaded = true;
		try
		{
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(
					File.ReadAllText(file, Encoding.UTF8))
				?? new Dictionary<string, string>();
			Main_Plugin.logger?.LogInfo($"Loaded {language} options text ({_entries.Count} entries)");
		}
		catch (Exception ex)
		{
			Main_Plugin.logger?.LogWarning($"Could not read options language file: {ex.Message}");
		}
	}
}
