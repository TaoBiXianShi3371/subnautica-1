using FModBankParser.Enums;

namespace FModBankParser.Objects;

internal readonly struct FParentContext
{
	public readonly ERIFFID NodeId;

	public readonly FModGuid Guid;

	public FParentContext(ERIFFID nodeId, FModGuid guid)
	{
		NodeId = nodeId;
		Guid = guid;
	}
}
