using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FModBankParser.Enums;

namespace FModBankParser.Objects;

internal class FRadixTreePacked
{
	public readonly struct FPackedNode
	{
		public readonly uint KeyInfo;

		public readonly uint ChildInfo;

		public int StringOffset => (int)(KeyInfo & 0xFFFFFF);

		public bool HasString => StringOffset != 16777215;

		public FPackedNode(BinaryReader Ar)
		{
			KeyInfo = Ar.ReadUInt32();
			ChildInfo = Ar.ReadUInt32();
		}
	}

	private const int Sentinel24 = 16777215;

	public readonly FPackedNode[] Nodes;

	public readonly FModGuid[] Guids;

	public readonly byte[] StringBlob;

	public readonly FUInt24[] LeafIndices = Array.Empty<FUInt24>();

	public readonly FUInt24[] ParentIndices = Array.Empty<FUInt24>();

	private readonly Dictionary<FModGuid, int> _guidIndex = new Dictionary<FModGuid, int>();

	public FRadixTreePacked(BinaryReader Ar, EStringTableType type)
	{
		Nodes = FModReader.ReadElemListImp<FPackedNode>(Ar);
		Guids = FModReader.ReadElemListImp<FModGuid>(Ar);
		StringBlob = ReadByteArray(Ar);
		if (type == EStringTableType.StringTable_RadixTree_24Bit)
		{
			LeafIndices = FModReader.ReadSimpleArray24(Ar);
			ParentIndices = FModReader.ReadSimpleArray24(Ar);
		}
		for (int i = 0; i < Guids.Length; i++)
		{
			_guidIndex[Guids[i]] = i;
		}
	}

	private static byte[] ReadByteArray(BinaryReader Ar)
	{
		uint count = FModReader.ReadX16(Ar);
		return Ar.ReadBytes((int)count);
	}

	public bool TryGetString(FModGuid guid, out string path)
	{
		if (_guidIndex.TryGetValue(guid, out var value))
		{
			TryGetStringByIndex(value, out path);
			return true;
		}
		path = string.Empty;
		return false;
	}

	public bool TryGetStringByIndex(int guidIndex, out string path, int maxLen = int.MaxValue)
	{
		path = string.Empty;
		if (guidIndex < 0 || guidIndex >= Guids.Length)
		{
			return false;
		}
		if (LeafIndices.Length != Guids.Length)
		{
			return false;
		}
		if (ParentIndices.Length != Nodes.Length)
		{
			return false;
		}
		uint value = LeafIndices[guidIndex].Value;
		if (value == 16777215)
		{
			path = string.Empty;
			return true;
		}
		List<string> list = new List<string>(8);
		int num = 0;
		while (value != 16777215 && value >= 0 && value < Nodes.Length)
		{
			FPackedNode fPackedNode = Nodes[value];
			if (fPackedNode.HasString)
			{
				string item = ReadCString(fPackedNode.StringOffset);
				list.Add(item);
			}
			if (value >= ParentIndices.Length)
			{
				break;
			}
			value = ParentIndices[value].Value;
			if (++num > 100000)
			{
				throw new InvalidDataException("Parent chain too long");
			}
		}
		list.Reverse();
		string text = string.Concat(list);
		if (text.Length + 1 > maxLen)
		{
			path = ((text.Length >= maxLen - 1) ? text.Substring(0, Math.Max(0, maxLen - 1)) : text);
			return true;
		}
		path = text;
		return true;
	}

	private string ReadCString(int offset)
	{
		if (offset < 0 || offset >= StringBlob.Length)
		{
			return string.Empty;
		}
		int i;
		for (i = offset; i < StringBlob.Length && StringBlob[i] != 0; i++)
		{
		}
		return Encoding.UTF8.GetString(StringBlob, offset, i - offset);
	}
}
