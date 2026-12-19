using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Metadata;

internal class SoundTable
{
	public readonly uint HeaderFlag;

	public readonly int SoundbankIndex;

	public readonly ulong[] Keys;

	public readonly FUInt24[] Indices;

	public readonly uint Flags;

	public SoundTable(BinaryReader Ar)
	{
		HeaderFlag = Ar.ReadUInt32();
		SoundbankIndex = Ar.ReadInt32();
		Keys = ReadSimpleArrayImp(Ar);
		Indices = FModReader.ReadSimpleArray24(Ar);
		if (FModReader.Version >= 124)
		{
			Flags = Ar.ReadUInt32();
		}
	}

	public int Find(ulong key)
	{
		int num = Keys.Length;
		int num2 = 0;
		int num3 = num - 1;
		if (num3 < 0)
		{
			return -1;
		}
		while (num2 <= num3)
		{
			int num4 = num3 + num2 >> 1;
			ulong num5 = Keys[num4];
			if (key == num5)
			{
				return (int)Indices[num4].Value;
			}
			if (key < num5)
			{
				num3 = num4 - 1;
			}
			else
			{
				num2 = num4 + 1;
			}
		}
		return -1;
	}

	public bool TryGetKeyByIndex(int index, out ulong key)
	{
		for (int i = 0; i < Indices.Length; i++)
		{
			if (Indices[i].Value == index)
			{
				key = Keys[i];
				return true;
			}
		}
		key = 0uL;
		return false;
	}

	private static ulong[] ReadSimpleArrayImp(BinaryReader Ar)
	{
		uint num = FModReader.ReadX16(Ar);
		if (num < 0)
		{
			throw new InvalidDataException("Negative array length");
		}
		ulong[] array = new ulong[num];
		for (int i = 0; i < num; i++)
		{
			array[i] = Ar.ReadUInt64();
		}
		return array;
	}
}
