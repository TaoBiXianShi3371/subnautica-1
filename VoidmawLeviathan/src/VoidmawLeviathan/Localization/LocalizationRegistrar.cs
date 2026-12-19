using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace VoidmawLeviathan;

internal static class LocalizationRegistrar
{
	private const string FolderName = "language";

	private const string EnglishFileName = "English.json";

	public static void Load()
	{
		string directory = Path.GetDirectoryName(typeof(Plugin).Assembly.Location);
		if (string.IsNullOrEmpty(directory))
		{
			return;
		}
		string folder = Path.Combine(directory, FolderName);
		if (!Directory.Exists(folder))
		{
			Plugin.Log?.LogWarning("Language folder not found at: " + folder);
			return;
		}
		string[] files = Directory.GetFiles(folder, "*.json", SearchOption.TopDirectoryOnly);
		Array.Sort(files, StringComparer.OrdinalIgnoreCase);
		foreach (string file in files)
		{
			string fileName = Path.GetFileName(file);
			string language = Path.GetFileNameWithoutExtension(file);
			Dictionary<string, string> lines;
			try
			{
				lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
			}
			catch (Exception ex)
			{
				Plugin.Log?.LogWarning("Failed to read language file '" + fileName + "': " + ex.Message);
				continue;
			}
			if (lines == null || lines.Count == 0)
			{
				Plugin.Log?.LogWarning("Language file is empty, skipping: " + fileName);
				continue;
			}
			if (string.Equals(fileName, EnglishFileName, StringComparison.OrdinalIgnoreCase))
			{
				// English.json is only a reference/fallback key table. English display names are
				// registered explicitly through PrefabInfo.WithTechType and the encyclopedia API.
				continue;
			}
			LanguageHandler.RegisterLocalization(language, lines);
			Plugin.Log?.LogInfo("Loaded " + language + " language lines (" + lines.Count + " entries).");
		}
	}
}
