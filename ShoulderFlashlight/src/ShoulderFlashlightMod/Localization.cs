using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace ShoulderFlashlightMod;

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
				Dictionary<string, string> lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
			}
			catch (Exception ex)
			{
				Plugin.Log?.LogWarning("Could not register language file '" + Path.GetFileName(file) + "': " + ex.Message);
			}
		}
	}
}
