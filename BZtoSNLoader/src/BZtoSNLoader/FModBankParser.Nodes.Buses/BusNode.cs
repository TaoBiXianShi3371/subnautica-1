using System;
using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Buses;

internal class BusNode
{
	public readonly uint Flags;

	public readonly uint InputChannelLayout;

	public readonly FModGuid[] PreFaderEffects;

	public readonly FModGuid[] PostFaderEffects;

	public readonly FMixerStrip MixerStrip;

	public readonly int MaximumPolyphony;

	public readonly int PolyphonyLimitBehavior;

	public readonly uint[] PreFaderInputChannelLayouts = Array.Empty<uint>();

	public readonly uint[] PostFaderInputChannelLayouts = Array.Empty<uint>();

	public readonly int ObjectPannerIndex;

	public readonly EPortType PortType;

	public BusNode(BinaryReader Ar)
	{
		if (FModReader.Version >= 140)
		{
			Flags = Ar.ReadUInt32();
		}
		else
		{
			Flags = Ar.ReadByte();
		}
		InputChannelLayout = Ar.ReadUInt32();
		PreFaderEffects = FModReader.ReadElemListImp<FModGuid>(Ar);
		PostFaderEffects = FModReader.ReadElemListImp<FModGuid>(Ar);
		MixerStrip = new FMixerStrip(Ar);
		if (FModReader.Version >= 66)
		{
			MaximumPolyphony = Ar.ReadInt32();
			PolyphonyLimitBehavior = Ar.ReadInt32();
		}
		if (FModReader.Version >= 91)
		{
			PreFaderInputChannelLayouts = FModReader.ReadElemListImp(Ar, (BinaryReader Ar) => Ar.ReadUInt32());
			PostFaderInputChannelLayouts = FModReader.ReadElemListImp(Ar, (BinaryReader Ar) => Ar.ReadUInt32());
		}
		if (FModReader.Version >= 111)
		{
			ObjectPannerIndex = Ar.ReadInt32();
		}
		if (FModReader.Version >= 140)
		{
			PortType = (EPortType)Ar.ReadUInt32();
		}
	}
}
