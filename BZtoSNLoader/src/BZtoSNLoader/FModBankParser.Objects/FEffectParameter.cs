using System.IO;

namespace FModBankParser.Objects;

internal readonly struct FEffectParameter
{
	public readonly int Type;

	public readonly float FloatValue;

	public readonly byte[]? Buffer;

	public FEffectParameter(BinaryReader Ar)
	{
		Buffer = null;
		int num = Ar.ReadInt32();
		if (num < 0 || num > 3)
		{
			throw new InvalidDataException($"Invalid parameter type: {num}");
		}
		Type = num;
		switch (Type)
		{
		case 0:
		case 1:
			FloatValue = Ar.ReadSingle();
			break;
		case 2:
			FloatValue = (Ar.ReadBoolean() ? 1f : 0f);
			break;
		case 3:
		{
			uint num2 = FModReader.ReadX16(Ar);
			if (num2 != 0)
			{
				Buffer = Ar.ReadBytes((int)num2);
			}
			FloatValue = 0f;
			break;
		}
		default:
			throw new InvalidDataException($"Unknown parameter type: {num}");
		}
	}
}
