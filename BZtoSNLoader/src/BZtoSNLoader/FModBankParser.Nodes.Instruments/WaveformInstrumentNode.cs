using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class WaveformInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly EWaveformLoadingMode LegacyLoadingMode;

	public readonly FModGuid WaveformResourceGuid;

	public WaveformInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version < 70)
		{
			LegacyLoadingMode = (EWaveformLoadingMode)Ar.ReadUInt32();
		}
		WaveformResourceGuid = new FModGuid(Ar);
	}
}
