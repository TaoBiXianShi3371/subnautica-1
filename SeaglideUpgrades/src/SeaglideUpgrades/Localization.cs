using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace Ramune.SeaglideUpgrades;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the key table for
/// translators and is deliberately never registered with Nautilus: English item names/tooltips come
/// from the prefab constructors and English option text is the label string itself.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	internal const string WorkbenchTabKey = "ramune.su.workbenchtabname";

	private static readonly string LanguageFolder =
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	private static Dictionary<string, string> _options = new Dictionary<string, string>();

	private static bool _optionsLoaded;

	internal static void Register()
	{
		// Used through Language.main.Get by the workbench integration; other languages fall back to this line.
		LanguageHandler.SetLanguageLine(WorkbenchTabKey, "Seaglides", English);

		if (!Directory.Exists(LanguageFolder))
		{
			return;
		}

		foreach (string file in Directory.GetFiles(LanguageFolder, "*.json"))
		{
			string language = Path.GetFileNameWithoutExtension(file);
			if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}

			try
			{
				var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				SeaglideUpgrades.logger?.LogWarning($"Could not register language file '{file}': {ex.Message}");
			}
		}
	}

	internal static string WorkbenchTabName
	{
		get
		{
			Language language = Language.main;
			return language != null ? language.Get(WorkbenchTabKey) : "Seaglides";
		}
	}

	/// <summary>
	/// Translates an English option label/tooltip using the language file of the active game language.
	/// Missing entries fall back to the key itself (the English text).
	/// </summary>
	internal static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		EnsureOptionsLoaded();
		return _options.TryGetValue(text, out string value) ? value : text;
	}

	private static void EnsureOptionsLoaded()
	{
		if (_optionsLoaded)
		{
			return;
		}

		_optionsLoaded = true;
		try
		{
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
			string file = Path.Combine(LanguageFolder, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			_options = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
				?? new Dictionary<string, string>();
		}
		catch (Exception ex)
		{
			SeaglideUpgrades.logger?.LogWarning($"Could not read options language file: {ex.Message}");
		}
	}
}
