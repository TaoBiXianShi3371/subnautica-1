using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class ProgrammerInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly string Name = string.Empty;

	public ProgrammerInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		Name = FModReader.ReadString(Ar);
	}
}
