using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace AlterraBinoculars;

/// <summary>
/// Reads language/&lt;language&gt;.json next to the DLL and registers every non-English file with Nautilus
/// (so TechType names/tooltips follow the active game language). English.json is only the key reference
/// and is never registered with Nautilus.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly Dictionary<string, Dictionary<string, string>> Cache = new Dictionary<string, Dictionary<string, string>>();

	private static string LanguageDir
	{
		get
		{
			string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty;
			return Path.Combine(folder, "language");
		}
	}

	public static void Register(ManualLogSource log)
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
				Dictionary<string, string> entries = Read(file);
				if (entries == null || entries.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, entries);
			}
			catch (Exception ex)
			{
				log?.LogWarning("Could not register language file '" + Path.GetFileName(file) + "': " + ex.Message);
			}
		}
	}

	/// <summary>Returns the active-language text for an English key, falling back to the key itself.</summary>
	public static string Translate(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}

		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
		if (string.IsNullOrEmpty(language) || string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
		{
			return key;
		}

		Dictionary<string, string> entries = Load(language);
		return entries != null && entries.TryGetValue(key, out string value) ? value : key;
	}

	private static Dictionary<string, string> Load(string language)
	{
		if (Cache.TryGetValue(language, out Dictionary<string, string> cached))
		{
			return cached;
		}

		Dictionary<string, string> entries = null;
		try
		{
			string file = Path.Combine(LanguageDir, language + ".json");
			if (File.Exists(file))
			{
				entries = Read(file);
			}
		}
		catch (Exception)
		{
			entries = null;
		}

		Cache[language] = entries;
		return entries;
	}

	private static Dictionary<string, string> Read(string file)
	{
		return JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
	}
}
