using System;
using System.Collections.Generic;

namespace AssetsTools.NET;

internal class TypeTreeBlob
{
	private const int TYPE_TREE_HEADER_MAGIC = 1953785965;

	public List<TypeTreeNode> Nodes { get; set; }

	public byte[] StringBufferBytes { get; set; }

	public void Read(AssetsFileReader reader, uint version)
	{
		if (version >= 23 || version == uint.MaxValue)
		{
			if (reader.ReadUInt32() != 1953785965)
			{
				throw new Exception("Expected tthm in extended type tree type");
			}
			uint num = reader.ReadUInt32();
			if (version != uint.MaxValue)
			{
				if (num != version)
				{
					throw new Exception($"Expected version {version} in extended type tree type, found {num}");
				}
			}
			else
			{
				version = num;
			}
		}
		int num2 = reader.ReadInt32();
		int count = reader.ReadInt32();
		Nodes = new List<TypeTreeNode>(num2);
		for (int i = 0; i < num2; i++)
		{
			TypeTreeNode typeTreeNode = new TypeTreeNode();
			typeTreeNode.Read(reader, version);
			Nodes.Add(typeTreeNode);
		}
		StringBufferBytes = reader.ReadBytes(count);
	}

	public void Write(AssetsFileWriter writer, uint version)
	{
		if (version >= 23)
		{
			writer.Write(1953785965);
			writer.Write(version);
		}
		writer.Write(Nodes.Count);
		writer.Write(StringBufferBytes.Length);
		for (int i = 0; i < Nodes.Count; i++)
		{
			Nodes[i].Write(writer, version);
		}
		writer.Write(StringBufferBytes);
	}
}
