using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class EffectInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid EffectGuid;

	public EffectInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		EffectGuid = new FModGuid(Ar);
	}
}
