using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class MappingNode
{
	public readonly FModGuid BaseGuid;

	public readonly FMappingPoint[] MappingPoints;

	public MappingNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		MappingPoints = FModReader.ReadElemListImp<FMappingPoint>(Ar);
	}
}
