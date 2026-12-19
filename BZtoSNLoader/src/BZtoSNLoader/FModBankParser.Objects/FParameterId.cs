using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FParameterId
{
	public readonly uint Data1;

	public readonly uint Data2;

	public FParameterId(BinaryReader Ar)
	{
		Data1 = Ar.ReadUInt32();
		Data2 = Ar.ReadUInt32();
	}
}
