using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;

namespace EasyMarkup;

internal class StringBuffer : Deque<char>, IComparable, IConvertible, IEquatable<StringBuffer>, IEquatable<string>, ICloneable
{
	public bool IsEmpty => base.Count == 0;

	public int Length => base.Count;

	public StringBuffer()
	{
	}

	public StringBuffer(IEnumerable<char> collection)
		: base(collection)
	{
	}

	public StringBuffer(string value)
		: base((IEnumerable<char>)value.ToCharArray())
	{
	}

	public StringBuffer(StringBuffer original)
		: base((IEnumerable<char>)original)
	{
	}

	public StringBuffer(params StringBuffer[] originals)
	{
		for (int i = 0; i < originals.Length; i++)
		{
			foreach (char item in originals[i])
			{
				PushTail(item);
			}
		}
	}

	public StringBuffer(int capacity)
		: base(capacity)
	{
	}

	public object Clone()
	{
		return new StringBuffer(this);
	}

	public StringBuffer Copy()
	{
		return new StringBuffer(this);
	}

	public int CompareTo(object obj)
	{
		return string.Compare(ToString(), obj.ToString(), StringComparison.Ordinal);
	}

	public TypeCode GetTypeCode()
	{
		return TypeCode.Object;
	}

	public bool ToBoolean(IFormatProvider provider)
	{
		return Convert.ToBoolean(ToString(), provider);
	}

	public char ToChar(IFormatProvider provider)
	{
		return Convert.ToChar(ToString(), provider);
	}

	public sbyte ToSByte(IFormatProvider provider)
	{
		return Convert.ToSByte(ToString(), provider);
	}

	public byte ToByte(IFormatProvider provider)
	{
		return Convert.ToByte(ToString(), provider);
	}

	public short ToInt16(IFormatProvider provider)
	{
		return Convert.ToInt16(ToString(), provider);
	}

	public ushort ToUInt16(IFormatProvider provider)
	{
		return Convert.ToUInt16(ToString(), provider);
	}

	public int ToInt32(IFormatProvider provider)
	{
		return Convert.ToInt32(ToString(), provider);
	}

	public uint ToUInt32(IFormatProvider provider)
	{
		return Convert.ToUInt32(ToString(), provider);
	}

	public long ToInt64(IFormatProvider provider)
	{
		return Convert.ToInt64(ToString(), provider);
	}

	public ulong ToUInt64(IFormatProvider provider)
	{
		return Convert.ToUInt64(ToString(), provider);
	}

	public float ToSingle(IFormatProvider provider)
	{
		return Convert.ToSingle(ToString(), provider);
	}

	public double ToDouble(IFormatProvider provider)
	{
		return Convert.ToDouble(ToString(), provider);
	}

	public decimal ToDecimal(IFormatProvider provider)
	{
		return Convert.ToDecimal(ToString(), provider);
	}

	public DateTime ToDateTime(IFormatProvider provider)
	{
		return Convert.ToDateTime(ToString(), provider);
	}

	public string ToString(IFormatProvider provider)
	{
		return ToString();
	}

	public object ToType(Type conversionType, IFormatProvider provider)
	{
		return Convert.ChangeType(ToString(), conversionType, provider);
	}

