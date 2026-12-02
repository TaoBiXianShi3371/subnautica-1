using System.Collections.Generic;

namespace Common.ConfigurationParser;

public class ConfigDataNew
{
	public string Section { get; private set; }

	public Dictionary<string, string> KeyValues { get; private set; }

	public string[] Keys { get; private set; }

	public string[] Values { get; private set; }

	public ConfigDataNew(string section, Dictionary<string, string> keyValues)
	{
		Section = section;
		KeyValues = keyValues;
		Keys = new string[keyValues.Count];
		Values = new string[keyValues.Count];
		int num = 0;
		foreach (KeyValuePair<string, string> keyValue in keyValues)
		{
			Keys[num] = keyValue.Key;
			Values[num] = keyValue.Value;
			num++;
		}
	}
}
