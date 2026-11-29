using System;
using System.Collections.Generic;
using System.Globalization;

namespace EasyMarkup;

internal abstract class EmProperty : IEquatable<EmProperty>
{
	protected delegate void OnValueExtracted();

	internal const char SpChar_KeyDelimiter = ':';

	internal const char SpChar_ValueDelimiter = ';';

	internal const char SpChar_BeginComplexValue = '(';

	internal const char SpChar_FinishComplexValue = ')';

	internal const char SpChar_ListItemSplitter = ',';

	internal const char SpChar_CommentBlock = '#';

	internal const char SpChar_LiteralStringBlock = '"';

	internal const char SpChar_EscapeChar = '\\';

	internal readonly string UnbalancedContainersError = $"Mismatch detected in number of '{'('}' and '{')'}' characters.";

	protected OnValueExtracted OnValueExtractedEvent;

	internal string SerializedValue;

	public bool Optional { get; set; }

	public abstract bool HasValue { get; }

	public string Key { get; protected set; }

	public override string ToString()
	{
		if (string.IsNullOrEmpty(SerializedValue) && Optional)
		{
			return string.Empty;
		}
		return $"{Key}{':'}{EscapeSpecialCharacters(SerializedValue)}{';'}";
	}

	public static bool CheckKey(string rawValue, out string foundKey, string keyToValidate)
	{
		if (CheckKey(rawValue, out foundKey))
		{
			return foundKey == keyToValidate;
		}
		return false;
	}

	public static bool CheckKey(string rawValue, out string foundKey)
	{
		StringBuffer stringBuffer = CleanValue(new StringBuffer(rawValue), stopAtKey: true);
		foundKey = stringBuffer.ToString();
		return !string.IsNullOrEmpty(foundKey);
	}

	public bool FromString(string rawValue, bool haltOnKeyMismatch = false)
	{
		StringBuffer stringBuffer = CleanValue(new StringBuffer(rawValue));
		if (stringBuffer.IsEmpty)
		{
			return false;
		}
		StringBuffer stringBuffer2 = ExtractKey(stringBuffer);
		if (string.IsNullOrEmpty(Key))
		{
			Key = stringBuffer2.ToString();
		}
		else if (haltOnKeyMismatch && Key != stringBuffer2.ToString())
		{
			throw new EmException("Key mismatch. Expected key " + Key + " was not found", stringBuffer2);
		}
		if (stringBuffer.Count <= 1)
		{
			return true;
		}
		SerializedValue = ExtractValue(stringBuffer);
		OnValueExtractedEvent?.Invoke();
		return true;
	}

	protected virtual StringBuffer ExtractKey(StringBuffer fullString)
	{
		StringBuffer stringBuffer = new StringBuffer();
		while (fullString.Count > 0 && fullString.PeekStart() != ':')
		{
			stringBuffer.PushToEnd(fullString.PopFromStart());
		}
		fullString.PopFromStart();
		return stringBuffer;
	}

	protected virtual string ExtractValue(StringBuffer fullString)
	{
		return ReadUntilDelimiter(fullString, ';').ToString();
	}

	internal abstract EmProperty Copy();

	public string PrettyPrint()
	{
		string value = ToString();
		if (string.IsNullOrEmpty(value))
		{
			return string.Empty;
		}
		StringBuffer stringBuffer = new StringBuffer(value);
		StringBuffer stringBuffer2 = new StringBuffer();
		int num = 0;
		do
		{
			switch (stringBuffer.PeekStart())
			{
			case '(':
				stringBuffer2.PushToEnd('\r', '\n');
				stringBuffer2.PushToEnd(' ', num * 4);
				num++;
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				stringBuffer2.PushToEnd('\r', '\n');
				stringBuffer2.PushToEnd(' ', num * 4);
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				break;
			case ';':
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				if (stringBuffer.IsEmpty || stringBuffer.PeekStart() == ')')
				{
					num--;
				}
				stringBuffer2.PushToEnd('\r', '\n');
				stringBuffer2.PushToEnd(' ', num * 4);
				break;
			case '#':
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				do
				{
					stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				}
				while (!stringBuffer.IsEmpty && stringBuffer2.PeekEnd() != '#');
				stringBuffer2.PushToEnd('\r', '\n');
				stringBuffer2.PushToEnd(' ', num * 4);
				break;
			case ':':
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				stringBuffer2.PushToEnd(' ');
				break;
			default:
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
				break;
			}
		}
		while (!stringBuffer.IsEmpty);
		return stringBuffer2.ToString();
	}

	internal abstract bool ValueEquals(EmProperty other);

	public bool Equals(EmProperty other)
	{
		if ((object)other == null)
		{
			return false;
		}
		if ((object)this == other)
		{
			return true;
		}
		if (GetType() != other.GetType())
		{
			return false;
		}
		if (Key == other.Key)
		{
			return ValueEquals(other);
		}
		return false;
	}

