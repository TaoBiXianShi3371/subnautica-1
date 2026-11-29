using System;
using System.Collections.Generic;
using System.IO;

using Newtonsoft.Json;

using Nautilus.Handlers;

namespace HabitatPlatform
{
	// loads <mod folder>\language\<GameLanguage>.json
	// file name must match the game language name, e.g. "English.json", "Russian.json", "Chinese (Simplified).json"
	static class Localization
	{
		static readonly Dictionary<string, string> lines = new();

		public static void load()
		{
			string dir = Path.Combine(Plugin.ModFolder, "language");

			if (!Directory.Exists(dir))
			{
				$"localization folder not found: {dir}".logWarn();
				return;
			}

			foreach (string file in Directory.GetFiles(dir, "*.json"))
			{
				string language = Path.GetFileNameWithoutExtension(file);

				try
				{
					var dict = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file));

					if (dict == null)
						continue;

					foreach (KeyValuePair<string, string> pair in dict)
					{
						if (string.IsNullOrEmpty(pair.Key) || pair.Value == null)
							continue;

						LanguageHandler.SetLanguageLine(pair.Key, pair.Value, language);

						if (language == "English")
							lines[pair.Key] = pair.Value;
					}

					$"loaded {dict.Count} language lines for '{language}'".logDbg();
				}
				catch (Exception e)
				{
					$"failed to load language file '{file}': {e}".logError();
				}
			}
		}

		// fallback for texts that are not registered as language lines (e.g. the craft tree tab)
		public static string get(string key)
		{
			try
			{
				if (Language.main)
				{
					string text = Language.main.Get(key);

					if (!string.IsNullOrEmpty(text) && text != key)
						return text;
				}
			}
			catch
			{
				// ignored
			}

			return lines.TryGetValue(key, out string value)? value: key;
		}
	}
}
