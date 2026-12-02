using System;
using System.Collections.Generic;
using System.Text;

namespace Common.ConfigurationParser;

public class Section : Dictionary<string, string>
{
	public string Name { get; private set; }

	public Section(string name)
	{
		Name = name;
	}

	public string GetKeyValue(string key)
	{
		try
		{
			return base[key];
		}
		catch
		{
			Console.WriteLine("Parser Error! [" + key + "] is missing!");
			return key;
		}
	}

	public void SetKeyValue(string key, string value)
	{
		base[key] = value;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.AppendFormat("[" + Name + "]\r\n");
		using (Enumerator enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				KeyValuePair<string, string> current = enumerator.Current;
				stringBuilder.AppendFormat(current.Key + ": " + current.Value + "\r\n");
			}
		}
		return stringBuilder.ToString();
	}
}
