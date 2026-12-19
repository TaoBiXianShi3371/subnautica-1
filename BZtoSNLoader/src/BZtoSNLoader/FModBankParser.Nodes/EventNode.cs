using System;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class EventNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid SnapshotGuid;

	public readonly FModGuid TimelineGuid;

	public readonly FModGuid InputBusGuid;

	public readonly FModGuid MasterTrackGuid;

	public readonly int MaximumPolyphony;

	public readonly int Priority;

	public readonly bool PolyphonyLimitBehavior;

	public readonly int SchedulingMode;

	public readonly FModGuid[] ParameterLayouts;

	public readonly FUserPropertyFloat[] UserPropertyFloatList;

	public readonly FUserPropertyString[] UserPropertyStringList;

	public readonly float? DopplerScale;

	public readonly float? TriggerCooldown;

	public readonly uint? Flags;

	public readonly FModGuid[] NonMasterTracks = Array.Empty<FModGuid>();

	public readonly FParameterId[] ParameterIds = Array.Empty<FParameterId>();

	public readonly FModGuid[] EventTriggeredInstruments = Array.Empty<FModGuid>();

	public readonly float? MinimumDistance;

	public readonly float? MaximumDistance;

	public EventNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		SnapshotGuid = new FModGuid(Ar);
		TimelineGuid = new FModGuid(Ar);
		InputBusGuid = new FModGuid(Ar);
		MasterTrackGuid = new FModGuid(Ar);
		MaximumPolyphony = Ar.ReadInt32();
		Priority = Ar.ReadInt32();
		PolyphonyLimitBehavior = Ar.ReadByte() != 0;
		SchedulingMode = Ar.ReadInt32();
		ParameterLayouts = FModReader.ReadElemListImp<FModGuid>(Ar);
		if (FModReader.Version < 60)
		{
			Ar.ReadUInt16();
		}
		UserPropertyFloatList = FModReader.ReadVersionedElemListImp<FUserPropertyFloat>(Ar);
		UserPropertyStringList = FModReader.ReadVersionedElemListImp<FUserPropertyString>(Ar);
		if (FModReader.Version >= 48)
		{
			DopplerScale = Ar.ReadSingle();
		}
		if (FModReader.Version >= 52)
		{
			PolyphonyLimitBehavior = Ar.ReadInt32() != 0;
		}
		if (FModReader.Version >= 78)
		{
			TriggerCooldown = Ar.ReadSingle();
		}
		if (FModReader.Version >= 97)
		{
			Flags = Ar.ReadUInt32();
		}
		if (FModReader.Version >= 107)
		{
			NonMasterTracks = FModReader.ReadElemListImp<FModGuid>(Ar);
		}
		if (FModReader.Version >= 118)
		{
			ParameterIds = FModReader.ReadElemListImp<FParameterId>(Ar);
		}
		if (FModReader.Version >= 131)
		{
			EventTriggeredInstruments = FModReader.ReadElemListImp<FModGuid>(Ar);
		}
		if (FModReader.Version >= 137)
		{
			MinimumDistance = Ar.ReadSingle();
			MaximumDistance = Ar.ReadSingle();
		}
	}
}
