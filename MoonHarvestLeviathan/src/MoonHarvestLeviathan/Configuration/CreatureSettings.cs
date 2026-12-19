using BepInEx.Logging;
using UnityEngine;

namespace MoonHarvestLeviathan.Configuration;

internal sealed class CreatureSettings
{
    public bool EnableNaturalSpawn { get; }

    public float HealthMultiplier { get; }

    public float DamageMultiplier { get; }

    public float AggressionRange { get; }

    public bool AttackVehicles { get; }

    public bool AttackCyclops { get; }

    private CreatureSettings(bool enableNaturalSpawn, float healthMultiplier, float damageMultiplier, float aggressionRange, bool attackVehicles, bool attackCyclops)
    {
        EnableNaturalSpawn = enableNaturalSpawn;
        HealthMultiplier = healthMultiplier;
        DamageMultiplier = damageMultiplier;
        AggressionRange = aggressionRange;
        AttackVehicles = attackVehicles;
        AttackCyclops = attackCyclops;
    }

    public static CreatureSettings FromConfig(ModConfig config, ManualLogSource logger)
    {
        float health = Sanitize(config.HealthMultiplier, 0.25f, 3f, 1f);
        float damage = Sanitize(config.DamageMultiplier, 0.25f, 3f, 1f);
        float range = Sanitize(config.AggressionRange, 40f, 180f, 120f);
        if (!Mathf.Approximately(health, config.HealthMultiplier) || !Mathf.Approximately(damage, config.DamageMultiplier) || !Mathf.Approximately(range, config.AggressionRange))
        {
            logger.LogWarning("One or more configuration values were outside their supported range and were clamped.");
        }
        return new CreatureSettings(config.EnableNaturalSpawn, health, damage, range, config.AttackVehicles, config.AttackCyclops);
    }

    private static float Sanitize(float value, float minimum, float maximum, float fallback)
    {
        if (float.IsNaN(value) || float.IsInfinity(value))
        {
            return fallback;
        }
        return Mathf.Clamp(value, minimum, maximum);
    }
}
