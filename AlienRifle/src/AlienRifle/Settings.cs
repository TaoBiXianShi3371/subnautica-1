using System;
using System.Collections.Generic;
using System.IO;
using AlienRifle.MonoBehaviours;
using BepInEx.Configuration;
using UnityEngine;

namespace AlienRifle;

/// <summary>
/// Tunables live in the BepInEx config (BepInEx/config/com.kaithebat.alienrifle.cfg). Upstream
/// used a JsonUtility file next to the DLL; its two numeric values are carried over once and
/// the file is removed. The battery list is not carried over: upstream shipped it with only
/// the ion battery and the point of this build is to accept every battery type.
/// </summary>
public static class Settings
{
    private const string Section = "Rifle";

    public const float DefaultDamage = 250f;
    public const float DefaultEnergyCost = 40f;
    public const string DefaultBatteries = "Battery,PrecursorIonBattery,PowerCell,PrecursorIonPowerCell";

    public static ConfigEntry<float> RifleDamage { get; private set; }
    public static ConfigEntry<float> RifleEnergyCost { get; private set; }
    public static ConfigEntry<string> AllowedBatteries { get; private set; }

    public static void Bind(ConfigFile config, string modFolder)
    {
        var legacy = LegacyConfig.Read(modFolder);

        RifleDamage = config.Bind(
            Section, nameof(RifleDamage), legacy?.rifleDamage ?? DefaultDamage,
            new ConfigDescription(
                "Damage per shot. Applies to every rifle variant.",
                new AcceptableValueRange<float>(1f, 5000f)));

        RifleEnergyCost = config.Bind(
            Section, nameof(RifleEnergyCost), legacy?.rifleEnergyCost ?? DefaultEnergyCost,
            new ConfigDescription(
                "Energy consumed per shot of the base rifle. MK2 costs 70% and MK3 costs 40% of this value.",
                new AcceptableValueRange<float>(0f, 1000f)));

        AllowedBatteries = config.Bind(
            Section, nameof(AllowedBatteries), DefaultBatteries,
            new ConfigDescription(
                "Comma separated TechType names the rifles accept as batteries. Single cell: Battery, PrecursorIonBattery. "
                + "Power cells: PowerCell, PrecursorIonPowerCell."));

        legacy?.Delete(modFolder);
    }

    private static List<TechType> resolvedBatteries;
    private static string resolvedBatteriesSource;

    /// <summary>
    /// Parses the configured battery list (cached; re-parsed when the cfg value changes). Unknown
    /// names are logged once and skipped so one typo cannot leave the rifle without any accepted battery.
    /// </summary>
    public static List<TechType> ResolveBatteries()
    {
        string source = AllowedBatteries.Value ?? string.Empty;
        if (resolvedBatteries != null && string.Equals(resolvedBatteriesSource, source, StringComparison.Ordinal))
        {
            return resolvedBatteries;
        }

        var result = new List<TechType>();
        foreach (string raw in source.Split(','))
        {
            string name = raw.Trim();
            if (name.Length == 0)
            {
                continue;
            }

            if (TechTypeExtensions.FromString(name, out TechType techType, true))
            {
                result.Add(techType);
            }
            else
            {
                Plugin.Logger.LogWarning($"Battery '{name}' is not a TechType; skipping.");
            }
        }

        if (result.Count == 0)
        {
            Plugin.Logger.LogWarning("No valid battery left in AllowedBatteries; falling back to the default list.");
            foreach (string raw in DefaultBatteries.Split(','))
            {
                if (TechTypeExtensions.FromString(raw, out TechType techType, true))
                {
                    result.Add(techType);
                }
            }
        }

        resolvedBatteries = result;
        resolvedBatteriesSource = source;
        return result;
    }

    public static float Damage => RifleDamage.Value;

    public static float EnergyCost(RifleVariant variant) => RifleEnergyCost.Value * variant.EnergyScale;

    public static float ChargeTime(RifleVariant variant) => RifleTool.BaseChargeTime * variant.ChargeScale;

    /// <summary>Upstream config.json: damage, energy cost and the battery list, written by JsonUtility.</summary>
    [Serializable]
    private sealed class LegacyConfig
    {
        public float rifleDamage;
        public float rifleEnergyCost;
        public string[] allowedBatteries;

        private const string FileName = "config.json";

        public static LegacyConfig Read(string modFolder)
        {
            string path = Path.Combine(modFolder, FileName);
            if (!File.Exists(path))
            {
                return null;
            }

            try
            {
                var legacy = JsonUtility.FromJson<LegacyConfig>(File.ReadAllText(path));
                if (legacy == null)
                {
                    return null;
                }

                if (legacy.rifleDamage <= 0f)
                {
                    legacy.rifleDamage = DefaultDamage;
                }

                if (legacy.rifleEnergyCost < 0f)
                {
                    legacy.rifleEnergyCost = DefaultEnergyCost;
                }

                Plugin.Logger.LogInfo(
                    $"Imported legacy {FileName}: damage {legacy.rifleDamage}, energy cost {legacy.rifleEnergyCost}.");
                return legacy;
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"Could not read legacy {FileName}: {ex.Message}");
                return null;
            }
        }

        public void Delete(string modFolder)
        {
            try
            {
                File.Delete(Path.Combine(modFolder, FileName));
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogWarning($"Could not remove legacy {FileName}: {ex.Message}");
            }
        }
    }
}
