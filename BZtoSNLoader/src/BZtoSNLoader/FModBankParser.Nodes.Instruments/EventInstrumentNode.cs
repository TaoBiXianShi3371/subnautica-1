using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class EventInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid EventGuid;

	public readonly float SnapshotIntensity;

	public readonly FEventParameterStub[] EventParameterStubs;

	public EventInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		EventGuid = new FModGuid(Ar);
		SnapshotIntensity = Ar.ReadSingle();
		EventParameterStubs = FModReader.ReadElemListImp<FEventParameterStub>(Ar);
	}
}
