using System.Collections.Generic;
using System.IO;
using FModBankParser.Enums;

namespace FModBankParser.Objects;

internal readonly struct FEvaluator
{
	public readonly EEvaluatorType Type;

	public readonly object? Data;

	public FEvaluator(BinaryReader Ar)
	{
		uint num = Ar.ReadUInt32();
		Type = (EEvaluatorType)(num & 0xFFu);
		Data = null;
		switch (Type)
		{
		case EEvaluatorType.Basic0:
		case EEvaluatorType.Basic1:
		case EEvaluatorType.Basic2:
		case EEvaluatorType.Basic3:
		case EEvaluatorType.Type12:
		case EEvaluatorType.Type30:
			break;
		case EEvaluatorType.Type10:
			Data = Ar.ReadUInt32();
			break;
		case EEvaluatorType.Type11:
			Data = new FModGuid(Ar);
			break;
		case EEvaluatorType.Type20:
			Data = new float[2]
			{
				Ar.ReadSingle(),
				Ar.ReadSingle()
			};
			break;
		default:
			throw new InvalidDataException($"Unknown evaluator type: {Type} (Raw: {num})");
		}
	}

	public static List<FEvaluator> ReadEvaluatorList(BinaryReader Ar)
	{
		List<FEvaluator> list = new List<FEvaluator>();
		int num = Ar.ReadInt32();
		if (num <= 0)
		{
			return new List<FEvaluator>();
		}
		long position = Ar.BaseStream.Position;
		long num2 = position + num;
		while (Ar.BaseStream.Position < num2)
		{
			list.Add(new FEvaluator(Ar));
		}
		return list;
	}
}
