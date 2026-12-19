using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class SnapshotNode
{
	public readonly FModGuid BaseGuid;

	public readonly int Priority;

	public readonly FSnapshot[] Snapshots;

	public readonly bool BlendingSnapshot;

	public readonly EAutomationConflictResolutionMethod GroupResolutionMethod;

	public readonly float Intensity;

	public SnapshotNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		Priority = Ar.ReadInt32();
		Snapshots = FModReader.ReadElemListImp<FSnapshot>(Ar);
		BlendingSnapshot = Ar.ReadBoolean();
		GroupResolutionMethod = (EAutomationConflictResolutionMethod)Ar.ReadUInt32();
		Intensity = Ar.ReadSingle();
	}
}
