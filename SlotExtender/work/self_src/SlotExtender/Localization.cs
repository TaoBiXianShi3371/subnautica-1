using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace SlotExtender;

internal static class Localization
{
	private const string LanguageFolder = "language";

	private static Dictionary<string, string> _table;

	internal static void Load(string assemblyPath)
	{
		try
		{
			string directoryName = Path.GetDirectoryName(assemblyPath);
			if (!string.IsNullOrEmpty(directoryName))
			{
				string path = Path.Combine(directoryName, "language", "Chinese (Simplified).json");
				if (File.Exists(path))
				{
					_table = JsonConvert.DeserializeObject<Dictionary<string, string>>(File.ReadAllText(path));
				}
			}
		}
		catch
		{
			_table = null;
		}
	}

	internal static string Get(string key)
	{
		if (_table != null && _table.TryGetValue(key, out var value) && !string.IsNullOrEmpty(value))
		{
			return value;
		}
		return key;
	}
}
