using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FRangeFloat
{
	public readonly float Minimum;

	public readonly float Maximum;

	public FRangeFloat(BinaryReader Ar)
	{
		Minimum = Ar.ReadSingle();
		Maximum = Ar.ReadSingle();
	}
}
