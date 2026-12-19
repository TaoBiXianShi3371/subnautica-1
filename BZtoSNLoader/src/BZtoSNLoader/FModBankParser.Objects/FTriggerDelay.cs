using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FTriggerDelay
{
	public readonly float Min;

	public readonly float Max;

	public FTriggerDelay(BinaryReader Ar)
	{
		Min = Ar.ReadSingle();
		Max = Ar.ReadSingle();
	}
}
