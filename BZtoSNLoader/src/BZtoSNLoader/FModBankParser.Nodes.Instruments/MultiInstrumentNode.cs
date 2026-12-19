using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class MultiInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public PlaylistNode? PlaylistBody;

	public MultiInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
	}
}