	private static StringBuffer CleanValue(StringBuffer rawValue, bool stopAtKey = false)
	{
		StringBuffer stringBuffer = new StringBuffer();
		while (!rawValue.IsEmpty)
		{
			switch (rawValue.PeekStart())
			{
			case ' ':
				rawValue.TrimStart(' ');
				continue;
			case '\t':
				rawValue.TrimStart('\t');
				continue;
			case '\n':
			case '\r':
				rawValue.TrimStart('\r', '\n');
				continue;
			case '#':
			{
				rawValue.PopFromStart();
				char c2;
				do
				{
					c2 = rawValue.PopFromStart();
				}
				while (!rawValue.IsEmpty && c2 != '#');
				continue;
			}
			case ':':
				if (stopAtKey)
				{
					return stringBuffer;
				}
				break;
			case '"':
			{
				stringBuffer.PushToEnd(rawValue.PopFromStart());
				char c;
				do
				{
					c = rawValue.PopFromStart();
					stringBuffer.PushToEnd(c);
				}
				while (c != '"');
				continue;
			}
			case '\\':
				stringBuffer.PushToEnd(rawValue.PopFromStart());
				stringBuffer.PushToEnd(rawValue.PopFromStart());
				continue;
			}
			stringBuffer.PushToEnd(rawValue.PopFromStart());
		}
		return stringBuffer;
	}

	internal static string ReadUntilDelimiter(StringBuffer fullString, char delimeter)
	{
		return ReadUntilDelimiter(fullString, new HashSet<char> { delimeter });
	}

	internal static string ReadUntilDelimiter(StringBuffer fullString, ICollection<char> delimeters)
	{
		StringBuffer stringBuffer = new StringBuffer();
		char c;
		while (!fullString.IsEmpty && !delimeters.Contains(c = fullString.PeekStart()))
		{
			switch (c)
			{
			case '\\':
				fullString.PopFromStart();
				stringBuffer.PushToEnd(fullString.PopFromStart());
				break;
			case '"':
				fullString.PopFromStart();
				while (!fullString.IsEmpty && (c = fullString.PopFromStart()) != '"')
				{
					stringBuffer.PushToEnd(c);
				}
				break;
			default:
				stringBuffer.PushToEnd(fullString.PopFromStart());
				break;
			}
		}
		fullString.PopFromStart();
		return stringBuffer.ToString();
	}

	internal static string EscapeSpecialCharacters(string unescapedValue)
	{
		if (string.IsNullOrEmpty(unescapedValue))
		{
			return string.Empty;
		}
		StringBuffer stringBuffer = new StringBuffer(unescapedValue);
		StringBuffer stringBuffer2 = new StringBuffer();
		if (stringBuffer.Contains(' '))
		{
			stringBuffer2.PushToEnd('"');
			stringBuffer2.TransferToEnd(stringBuffer);
			stringBuffer2.PushToEnd('"');
		}
		else
		{
			while (!stringBuffer.IsEmpty)
			{
				switch (stringBuffer.PeekStart())
				{
				case '#':
				case '(':
				case ')':
				case ',':
				case ':':
				case ';':
				case '\\':
					stringBuffer2.PushToEnd('\\');
					break;
				}
				stringBuffer2.PushToEnd(stringBuffer.PopFromStart());
			}
		}
		return stringBuffer2.ToString();
	}

	public override bool Equals(object obj)
	{
		return base.Equals(obj);
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static bool operator ==(EmProperty a, EmProperty b)
	{
		return a?.Equals(b) ?? ((object)b == null);
	}

	public static bool operator !=(EmProperty a, EmProperty b)
	{
		if ((object)a == null)
		{
			return (object)b != null;
		}
		return !a.Equals(b);
	}
}
internal class EmProperty<T> : EmProperty, IValueConfirmation where T : IConvertible
{
	private bool hasValue;

	private T ObjValue;

	private readonly Type DataType;

	public string InLineComment { get; set; }

	public override bool HasValue => hasValue;

	public T DefaultValue { get; set; }

	public T Value
	{
		get
		{
			return ObjValue;
		}
		set
		{
			ObjValue = value;
			hasValue = value != null;
			SerializedValue = ObjValue?.ToString(CultureInfo.InvariantCulture);
		}
	}

	public EmProperty(string key, T defaultValue = default(T))
	{
		DataType = typeof(T);
		base.Key = key;
		ObjValue = defaultValue;
		DefaultValue = defaultValue;
		SerializedValue = ObjValue?.ToString(CultureInfo.InvariantCulture);
	}

	public override string ToString()
	{
		if (!HasValue && base.Optional)
		{
			return string.Empty;
		}
		return base.ToString() + EmUtils.CommentText(InLineComment);
	}

	protected override string ExtractValue(StringBuffer fullString)
	{
		string text = base.ExtractValue(fullString);
		Value = ConvertFromSerial(text);
		hasValue = true;
		return text;
	}

	public virtual T ConvertFromSerial(string value)
	{
		try
		{
			return DataType.IsEnum ? ((T)Enum.Parse(DataType, value, ignoreCase: true)) : ((T)Convert.ChangeType(value, typeof(T)));
		}
		catch
		{
			hasValue = false;
			return DefaultValue;
		}
	}

	internal override EmProperty Copy()
	{
		if (HasValue)
		{
			return new EmProperty<T>(base.Key, ObjValue)
			{
				Optional = base.Optional
			};
		}
		return new EmProperty<T>(base.Key, DefaultValue)
		{
			Optional = base.Optional
		};
	}

	internal override bool ValueEquals(EmProperty other)
	{
		if (other is EmProperty<T> emProperty)
		{
			return Value.Equals(emProperty.Value);
		}
		return false;
	}
}
