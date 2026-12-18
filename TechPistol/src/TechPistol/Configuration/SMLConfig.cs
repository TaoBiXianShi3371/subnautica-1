using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace TechPistol.Configuration;

[Menu("TechPistol")]
public class SMLConfig : ConfigFile
{
    [Slider("Targeting Range", 1f, 200f, DefaultValue = 40f, Step = 1f,
        LabelLanguageId = "TechPistol_optTargetingRange")]
    public float TargetingRange = 40f;

    [Slider("Cannon Damage", 0f, 1000f, DefaultValue = 150f, Step = 10f,
        Tooltip = "Divide this by Explosion Size and Multiply by Charge Cost.",
        LabelLanguageId = "TechPistol_optCannonDamage",
        TooltipLanguageId = "TechPistol_tipCannonDamage")]
    public float CannonDamage = 150f;

    [Slider("Cannon Explosion Size", 1f, 100f, DefaultValue = 15f, Step = 1f,
        LabelLanguageId = "TechPistol_optCannonExplosionSize")]
    public float CannonExplosionSize = 15f;

    [Slider("Cannon Charge Speed", 1f, 10f, DefaultValue = 1f, Step = 1f,
        LabelLanguageId = "TechPistol_optCannonChargeSpeed")]
    public float CannonChargeSpeed = 1f;

    [Slider("Laser Damage", 0f, 100f, DefaultValue = 1f, Step = 1f,
        Tooltip = "Damage = Power cost per second",
        LabelLanguageId = "TechPistol_optLaserDamage",
        TooltipLanguageId = "TechPistol_tipLaserDamage")]
    public float LaserDamage = 1f;

    [Toggle("Lethal Resizing", LabelLanguageId = "TechPistol_optLethalResizing")]
    public bool LethalResizing = true;

    [Slider("Scale Kill Size", 10f, 100f, DefaultValue = 10f, Step = 1f,
        LabelLanguageId = "TechPistol_optScaleKillSize")]
    public int ScaleKillSize = 10;

    [Slider("Increase Size Speed", 0.01f, 0.3f, DefaultValue = 0.01f, Step = 0.01f, Format = "{0:F2}",
        LabelLanguageId = "TechPistol_optScaleUpSpeed")]
    public float ScaleUpspeed = 0.01f;

    [Slider("Decrease Size Speed", 0.01f, 0.3f, DefaultValue = 0.01f, Step = 0.01f, Format = "{0:F2}",
        LabelLanguageId = "TechPistol_optScaleDownSpeed")]
    public float ScaleDownspeed = 0.01f;
}
