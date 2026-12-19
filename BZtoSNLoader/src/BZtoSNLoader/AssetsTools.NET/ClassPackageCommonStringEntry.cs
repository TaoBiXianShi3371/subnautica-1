namespace AssetsTools.NET;

internal struct ClassPackageCommonStringEntry
{
	public ushort Offset;

	public ushort StringIndex;

	public void Read(AssetsFileReader reader)
	{
		Offset = reader.ReadUInt16();
		StringIndex = reader.ReadUInt16();
	}

	public void Write(AssetsFileWriter writer)
	{
		writer.Write(Offset);
		writer.Write(StringIndex);
	}

	public static long GetSize()
	{
		return 4L;
	}
}
