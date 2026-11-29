using System;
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
