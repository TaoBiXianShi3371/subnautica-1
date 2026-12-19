using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace BelowZeroCreatures;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is an identity table for
/// translators and is intentionally not registered: the English lines are filled at runtime from
/// the Below Zero installation's language files (BZtoSNLoader) and registering English again
/// would overwrite them.
/// </summary>
internal static class Localization
{
	public const string FolderName = "language";

	private const string English = "English";

	private static string ModFolder => Path.GetDirectoryName(typeof(Localization).Assembly.Location);

	public static void Register()
	{
		string folder = Path.Combine(ModFolder, FolderName);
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
				Plugin.Logger.LogInfo($"Registered {lines.Count} '{language}' language lines.");
			}
			catch (Exception ex)
			{
				Plugin.Logger.LogError($"Could not register language file '{file}': {ex.Message}");
			}
		}
	}
}
