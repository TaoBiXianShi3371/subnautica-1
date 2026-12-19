using System.IO;

namespace FModBankParser.Nodes.ModulatorSubnodes;

internal class RandomModulatorNode
{
	public readonly float Amount;

	public readonly float Minimum;

	public readonly float Maximum;

	public RandomModulatorNode(BinaryReader Ar)
	{
		if (FModReader.Version >= 85)
		{
			Amount = Ar.ReadSingle();
			return;
		}
		Minimum = Ar.ReadSingle();
		Maximum = Ar.ReadSingle();
	}
}
