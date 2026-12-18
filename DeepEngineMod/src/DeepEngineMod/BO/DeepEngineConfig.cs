using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace DeepEngineMod.BO;

[Menu("Deep Engine Settings")]
public class DeepEngineConfig : ConfigFile
{
    [Slider("Max Power Allowed", 500f, 750f, DefaultValue = 750f, Step = 5f,
        Tooltip = "Max power capacity for each generator",
        LabelLanguageId = "Max Power Allowed",
        TooltipLanguageId = "Max power capacity for each generator")]
    public int MaxPowerAllowed { get; set; } = 750;

    [Slider("Power Multiplier", 1f, 3f, DefaultValue = 2f,
        Tooltip = "Power multiplier for depth algo",
        LabelLanguageId = "Power Multiplier",
        TooltipLanguageId = "Power multiplier for depth algo")]
    public int PowerMultiplier { get; set; } = 2;

    [Toggle("Makes Noise", LabelLanguageId = "Makes Noise")]
    public bool MakesNoise { get; set; } = false;
}
