using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace DrillTool;

[Menu("Drill Tool")]
public class ModOptions : ConfigFile
{
    [Slider(0f, 1f, DefaultValue = 0.07f, Step = 0.01f, Format = "{0:F2}", LabelLanguageId = "DrillTool.EnergyCostLabel", TooltipLanguageId = "DrillTool.EnergyCostTooltip")]
    public float DrillToolEnergyCost = 0.07f;

    [Slider(0f, 0.5f, DefaultValue = 0.13f, Step = 0.01f, Format = "{0:F2}", LabelLanguageId = "DrillTool.HitIntervalLabel", TooltipLanguageId = "DrillTool.HitIntervalTooltip")]
    public float DrillToolHitInterval = 0.13f;

    [Slider(0f, 100f, DefaultValue = 4f, Step = 1f, Format = "{0:F0}", LabelLanguageId = "DrillTool.CreatureDamageLabel", TooltipLanguageId = "DrillTool.CreatureDamageTooltip")]
    public float DrillToolCreatureDamage = 4f;

    [Toggle(LabelLanguageId = "DrillTool.AutoCollectLabel", TooltipLanguageId = "DrillTool.AutoCollectTooltip")]
    public bool DrillToolAutoCollect = true;
}
