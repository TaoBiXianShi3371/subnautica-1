using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FTimelineNamedMarker
{
	public readonly FModGuid BaseGuid;

	public readonly uint Position;

	public readonly string Name;

	public readonly uint Length;

	public FTimelineNamedMarker(BinaryReader Ar)
	{
		Length = 0u;
		BaseGuid = new FModGuid(Ar);
		Position = Ar.ReadUInt32();
		Name = FModReader.ReadString(Ar);
		if (FModReader.Version >= 121)
		{
			Length = Ar.ReadUInt32();
		}
	}
}
