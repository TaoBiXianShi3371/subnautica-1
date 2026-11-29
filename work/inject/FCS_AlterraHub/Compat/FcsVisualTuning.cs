using System;
using System.IO;
using UnityEngine;

/// <summary>
/// Runtime visual tuning for FCS. Kept in a JSON file so users can adjust
/// light intensity without recompiling the plugin.
/// </summary>
public static class FcsVisualTuning
{
    private static bool _loaded;
    public static bool ClampSparkLights { get; private set; } = true;
    public static bool DisableSparkLights { get; private set; }
    public static float MaxLightIntensity { get; private set; } = 1.2f;
    public static float MaxLightRange { get; private set; } = 8f;
    public static float EmissionGlowStrength { get; private set; } = 1f;
    public static float EmissionGlowStrengthNight { get; private set; } = 1f;
    public static float EmissionLM { get; private set; } = 1f;
    public static bool EnableBuoyancyGuard { get; private set; } = true;
    public static int GlassFixMode { get; private set; } = 4;
    public static bool TranslateWorldSigns { get; private set; } = true;
    public static bool StationLightsAlwaysOn { get; private set; }

    private static void Load()
    {
        if (_loaded) return;
        _loaded = true;
        try
        {
            string path = System.IO.Path.Combine(
                FCS_AlterraHub.Configuration.Mod.GetModDirectory(), "Configurations", "visual-tuning.json");
            if (!System.IO.File.Exists(path)) return;
            var cfg = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(path));
            System.Func<string, float, float> num = (key, fallback) =>
            {
                var token = cfg[key];
                return token != null && float.TryParse(token.ToString(), out float v) ? v : fallback;
            };
            ClampSparkLights = num("ClampSparkLights", 1f) > 0.5f;
            DisableSparkLights = num("DisableSparkLights", 0f) > 0.5f;
            MaxLightIntensity = num("MaxLightIntensity", 1.2f);
            MaxLightRange = num("MaxLightRange", 8f);
            EmissionGlowStrength = num("EmissionGlowStrength", 1f);
            EmissionGlowStrengthNight = num("EmissionGlowStrengthNight", 1f);
            EmissionLM = num("EmissionLM", 1f);
            EnableBuoyancyGuard = num("EnableBuoyancyGuard", 1f) > 0.5f;
            GlassFixMode = (int)num("GlassFixMode", 4f);
            TranslateWorldSigns = num("TranslateWorldSigns", 1f) > 0.5f;
            StationLightsAlwaysOn = num("StationLightsAlwaysOn", 0f) > 0.5f;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] visual-tuning.json read failed: " + ex.Message);
        }
    }

    /// <summary>Clamps lights on UWE decoration prefabs that became visible after
    /// the synchronous-spawn fix; the original prefabs are authored for an older
    /// rendering build and blow out on the current game.</summary>
    public static int ClampLights(GameObject root)
    {
        Load();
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

    public static int GlassMode { get { Load(); return GlassFixMode; } }
    public static bool WorldSignsEnabled { get { Load(); return TranslateWorldSigns; } }
    public static float GlowStrength { get { Load(); return EmissionGlowStrength; } }
    public static float GlowStrengthNight { get { Load(); return EmissionGlowStrengthNight; } }
    public static float EmissionLMScale { get { Load(); return EmissionLM; } }
    public static bool BuoyancyGuardEnabled { get { Load(); return EnableBuoyancyGuard; } }
}
