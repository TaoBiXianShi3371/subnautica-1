using System;
using System.IO;
using System.Collections.Generic;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace Ramune.RamunesWorkbench;

/// <summary>
/// Translations for the Nautilus-generated options screen, the workbench tabs and the prefab names,
/// read from language/ next to the DLL. Keys of Translate are the English labels/tooltips declared on
/// <see cref="Config"/>; misses fall back to the key. The dictionary is loaded lazily because
/// Language.main is not ready during Awake.
/// </summary>
internal static class Localization
{
	internal const string English = "English";

	internal const string WorkbenchNameKey = "ramune.rw.ramunesworkbench.name";

	internal const string WorkbenchDescriptionKey = "ramune.rw.ramunesworkbench.desc";

	private static readonly string LanguageDir =
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	private static Dictionary<string, string> _entries = new Dictionary<string, string>();

	private static bool _entriesLoaded;

	/// <summary>
	/// Registers English fallback lines used through Language.main.Get while building the prefabs and
	/// registers every non-English language file with Nautilus. English.json is only a key table for
	/// translators and is deliberately never registered with Nautilus.
	/// </summary>
	internal static void Register()
	{
		LanguageHandler.SetLanguageLine(WorkbenchNameKey, "Ramune's workbench", English);
		LanguageHandler.SetLanguageLine(WorkbenchDescriptionKey, "Used to create items from RamuneNeptune's mods", English);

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
				Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				RamunesWorkbench.logger?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}

	internal static string GetWorkbenchName()
	{
		string value = Language.main.Get(WorkbenchNameKey);
		return string.IsNullOrEmpty(value) || value == WorkbenchNameKey ? "Ramune's workbench" : value;
	}

	internal static string GetWorkbenchDescription()
	{
		string value = Language.main.Get(WorkbenchDescriptionKey);
		return string.IsNullOrEmpty(value) || value == WorkbenchDescriptionKey ? "Used to create items from RamuneNeptune's mods" : value;
	}

	internal static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		EnsureEntriesLoaded();
		return _entries.TryGetValue(text, out string value) ? value : text;
	}

	internal static string TabName(string key, string fallback)
	{
		EnsureEntriesLoaded();
		return _entries.TryGetValue(key, out string value) ? value : fallback;
	}

	private static void EnsureEntriesLoaded()
	{
		if (_entriesLoaded)
		{
			return;
		}

		_entriesLoaded = true;
		try
		{
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
				?? new Dictionary<string, string>();
		}
		catch (Exception ex)
		{
			RamunesWorkbench.logger?.LogWarning("Could not read options language file: " + ex.Message);
		}
	}
}
