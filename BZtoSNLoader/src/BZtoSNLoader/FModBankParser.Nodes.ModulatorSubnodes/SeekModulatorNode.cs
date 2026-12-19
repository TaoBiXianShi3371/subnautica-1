using System.IO;

namespace FModBankParser.Nodes.ModulatorSubnodes;

internal class SeekModulatorNode
{
	public readonly uint Flags;

	public readonly float SeekSpeedAscending;

	public readonly float SeekSpeedDescending;

	public SeekModulatorNode(BinaryReader Ar)
	{
		Flags = Ar.ReadUInt32();
		SeekSpeedAscending = Ar.ReadSingle();
		SeekSpeedDescending = Ar.ReadSingle();
	}
}
