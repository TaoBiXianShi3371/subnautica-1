using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class ControllerOwnerNode
{
	public readonly FModGuid[] Controllers;

	public ControllerOwnerNode(BinaryReader Ar)
	{
		Controllers = FModReader.ReadElemListImp<FModGuid>(Ar);
	}
}
