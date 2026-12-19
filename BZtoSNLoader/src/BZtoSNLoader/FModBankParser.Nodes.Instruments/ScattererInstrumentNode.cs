using System.IO;
using FModBankParser.Objects;

namespace FModBankParser.Nodes.Instruments;

internal class ScattererInstrumentNode : BaseInstrumentNode
{
	public readonly FModGuid BaseGuid;

	public readonly int MaximumSpawnPolyphony;

	public readonly int SpawnCount;

	public readonly FRangeFloat SpawnTime;

	public readonly int SpawnPolyphonyLimitBehavior;

	public readonly float SpawnRate;

	public readonly FQuantization? SpawnQuantization;

	public PlaylistNode? PlaylistBody;

	public ScattererInstrumentNode(BinaryReader Ar)
	{
		BaseGuid = new FModGuid(Ar);
		MaximumSpawnPolyphony = Ar.ReadInt32();
		SpawnCount = Ar.ReadInt32();
		if (FModReader.Version >= 138)
		{
			if (FModReader.Version < 142 && SpawnCount == int.MaxValue)
			{
				SpawnCount = 33;
			}
		}
		else if (SpawnCount == 0 || SpawnCount == int.MaxValue)
		{
			SpawnCount = 33;
		}
		SpawnTime = new FRangeFloat(Ar);
		if (FModReader.Version < 104)
		{
			Ar.ReadSingle();
			Ar.ReadSingle();
		}
		if (FModReader.Version >= 57)
		{
			SpawnPolyphonyLimitBehavior = Ar.ReadInt32();
		}
		if (FModReader.Version >= 94)
		{
			SpawnRate = Ar.ReadSingle();
		}
		if (FModReader.Version >= 133)
		{
			SpawnQuantization = new FQuantization(Ar);
		}
	}
}
