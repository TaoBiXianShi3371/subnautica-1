using System.IO;

namespace FModBankParser.Nodes.Buses;

internal class InputBusNode : BaseBusNode
{
	public InputBusNode(BinaryReader Ar)
		: base(Ar, includeRoutable: true)
	{
	}
}
