using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Metadata;

internal class StringTable
{
	public readonly EStringTableType Type;

	public readonly FRadixTreePacked? RadixTree;

	public StringTable(BinaryReader Ar)
	{
		Type = (EStringTableType)Ar.ReadUInt32();
		if (Type == EStringTableType.StringTable_RadixTree_24Bit)
		{
			RadixTree = new FRadixTreePacked(Ar, Type);
		}
	}
}
