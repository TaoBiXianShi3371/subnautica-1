using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class SilenceInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly float Duration;

	public SilenceInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		Duration = Ar.ReadSingle();
	}
}
