using System.Collections.Generic;

namespace LaserCannon;

/// <summary>
/// One tier of the module. Upstream shipped a single module whose damage came from an options slider;
/// that module stays as the base tier, and MK2 / MK3 are separate TechTypes with their own recipe,
/// damage and energy multipliers and beam colour. The control component reads the tier from the slot
/// it is installed in, so all three share one GameObject prefab.
/// </summary>
internal sealed class LaserVariant
{
    /// <summary>Damage of one shot from the base module. Fixed: the damage slider is gone.</summary>
    public const float BaseDamage = 50f;

    /// <summary>Energy of one shot from the base module.</summary>
    public const float BaseEnergy = 1f + BaseDamage * 0.05f;

    public static readonly LaserVariant Base = new LaserVariant(
        "LaserCannon",
        "Laser Cannon",
        "Recovered laser beam technology from an ancient Precursor weapon fragment.",
        1f,
        1f,
        "LaserCannon.png");

    public static readonly LaserVariant Mk2 = new LaserVariant(
        "LaserCannonMK2",
        "Laser Cannon MK2",
        "A laser cannon rebuilt around a high-output power cell bank. 30% more damage for 30% less energy.",
        1.3f,
        0.7f,
        "LaserCannon_MK2.png");

    public static readonly LaserVariant Mk3 = new LaserVariant(
        "LaserCannonMK3",
        "Laser Cannon MK3",
        "Overcharged with reactor-grade components. 60% more damage for 60% less energy.",
        1.6f,
        0.4f,
        "LaserCannon_MK3.png");

    public static readonly LaserVariant[] All = { Base, Mk2, Mk3 };

    private LaserVariant(
        string classId, string displayName, string description,
        float damageScale, float energyScale, string iconFile)
    {
        ClassId = classId;
        DisplayName = displayName;
        Description = description;
        DamageScale = damageScale;
        EnergyScale = energyScale;
        IconFile = iconFile;
    }

    /// <summary>TechType name, also the key of the localized item name.</summary>
    public string ClassId { get; }

    /// <summary>English name handed to Nautilus; the localized name lives under <see cref="ClassId"/>.</summary>
    public string DisplayName { get; }

    public string Description { get; }

    public float DamageScale { get; }

    public float EnergyScale { get; }

    /// <summary>Icon file under Assets/; the upgrades use a tinted copy so the tiers read at a glance.</summary>
    public string IconFile { get; }

    /// <summary>Assigned once the prefab has been registered.</summary>
    public TechType TechType { get; set; } = TechType.None;

    public float Damage => BaseDamage * DamageScale;

    public float EnergyCost => BaseEnergy * EnergyScale;

    /// <summary>The tier installed in a slot, or null when the TechType is not one of ours.</summary>
    public static LaserVariant FromTechType(TechType techType)
    {
        if (techType == TechType.None)
        {
            return null;
        }

        foreach (LaserVariant variant in All)
        {
            if (variant.TechType == techType)
            {
                return variant;
            }
        }

        return null;
    }

    /// <summary>Ingredients of this tier; each upgrade consumes the module of the tier below it.</summary>
    public IEnumerable<(TechType TechType, int Count)> Ingredients()
    {
        if (this == Mk2)
        {
            yield return (Base.TechType, 1);
            yield return (TechType.PowerCell, 2);
            yield return (TechType.Magnetite, 2);
            yield return (TechType.Lithium, 2);
            yield return (TechType.Diamond, 2);
            yield break;
        }

        if (this == Mk3)
        {
            yield return (Mk2.TechType, 1);
            yield return (TechType.AluminumOxide, 2);
            yield return (TechType.HydrochloricAcid, 2);
            yield return (TechType.ReactorRod, 2);
            yield return (TechType.UraniniteCrystal, 2);
            yield break;
        }

        // Upstream recipe, unchanged.
        yield return (TechType.RepulsionCannon, 1);
        yield return (TechType.PropulsionCannon, 1);
        yield return (TechType.PowerCell, 2);
        yield return (TechType.AdvancedWiringKit, 2);
    }
}
