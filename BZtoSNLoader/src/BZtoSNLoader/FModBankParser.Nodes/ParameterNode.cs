using System;
using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class ParameterNode
{
	public readonly FModGuid BaseGuid;

	public readonly int Flags;

	public readonly EFModStudioParameterType Type;

	public readonly string Name = string.Empty;

	public readonly float Minimum;

	public readonly float Maximum;

	public readonly float DefaultValue;

	public readonly float Velocity;

	public readonly float SeekSpeed;

	public readonly float SeekSpeedDown;

	public readonly string[] Labels = Array.Empty<string>();

	public ParameterNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version >= 112)
		{
			Flags = Ar.ReadInt32();
		}
		if (FModReader.Version < 112)
		{
			Ar.ReadBoolean();
		}
		Type = (EFModStudioParameterType)Ar.ReadUInt32();
		Name = FModReader.ReadString(Ar);
		Minimum = Ar.ReadSingle();
		Maximum = Ar.ReadSingle();
		DefaultValue = Ar.ReadSingle();
		Velocity = Ar.ReadSingle();
		if (FModReader.Version < 143)
		{
			SeekSpeed = Ar.ReadSingle();
		}
		if (FModReader.Version < 112)
		{
			Ar.ReadBoolean();
		}
		if (FModReader.Version < 96)
		{
			FModReader.ReadElemListImp<FModGuid>(Ar);
		}
		if (FModReader.Version > 82 && FModReader.Version <= 142)
		{
			SeekSpeedDown = Ar.ReadSingle();
		}
		if (FModReader.Version > 82 && FModReader.Version <= 111)
		{
			Ar.ReadBoolean();
		}
		Labels = ((FModReader.Version >= 139) ? FModReader.ReadVersionedElemListImp(Ar, FModReader.ReadString) : Array.Empty<string>());
	}
}
