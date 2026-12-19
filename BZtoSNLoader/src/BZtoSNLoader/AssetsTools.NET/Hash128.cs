using System.Text;
using AssetsTools.NET.Extra;

namespace AssetsTools.NET;

internal struct Hash128
{
	public byte[] data;

	public Hash128(byte[] data)
	{
		this.data = data;
	}

	public Hash128(AssetsFileReader reader)
	{
		data = reader.ReadBytes(16);
	}

	public bool IsZero()
	{
		if (data == null)
		{
			return true;
		}
		for (int i = 0; i < data.Length; i++)
		{
			if (data[i] != 0)
			{
				return false;
			}
		}
		return true;
	}

	public static bool TryParse(string str, out Hash128 guid)
	{
		if (str.Length != 32 || !Net35Polyfill.TryParseHexString(str, out var array))
		{
			guid = NewBlankHash();
			return false;
		}
		guid = new Hash128(array);
		return true;
	}

	public override bool Equals(object obj)
	{
		if (!(obj is Hash128 hash))
		{
			return false;
		}
		if (hash.data.Length != 16 || data.Length != 16)
		{
			return false;
		}
		byte[] array = hash.data;
		byte[] array2 = data;
		for (int i = 0; i < 16; i += 4)
		{
			if (array[i] != array2[i] || array[i + 1] != array2[i + 1] || array[i + 2] != array2[i + 2] || array[i + 3] != array2[i + 3])
			{
				return false;
			}
		}
		return true;
	}

	public override int GetHashCode()
	{
		if (data.Length != 16)
		{
			return 0;
		}
		int num = (data[0] << 24) | (data[1] << 16) | (data[2] << 8) | data[3];
		int num2 = (data[4] << 24) | (data[5] << 16) | (data[6] << 8) | data[7];
		int num3 = (data[8] << 24) | (data[9] << 16) | (data[10] << 8) | data[11];
		int num4 = (data[12] << 24) | (data[13] << 16) | (data[14] << 8) | data[15];
		return num ^ num2 ^ num3 ^ num4;
	}

	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder(data.Length * 2);
		byte[] array = data;
		foreach (byte b in array)
		{
			stringBuilder.AppendFormat("{0:x2}", b);
		}
		return stringBuilder.ToString();
	}

	public static Hash128 NewBlankHash()
	{
		Hash128 result = default(Hash128);
		result.data = new byte[16];
		return result;
	}
}
