using System.Collections.Generic;
using System.IO;
using System.Linq;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Transitions;

internal class TransitionRegionNode : BaseTransitionNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid DestinationGuid;

	public readonly uint Start;

	public readonly uint End;

	public readonly FLegacyParameterConditions? LegacyParameterConditions;

	public readonly List<FEvaluator> Evaluators = new List<FEvaluator>();

	public readonly FQuantization Quantization;

	public readonly float TransitionChancePercent;

	public readonly uint Flags;

	public TransitionRegionNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		DestinationGuid = new FModGuid(Ar);
		Start = Ar.ReadUInt32();
		End = Ar.ReadUInt32();
		if (FModReader.Version < 67)
		{
			LegacyParameterConditions = new FLegacyParameterConditions(Ar);
		}
		else if (FModReader.Version >= 67 && FModReader.Version < 130)
		{
			LegacyParameterConditions = FModReader.ReadElemListImp<FLegacyParameterConditions>(Ar).FirstOrDefault();
		}
		else
		{
			Evaluators = FEvaluator.ReadEvaluatorList(Ar);
		}
		Quantization = new FQuantization(Ar);
		TransitionChancePercent = Ar.ReadSingle();
		if (FModReader.Version >= 127)
		{
			Flags = Ar.ReadUInt32();
			return;
		}
		Flags = Ar.ReadUInt32();
		if (FModReader.Version >= 56)
		{
			Ar.ReadBoolean();
		}
		if (FModReader.Version >= 103)
		{
			Ar.ReadBoolean();
		}
		if (FModReader.Version >= 121)
		{
			Ar.ReadBoolean();
		}
		if (FModReader.Version >= 122)
		{
			Ar.ReadBoolean();
		}
		if (FModReader.Version >= 123)
		{
			Ar.ReadBoolean();
		}
	}
}
