using System;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class TimelineNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid LegacyGuid;

	public readonly FTriggerBox[] TriggerBoxes = Array.Empty<FTriggerBox>();

	public readonly FTriggerBox[] TimeLockedTriggerBoxes = Array.Empty<FTriggerBox>();

	public readonly FSustainPoint[] SustainPoints = Array.Empty<FSustainPoint>();

	public readonly FTimelineNamedMarker[] TimelineNamedMarkers = Array.Empty<FTimelineNamedMarker>();

	public readonly FTimelineTempoMarker[] TimelineTempoMarkers = Array.Empty<FTimelineTempoMarker>();

	public readonly uint[] LegacyUIntArray = Array.Empty<uint>();

	public TimelineNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version < 109)
		{
			LegacyGuid = new FModGuid(Ar);
		}
		TriggerBoxes = FModReader.ReadElemListImp<FTriggerBox>(Ar);
		TimeLockedTriggerBoxes = FModReader.ReadElemListImp<FTriggerBox>(Ar);
		if (FModReader.Version < 132)
		{
			LegacyUIntArray = FModReader.ReadElemListImp(Ar, (BinaryReader Ar) => Ar.ReadUInt32());
		}
		else
		{
			SustainPoints = FModReader.ReadVersionedElemListImp<FSustainPoint>(Ar);
		}
		TimelineNamedMarkers = FModReader.ReadVersionedElemListImp<FTimelineNamedMarker>(Ar);
		TimelineTempoMarkers = FModReader.ReadElemListImp<FTimelineTempoMarker>(Ar);
	}
}
