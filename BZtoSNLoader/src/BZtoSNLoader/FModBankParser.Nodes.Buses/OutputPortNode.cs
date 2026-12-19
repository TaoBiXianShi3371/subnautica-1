using System.IO;

namespace FModBankParser.Nodes.Buses;

internal class OutputPortNode : BaseBusNode
{
	public OutputPortNode(BinaryReader Ar)
		: base(Ar, includeRoutable: true)
	{
	}
}
