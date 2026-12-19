namespace AssetsTools.NET;

internal class ClassPackageTypeNode
{
	public ushort TypeName { get; set; }

	public ushort FieldName { get; set; }

	public int ByteSize { get; set; }

	public ushort Version { get; set; }

	public byte TypeFlags { get; set; }

	public uint MetaFlag { get; set; }

	public ushort[] SubNodes { get; set; }

	public void Read(AssetsFileReader reader)
	{
		TypeName = reader.ReadUInt16();
		FieldName = reader.ReadUInt16();
		ByteSize = reader.ReadInt32();
		Version = reader.ReadUInt16();
		TypeFlags = reader.ReadByte();
		MetaFlag = reader.ReadUInt32();
		ushort num = reader.ReadUInt16();
		SubNodes = new ushort[num];
		for (int i = 0; i < num; i++)
		{
			SubNodes[i] = reader.ReadUInt16();
		}
	}

	public void Write(AssetsFileWriter writer)
	{
		writer.Write(TypeName);
		writer.Write(FieldName);
		writer.Write(ByteSize);
		writer.Write(Version);
		writer.Write(TypeFlags);
		writer.Write(MetaFlag);
		writer.Write((ushort)SubNodes.Length);
		for (int i = 0; i < SubNodes.Length; i++)
		{
			writer.Write(SubNodes[i]);
		}
	}
}
