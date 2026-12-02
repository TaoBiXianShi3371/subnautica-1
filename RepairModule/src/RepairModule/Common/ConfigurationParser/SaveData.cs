using System.Collections.Generic;

namespace Common.ConfigurationParser;

public class SaveData : List<SaveData>
{
	public string Section { get; private set; }

	public string Key { get; private set; }

	public string Value { get; private set; }

	public SaveData(string section, string key, string value)
	{
		Section = section;
		Key = key;
		Value = value;
	}
}
