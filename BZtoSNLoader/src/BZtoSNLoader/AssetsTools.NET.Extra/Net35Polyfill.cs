using System;
using System.IO;

namespace AssetsTools.NET.Extra;

internal static class Net35Polyfill
{
	public static void CopyToCompat(this Stream input, Stream output, long bytes = -1L, int bufferSize = 81920)
	{
		byte[] array = new byte[bufferSize];
		if (bytes == -1)
		{
			bytes = long.MaxValue;
		}
		int num;
		while (bytes > 0 && (num = input.Read(array, 0, (int)Math.Min(array.Length, bytes))) > 0)
		{
			output.Write(array, 0, num);
			bytes -= num;
		}
	}

	public static bool HasFlag(Enum variable, Enum value)
	{
		if (variable == null)
		{
			return false;
		}
		if (value == null)
		{
			throw new ArgumentNullException("value");
		}
		if (!Enum.IsDefined(variable.GetType(), value))
		{
			throw new ArgumentException($"Enumeration type mismatch.  The flag is of type '{value.GetType()}', was expecting '{variable.GetType()}'.");
		}
		ulong num = Convert.ToUInt64(value);
		return (Convert.ToUInt64(variable) & num) == num;
	}

	public static bool TryParseHexString(string str, out byte[] data)
	{
		data = new byte[0];
		if (str.Length % 2 != 0)
		{
			return false;
		}
		data = new byte[str.Length / 2];
		int num = 0;
		int num2 = 0;
		while (num < str.Length)
		{
			uint num3 = HexCharacterValue(str[num]);
			uint num4 = HexCharacterValue(str[num + 1]);
			if (num3 == uint.MaxValue || num4 == uint.MaxValue)
			{
				return false;
			}
			data[num2] = (byte)((num3 << 4) | num4);
			num += 2;
			num2++;
		}
		return true;
	}

	private static uint HexCharacterValue(char c)
	{
		return c switch
		{
			'0' => 0u, 
			'1' => 1u, 
			'2' => 2u, 
			'3' => 3u, 
			'4' => 4u, 
			'5' => 5u, 
			'6' => 6u, 
			'7' => 7u, 
			'8' => 8u, 
			'9' => 9u, 
			'a' => 10u, 
			'b' => 11u, 
			'c' => 12u, 
			'd' => 13u, 
			'e' => 14u, 
			'f' => 15u, 
			_ => uint.MaxValue, 
		};
	}
}
