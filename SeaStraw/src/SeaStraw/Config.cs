using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace SeaStraw;

[Menu("SeaStraw")]
public class Config : ConfigFile
{
	[Slider("SeaStraw regeneration rate", 1f, 2f, DefaultValue = 1.5f, Step = 0.1f, Format = "{0:F1}",
		LabelLanguageId = "SeaStraw regeneration rate",
		Tooltip = "Water restored per second while holding right-click underwater with the SeaStraw equipped",
		TooltipLanguageId = "Water restored per second while holding right-click underwater with the SeaStraw equipped")]
	public float SeaStrawRegenerationRate = 1.5f;

	[Slider("RefillerChip regeneration rate", 0.05f, 1f, DefaultValue = 0.05f, Step = 0.01f, Format = "{0:F2}",
		LabelLanguageId = "RefillerChip regeneration rate",
		Tooltip = "Water restored per second for each SeaStraw while the Refiller Chip is equipped underwater",
		TooltipLanguageId = "Water restored per second for each SeaStraw while the Refiller Chip is equipped underwater")]
	public float RefillerChipRegenerationRate = 0.05f;

	[Slider("Consume", 1f, 100f, DefaultValue = 12f,
		LabelLanguageId = "Consume",
		Tooltip = "Maximum water drunk from the SeaStraw per use",
		TooltipLanguageId = "Maximum water drunk from the SeaStraw per use")]
	public float Consume = 12f;
}