	public override string ToString()
	{
		if (IsEmpty)
		{
			return string.Empty;
		}
		char[] array = new char[base.Count];
		int num = 0;
		using (IEnumerator<char> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				char current = enumerator.Current;
				array[num] = current;
				num++;
			}
		}
		return new string(array);
	}

	public override int GetHashCode()
	{
		return RuntimeHelpers.GetHashCode(this);
	}

	public bool Equals(string other)
	{
		return ToString() == other;
	}

	public bool Equals(StringBuffer other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		if (base.Count != other.Count)
		{
			return false;
		}
		IEnumerator<char> enumerator = GetEnumerator();
		IEnumerator<char> enumerator2 = other.GetEnumerator();
		bool result = true;
		while (enumerator2.MoveNext() && enumerator.MoveNext())
		{
			if (enumerator.Current != enumerator2.Current)
			{
				result = false;
				break;
			}
		}
		enumerator.Dispose();
		enumerator2.Dispose();
		return result;
	}

	public override bool Equals(object obj)
	{
		if (obj == null)
		{
			return false;
		}
		if (this == obj)
		{
			return true;
		}
		if (obj.GetType() != GetType())
		{
			return false;
		}
		return Equals((StringBuffer)obj);
	}

	public static bool operator ==(StringBuffer a, StringBuffer b)
	{
		return a?.Equals(b) ?? ((object)b == null);
	}

	public static bool operator !=(StringBuffer a, StringBuffer b)
	{
		return !BuffersAreEqual(a, b);
	}

	public static bool operator ==(StringBuffer a, string b)
	{
		return a?.Equals(b) ?? (b == null);
	}

	public static bool operator !=(StringBuffer a, string b)
	{
		return !BufferEqualToString(a, b);
	}

	public static bool operator ==(string a, StringBuffer b)
	{
		return b?.Equals(a) ?? (a == null);
	}

	public static bool operator !=(string a, StringBuffer b)
	{
		return !BufferEqualToString(b, a);
	}

	private static bool BuffersAreEqual(StringBuffer a, StringBuffer b)
	{
		return a?.Equals(b) ?? ((object)b == null);
	}

	private static bool BufferEqualToString(StringBuffer a, string b)
	{
		if ((object)a == null)
		{
			return b == null;
		}
		if (a.Count != b?.Length)
		{
			return false;
		}
		IEnumerator<char> enumerator = a.GetEnumerator();
		CharEnumerator enumerator2 = b.GetEnumerator();
		bool result = true;
		while (enumerator2.MoveNext() && enumerator.MoveNext())
		{
			if (enumerator.Current != enumerator2.Current)
			{
				result = false;
				break;
			}
		}
		enumerator.Dispose();
		return result;
	}

	public char PeekStart()
	{
		return PeekHead();
	}

	public char PeekEnd()
	{
		return PeekTail();
	}

	public char PopFromStart()
	{
		return PopHead();
	}

	public bool PopFromStartIfEquals(char value)
	{
		if (!IsEmpty && PeekHead() == value)
		{
			PopHead();
			return true;
		}
		return false;
	}

	public bool PopFromStartIfEquals(params char[] values)
	{
		if (!IsEmpty && Enumerable.Contains(values, PeekHead()))
		{
			PopHead();
			return true;
		}
		return false;
	}

	public char PopFromEnd()
	{
		return PopTail();
	}

	public bool PopFromEndIfEquals(char value)
	{
		if (!IsEmpty && PeekTail() == value)
		{
			PopTail();
			return true;
		}
		return false;
	}

	public bool PopFromEndIfEquals(params char[] values)
	{
		if (!IsEmpty && Enumerable.Contains(values, PeekTail()))
		{
			PopTail();
			return true;
		}
		return false;
	}

	public void PopAllFromStartIfEquals(char value)
	{
		while (PopFromStartIfEquals(value))
		{
		}
	}

	public void PopAllFromStartIfEquals(params char[] values)
	{
		while (PopFromStartIfEquals(values))
		{
		}
	}

	public void PopAllFromEndIfEquals(char value)
	{
		while (PopFromEndIfEquals(value))
		{
		}
	}

	public void PopAllFromEndIfEquals(params char[] values)
	{
		while (PopFromEndIfEquals(values))
		{
		}
	}

	public bool StartsWith(char value)
	{
		if (!IsEmpty)
		{
			return PeekHead() == value;
		}
		return false;
	}

	public bool StartsWith(params char[] values)
	{
		if (IsEmpty || base.Count < values.Length)
		{
			return false;
		}
		int num = 0;
		using (IEnumerator<char> enumerator = GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				if (enumerator.Current != values[num])
				{
					return false;
				}
				num++;
				if (num == values.Length)
				{
					break;
				}
			}
		}
		return true;
	}

	public bool StartsWith(string value)
	{
		return StartsWith(value.ToCharArray());
	}

	public bool StartsWithAny(params char[] values)
	{
		if (!IsEmpty)
		{
			return Enumerable.Contains(values, PeekStart());
		}
		return false;
	}

	public bool EndsWith(char value)
	{
		if (!IsEmpty)
		{
			return PeekTail() == value;
		}
		return false;
	}

	public bool EndsWith(params char[] values)
	{
		if (IsEmpty || base.Count < values.Length)
		{
			return false;
		}
		int num = base.Count - 1;
		int num2 = values.Length - 1;
		for (int num3 = num; num3 > num - values.Length; num3--)
		{
			if (base[num3] != values[num2])
			{
				return false;
			}
			num2--;
		}
		return true;
	}

	public bool EndsWith(string value)
	{
		return EndsWith(value.ToCharArray());
	}

	public bool EndsWithAny(params char[] values)
	{
		if (!IsEmpty)
		{
			return Enumerable.Contains(values, PeekTail());
		}
		return false;
	}

	public void PushToStart(params char[] values)
	{
		Stack<char> stack = new Stack<char>(values);
		while (stack.Count > 0)
		{
			PushHead(stack.Pop());
		}
	}

	public void PushToStart(char value, int count = 1)
	{
		switch (count)
		{
		case 0:
			return;
		case 1:
			PushHead(value);
			return;
		}
		while (count-- > 0)
		{
			PushHead(value);
		}
	}

	public void PushToStart(string value)
	{
		PushToStart(value.ToCharArray());
	}

	public void PushToEnd(params char[] values)
	{
		foreach (char item in values)
		{
			PushTail(item);
		}
	}

	public void PushToEnd(char value, int count = 1)
	{
		switch (count)
		{
		case 0:
			return;
		case 1:
			PushTail(value);
			return;
		}
		while (count-- > 0)
		{
			PushTail(value);
		}
	}

	public void PushToEnd(string value)
	{
		PushToEnd(value.ToCharArray());
	}

	public StringBuffer TrimStart(char value)
	{
		PopAllFromStartIfEquals(value);
		return this;
	}

	public StringBuffer TrimStart(params char[] values)
	{
		PopAllFromStartIfEquals(values);
		return this;
	}

	public StringBuffer TrimEnd(char value)
	{
		PopAllFromEndIfEquals(value);
		return this;
	}

	public StringBuffer TrimEnd(params char[] values)
	{
		PopAllFromEndIfEquals(values);
		return this;
	}

	public StringBuffer Trim(char value)
	{
		PopAllFromStartIfEquals(value);
		PopAllFromEndIfEquals(value);
		return this;
	}

	public StringBuffer Trim(params char[] values)
	{
		PopAllFromStartIfEquals(values);
		PopAllFromEndIfEquals(values);
		return this;
	}

	public void Replace(char original, char replacement)
	{
		if (IsEmpty)
		{
			return;
		}
		for (int i = 0; i < base.Count; i++)
		{
			if (base[i] == original)
			{
				base[i] = replacement;
			}
		}
	}

	public void Replace(char[] original, char[] replacement)
	{
		if (IsEmpty)
		{
			return;
		}
		StringBuffer stringBuffer = new StringBuffer(base.Count);
		StringBuffer stringBuffer2 = new StringBuffer(base.Count);
		int num = 0;
		int num2 = original.Length;
		do
		{
			if (PeekStart() == original[num])
			{
				stringBuffer2.PushToEnd(PopFromStart());
				num++;
				if (num == num2)
				{
					foreach (char value in replacement)
					{
						stringBuffer.PushToEnd(value);
					}
					stringBuffer2.Clear();
					num = 0;
				}
			}
			else
			{
				num = 0;
				while (!stringBuffer2.IsEmpty)
				{
					stringBuffer.PushToEnd(stringBuffer2.PopFromStart());
				}
				stringBuffer.PushToEnd(PopFromStart());
			}
		}
		while (!IsEmpty);
		do
		{
			PushToEnd(stringBuffer.PopFromStart());
		}
		while (!stringBuffer.IsEmpty);
	}

	public void Replace(string original, string replacement)
	{
		Replace(original.ToCharArray(), replacement.ToCharArray());
	}

	public void TransferToStart(StringBuffer valuesToTransfer)
	{
		while (!valuesToTransfer.IsEmpty)
		{
			PushToStart(valuesToTransfer.PopFromEnd());
		}
	}

	public void TransferToEnd(StringBuffer valuesToTransfer)
	{
		while (!valuesToTransfer.IsEmpty)
		{
			PushToEnd(valuesToTransfer.PopFromStart());
		}
	}
}
