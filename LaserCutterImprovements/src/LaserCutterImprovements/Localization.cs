using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace LaserCutterImprovements;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity key table
/// for translators and is deliberately not registered (English text comes from PrefabInfo).
/// </summary>
internal static class Localization
{
	private const string English = "English";

	private static readonly string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	public static void Register()
	{
		string folder = Path.Combine(ModFolder, "language");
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
				var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				LanguageHandler.RegisterLocalization(language, lines);
				Main_Plugin.Log?.LogInfo($"Registered {lines.Count} '{language}' language lines.");
			}
			catch (Exception ex)
			{
				Main_Plugin.Log?.LogWarning("Could not read language file '" + file + "': " + ex.Message);
			}
		}
	}
}
