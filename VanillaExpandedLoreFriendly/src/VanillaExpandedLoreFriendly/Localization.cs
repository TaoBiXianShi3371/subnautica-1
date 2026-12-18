using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using Newtonsoft.Json;
using Nautilus.Handlers;

namespace VanillaExpandedLoreFriendly;

/// <summary>
/// Loads language/&lt;language&gt;.json. Keys are the English default strings (for Lang fields,
/// option labels and the Mods heading) plus prefab ClassIDs / Tooltip_ClassIDs. English.json is
/// only the key table and is never registered through Nautilus.
/// </summary>
internal static class Localization
{
	private const string FolderName = "language";
	private const string English = "English";

	public static readonly Lang EnglishLang = new Lang();

	private static readonly string ModFolder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);

	private static Dictionary<string, string> entries;
	private static string loadedLanguage;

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
				var lines = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8));
				if (lines == null || lines.Count == 0)
				{
					continue;
				}

				var prefabLines = new Dictionary<string, string>();
				foreach (KeyValuePair<string, string> line in lines)
				{
					if (IsPrefabKey(line.Key))
					{
						prefabLines[line.Key] = line.Value;
					}
				}

				if (prefabLines.Count > 0)
				{
					LanguageHandler.RegisterLocalization(language, prefabLines);
				}
			}
			catch (Exception ex)
			{
				Plugin.Logger?.LogWarning("Could not register language file '" + file + "': " + ex.Message);
			}
		}
	}

	public static void Apply(Lang lang)
	{
		if (lang == null)
		{
			return;
		}

		EnsureLoaded();
		if (entries == null || entries.Count == 0)
		{
			return;
		}

		foreach (FieldInfo field in typeof(Lang).GetFields(BindingFlags.Public | BindingFlags.Instance))
		{
			if (field.FieldType != typeof(string))
			{
				continue;
			}

			string value = (string)field.GetValue(lang);
			if (!string.IsNullOrEmpty(value) && entries.TryGetValue(value, out string translated))
			{
				field.SetValue(lang, translated);
			}
		}
	}

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		EnsureLoaded();
		return entries != null && entries.TryGetValue(text, out string value) ? value : text;
	}

	private static void EnsureLoaded()
	{
		string language = Language.main != null ? Language.main.GetCurrentLanguage() : English;
		if (entries != null && string.Equals(loadedLanguage, language, StringComparison.Ordinal))
		{
			return;
		}

		loadedLanguage = language;
		entries = new Dictionary<string, string>();
		if (string.Equals(language, English, StringComparison.OrdinalIgnoreCase))
		{
			return;
		}

		try
		{
			string file = Path.Combine(ModFolder, FolderName, language + ".json");
			if (File.Exists(file))
			{
				entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(file, Encoding.UTF8))
					?? new Dictionary<string, string>();
			}
		}
		catch (Exception ex)
		{
			Plugin.Logger?.LogWarning("Could not read language file: " + ex.Message);
		}
	}

	private static bool IsPrefabKey(string key)
	{
		if (key.StartsWith("ve_", StringComparison.OrdinalIgnoreCase)
			|| key.StartsWith("Tooltip_ve_", StringComparison.OrdinalIgnoreCase))
		{
			return true;
		}

		foreach (string id in new[]
		{
			"turretblastermk1_ammo", "turretplasma_ammo", "turrettorpedo_ammo"
		})
		{
			if (key == id || key == "Tooltip_" + id)
			{
				return true;
			}
		}

		return false;
	}
}
