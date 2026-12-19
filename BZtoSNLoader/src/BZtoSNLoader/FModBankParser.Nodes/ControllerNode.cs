using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class ControllerNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid PropertyOwnerGuid;

	public readonly FModGuid CurveGuid;

	public readonly int PropertyIndex;

	public ControllerNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		PropertyOwnerGuid = new FModGuid(Ar);
		if (FModReader.Version < 90)
		{
			new FModGuid(Ar);
		}
		CurveGuid = new FModGuid(Ar);
		PropertyIndex = Ar.ReadInt32();
	}
}
