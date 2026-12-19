using System.IO;

namespace FModBankParser.Nodes.Buses;

internal class GroupBusNode : BaseBusNode
{
	public GroupBusNode(BinaryReader Ar)
		: base(Ar, includeRoutable: true)
	{
	}
}
