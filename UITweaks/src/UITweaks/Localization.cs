using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Newtonsoft.Json;
using Nautilus.Handlers;

namespace UITweaks
{
	using Common;

	// Registers all language/*.json files except English.json (English is the fallback key / code default,
	// and registering English.json into Nautilus' English row would overwrite other mods' TechType names).
	internal static class Localization
	{
		public static void Initialize()
		{
			// option choice labels that may be missing from the game's own language tables
			LanguageHandler.SetLanguageLine("Default", "Default", "English");
			LanguageHandler.SetLanguageLine("Tight", "Tight", "English");
			LanguageHandler.SetLanguageLine("Compact", "Compact", "English");

			string dir = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "language");
			if (!Directory.Exists(dir))
				return;

			foreach (var file in Directory.GetFiles(dir, "*.json"))
			{
				string language = Path.GetFileNameWithoutExtension(file);
				if (language.Equals("English", StringComparison.OrdinalIgnoreCase))
					continue;

				try
				{
					var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));
					if (lines == null || lines.Count == 0)
						continue;

					LanguageHandler.RegisterLocalization(language, lines);
					Log.msg($"Loaded {language} localization ({lines.Count} entries)", Log.MsgType.INFO);
				}
				catch (Exception e)
				{
					Log.msg(e, $"Loading localization file '{file}'");
				}
			}
		}
	}
}
