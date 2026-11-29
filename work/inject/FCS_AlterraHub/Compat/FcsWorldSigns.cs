using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// The station's door captions (STAFF LOUNGE / GENERATOR ROOM / FABRICATOR ROOM)
/// are baked into sign textures, so no uGUI/TextMesh localizer can reach them.
/// When enabled this class adds a Chinese TextMesh in front of a matched sign
/// and dims the original art-baked English. Everything is optional: if the OS
/// font or the sign objects cannot be found, the station is left untouched.
/// Captions are always read from the external language files.
/// </summary>
public static class FcsWorldSigns
{
    private static readonly string[] SignWords =
    {
        "STAFF LOUNGE", "GENERATOR ROOM", "FABRICATOR ROOM"
    };
    private static Font _font;
    private static bool _fontTried;

    public static int Apply(GameObject root)
    {
        if (root == null || !FcsVisualTuning.WorldSignsEnabled) return 0;
        Font font = GetFont();
        if (font == null) return 0;

        int changed = 0;
        try
        {
            foreach (Renderer render in root.GetComponentsInChildren<Renderer>(true))
            {
                if (render == null || !render.enabled) continue;
                string label = Match(render);
                if (string.IsNullOrEmpty(label)) continue;

                string caption = FcsLocalization.Localize(label);
                if (string.Equals(caption, label, StringComparison.Ordinal)) continue;

                Bounds bounds = render.bounds;
                var host = new GameObject("FCS_Sign_CN");
                host.transform.SetParent(render.transform, false);
                host.transform.position = bounds.center + render.transform.forward * 0.015f;
                host.transform.rotation = render.transform.rotation;

                var mesh = host.AddComponent<TextMesh>();
                mesh.font = font;
                mesh.text = caption;
                mesh.anchor = TextAnchor.MiddleCenter;
                mesh.alignment = TextAlignment.Center;
                mesh.color = new Color(0.35f, 1f, 1f, 1f);
                mesh.fontSize = 64;
                mesh.characterSize = Mathf.Max(0.012f, Mathf.Min(bounds.extents.y, bounds.extents.x) * 0.28f);
                var signRenderer = host.GetComponent<MeshRenderer>();
                if (signRenderer != null) signRenderer.sharedMaterial = font.material;

                // Dim the art-baked English so the Chinese caption reads cleanly.
                try
                {
                    var mat = render.material;
                    if (mat != null && mat.HasProperty("_Color"))
                        mat.color = new Color(mat.color.r * 0.22f, mat.color.g * 0.22f,
                                             mat.color.b * 0.22f, mat.color.a);
                }
                catch { /* custom sign shaders are left as-is */ }
                changed++;
            }
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] World sign localization failed: " + ex.Message);
        }
        return changed;
    }

    private static string Match(Renderer render)
    {
        string name = render.gameObject.name ?? string.Empty;
        string mat = render.sharedMaterial != null ? render.sharedMaterial.name : string.Empty;
        string tex = render.sharedMaterial != null && render.sharedMaterial.mainTexture != null
            ? render.sharedMaterial.mainTexture.name : string.Empty;
        string all = (name + " " + mat + " " + tex).ToUpperInvariant();
        // Only treat an object as a caption plate when it is explicitly a
        // sign/label or carries a baked sign texture. Generator machinery and
        // room modules must never be decorated with a floating caption.
        bool isSign = all.Contains("SIGN") || all.Contains("LABEL")
                   || all.Contains("DOORPLATE") || all.Contains(".JPEG")
                   || all.Contains(".PNG");
        if (!isSign) return null;
        if (all.Contains("STAFF") || all.Contains("LOUNGE")) return SignWords[0];
        if (all.Contains("GENERATOR")) return SignWords[1];
        if (all.Contains("FABRICATOR")) return SignWords[2];
        return null;
    }

    private static Font GetFont()
    {
        if (_fontTried) return _font;
        _fontTried = true;
        try
        {
            _font = Font.CreateDynamicFontFromOSFont(
                new[] { "Microsoft YaHei", "SimHei", "SimSun", "Arial Unicode MS" }, 64);
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[FCS] Chinese sign font unavailable: " + ex.Message);
        }
        return _font;
    }
}
