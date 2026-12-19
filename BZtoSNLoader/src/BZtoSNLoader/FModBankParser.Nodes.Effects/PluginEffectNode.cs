using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Effects;

internal class PluginEffectNode : BaseEffectNode
{
	public readonly FModGuid BaseGuid;

	public readonly string PluginName;

	public readonly string Name = string.Empty;

	public ParameterizedEffectNode? ParamEffectBody;

	public PluginEffectNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		if (FModReader.Version < 91)
		{
			Ar.ReadUInt32();
		}
		PluginName = FModReader.ReadString(Ar);
		if (FModReader.Version >= 54)
		{
			Name = FModReader.ReadString(Ar);
		}
		if (FModReader.Version >= 61 && FModReader.Version <= 145)
		{
			bool flag = Ar.ReadBoolean();
		}
	}
}
