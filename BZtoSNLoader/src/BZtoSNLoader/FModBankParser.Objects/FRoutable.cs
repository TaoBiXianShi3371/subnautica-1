using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FRoutable
{
	public readonly FModGuid BaseGuid;

	public readonly uint OutputChannelLayout;

	public readonly uint ChannelMask;

	public FRoutable(BinaryReader Ar)
	{
		Ar.ReadInt16();
		BaseGuid = new FModGuid(Ar);
		OutputChannelLayout = Ar.ReadUInt32();
		ChannelMask = Ar.ReadUInt32();
	}
}
