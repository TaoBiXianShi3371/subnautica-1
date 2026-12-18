using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace KallieʼsPropPack;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is kept as the key table
/// for translators and is deliberately not registered as an English language file.
/// </summary>
internal static class Localization
{
	public const string FolderName = "language";

	private const string English = "English";

	public static void Register()
	{
		string modFolder = Path.GetDirectoryName(typeof(Localization).Assembly.Location);
		if (string.IsNullOrEmpty(modFolder))
		{
			return;
		}
		string folder = Path.Combine(modFolder, FolderName);
		if (!Directory.Exists(folder))
		{
			Plugin.Logger.LogWarning("Language folder '" + folder + "' is missing; only English defaults will be shown.");
			return;
		}
		foreach (string file in Directory.GetFiles(folder, "*.json"))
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
				Plugin.Logger.LogError("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}

	/// <summary>Returns the active-language text for an English key, or the key itself.</summary>
	public static string Translate(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}
		Language language = Language.main;
		return language != null ? language.Get(key) : key;
	}
}
