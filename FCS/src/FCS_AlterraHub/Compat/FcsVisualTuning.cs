using System;
using UnityEngine;

/// <summary>
/// Visual tuning for FCS. These used to be read from
/// Configurations/visual-tuning.json; the values below are the fixed defaults
/// (identical to the tuned JSON that shipped before) so the mod needs no
/// external settings file at all.
/// </summary>
public static class FcsVisualTuning
{
    public static bool ClampSparkLights { get; private set; } = true;
    public static bool DisableSparkLights { get; private set; } = false;
    public static float MaxLightIntensity { get; private set; } = 0.9f;
    public static float MaxLightRange { get; private set; } = 7f;
    public static float EmissionGlowStrength { get; private set; } = 0.8f;
    public static float EmissionGlowStrengthNight { get; private set; } = 0.8f;
    public static float EmissionLM { get; private set; } = 0.8f;
    public static bool EnableBuoyancyGuard { get; private set; } = true;
    public static int GlassFixMode { get; private set; } = 4;
    public static bool TranslateWorldSigns { get; private set; } = true;
    /// <summary>Alpha applied to FCS window glass (higher = thicker).</summary>
    public static float GlassAlpha { get; private set; } = 0.30f;
    /// <summary>Gloss/specular strength of FCS window glass.</summary>
    public static float GlassGloss { get; private set; } = 0.55f;
    public static bool StationLightsAlwaysOn { get; private set; } = false;
    public static bool PortalProximityDimming { get; private set; } = true;
    /// <summary>Opt-in: hide only HabitatPlatform's rocket constructor pad.</summary>
    public static bool HidePlatformRocket { get; private set; } = false;
    public static float PortalDimRadius { get; private set; } = 2.5f;
    public static float PortalDimMinFactor { get; private set; } = 0.06f;

    /// <summary>Hide the HUD/PDA beacon that points at the AlterraHub station.</summary>
    public static bool HideStationBeacon { get; private set; } = true;
    /// <summary>
    /// The store now hands purchases straight to the player, so the whole station
    /// puzzle is optional. When enabled, new saves do not spawn the station and
    /// existing ones have it removed once the player is away from it.
    /// </summary>
    public static bool DisableStationBuilding { get; private set; } = true;
    /// <summary>Keep the drone pad / depot prefabs but hide their blueprints.</summary>
    public static bool HideLogisticsBlueprints { get; private set; } = true;

    /// <summary>
    /// Kept for call sites that used to force the JSON read. Everything is a
    /// compile-time constant now, so there is nothing left to load.
    /// </summary>
    public static void EnsureLoaded()
    {
    }

    /// <summary>Clamps lights on UWE decoration prefabs that became visible after
    /// the synchronous-spawn fix; the original prefabs are authored for an older
    /// rendering build and blow out on the current game.</summary>
    public static int ClampLights(GameObject root)
    {
        if (root == null || !ClampSparkLights) return 0;
        int changed = 0;
        try
        {
            foreach (Light light in root.GetComponentsInChildren<Light>(true))
            {
                if (light == null) continue;
                if (DisableSparkLights)
                {
                    light.enabled = false;
                    changed++;
                    continue;
                }
                if (light.intensity > MaxLightIntensity)
                {
                    light.intensity = MaxLightIntensity;
                    changed++;
                }
                if (light.range > MaxLightRange)
                {
                    light.range = MaxLightRange;
                    changed++;
                }
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] light clamp failed: " + ex.Message);
        }
        return changed;
    }

    public static int GlassMode => GlassFixMode;
    public static bool WorldSignsEnabled => TranslateWorldSigns;
    public static float GlowStrength => EmissionGlowStrength;
    public static float GlowStrengthNight => EmissionGlowStrengthNight;
    public static float EmissionLMScale => EmissionLM;
    public static bool BuoyancyGuardEnabled => EnableBuoyancyGuard;
}
