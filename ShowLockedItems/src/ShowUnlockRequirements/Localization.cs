using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Newtonsoft.Json;

namespace Ramune.ShowUnlockRequirements;

/// <summary>
/// Translations for the Nautilus-generated options screen, read from language/ next to the DLL.
/// Keys are the English labels/tooltips declared on <see cref="Config"/>; misses fall back to the key.
/// The dictionary is loaded lazily because Language.main is not ready during Awake.
/// </summary>
internal static class Localization
{
	private static Dictionary<string, string> _entries = new Dictionary<string, string>();

	private static bool _loaded;

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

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
			string language = Language.main != null ? Language.main.GetCurrentLanguage() : "English";
			string file = Path.Combine(LanguageDir, language + ".json");
			if (!File.Exists(file))
			{
				return;
			}

			_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
				?? new Dictionary<string, string>();
			ShowUnlockRequirements.logger?.LogInfo("Loaded " + language + " options text (" + _entries.Count + " entries)");
		}
		catch (Exception ex)
		{
			// A missing or malformed language file must not break the options screen.
			ShowUnlockRequirements.logger?.LogWarning("Could not read options language file: " + ex.Message);
		}
	}
}
