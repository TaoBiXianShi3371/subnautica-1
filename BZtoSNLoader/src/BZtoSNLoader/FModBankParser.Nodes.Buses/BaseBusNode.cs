using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Buses;

internal class BaseBusNode
{
	public readonly FModGuid BaseGuid;

	public readonly FRoutable Routable;

	public BusNode? BusBody;

	public BaseBusNode(BinaryReader Ar, bool includeRoutable)
	{
		BaseGuid = new FModGuid(Ar);
		if (includeRoutable)
		{
			Routable = new FRoutable(Ar);
		}
	}
}
