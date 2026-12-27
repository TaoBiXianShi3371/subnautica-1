using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace LightSaberModN;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity table for
/// translators and is deliberately not registered (English text comes from the prefab info and the
/// English keys themselves).
/// </summary>
internal static class Localization
{
	private const string English = "English";

	public const string OptionsTitle = "Light Saber Mod Options";
	public const string DamageTooltip = "Multiplier applied to the light saber's base damage (80). Default 2 = 160 damage.";
	public const string DistanceTooltip = "Multiplier applied to the light saber's base attack range (5 m). Default 2 = 10 m.";
	public const string SoundVolumeTooltip = "Volume level for the light saber's sounds. 1-10 (10 = original max volume 0.75). Default 1.";
	public const string BrightnessTooltip = "Brightness level for the light saber's light and blade glow. 1-10 (10 = original brightness). Default 8.";

	public static void Register(string modFolder)
	{
		string folder = Path.Combine(modFolder, "language");
		if (!Directory.Exists(folder))
		{
			Plugin.Log.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
				Plugin.Log.LogInfo($"Registered {lines.Count} '{language}' language lines.");
			}
			catch (Exception ex)
			{
				Plugin.Log.LogError($"Could not register language file '{file}': {ex.Message}");
			}
		}
	}

	/// <summary>Returns the active-language text for an English string, or the string itself.</summary>
	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}

		Language language = Language.main;
		return language != null ? language.Get(text) : text;
	}
}
