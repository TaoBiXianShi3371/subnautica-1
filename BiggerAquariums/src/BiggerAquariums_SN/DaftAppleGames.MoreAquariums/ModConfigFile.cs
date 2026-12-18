using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace DaftAppleGames.MoreAquariums;

[Menu("More Aquariums")]
internal class ModConfigFile : ConfigFile
{
	[Toggle("Use Observatory Flood Water (Requires Restart)",
		LabelLanguageId = "MoreAquariums_optFloodWater",
		Tooltip = "If you don't like the murky look of the water in the Observatory Aquarium, you can turn it off",
		TooltipLanguageId = "MoreAquariums_tipFloodWater")]
	public bool UseObservatoryFloodWater = true;

	[Toggle("Bubble Audio (Requires Restart)",
		LabelLanguageId = "MoreAquariums_optBubbleAudio",
		Tooltip = "If the ambient bubble audio annoys you, turn it off here.",
		TooltipLanguageId = "MoreAquariums_tipBubbleAudio")]
	public bool BubbleAudioEnabled = true;
}
