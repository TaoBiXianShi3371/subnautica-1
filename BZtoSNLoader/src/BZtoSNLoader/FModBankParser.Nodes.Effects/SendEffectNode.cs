using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Effects;

internal class SendEffectNode : BaseEffectNode
{
	public readonly FModGuid BaseGuid;

	public readonly uint InputChannelLayout;

	public readonly FModGuid ReturnGuid;

	public readonly float SendLevel;

	public SendEffectNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version < 91)
		{
			InputChannelLayout = Ar.ReadUInt32();
		}
		ReturnGuid = new FModGuid(Ar);
		SendLevel = Ar.ReadSingle();
		if (FModReader.Version >= 61 && FModReader.Version <= 145)
		{
			bool flag = Ar.ReadBoolean();
		}
	}
}
