using System.Collections.Generic;
using System.IO;

namespace Common.ConfigurationParser;

public class ParserHelper
{
	public static void CreateDefaultConfigFile(string filename, string programName, string version, List<ConfigData> configData)
	{
		File.WriteAllText(filename, "[" + programName + "]\r\nVersion: " + version + "\r\n");
		if (configData == null)
		{
			return;
		}
		Parser parser = new Parser(filename);
		foreach (ConfigData configDatum in configData)
		{
			if (!parser.IsExistsSection(configDatum.Section))
			{
				parser.AddNewSection(configDatum.Section);
			}
			parser.SetKeyValueInSection(configDatum.Section, configDatum.Key, configDatum.Value);
		}
	}

	public static void CreateSaveGameFile(string path, string programName, string version, List<SaveData> saveDatas)
	{
		File.WriteAllText(path, "[" + programName + "]\r\nVersion: " + version + "\r\n");
		Parser parser = new Parser(path);
		if (saveDatas == null)
		{
			return;
		}
		foreach (SaveData saveData in saveDatas)
		{
			if (!parser.IsExistsSection(saveData.Section))
			{
				parser.AddNewSection(saveData.Section);
			}
			parser.SetKeyValueInSection(saveData.Section, saveData.Key, saveData.Value);
		}
	}

	public static void AddInfoText(string filename, string key, string value)
	{
		Parser parser = new Parser(filename);
		if (!parser.IsExistsSection("Information"))
		{
			parser.AddNewSection("Information");
		}
		parser.SetKeyValueInSection("Information", key, value);
	}

	public static string GetKeyValue(string filename, string section, string key)
	{
		Parser parser = new Parser(filename);
		if (parser.IsExistsKey(section, key))
		{
			return parser.GetKeyValueFromSection(section, key);
		}
		return string.Empty;
	}

	public static Dictionary<string, string> GetAllKeyValuesFromSection(string filename, string section, string[] keys)
	{
		Parser parser = new Parser(filename);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!parser.IsExistsSection(section))
		{
			dictionary.Add(section, "Error");
			return dictionary;
		}
		foreach (string text in keys)
		{
			if (parser.IsExistsKey(section, text))
			{
				dictionary.Add(text, parser.GetKeyValueFromSection(section, text));
			}
			else
			{
				dictionary.Add(section, text);
			}
		}
		return dictionary;
	}

	public static Dictionary<string, string> GetAllKVPFromSection(string filename, string section)
	{
		Parser parser = new Parser(filename);
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!parser.IsExistsSection(section))
		{
			return dictionary;
		}
		foreach (KeyValuePair<string, string> item in parser.GetSection(section))
		{
			dictionary.Add(item.Key, item.Value);
		}
		return dictionary;
	}

	public static void SetKeyValue(string filename, string section, string key, string value)
	{
		Parser parser = new Parser(filename);
		if (!parser.IsExistsSection(section))
		{
			parser.AddNewSection(section);
		}
		parser.SetKeyValueInSection(section, key, value);
	}

	public static bool SetAllKeyValuesInSection(string filename, string section, Dictionary<string, string> keyValuePairs)
	{
		Parser parser = new Parser(filename);
		if (!parser.IsExistsSection(section))
		{
			parser.AddNewSection(section);
		}
		if (keyValuePairs.Count == 0)
		{
			parser.ClearAndWrite(section);
			return true;
		}
		foreach (KeyValuePair<string, string> keyValuePair in keyValuePairs)
		{
			parser.SetKeyValueInSection(section, keyValuePair.Key, keyValuePair.Value);
		}
		return true;
	}

	public static bool CheckSectionKeys(string filename, string section, string[] keys)
	{
		Parser parser = new Parser(filename);
		if (!parser.IsExistsSection(section))
		{
			return false;
		}
		foreach (string key in keys)
		{
			if (!parser.IsExistsKey(section, key))
			{
				return false;
			}
		}
		return true;
	}

	public static bool CheckSectionKey(string filename, string section, string key)
	{
		if (!new Parser(filename).IsExistsKey(section, key))
		{
			return false;
		}
		return true;
	}

	public static bool CheckSectionValuesExists(string filename, string section)
	{
		Parser parser = new Parser(filename);
		if (!parser.IsExistsSection(section))
		{
			return false;
		}
		foreach (KeyValuePair<string, string> item in parser.GetSection(section))
		{
			if (!parser.IsExistsKeyValue(section, item.Key))
			{
				return false;
			}
		}
		return true;
	}

	public static void ClearSection(string filename, string section)
	{
		new Parser(filename).ClearAndWrite(section);
	}
}
