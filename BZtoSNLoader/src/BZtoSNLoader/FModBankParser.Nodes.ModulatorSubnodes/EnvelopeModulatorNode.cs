using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.ModulatorSubnodes;

internal class EnvelopeModulatorNode
{
	public readonly float? Amount;

	public readonly float ThresholdMinimum;

	public readonly float ThresholdMaximum;

	public readonly float? AttackTime;

	public readonly float? ReleaseTime;

	public readonly bool? UseRMS;

	public readonly float? Minimum;

	public readonly float? Maximum;

	public readonly FModGuid? EffectId;

	public EnvelopeModulatorNode(BinaryReader Ar)
	{
		if (FModReader.Version >= 85)
		{
			Amount = Ar.ReadSingle();
		}
		else
		{
			Minimum = Ar.ReadSingle();
			Maximum = Ar.ReadSingle();
		}
		ThresholdMinimum = Ar.ReadSingle();
		ThresholdMaximum = Ar.ReadSingle();
		if (FModReader.Version >= 83)
		{
			AttackTime = Ar.ReadSingle();
			ReleaseTime = Ar.ReadSingle();
			if (FModReader.Version >= 125)
			{
				UseRMS = Ar.ReadBoolean();
			}
		}
		else
		{
			EffectId = new FModGuid(Ar);
		}
	}
}
