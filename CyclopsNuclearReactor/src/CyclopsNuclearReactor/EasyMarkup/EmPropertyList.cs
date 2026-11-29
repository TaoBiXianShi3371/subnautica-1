using System;
using System.Collections;
using System.Collections.Generic;

namespace EasyMarkup;

internal class EmPropertyList<T> : EmProperty, IEnumerable<T>, IEnumerable where T : IConvertible
{
	private static HashSet<char> ListDelimeters { get; } = new HashSet<char> { ',', ';' };


	public override bool HasValue => Values.Count > 0;

	public T this[int index] => Values[index];

	public int Count => Values.Count;

	public IList<T> Values { get; } = new List<T>();


	public void Add(T item)
	{
		Values.Add(item);
	}

	public void Clear()
	{
		Values.Clear();
	}

	public IEnumerator<T> GetEnumerator()
	{
		return Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Values.GetEnumerator();
	}

	public EmPropertyList(string key)
	{
		base.Key = key;
	}

	public EmPropertyList(string key, IEnumerable<T> values)
		: this(key)
	{
		Values = new List<T>();
		foreach (T value in values)
		{
			Values.Add(value);
		}
	}

	public override string ToString()
	{
		if (!HasValue && base.Optional)
		{
			return string.Empty;
		}
		string text = $"{base.Key}{':'}";
		foreach (T value in Values)
		{
			text += $"{EmProperty.EscapeSpecialCharacters(value.ToString())}{','}";
		}
		text = text.TrimEnd(',');
		return text + ";";
	}

	protected override string ExtractValue(StringBuffer fullString)
	{
		string text = string.Empty;
		do
		{
			string text2 = EmProperty.ReadUntilDelimiter(fullString, ListDelimeters);
			Values.Add(ConvertFromSerial(text2));
			text = text + text2 + ",";
		}
		while (fullString.Count > 0 && fullString.PeekStart() != ';');
		return text.TrimEnd(',');
	}

	internal override EmProperty Copy()
	{
		return new EmPropertyList<T>(base.Key, Values)
		{
			Optional = base.Optional
		};
	}

	public virtual T ConvertFromSerial(string value)
	{
		Type typeFromHandle = typeof(T);
		try
		{
			return typeFromHandle.IsEnum ? ((T)Enum.Parse(typeFromHandle, value, ignoreCase: true)) : ((T)Convert.ChangeType(value, typeof(T)));
		}
		catch
		{
			return default(T);
		}
	}

	internal override bool ValueEquals(EmProperty other)
	{
		if (other is EmPropertyList<T> emPropertyList)
		{
			if (Count != emPropertyList.Count)
			{
				return false;
			}
			for (int i = 0; i < Count; i++)
			{
				if (!this[i].Equals(emPropertyList[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
