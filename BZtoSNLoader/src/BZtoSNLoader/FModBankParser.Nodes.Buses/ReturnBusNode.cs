using System.IO;

namespace FModBankParser.Nodes.Buses;

internal class ReturnBusNode : BaseBusNode
{
	public ReturnBusNode(BinaryReader Ar)
		: base(Ar, includeRoutable: true)
	{
	}
}
