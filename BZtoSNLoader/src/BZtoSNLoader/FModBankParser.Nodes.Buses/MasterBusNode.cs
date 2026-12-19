using System.IO;

namespace FModBankParser.Nodes.Buses;

internal class MasterBusNode : BaseBusNode
{
	public MasterBusNode(BinaryReader Ar)
		: base(Ar, FModReader.Version >= 73)
	{
	}
}
