using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FLegacyTriggerBox
{
	public readonly FModGuid InstrumentGuid;

	public readonly float Position;

	public readonly float Length;

	public FLegacyTriggerBox(BinaryReader Ar)
	{
		InstrumentGuid = new FModGuid(Ar);
		Position = Ar.ReadSingle();
		Length = Ar.ReadSingle();
	}
}
