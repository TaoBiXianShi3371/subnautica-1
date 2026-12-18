using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace IncreasedChunkDrops.Configuration;

[Menu("Increased Chunk Drop Settings")]
public class SMLConfig : ConfigFile
{
	[Slider("Extra items min", 0f, 100f, Step = 1f)]
	public int ExtraCount = 0;

	[Slider("Extra items Max", 0f, 100f, Step = 1f)]
	public int ExtraCountMax = 0;
}
