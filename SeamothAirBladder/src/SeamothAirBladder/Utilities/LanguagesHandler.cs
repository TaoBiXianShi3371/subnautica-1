using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace SeamothAirBladder.Utilities;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is only the key table and is
/// never registered, so it cannot overwrite localized TechType lines. Runtime strings that are
/// looked up directly through Language.main.Get / TryGet get English defaults here.
/// </summary>
public static class LanguagesHandler
{
	private const string English = "English";

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? string.Empty, "language");

	public static void GlobalPatch()
	{
		LanguageHandler.SetLanguageLine("SeamothAirBladderModule_MaxOneInstalled", "Air bladder system already installed", English);
		LanguageHandler.SetLanguageLine("Options.SeamothAirBladder_BuoyancyForce", "Buoyancy Force", English);
		LanguageHandler.SetLanguageLine(
			"Options.SeamothAirBladder_BuoyancyForce.Tooltip",
			"Adjusts the upward force applied when the Seamoth air bladder is activated. Higher values result in faster ascents.",
			English);

		if (!Directory.Exists(LanguageDir))
		{
			return;
		}

		foreach (string file in Directory.GetFiles(LanguageDir, "*.json"))
		{
			string language = Path.GetFileNameWithoutExtension(file);
			if (string.IsNullOrEmpty(language) || string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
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
				Plugin.Log?.LogWarning("Could not register language file '" + Path.GetFileName(file) + "': " + ex.Message);
			}
		}
	}
}
