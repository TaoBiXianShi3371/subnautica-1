using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using BepInEx.Logging;
using HarmonyLib;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace DaftAppleGames.MoreAquariums;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus and translates strings that
/// Nautilus does not resolve itself (the Mods heading). English.json is the key table
/// for translators and is deliberately not registered.
/// </summary>
internal static class Localization
{
	private const string FolderName = "language";
	private const string English = "English";

	private static Dictionary<string, string> _entries;
	private static string _loadedLanguage;

	private static string LanguageDir =>
		Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location) ?? string.Empty, FolderName);

	public static void Register()
	{
		string folder = LanguageDir;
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
				if (lines != null && lines.Count > 0)
				{
					LanguageHandler.RegisterLocalization(language, lines);
				}
			}
			catch (Exception ex)
			{
				LogWarning("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}

	/// <summary>Returns the active-language text for a key, or the key itself.</summary>
	public static string Translate(string key)
	{
		if (string.IsNullOrEmpty(key))
		{
			return key;
		}
		EnsureLoaded();
		return _entries != null && _entries.TryGetValue(key, out string value) ? value : key;
	}

	private static void EnsureLoaded()
	{
		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
		if (string.Equals(language, _loadedLanguage, StringComparison.Ordinal))
		{
			return;
		}
		_loadedLanguage = language;
		_entries = null;
		if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}
		try
		{
			string file = Path.Combine(LanguageDir, language + ".json");
			if (File.Exists(file))
			{
				_entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
			}
		}
		catch (Exception ex)
		{
			LogWarning("Could not read language file: " + ex.Message);
		}
	}

	private static void LogWarning(string message)
	{
		ManualLogSource log = MoreAquariumsPlugin.Log;
		if (log != null)
		{
			log.LogWarning(message);
		}
	}
}

[HarmonyPatch(typeof(uGUI_TabbedControlsPanel), nameof(uGUI_TabbedControlsPanel.AddHeading))]
internal static class AddHeading_Localize
{
	[HarmonyPrefix]
	private static void Prefix(ref string label)
	{
		label = Localization.Translate(label);
	}
}
