using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Metadata;

internal readonly struct FBankInfo
{
	public readonly FModGuid BaseGuid;

	public readonly ulong Hash;

	public readonly int FileVersion;

	public readonly int TopLevelEventCount;

	public readonly int ExportFlags;

	public FBankInfo(BinaryReader Ar)
	{
		Hash = 0uL;
		TopLevelEventCount = 0;
		ExportFlags = 0;
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version >= 55)
		{
			Hash = Ar.ReadUInt64();
		}
		FileVersion = FModReader.Version;
		if (FModReader.Version >= 65)
		{
			TopLevelEventCount = Ar.ReadInt32();
		}
		if (FModReader.Version >= 77)
		{
			ExportFlags = Ar.ReadInt32();
		}
	}
}
