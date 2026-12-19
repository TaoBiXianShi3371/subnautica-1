using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace StimulantMod;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity table for
/// translators and is deliberately not registered (the English lines come from the prefab itself).
/// </summary>
internal static class Localization
{
	private const string English = "English";

	public static void Register()
	{
		try
		{
			string folder = Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");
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
					StimulantPlugin.Log?.LogWarning("Stimulant: could not read language file '" + file + "': " + ex.Message);
				}
			}
		}
		catch (Exception ex)
		{
			StimulantPlugin.Log?.LogWarning("Stimulant: could not register language files: " + ex.Message);
		}
	}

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
