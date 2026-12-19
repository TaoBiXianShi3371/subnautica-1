using System.IO;
using FModBankParser.Enums;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Effects;

internal class BuiltInEffectNode : BaseEffectNode
{
	public readonly FModGuid BaseGuid;

	public readonly uint InputChannelLayout;

	public readonly EDSPType DSPType;

	public ParameterizedEffectNode? ParamEffectBody;

	public BuiltInEffectNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version < 91)
		{
			InputChannelLayout = Ar.ReadUInt32();
		}
		DSPType = (EDSPType)Ar.ReadUInt32();
		if (FModReader.Version >= 61 && FModReader.Version <= 145)
		{
			bool flag = Ar.ReadBoolean();
		}
	}
}
