using System;
using System.Collections.Generic;
using System.IO;
using LitJson;
using Nautilus.Handlers;

namespace BZtoSNLoader;

public static class BZLocalizationLoader
{
	private static Dictionary<string, string> CachedLocalization { get; set; }

	private static string CurrentlyCachedLanguageName { get; set; }

	internal static void Register()
	{
		WaitScreenHandler.RegisterLateLoadTask("Below Zero to Subnautica Loader", (Action<WaitScreenHandler.WaitScreenTask>)OnLoadingScreenEnd, (string)null);
	}

	public static string[] GetLocalization(string[] requestedKeys, bool warnMissing, string languageOverride = null)
	{
		BZGameData.ThrowIfNotFound();
		if (!WaitScreen.IsWaiting)
		{
			throw new Exception("Below Zero localization cannot be accessed outside of the WaitScreen.");
		}
		string text = ((!string.IsNullOrEmpty(languageOverride)) ? languageOverride : Language.main.GetCurrentLanguage());
		string localizationFilePath = BZGameData.GetLocalizationFilePath(text + ".json");
		if (!File.Exists(localizationFilePath))
		{
			Plugin.Logger.LogError((object)("Failed to find language file by name " + text + "; falling back!"));
			text = "English";
			localizationFilePath = BZGameData.GetLocalizationFilePath("English.json");
			if (!File.Exists(localizationFilePath))
			{
				throw new FileNotFoundException("Below Zero localization files not found (path: '" + localizationFilePath + "').");
			}
		}
		CacheLocalizationLanguage(localizationFilePath, text);
		string[] array = new string[requestedKeys.Length];
		for (int i = 0; i < requestedKeys.Length; i++)
		{
			if (CachedLocalization.TryGetValue(requestedKeys[i], out var value))
			{
				array[i] = value;
				continue;
			}
			if (warnMissing)
			{
				Plugin.Logger.LogWarning((object)("Translation not found for key '" + requestedKeys[i] + "'"));
			}
			array[i] = requestedKeys[i];
		}
		return array;
	}

	private static void CacheLocalizationLanguage(string filePath, string languageName)
	{
		Dictionary<string, string> cachedLocalization = CachedLocalization;
		if (cachedLocalization != null && cachedLocalization.Count > 0 && languageName.Equals(CurrentlyCachedLanguageName, StringComparison.InvariantCultureIgnoreCase))
		{
			return;
		}
		CurrentlyCachedLanguageName = languageName;
		using StreamReader streamReader = new StreamReader(filePath);
		JsonData val;
		try
		{
			val = JsonMapper.ToObject((TextReader)streamReader);
		}
		catch
		{
			Plugin.Logger.LogError((object)("Exception thrown while loading localization for language '" + languageName + "'."));
			throw;
		}
		CachedLocalization?.Clear();
		CachedLocalization = new Dictionary<string, string>();
		foreach (string key in val.Keys)
		{
			CachedLocalization[key] = (string)val[key];
		}
		Plugin.Logger.LogInfo((object)$"Loaded {val.Count} entries from Below Zero localization.");
	}

	private static void OnLoadingScreenEnd(WaitScreenHandler.WaitScreenTask task)
	{
		CachedLocalization?.Clear();
		CachedLocalization = null;
		CurrentlyCachedLanguageName = null;
	}
}
