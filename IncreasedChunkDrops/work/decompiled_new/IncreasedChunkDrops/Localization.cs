using System;
using System.Collections.Generic;
using System.IO;
using BepInEx.Logging;
using Newtonsoft.Json;
using UnityEngine;

namespace IncreasedChunkDrops;

internal static class Localization
{
	private static Dictionary<string, string> entries = new Dictionary<string, string>();

	private static bool loaded;

	private static string LanguageDir => Path.Combine(Path.GetDirectoryName(typeof(Localization).Assembly.Location), "language");

	public static string Translate(string text)
	{
		if (string.IsNullOrEmpty(text))
		{
			return text;
		}
		EnsureLoaded();
		if (!entries.TryGetValue(text, out var value))
		{
			return text;
		}
		return value;
	}

	private static void EnsureLoaded()
	{
		if (loaded)
		{
			return;
		}
		loaded = true;
		try
		{
			string text = (((Object)(object)Language.main != (Object)null) ? Language.main.GetCurrentLanguage() : "English");
			string path = Path.Combine(LanguageDir, text + ".json");
			if (File.Exists(path))
			{
				entries = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path)) ?? new Dictionary<string, string>();
				ManualLogSource logSource = Main.logSource;
				if (logSource != null)
				{
					logSource.LogInfo((object)$"Loaded {text} options text ({entries.Count} entries)");
				}
			}
		}
		catch (Exception ex)
		{
			ManualLogSource logSource2 = Main.logSource;
			if (logSource2 != null)
			{
				logSource2.LogWarning((object)("Could not read options language file: " + ex.Message));
			}
		}
	}
}
