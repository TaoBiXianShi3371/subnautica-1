using System;
using System.Collections.Generic;

namespace EasyMarkup;

public abstract class EmPropertyCollection : EmProperty
{
	protected readonly Dictionary<string, EmProperty> Properties;

	public readonly ICollection<EmProperty> Definitions;

	public EmProperty this[string key]
	{
		get
		{
			return Properties[key];
		}
		internal set
		{
			Properties[key] = value;
		}
	}

	public Dictionary<string, EmProperty>.KeyCollection Keys => Properties.Keys;

	public Dictionary<string, EmProperty>.ValueCollection Values => Properties.Values;

	public override bool HasValue
	{
		get
		{
			foreach (EmProperty value in Properties.Values)
			{
				if (value.HasValue)
				{
					return true;
				}
			}
			return false;
		}
	}

	protected ICollection<EmProperty> CopyDefinitions
	{
		get
		{
			List<EmProperty> list = new List<EmProperty>(Properties.Count);
			foreach (EmProperty value in Properties.Values)
			{
				list.Add(value.Copy());
			}
			return list;
		}
	}

	protected EmPropertyCollection(string key, ICollection<EmProperty> definitions)
	{
		base.Key = key;
		Definitions = definitions;
		Properties = new Dictionary<string, EmProperty>(definitions.Count, StringComparer.InvariantCultureIgnoreCase);
		foreach (EmProperty definition in definitions)
		{
			Properties[definition.Key] = definition;
		}
	}

	public override string ToString()
	{
		string text = $"{base.Key}{':'}{'('}";
		foreach (EmProperty value in Properties.Values)
		{
			if (value.HasValue || !value.Optional)
			{
				text += $"{value}";
			}
		}
		return text + $"{')'}{';'}";
	}

	protected override string ExtractValue(StringBuffer fullString)
	{
		string text = $"{'('}";
		int num = 0;
		string text2 = null;
		StringBuffer stringBuffer = new StringBuffer();
		bool flag = false;
		do
		{
			char c = fullString.PeekStart();
			char c2 = c;
			if ((uint)c2 <= 41u)
			{
				if (c2 == '"')
				{
					stringBuffer.PushToEnd(fullString.PopFromStart());
					char c3;
					do
					{
						c3 = fullString.PopFromStart();
						stringBuffer.PushToEnd(c3);
					}
					while (c3 != '"' && fullString.Count > 0);
					continue;
				}
				switch (c2)
				{
				case '(':
					num++;
					break;
				case ')':
					num--;
					if (num < 0)
					{
						throw new EmException(UnbalancedContainersError, stringBuffer);
					}
					break;
				}
			}
			else
			{
				switch (c2)
				{
				case ';':
					if (num == 0 && stringBuffer.PeekEnd() == ')' && fullString.Count == 1)
					{
						flag = true;
					}
					else if (num == 1 && text2 != null)
					{
						stringBuffer.PushToEnd(fullString.PopFromStart());
						if (!Properties.TryGetValue(text2, out var value))
						{
							throw new EmException("Unknown key value: '" + text2 + "'", stringBuffer);
						}
						value.FromString(stringBuffer.ToString());
						stringBuffer.Clear();
						text += value.ToString();
						text2 = null;
					}
					break;
				case ':':
					if (num == 1)
					{
						stringBuffer.PopFromStartIfEquals('(');
						stringBuffer.PopFromStartIfEquals(',');
						text2 = stringBuffer.ToString();
					}
					break;
				case '\\':
					stringBuffer.PushToEnd(fullString.PopFromStart());
					break;
				}
			}
			stringBuffer.PushToEnd(fullString.PopFromStart());
		}
		while (fullString.Count > 0 && !flag);
		if (num != 1)
		{
			throw new EmException(UnbalancedContainersError, stringBuffer);
		}
		return text + ")";
	}

	internal override bool ValueEquals(EmProperty other)
	{
		if (other is EmPropertyCollection emPropertyCollection)
		{
			if (Properties.Count != emPropertyCollection.Properties.Count)
			{
				return false;
			}
			foreach (KeyValuePair<string, EmProperty> property in Properties)
			{
				if (!emPropertyCollection.Properties.TryGetValue(property.Key, out var value))
				{
					return false;
				}
				if (!property.Value.Equals(value))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
