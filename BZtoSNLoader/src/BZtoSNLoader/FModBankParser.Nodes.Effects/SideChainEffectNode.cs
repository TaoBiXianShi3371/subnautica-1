using System;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Effects;

internal class SideChainEffectNode : BaseEffectNode
{
	public readonly FModGuid BaseGuid;

	public readonly bool IsActive;

	public readonly FModGuid[] Targets;

	public readonly uint InputChannelLayout;

	public readonly FModGuid[] Modulators = Array.Empty<FModGuid>();

	public readonly float SideChainLevel;

	public SideChainEffectNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		IsActive = Ar.ReadBoolean();
		Targets = FModReader.ReadElemListImp<FModGuid>(Ar);
		if (FModReader.Version >= 74 && FModReader.Version <= 90)
		{
			InputChannelLayout = Ar.ReadUInt32();
		}
		if (FModReader.Version >= 83)
		{
			Modulators = FModReader.ReadElemListImp<FModGuid>(Ar);
		}
		if (FModReader.Version >= 136)
		{
			SideChainLevel = Ar.ReadSingle();
		}
	}
}
