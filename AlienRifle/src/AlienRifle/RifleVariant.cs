using System;
using System.IO;
using Nautilus.Assets;
using Nautilus.Utility;
using UnityEngine;

namespace AlienRifle;

/// <summary>
/// Everything that differs between the three rifles. <see cref="Base"/> keeps the upstream values
/// untouched (same ClassId, recipe and colours, so old saves and blueprints stay valid); MK2 and MK3
/// are upgrades that charge faster, drain less energy and hit harder, with their own look.
/// Upstream's relic material is orange, so the upgrades take ion-cyan (MK2) and kyanite magenta (MK3):
/// the three hues sit far enough apart on the colour wheel to tell apart at a glance.
/// </summary>
public sealed class RifleVariant
{
    /// <summary>Workbench tab ("Weapons") that holds every rifle.</summary>
    public const string TabId = "AlienRifle";

    public const string TabDisplayName = "Weapons";

    /// <summary>
    /// Fixed ClassId for the battery root node. ClassId is serialized and copied by Instantiate but
    /// would otherwise be a new GUID per instance, so the save could never find the node again.
    /// </summary>
    public string BatteryRootClassId { get; }

    public static readonly RifleVariant Base = new RifleVariant(
        classId: "AlienRifleWeapon",
        displayName: "Alien Rifle",
        description: "An ancient weapon found in an alien facility.",
        chargeScale: 1f,
        energyScale: 1f,
        damageScale: 1f,
        chargeGlow: new Color(0.259434f, 1f, 0.2652424f));

    public static readonly RifleVariant Mk2 = new RifleVariant(
        classId: "AlienRifleWeaponMK2",
        displayName: "Alien Rifle MK2",
        description: "An ancient weapon re-tuned with precursor components. Charges 30% faster, uses 30% less energy and deals 30% more damage per shot.",
        chargeScale: 0.7f,
        energyScale: 0.7f,
        damageScale: 1.3f,
        chargeGlow: new Color(0.20f, 0.85f, 1.00f),
        bodyColor: new Color(0.15f, 0.75f, 1.00f),
        bodyGlowStrength: 1.5f,
        iconFile: "alienrifle_mk2.png");

    public static readonly RifleVariant Mk3 = new RifleVariant(
        classId: "AlienRifleWeaponMK3",
        displayName: "Alien Rifle MK3",
        description: "An ancient weapon overcharged with kyanite-clad ion power cells. Charges 60% faster, uses 60% less energy and deals 60% more damage per shot.",
        chargeScale: 0.4f,
        energyScale: 0.4f,
        damageScale: 1.6f,
        chargeGlow: new Color(1.00f, 0.35f, 0.90f),
        bodyColor: new Color(1.00f, 0.25f, 0.85f),
        bodyGlowStrength: 2.0f,
        iconFile: "alienrifle_mk3.png");

    public static readonly RifleVariant[] All = { Base, Mk2, Mk3 };

    public string ClassId { get; }
    public string DisplayName { get; }
    public string Description { get; }
    public string IconFile { get; }

    /// <summary>Multiplier on the base charge time: MK2 0.7, MK3 0.4.</summary>
    public float ChargeScale { get; }

    /// <summary>Multiplier on the base per-shot energy cost: MK2 0.7, MK3 0.4.</summary>
    public float EnergyScale { get; }

    /// <summary>Multiplier on the base damage: MK2 1.3, MK3 1.6.</summary>
    public float DamageScale { get; }

    /// <summary>Colour of the heat bars while charging.</summary>
    public Color ChargeGlow { get; }

    /// <summary>Replacement body colour. White means keep the relic's own material.</summary>
    public Color BodyColor { get; }

    /// <summary>Emission strength for the recoloured body; negative means leave the shader alone.</summary>
    public float BodyGlowStrength { get; }

    public PrefabInfo Info { get; private set; }

    /// <summary>Inventory/PDA icon, also used for the Workbench tab.</summary>
    public Sprite Icon { get; private set; }

    /// <summary>TechType of this variant; TechType.None until <see cref="CreateInfo"/> has run.</summary>
    public TechType TechType => Info.TechType;

    private RifleVariant(
        string classId, string displayName, string description, float chargeScale, float energyScale,
        float damageScale, Color chargeGlow, Color bodyColor = default, float bodyGlowStrength = -1f,
        string iconFile = "alienrifle.png")
    {
        ClassId = classId;
        BatteryRootClassId = classId + "BatteryRoot";
        DisplayName = displayName;
        Description = description;
        ChargeScale = chargeScale;
        EnergyScale = energyScale;
        DamageScale = damageScale;
        ChargeGlow = chargeGlow;
        BodyColor = bodyColor;
        BodyGlowStrength = bodyGlowStrength;
        IconFile = iconFile;
    }

    /// <summary>Creates the TechType. Must run for every variant before any recipe is built.</summary>
    public void CreateInfo()
    {
        // PrefabInfo is a record struct: comparing it to null would be true forever.
        if (!string.IsNullOrEmpty(Info.ClassID))
        {
            return;
        }

        Sprite icon = null;
        try
        {
            icon = ImageUtils.LoadSpriteFromFile(Path.Combine(Plugin.ModFolder, "Assets", IconFile));
        }
        catch (Exception ex)
        {
            Plugin.Logger.LogWarning($"Could not load icon {IconFile}: {ex.Message}");
        }

        var info = PrefabInfo.WithTechType(ClassId, DisplayName, Description);
        if (icon != null)
        {
            info = info.WithIcon(icon);
        }

        Icon = icon;
        Info = info;
    }

    /// <summary>Recipe ingredients. Upgrades consume the previous tier.</summary>
    public (TechType techType, int count)[] Ingredients()
    {
        if (ReferenceEquals(this, Base))
        {
            return new[]
            {
                (TechType.StasisRifle, 1),
                (TechType.Magnetite, 3),
                (TechType.PlasteelIngot, 2),
                (TechType.PrecursorIonCrystal, 1),
            };
        }

        if (ReferenceEquals(this, Mk2))
        {
            return new[]
            {
                (Base.TechType, 1),
                (TechType.PowerCell, 2),
                (TechType.ReactorRod, 2),
                (TechType.JeweledDiskPiece, 2),
            };
        }

        return new[]
        {
            (Mk2.TechType, 1),
            (TechType.PrecursorIonPowerCell, 2),
            (TechType.ReactorRod, 2),
            (TechType.Kyanite, 2),
        };
    }

    public static RifleVariant Find(string classId)
    {
        foreach (RifleVariant variant in All)
        {
            if (string.Equals(variant.ClassId, classId, StringComparison.Ordinal))
            {
                return variant;
            }
        }

        return null;
    }
}
