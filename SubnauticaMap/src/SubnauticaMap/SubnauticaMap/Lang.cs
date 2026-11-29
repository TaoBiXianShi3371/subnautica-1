using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using LitJson;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SubnauticaMap;

public static class Lang
{
	public static void LoadLanguageFile(string language)
	{
		string path = Path.Combine(Mod.Dir, "lang/", language + ".json");
		if (!File.Exists(path))
		{
			Debug.Log((object)(language + " localization not found."));
		}
		JsonData val;
		using (StreamReader streamReader = new StreamReader(path))
		{
			try
			{
				val = JsonMapper.ToObject((TextReader)streamReader);
			}
			catch (Exception ex)
			{
				Debug.LogException(ex);
				return;
			}
		}
		Dictionary<string, string> value = Traverse.Create((object)Language.main).Field("strings").GetValue<Dictionary<string, string>>();
		foreach (string key in val.Keys)
		{
			value[key] = (string)val[key];
		}
	}
}
