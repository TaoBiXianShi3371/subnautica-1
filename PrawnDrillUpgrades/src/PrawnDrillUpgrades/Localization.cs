using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace PrawnDrillArmUpgrades;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus (English.json is the key table and is
/// deliberately not registered), and supplies translations for the Nautilus-generated Mods options
/// and the mismatched-drill warning. English.json is always loaded as the fallback table.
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
				Dictionary<string, string> lines = ReadFile(file);
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				PrawnDrillArmUpgrades.Log?.LogWarning($"Could not register localization '{language}': {ex.Message}");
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
		return _entries.TryGetValue(text, out string value) && !string.IsNullOrEmpty(value) ? value : text;
	}

	public static string Translate(string text, string fallback)
	{
		if (string.IsNullOrEmpty(text))
		{
			return fallback ?? text;
		}

		EnsureLoaded();
		return _entries.TryGetValue(text, out string value) && !string.IsNullOrEmpty(value) ? value : (fallback ?? text);
	}

	private static Dictionary<string, string> ReadFile(string file)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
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
			Dictionary<string, string> entries = ReadFile(Path.Combine(LanguageDir, English + ".json"))
				?? new Dictionary<string, string>();

			string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
			if (!string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
			{
				string file = Path.Combine(LanguageDir, language + ".json");
				if (File.Exists(file))
				{
					Dictionary<string, string> localized = ReadFile(file);
					if (localized != null)
					{
						foreach (KeyValuePair<string, string> line in localized)
						{
							entries[line.Key] = line.Value;
						}
						PrawnDrillArmUpgrades.Log?.LogInfo($"Loaded {language} options text ({localized.Count} entries)");
					}
				}
			}

			_entries = entries;
		}
		catch (Exception ex)
		{
			PrawnDrillArmUpgrades.Log?.LogWarning($"Could not read options language file: {ex.Message}");
		}
	}
}
