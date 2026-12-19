using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FMappingPoint
{
	public readonly float X;

	public readonly float Y;

	public FMappingPoint(BinaryReader Ar)
	{
		X = Ar.ReadSingle();
		Y = Ar.ReadSingle();
	}
}
