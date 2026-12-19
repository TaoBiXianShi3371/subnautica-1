using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace PanoramicWindows;

/// <summary>
/// Registers the mod's language files with Nautilus. English.json is only the key reference for
/// translators and is deliberately never registered (the game falls back to the key itself).
/// </summary>
internal static class Localization
{
	private const string English = "English";

	public static void Register(string modFolder)
	{
		string folder = Path.Combine(modFolder, "language");
		if (!Directory.Exists(folder))
		{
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
				Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}
				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				UnityEngine.Debug.LogWarning("PanoramicWindows: could not register language file '" + Path.GetFileName(file) + "': " + ex.Message);
			}
		}
	}
}
