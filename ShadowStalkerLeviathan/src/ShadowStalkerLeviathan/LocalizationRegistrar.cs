using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace ShadowStalkerLeviathanMod;

/// <summary>
/// Loads language/*.json files shipped next to the DLL. English.json is only a reference key table
/// and is never registered into Nautilus (English text is registered through the prefab/encyclopedia APIs).
/// </summary>
internal static class LocalizationRegistrar
{
	private const string FolderName = "language";

	private const string EnglishFileName = "English.json";

	public static void Load()
	{
		string directory = Plugin.ModDirectory;
		if (string.IsNullOrEmpty(directory))
		{
			return;
		}
		string folder = Path.Combine(directory, FolderName);
		if (!Directory.Exists(folder))
		{
			return;
		}
		string[] files = Directory.GetFiles(folder, "*.json", SearchOption.TopDirectoryOnly);
		Array.Sort(files, StringComparer.OrdinalIgnoreCase);
		foreach (string file in files)
		{
			string fileName = Path.GetFileName(file);
			string language = Path.GetFileNameWithoutExtension(file);
			if (string.Equals(fileName, EnglishFileName, StringComparison.OrdinalIgnoreCase))
			{
				continue;
			}
			Dictionary<string, string> lines;
			try
			{
				lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
			}
			catch (Exception ex)
			{
				Plugin.ModLogger?.LogWarning("Failed to read language file '" + fileName + "': " + ex.Message);
				continue;
			}
			if (lines == null || lines.Count == 0)
			{
				continue;
			}
			LanguageHandler.RegisterLocalization(language, lines);
			Plugin.ModLogger?.LogInfo("Loaded " + language + " language lines (" + lines.Count + " entries).");
		}
	}

	public static string Translate(string key)
	{
		if (Language.main == null || string.IsNullOrEmpty(key))
		{
			return key;
		}
		string text = Language.main.Get(key);
		return string.IsNullOrEmpty(text) ? key : text;
	}
}
