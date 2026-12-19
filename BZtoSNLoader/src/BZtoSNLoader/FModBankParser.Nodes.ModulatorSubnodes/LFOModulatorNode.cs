using System.IO;

namespace FModBankParser.Nodes.ModulatorSubnodes;

internal class LFOModulatorNode
{
	public readonly uint Shape;

	public readonly uint Flags;

	public readonly float Rate;

	public readonly float Amount;

	public readonly float Phase;

	public readonly float Direction;

	public LFOModulatorNode(BinaryReader Ar)
	{
		Shape = Ar.ReadUInt32();
		Flags = Ar.ReadUInt32();
		Rate = Ar.ReadSingle();
		Amount = Ar.ReadSingle();
		Phase = Ar.ReadSingle();
		Direction = Ar.ReadSingle();
	}
}
