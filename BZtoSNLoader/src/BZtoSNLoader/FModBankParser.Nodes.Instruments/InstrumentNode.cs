using System.Collections.Generic;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class InstrumentNode
{
	public readonly FModGuid TimelineGuid;

	public readonly float Volume;

	public readonly float Pitch;

	public readonly int LoopCount;

	public readonly int Flags;

	public readonly float Offset3DDistance;

	public readonly float TriggerChancePercent;

	public readonly FTriggerDelay TriggerDelay;

	public readonly FQuantization Quantization;

	public readonly FModGuid ControlParameterGuid;

	public readonly float AutoPitchReference;

	public readonly float InitialSeekPosition;

	public readonly int MaximumPolyphony;

	public readonly FRoutable Routable;

	public readonly int PolyphonyLimitBehavior;

	public readonly uint LeftTrimOffset;

	public readonly float InitialSeekPercent;

	public readonly float AutoPitchAtMinimum;

	public readonly List<FEvaluator> Evaluators = new List<FEvaluator>();

	public InstrumentNode(BinaryReader Ar)
	{
		TimelineGuid = new FModGuid(Ar);
		Volume = Ar.ReadSingle();
		Pitch = Ar.ReadSingle();
		LoopCount = Ar.ReadInt32();
		if (FModReader.Version >= 130)
		{
			Flags = Ar.ReadInt32();
		}
		else
		{
			Flags = Ar.ReadByte();
		}
		Offset3DDistance = Ar.ReadSingle();
		TriggerChancePercent = Ar.ReadSingle();
		TriggerDelay = new FTriggerDelay(Ar);
		Quantization = new FQuantization(Ar);
		ControlParameterGuid = new FModGuid(Ar);
		AutoPitchReference = Ar.ReadSingle();
		InitialSeekPosition = Ar.ReadSingle();
		MaximumPolyphony = Ar.ReadInt32();
		Routable = new FRoutable(Ar);
		if (FModReader.Version >= 53)
		{
			PolyphonyLimitBehavior = Ar.ReadInt32();
		}
		if (FModReader.Version >= 71)
		{
			LeftTrimOffset = Ar.ReadUInt32();
		}
		if (FModReader.Version >= 72)
		{
			InitialSeekPercent = Ar.ReadSingle();
		}
		if (FModReader.Version >= 80)
		{
			AutoPitchAtMinimum = Ar.ReadSingle();
		}
		if (FModReader.Version >= 130)
		{
			Evaluators = FEvaluator.ReadEvaluatorList(Ar);
		}
	}
}
