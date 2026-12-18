using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace Night_Vision_Update;

internal static class Localization
{
	private const string English = "English";

	public static void Register()
	{
		string folder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "language");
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
				var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				NightVisionChipMain.logger?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}
}
