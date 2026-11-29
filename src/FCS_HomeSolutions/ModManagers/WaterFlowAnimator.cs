using System;
using UnityEngine;

namespace FCS_HomeSolutions.ModManagers
{
    /// <summary>
    /// The fountain stream is a pair of particle systems that shipped with a sprite
    /// sheet and no tuning, so every particle looked like a glowing blue chip of
    /// glass. Replace the sheet with a generated vertical water thread, switch off
    /// the sheet animation (its UV tiles were what produced the hard rectangle),
    /// tint it sea blue and slow the whole system down.
    /// </summary>
    internal class WaterFlowAnimator : MonoBehaviour
    {
        private static readonly Color SeaBlue = new Color(0.34f, 0.70f, 0.94f, 0.45f);
        private static Texture2D _waterThread;

        private void Start()
        {
            try
            {
                // Round 25 created a runtime cylinder here and the game saved it
                // into the base; on reload it has no material and shows up as a
                // black post. Delete any leftover before tuning the particles.
                foreach (Transform child in GetComponentsInChildren<Transform>(true))
                {
                    if (child != null && child.name.StartsWith("FCS_WaterColumn", StringComparison.OrdinalIgnoreCase))
                    {
                        Destroy(child.gameObject);
                    }
                }

                int tuned = 0;
                foreach (var system in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system == null) continue;

                    var main = system.main;
                    main.startColor = new ParticleSystem.MinMaxGradient(SeaBlue);
                    main.startSizeMultiplier = Mathf.Max(0.05f, main.startSizeMultiplier * 0.45f);
                    main.startSpeedMultiplier = Mathf.Max(0.05f, main.startSpeedMultiplier * 0.22f);
                    // Keep the streaks upright: random rotation made them look like
                    // scattered flakes instead of falling water.
                    main.startRotation = 0f;
                    main.simulationSpeed = 0.55f;

                    // The sheet animation sampled a small tile of the original atlas,
                    // which is why the result was a solid rectangle. Draw the whole
                    // texture per particle instead.
                    var sheet = system.textureSheetAnimation;
                    sheet.enabled = false;

                    var emission = system.emission;
                    emission.rateOverTimeMultiplier = Mathf.Max(1f, emission.rateOverTimeMultiplier * 0.8f);

                    var colorOverLifetime = system.colorOverLifetime;
                    colorOverLifetime.enabled = false;

                    var sizeOverLifetime = system.sizeOverLifetime;
                    sizeOverLifetime.enabled = false;

                    var renderer = system.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null)
                    {
                        renderer.renderMode = ParticleSystemRenderMode.Billboard;
                        ApplyMaterial(renderer.material);
                        ApplyMaterial(renderer.trailMaterial);
                    }

                    tuned++;
                }

                if (tuned > 0)
                {
                    FCSCommon.Utilities.QuickLogger.Info("[FCS] Fountain water tuned on " + tuned + " particle system(s)");
                }
            }
            catch (Exception ex)
            {
                FCSCommon.Utilities.QuickLogger.Warning("[FCS] Fountain water tuning skipped: " + ex.Message);
            }
        }

        private static void ApplyMaterial(Material material)
        {
            if (material == null) return;

            Texture thread = GetWaterThread();
            if (thread != null)
            {
                material.mainTexture = thread;
                material.mainTextureScale = Vector2.one;
                material.mainTextureOffset = Vector2.zero;
            }

            if (material.HasProperty("_Color")) material.SetColor("_Color", SeaBlue);
            if (material.HasProperty("_TintColor")) material.SetColor("_TintColor", SeaBlue);
            if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", Color.black);
            if (material.HasProperty("_GlowStrength")) material.SetFloat("_GlowStrength", 0f);
            if (material.HasProperty("_GlowStrengthNight")) material.SetFloat("_GlowStrengthNight", 0f);
            if (material.HasProperty("_Glossiness")) material.SetFloat("_Glossiness", 0f);
            material.DisableKeyword("_EMISSION");
            material.DisableKeyword("MARMO_EMISSION");
        }

        /// <summary>
        /// A soft vertical thread: opaque in the middle, fading out to both sides
        /// and to the top/bottom. Particle billboards then read as flowing water
        /// instead of squares.
        /// </summary>
        private static Texture2D GetWaterThread()
        {
            if (_waterThread != null) return _waterThread;

            const int width = 32;
            const int height = 128;
            var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            float halfWidth = (width - 1) * 0.5f;
            for (int y = 0; y < height; y++)
            {
                float v = y / (float)(height - 1);

                // Soft caps so the two ends of the thread dissolve.
                float top = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((1f - v) / 0.18f));
                float bottom = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(v / 0.30f));
                float vertical = Mathf.Min(top, bottom);

                for (int x = 0; x < width; x++)
                {
                    float u = (x - halfWidth) / halfWidth;
                    float core = Mathf.Exp(-u * u * 4.5f);
                    float alpha = Mathf.Clamp01(core * vertical);

                    Color color = Color.white;
                    color.a = alpha;
                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            _waterThread = texture;
            return texture;
        }
    }
}
