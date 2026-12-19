using System;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Transitions;

internal class TransitionTimelineNode
{
	public readonly uint Length;

	public readonly FTriggerBox[] TimeLockedTriggerBoxes = Array.Empty<FTriggerBox>();

	public readonly FTriggerBox[] TriggeredTriggerBoxes = Array.Empty<FTriggerBox>();

	public readonly uint LeadInLength;

	public readonly uint LeadOutLength;

	public readonly FFadeCurve[] LeadInCurves = Array.Empty<FFadeCurve>();

	public readonly FFadeCurve[] LeadOutCurves = Array.Empty<FFadeCurve>();

	public readonly FModGuid CurveMappingGuid;

	public readonly FControllerOverride[] FadeOverrides = Array.Empty<FControllerOverride>();

	public TransitionTimelineNode(BinaryReader Ar)
	{
		Length = Ar.ReadUInt32();
		FadeOverrides = FModReader.ReadElemListImp<FControllerOverride>(Ar);
		TimeLockedTriggerBoxes = FModReader.ReadElemListImp<FTriggerBox>(Ar);
		TriggeredTriggerBoxes = FModReader.ReadElemListImp<FTriggerBox>(Ar);
		LeadInLength = Length;
		if (FModReader.Version >= 62)
		{
			LeadInLength = Ar.ReadUInt32();
			LeadOutLength = Ar.ReadUInt32();
			LeadInCurves = FModReader.ReadElemListImp<FFadeCurve>(Ar);
			LeadOutCurves = FModReader.ReadElemListImp<FFadeCurve>(Ar);
			CurveMappingGuid = new FModGuid(Ar);
			if (FModReader.Version >= 126)
			{
				FadeOverrides = FModReader.ReadElemListImp<FControllerOverride>(Ar);
			}
		}
	}
}
