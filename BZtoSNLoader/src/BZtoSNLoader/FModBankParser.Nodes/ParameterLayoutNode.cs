using System;
using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes;

internal class ParameterLayoutNode
{
	public readonly FModGuid BaseGuid;

	public readonly FModGuid ParameterGuid;

	public readonly FModGuid LegacyGuid;

	public readonly FModGuid[] Instruments = Array.Empty<FModGuid>();

	public readonly uint Flags;

	public readonly FTriggerBoxParameterLayout[] TriggerBoxes = Array.Empty<FTriggerBoxParameterLayout>();

	public ParameterLayoutNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		ParameterGuid = new FModGuid(Ar);
		if (FModReader.Version < 109)
		{
			LegacyGuid = new FModGuid(Ar);
		}
		if (FModReader.Version >= 130)
		{
			Instruments = FModReader.ReadElemListImp<FModGuid>(Ar);
			Flags = Ar.ReadUInt32();
			return;
		}
		if (FModReader.Version >= 106)
		{
			TriggerBoxes = FModReader.ReadElemListImp<FTriggerBoxParameterLayout>(Ar);
			Flags = Ar.ReadUInt32();
			return;
		}
		FLegacyTriggerBox[] array = FModReader.ReadElemListImp<FLegacyTriggerBox>(Ar);
		FTriggerBoxParameterLayout[] array2 = new FTriggerBoxParameterLayout[array.Length];
		for (int i = 0; i < array.Length; i++)
		{
			array2[i] = new FTriggerBoxParameterLayout(array[i].InstrumentGuid, 0f, 0f, includeEnd: true);
		}
		TriggerBoxes = array2;
	}
}
