using System;
using System.Collections;
using System.Collections.Generic;

namespace EasyMarkup;

public class EmPropertyCollectionList<ListedType> : EmProperty, IEnumerable<ListedType>, IEnumerable, IValueConfirmation where ListedType : EmPropertyCollection, new()
{
	protected EmPropertyCollection Template;

	public override bool HasValue => Count > 0;

	public Type ItemType => typeof(ListedType);

	public ListedType this[int index] => Values[index];

	public int Count => Values.Count;

	public IList<ListedType> Values { get; } = new List<ListedType>();


	public void Add(ListedType item)
	{
		Values.Add(item);
	}

	public void Remove(ListedType item)
	{
		Values.Remove(item);
	}

	public IEnumerator<ListedType> GetEnumerator()
	{
		return Values.GetEnumerator();
	}

	IEnumerator IEnumerable.GetEnumerator()
	{
		return Values.GetEnumerator();
	}

	public EmPropertyCollectionList(string key)
	{
		base.Key = key;
		Template = new ListedType();
	}

	public override string ToString()
	{
		if (!HasValue && base.Optional)
		{
			return string.Empty;
		}
		string text = $"{base.Key}{':'}";
		foreach (ListedType value in Values)
		{
			text += "(";
			foreach (EmProperty value2 in value.Values)
			{
				if (value2.HasValue || !value2.Optional)
				{
					text += $"{value2}";
				}
			}
			text += $"{')'}{','}";
		}
		return text.TrimEnd(',') + ";";
	}

	protected override string ExtractValue(StringBuffer fullString)
	{
		string text = $"{'('}";
		int num = 0;
		StringBuffer stringBuffer = new StringBuffer();
		do
		{
			ListedType val;
			switch (fullString.PeekStart())
			{
			case ';':
				if (num != 0)
				{
					break;
				}
				goto IL_006c;
			case ',':
				if (num != 0 || fullString.Count <= 0)
				{
					break;
				}
				goto IL_006c;
			case '(':
				num++;
				break;
			case ')':
				{
					num--;
					if (num < 0)
					{
						throw new EmException(UnbalancedContainersError, stringBuffer);
					}
					break;
				}
				IL_006c:
				fullString.PopFromStart();
				val = (ListedType)Template.Copy();
				val.FromString($"{base.Key}{':'}{stringBuffer.ToString()}{';'}");
				Values.Add(val);
				stringBuffer.Clear();
				text += $"{val.SerializedValue}{','}";
				continue;
			}
			stringBuffer.PushToEnd(fullString.PopFromStart());
		}
		while (fullString.Count > 0);
		if (num != 0)
		{
			throw new EmException(UnbalancedContainersError, stringBuffer);
		}
		return text.TrimEnd(',') + ")";
	}

	public override EmProperty Copy()
	{
		return new EmPropertyCollectionList<ListedType>(base.Key)
		{
			Optional = base.Optional
		};
	}

	internal override bool ValueEquals(EmProperty other)
	{
		if (other is EmPropertyCollectionList<ListedType> emPropertyCollectionList)
		{
			if (Count != emPropertyCollectionList.Count)
			{
				return false;
			}
			for (int i = 0; i < Count; i++)
			{
				if (!this[i].Equals(emPropertyCollectionList[i]))
				{
					return false;
				}
			}
			return true;
		}
		return false;
	}
}
