using System;
using System.Text;

namespace AssetsTools.NET;

internal class TypeTreeNode
{
	public ushort Version { get; set; }

	public byte Level { get; set; }

	public TypeTreeNodeFlags TypeFlags { get; set; }

	public uint TypeStrOffset { get; set; }

	public uint NameStrOffset { get; set; }

	public int ByteSize { get; set; }

	public uint Index { get; set; }

	public uint MetaFlags { get; set; }

	public ulong RefTypeHash { get; set; }

	public void Read(AssetsFileReader reader, uint version)
	{
		Version = reader.ReadUInt16();
		Level = reader.ReadByte();
		TypeFlags = (TypeTreeNodeFlags)reader.ReadByte();
		TypeStrOffset = reader.ReadUInt32();
		NameStrOffset = reader.ReadUInt32();
		ByteSize = reader.ReadInt32();
		Index = reader.ReadUInt32();
		MetaFlags = reader.ReadUInt32();
		if (version >= 18)
		{
			RefTypeHash = reader.ReadUInt64();
		}
	}

	public void Write(AssetsFileWriter writer, uint version)
	{
		writer.Write(Version);
		writer.Write(Level);
		writer.Write((byte)TypeFlags);
		writer.Write(TypeStrOffset);
		writer.Write(NameStrOffset);
		writer.Write(ByteSize);
		writer.Write(Index);
		writer.Write(MetaFlags);
		if (version >= 18)
		{
			writer.Write(RefTypeHash);
		}
	}

	public string GetTypeString(byte[] stringTable, byte[] commonStringTable = null)
	{
		return ReadStringTableString(stringTable, commonStringTable ?? TypeTreeType.COMMON_STRING_TABLE, TypeStrOffset);
	}

	public string GetNameString(byte[] stringTable, byte[] commonStringTable = null)
	{
		return ReadStringTableString(stringTable, commonStringTable ?? TypeTreeType.COMMON_STRING_TABLE, NameStrOffset);
	}

	public static long GetSize(uint version)
	{
		long num = 24L;
		if (version >= 18)
		{
			num += 8;
		}
		return num;
	}

	private string ReadStringTableString(byte[] stringTable, byte[] commonStringTable, uint offset)
	{
		if ((offset & 0x80000000u) != 0)
		{
			offset &= 0x7FFFFFFFu;
			stringTable = commonStringTable;
		}
		int num = Array.IndexOf(stringTable, (byte)0, (int)offset);
		return Encoding.UTF8.GetString(stringTable, (int)offset, (int)(num - offset));
	}
}
