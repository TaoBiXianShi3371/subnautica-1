using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class VCANode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid[] Strips;

	public readonly FMixerStrip MixerStrip;

	public VCANode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		Strips = FModReader.ReadElemListImp<FModGuid>(Ar);
		MixerStrip = new FMixerStrip(Ar);
	}
}
