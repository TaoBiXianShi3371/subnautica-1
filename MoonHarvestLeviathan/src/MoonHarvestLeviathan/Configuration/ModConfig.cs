using Nautilus.Json;
using Nautilus.Options.Attributes;

namespace MoonHarvestLeviathan.Configuration;

[Menu("Moon Harvest Leviathan")]
public sealed class ModConfig : ConfigFile
{
    [Toggle("Enable the natural Dunes spawn")]
    public bool EnableNaturalSpawn { get; set; } = true;

    [Slider("Health multiplier", 0.25f, 3f, DefaultValue = 1f, Step = 0.25f, Format = "{0:F2}x")]
    public float HealthMultiplier { get; set; } = 1f;

    [Slider("Bite damage multiplier", 0.25f, 3f, DefaultValue = 1f, Step = 0.25f, Format = "{0:F2}x")]
    public float DamageMultiplier { get; set; } = 1f;

    [Slider("Player detection range", 40f, 180f, DefaultValue = 120f, Step = 10f, Format = "{0:F0} m")]
    public float AggressionRange { get; set; } = 120f;

    [Toggle("Attack piloted vehicles")]
    public bool AttackVehicles { get; set; } = true;

    [Toggle("Attack the Cyclops")]
    public bool AttackCyclops { get; set; } = true;

    public ModConfig()
        : base("config", "MoonHarvestLeviathan")
    {
    }
}
