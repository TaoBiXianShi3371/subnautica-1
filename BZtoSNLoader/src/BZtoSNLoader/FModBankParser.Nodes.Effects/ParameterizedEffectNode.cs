using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Effects;

internal class ParameterizedEffectNode
{
	public readonly FEffectParameter[] Parameters;

	public readonly bool SideChainEnabled;

	public ParameterizedEffectNode(BinaryReader Ar)
	{
		int num = Ar.ReadInt32();
		Parameters = new FEffectParameter[num];
		for (int i = 0; i < num; i++)
		{
			Parameters[i] = new FEffectParameter(Ar);
		}
		if (FModReader.Version >= 110)
		{
			SideChainEnabled = Ar.ReadBoolean();
		}
	}
}
