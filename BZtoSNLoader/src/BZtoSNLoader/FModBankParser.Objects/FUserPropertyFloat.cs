using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FUserPropertyFloat
{
	public readonly string Name;

	public readonly float Value;

	public FUserPropertyFloat(BinaryReader Ar)
	{
		Name = FModReader.ReadString(Ar);
		Value = Ar.ReadSingle();
	}
}
