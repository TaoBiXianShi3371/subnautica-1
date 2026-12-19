using System;
using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FModGuid
{
	public readonly uint Data1;

	public readonly uint Data2;

	public readonly uint Data3;

	public readonly uint Data4;

	public bool IsEmpty => Data1 == 0 && Data2 == 0 && Data3 == 0 && Data4 == 0;

	public FModGuid(BinaryReader Ar)
	{
		Data1 = Ar.ReadUInt32();
		Data2 = Ar.ReadUInt32();
		Data3 = Ar.ReadUInt32();
		Data4 = Ar.ReadUInt32();
	}

	public FModGuid(Guid guid)
	{
		byte[] value = guid.ToByteArray();
		Data1 = BitConverter.ToUInt32(value, 0);
		Data2 = BitConverter.ToUInt32(value, 4);
		Data3 = BitConverter.ToUInt32(value, 8);
		Data4 = BitConverter.ToUInt32(value, 12);
	}

	public FModGuid(string text)
	{
		if (!TryParseInternal(text, out var guid))
		{
			throw new FormatException("Invalid FMOD GUID string: '" + text + "'");
		}
		this = new FModGuid(guid);
	}

	public bool Equals(FModGuid other)
	{
		return Data1 == other.Data1 && Data2 == other.Data2 && Data3 == other.Data3 && Data4 == other.Data4;
	}

	public override bool Equals(object? obj)
	{
		return obj is FModGuid other && Equals(other);
	}

	public override int GetHashCode()
	{
		return HashCode.Combine(Data1, Data2, Data3, Data4);
	}

	public Guid ToGuid()
	{
		System.Span<byte> span = stackalloc byte[16];
		BackportFixes.TryWriteBytes(span.Slice(0, 4), Data1);
		BackportFixes.TryWriteBytes(span.Slice(4, 4), Data2);
		BackportFixes.TryWriteBytes(span.Slice(8, 4), Data3);
		BackportFixes.TryWriteBytes(span.Slice(12, 4), Data4);
		return BackportFixes.ToGuid(span);
	}

	public override string ToString()
	{
		return ToGuid().ToString();
	}

	public static bool operator ==(FModGuid left, FModGuid right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(FModGuid left, FModGuid right)
	{
		return !(left == right);
	}

	private static bool TryParseInternal(string? text, out Guid guid)
	{
		guid = Guid.Empty;
		if (string.IsNullOrWhiteSpace(text))
		{
			return false;
		}
		text = text.Trim();
		if (text.Length >= 2 && text[0] == '{')
		{
			string? text2 = text;
			if (text2[text2.Length - 1] == '}')
			{
				string text3 = text;
				text = text3.Substring(1, text3.Length - 1 - 1);
			}
		}
		if (Guid.TryParse(text, out guid))
		{
			return true;
		}
		if (text.Length == 32)
		{
			try
			{
				string input = text.Substring(0, 8) + "-" + text.Substring(8, 4) + "-" + text.Substring(12, 4) + "-" + text.Substring(16, 4) + "-" + text.Substring(20, 12);
				if (Guid.TryParse(input, out guid))
				{
					return true;
				}
			}
			catch
			{
				return false;
			}
		}
		return false;
	}
}
