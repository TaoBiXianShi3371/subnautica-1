using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace SeaStraw;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the key table for
/// translators and is deliberately never registered with Nautilus: English item names/tooltips come
/// from the prefab constructors and English option text is the label/tooltip string itself.
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly string LanguageFolder =
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, "language");

	internal static void Register()
	{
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
				SeaStraw.Logger?.LogWarning("Could not register language file '" + Path.GetFileName(file) + "': " + ex.Message);
			}
		}
	}
}
