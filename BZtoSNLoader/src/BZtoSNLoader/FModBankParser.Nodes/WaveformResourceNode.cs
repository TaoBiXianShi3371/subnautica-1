using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class WaveformResourceNode
{
	public readonly FModGuid BaseGuid;

	public readonly int SoundBankIndex;

	public readonly int SubsoundIndex;

	public readonly EWaveformLoadingMode LoadingMode;

	public WaveformResourceNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		Ar.ReadUInt16();
		SoundBankIndex = Ar.ReadInt32();
		SubsoundIndex = Ar.ReadInt32();
		if (FModReader.Version >= 70)
		{
			LoadingMode = (EWaveformLoadingMode)Ar.ReadUInt32();
		}
	}
}
