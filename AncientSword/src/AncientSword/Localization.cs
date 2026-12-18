using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Nautilus.Handlers;
using Newtonsoft.Json;

namespace AncientSword;

/// <summary>
/// Registers language/&lt;language&gt;.json with Nautilus. English.json is the identity table for
/// translators and is deliberately not registered (English text comes from the prefab info).
/// </summary>
internal static class Localization
{
	public const string FolderName = "language";
	private const string English = "English";

	public static void Register(string modFolder)
	{
		string folder = Path.Combine(modFolder, FolderName);
		if (!Directory.Exists(folder))
		{
			AncientSword.Log.LogWarning($"Language folder '{folder}' is missing; only English will be shown.");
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
			}
			catch (Exception ex)
			{
				AncientSword.Log.LogError($"Could not register language file '{file}': {ex.Message}");
			}
		}
	}
}
