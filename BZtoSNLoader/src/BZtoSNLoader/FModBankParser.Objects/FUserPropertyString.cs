using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FUserPropertyString
{
	public readonly string Key;

	public readonly string Value;

	public FUserPropertyString(BinaryReader Ar)
	{
		Key = FModReader.ReadString(Ar);
		Value = FModReader.ReadString(Ar);
	}
}
