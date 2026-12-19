using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class CurveNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid OwnerGuid;

	public readonly FCurvePoint[] CurvePoints;

	public CurveNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		OwnerGuid = new FModGuid(Ar);
		CurvePoints = FModReader.ReadElemListImp<FCurvePoint>(Ar);
	}
}
