"""Round 23: revert the HabitatPlatform rocket-pad removal, add the proximity
glow dimmer for the quantum teleporter and silence the fountain Animator error.

Idempotent: each step checks a marker before patching.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations/visual-tuning.json"


def patch(path, marker, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if marker in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


PORTAL_DIMMER = r'''using System;
using System.Collections.Generic;
using FCSCommon.Utilities;
using UnityEngine;

namespace FCS_HomeSolutions.Mods.QuantumTeleporter.Mono
{
    /// <summary>
    /// The portal effect is a very bright additive halo. Standing in front of the
    /// control panel the glow washes the screen out, so once the player gets close
    /// the effect fades down. Only the portal subtree (Rings) is touched - the
    /// panel, the device lights and the frame keep their brightness.
    /// </summary>
    internal class PortalGlowDimmer : MonoBehaviour
    {
        private const float SmoothTime = 0.35f;
        private const float SampleInterval = 0.1f;

        private sealed class ParticleProfile
        {
            public ParticleSystem System;
            public float RateOverTime;
            public float RateOverDistance;
        }

        private sealed class LightProfile
        {
            public Light Light;
            public float Intensity;
        }

        private sealed class MaterialProfile
        {
            public Material Material;
            public string Property;
            public Color Value;
            public bool IsEmission;
        }

        private readonly List<ParticleProfile> _particles = new List<ParticleProfile>();
        private readonly List<LightProfile> _lights = new List<LightProfile>();
        private readonly List<MaterialProfile> _materials = new List<MaterialProfile>();

        private bool _collected;
        private bool _failed;
        private float _factor = 1f;
        private float _nextSample;

        private void OnEnable()
        {
            // Re-arm: the portal is deactivated when the device loses power.
            if (_collected) Apply(_factor);
        }

        private void Update()
        {
            if (_failed) return;

            if (Time.time < _nextSample) return;
            _nextSample = Time.time + SampleInterval;

            if (!_collected && !Collect()) return;

            float target = GetTargetFactor();
            if (Mathf.Approximately(target, _factor)) return;

            _factor = Mathf.MoveTowards(_factor, target, Time.deltaTime / SmoothTime * 4f);
            Apply(_factor);
        }

        private float GetTargetFactor()
        {
            FcsVisualTuning.EnsureLoaded();
            if (!FcsVisualTuning.PortalProximityDimming) return 1f;

            var player = Player.main;
            if (player == null) return 1f;

            float radius = Mathf.Max(0.5f, FcsVisualTuning.PortalDimRadius);
            float near = Mathf.Max(0.25f, radius * 0.4f);
            float distance = Vector3.Distance(player.transform.position, transform.position);

            if (distance >= radius) return 1f;

            // 0 at the panel, 1 at the dimming radius.
            float t = Mathf.InverseLerp(near, radius, distance);
            t = t * t * (3f - 2f * t); // smoothstep

            float min = Mathf.Clamp(FcsVisualTuning.PortalDimMinFactor, 0.01f, 1f);
            return Mathf.Lerp(min, 1f, t);
        }

        private bool Collect()
        {
            try
            {
                foreach (var system in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system == null) continue;
                    ParticleSystem.EmissionModule emission = system.emission;
                    _particles.Add(new ParticleProfile
                    {
                        System = system,
                        RateOverTime = emission.rateOverTimeMultiplier,
                        RateOverDistance = emission.rateOverDistanceMultiplier
                    });
                }

                foreach (var light in GetComponentsInChildren<Light>(true))
                {
                    if (light == null) continue;
                    _lights.Add(new LightProfile { Light = light, Intensity = light.intensity });
                }

                foreach (var renderer in GetComponentsInChildren<Renderer>(true))
                {
                    if (renderer == null) continue;
                    foreach (Material material in renderer.materials)
                    {
                        if (material == null) continue;

                        if (material.HasProperty("_EmissionColor"))
                        {
                            Color emission = material.GetColor("_EmissionColor");
                            if (emission.maxColorComponent > 0.01f)
                            {
                                _materials.Add(new MaterialProfile
                                {
                                    Material = material, Property = "_EmissionColor",
                                    Value = emission, IsEmission = true
                                });
                                continue;
                            }
                        }

                        // Only transparent/additive materials: dimming the solid
                        // metal housing would make the device look powered off.
                        if (material.renderQueue < 3000) continue;

                        string property = material.HasProperty("_Color") ? "_Color"
                            : material.HasProperty("_TintColor") ? "_TintColor" : null;
                        if (property == null) continue;

                        _materials.Add(new MaterialProfile
                        {
                            Material = material, Property = property,
                            Value = material.GetColor(property), IsEmission = false
                        });
                    }
                }

                _collected = true;
                QuickLogger.Info($"[FCS] Portal dimmer active ({_particles.Count} emitter(s), {_lights.Count} light(s), {_materials.Count} material(s))");
                return true;
            }
            catch (Exception ex)
            {
                _failed = true;
                QuickLogger.Warning("[FCS] Portal dimmer disabled: " + ex.Message);
                return false;
            }
        }

        private void Apply(float factor)
        {
            try
            {
                foreach (var profile in _particles)
                {
                    if (profile.System == null) continue;
                    ParticleSystem.EmissionModule emission = profile.System.emission;
                    emission.rateOverTimeMultiplier = profile.RateOverTime * factor;
                    emission.rateOverDistanceMultiplier = profile.RateOverDistance * factor;
                }

                foreach (var profile in _lights)
                {
                    if (profile.Light == null) continue;
                    profile.Light.intensity = profile.Intensity * factor;
                }

                foreach (var profile in _materials)
                {
                    if (profile.Material == null) continue;
                    Color color = profile.Value;
                    if (profile.IsEmission)
                    {
                        // Keep a sliver of glow so the ring still reads as active.
                        profile.Material.SetColor(profile.Property,
                            new Color(color.r * factor, color.g * factor, color.b * factor, color.a));
                    }
                    else
                    {
                        profile.Material.SetColor(profile.Property,
                            new Color(color.r * factor, color.g * factor, color.b * factor, color.a * factor));
                    }
                }
            }
            catch (Exception ex)
            {
                _failed = true;
                QuickLogger.Warning("[FCS] Portal dimmer stopped: " + ex.Message);
            }
        }
    }
}
'''


# ------------------------------------------------------- revert platform strip
def revert_platform():
    cleaner = HUB / "Compat/FcsPlatformCleaner.cs"
    if cleaner.exists():
        cleaner.unlink()
        print("  removed: FcsPlatformCleaner.cs")
    else:
        print("  already applied: cleaner removed")

    p = HUB / "Patches/PlayerPatch.cs"
    if p.exists():
        text = p.read_text(encoding="utf-8")
        if "FcsPlatformCleaner" in text:
            text = text.replace("            FcsBuoyancyGuard.Tick(__instance);\n            FcsPlatformCleaner.Tick();",
                                "            FcsBuoyancyGuard.Tick(__instance);")
            p.write_text(text, encoding="utf-8")
            print("  patched: drop cleaner tick")
        else:
            print("  already applied: drop cleaner tick")

    p = HUB / "Compat/FcsVisualTuning.cs"
    patch(p,
          "PortalProximityDimming",
          "    public static bool StationLightsAlwaysOn { get; private set; }\n    public static bool HidePlatformRocket { get; private set; } = true;",
          "    public static bool StationLightsAlwaysOn { get; private set; }\n    public static bool PortalProximityDimming { get; private set; } = true;\n    public static float PortalDimRadius { get; private set; } = 2.5f;\n    public static float PortalDimMinFactor { get; private set; } = 0.06f;",
          "tuning properties")
    patch(p,
          'num("PortalProximityDimming"',
          '            StationLightsAlwaysOn = num("StationLightsAlwaysOn", 0f) > 0.5f;\n            HidePlatformRocket = num("HidePlatformRocket", 1f) > 0.5f;',
          '            StationLightsAlwaysOn = num("StationLightsAlwaysOn", 0f) > 0.5f;\n            PortalProximityDimming = num("PortalProximityDimming", 1f) > 0.5f;\n            PortalDimRadius = num("PortalDimRadius", 2.5f);\n            PortalDimMinFactor = num("PortalDimMinFactor", 0.06f);',
          "tuning values")

    if CFG.exists():
        import json
        data = json.loads(CFG.read_text(encoding="utf-8"))
        if "HidePlatformRocket" in data or "PortalProximityDimming" not in data:
            data.pop("HidePlatformRocket", None)
            data["_readme"] = ("FCS 视觉调参。灯光采用渐变+迟滞开关；StationLightsAlwaysOn=1 让工作站灯常亮；"
                               "DisableSparkLights=1 关闭装饰电火花光源；EnableBuoyancyGuard 控制浮力自愈；"
                               "TranslateWorldSigns=1 给贴图门牌叠加中文；"
                               "PortalProximityDimming=1 靠近量子传送门时自动压暗特效（面板亮度不变），"
                               "PortalDimRadius=开始变暗的距离(米)，PortalDimMinFactor=贴脸时的亮度系数。"
                               "GlassFixMode: 0=原材质, 1=低反射透明, 2=隐藏玻璃网格, 3=隐藏整个玻璃物体, 4=轻微玻璃质感(默认)。")
            data["PortalProximityDimming"] = 1.0
            data["PortalDimRadius"] = 2.5
            data["PortalDimMinFactor"] = 0.06
            CFG.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: visual-tuning.json")
        else:
            print("  already applied: visual-tuning.json")


# --------------------------------------------------------- portal glow dimmer
def portal_dimmer():
    target = HOME / "Mods/QuantumTeleporter/Mono/PortalGlowDimmer.cs"
    if target.exists():
        print("  already applied: PortalGlowDimmer.cs")
    else:
        target.write_text(PORTAL_DIMMER, encoding="utf-8")
        print("  created: PortalGlowDimmer.cs")

    p = HOME / "Mods/QuantumTeleporter/Mono/QuantumTeleporterController.cs"
    patch(p,
          "PortalGlowDimmer",
          """            ApplyPortalRenderQueue();
            ChangeTrailColor();""",
          """            ApplyPortalRenderQueue();
            ChangeTrailColor();

            // Fade the halo down when the player stands at the panel; otherwise
            // the additive glow washes out the whole screen.
            if (_portal.GetComponent<PortalGlowDimmer>() == null)
            {
                _portal.AddComponent<PortalGlowDimmer>();
            }""",
          "attach portal dimmer")


# --------------------------------------------------- fountain Animator spam
def fountain_animation_manager():
    p = HOME / "Mods/MiniFountainFilter/Buildables/MiniFountainFilterPatcher.cs"
    patch(p,
          "AnimationManager was removed",
          "                prefab.AddComponent<AnimationManager>();",
          "                // AnimationManager was removed: this prefab has no Animator and it\n"
          "                // only logged \"Animator component not found\" on every build.",
          "fountain AnimationManager")


# ------------------------------------------------------ quieter glass warning
def glass_warning():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "Expected on current builds; the fallback path is the",
          '                        QuickLogger.Warning("Aquarium glass template unavailable; using configured glass fallback");',
          '                        // Expected on current builds; the fallback path is the\n'
          '                        // intended behaviour, so this is not a warning any more.\n'
          '                        QuickLogger.Debug("Aquarium glass template unavailable; using configured glass fallback");',
          "aquarium glass warning")


def main():
    revert_platform()
    portal_dimmer()
    fountain_animation_manager()
    glass_warning()
    print("round 23 patches applied")


if __name__ == "__main__":
    main()
