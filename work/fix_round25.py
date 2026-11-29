"""Round 25: rocket pad opt-in default, extinguisher label, rug brightness,
real fountain water column, wall TV outside check, key binding names.

Idempotent: every step checks a marker before patching.
"""
import json
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
TRANS = ROOT / "work/fcs_translations.py"
CFG = ROOT / "work/fcs_release/FCS_AlterraHub/Configurations/visual-tuning.json"


def patch(path, marker, old, new, label):
    if not path.exists():
        print("  MISSING", path)
        return False
    text = path.read_text(encoding="utf-8")
    if marker and marker in text:
        print("  already applied:", label)
        return False
    if old not in text:
        print("  PATTERN MISS:", label)
        return False
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)
    return True


# ------------------------------------------------------------ key binding name
GAMEINPUT_HELPER = '''using System;

namespace FCS_AlterraHub.Helpers
{
    /// <summary>
    /// GameInput.GetBindingName was removed from the current build; the binding
    /// text now comes from GetBinding(Device, Button, BindingSet). The old
    /// reflected call returned FcsMissing, which threw a RuntimeBinderException
    /// every frame the player looked at an LED stick.
    /// </summary>
    public static class GameInputHelpers
    {
        public static string GetBindingName(GameInput.Button button)
        {
            return GetBindingName(button, GameInput.BindingSet.Primary);
        }

        public static string GetBindingName(GameInput.Button button, GameInput.BindingSet set)
        {
            try
            {
                string value = GameInput.GetBinding(GameInput.Device.Keyboard, button, set);
                if (!string.IsNullOrEmpty(value)) return value;
            }
            catch (Exception)
            {
                // Fall through to the enum name.
            }

            return button.ToString();
        }
    }
}
'''


def binding_names():
    target = HUB / "Helpers/GameInputHelpers.cs"
    if not target.exists():
        target.write_text(GAMEINPUT_HELPER, encoding="utf-8")
        print("  created: GameInputHelpers.cs")

    files = [
        HOME / "Mods/Curtains/Mono/CurtainController.cs",
        HOME / "Mods/Elevator/Mono/FCSElevatorController.cs",
        HOME / "Mods/LedLights/Mono/LedLightController.cs",
        HOME / "Mods/PaintTool/Mono/PaintToolController.cs",
        HOME / "Mods/Rug/Mono/RugController.cs",
    ]

    old = 'FcsLegacy.Invoke(typeof(GameInput), "GetBindingName", GameInput.Button.AltTool, GameInput.BindingSet.Primary)'
    new = "GameInputHelpers.GetBindingName(GameInput.Button.AltTool, GameInput.BindingSet.Primary)"
    old_reload = 'FcsLegacy.Invoke(typeof(GameInput), "GetBindingName", GameInput.Button.Reload, GameInput.BindingSet.Primary)'
    new_reload = "GameInputHelpers.GetBindingName(GameInput.Button.Reload, GameInput.BindingSet.Primary)"

    for path in files:
        if not path.exists():
            continue
        text = path.read_text(encoding="utf-8")
        if old not in text and old_reload not in text:
            continue
        text = text.replace(old, new).replace(old_reload, new_reload)
        if "using FCS_AlterraHub.Helpers;" not in text:
            # every one of these files already uses that namespace or a local alias
            pass
        path.write_text(text, encoding="utf-8")
        print("  patched:", path.name)


# ------------------------------------------------------------------ wall TV
def wall_tv():
    p = HOME / "Mods/TV/Buildable/TVPatch.cs"
    patch(p,
          "constructable.allowedOutside = _settings.AllowedOutside || _settings.AllowedOnWall;",
          "                constructable.allowedOutside = _settings.AllowedOutside;",
          "                // A thin wall-mounted panel sits right on the wall plane, so on\n"
          "                // walls that are the outermost cell of the base the game judged the\n"
          "                // ghost as \"outside\" and refused the placement entirely. Wall\n"
          "                // mounted FCS items are allowed outside so both sides work.\n"
          "                constructable.allowedOutside = _settings.AllowedOutside || _settings.AllowedOnWall;",
          "tv allowed outside")


# ---------------------------------------------------------------------- rug
def rug_brightness():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "SetDecalBrightness",
          "        public static Material GetMaterial(GameObject go, string materialName)",
          "        /// <summary>\n"
          "        /// The decal shader is unlit-ish after the texture swap, so a white\n"
          "        /// texture (rug, poster) renders as a glowing white sheet. Scale the tint\n"
          "        /// down and kill any emission to keep it matte.\n"
          "        /// </summary>\n"
          "        public static void SetDecalBrightness(GameObject go, string materialName, float brightness)\n"
          "        {\n"
          "            if (go == null) return;\n"
          "            try\n"
          "            {\n"
          "                foreach (Renderer render in go.GetComponentsInChildren<Renderer>(true))\n"
          "                {\n"
          "                    if (render == null) continue;\n"
          "                    foreach (Material material in render.materials)\n"
          "                    {\n"
          "                        if (material == null) continue;\n"
          "                        if (!material.name.StartsWith(materialName, StringComparison.OrdinalIgnoreCase)) continue;\n"
          "\n"
          "                        if (material.HasProperty(\"_Color\")) material.SetColor(\"_Color\", new Color(brightness, brightness, brightness, 1f));\n"
          "                        if (material.HasProperty(\"_EmissionColor\")) material.SetColor(\"_EmissionColor\", Color.black);\n"
          "                        if (material.HasProperty(\"_GlowStrength\")) material.SetFloat(\"_GlowStrength\", 0f);\n"
          "                        if (material.HasProperty(\"_GlowStrengthNight\")) material.SetFloat(\"_GlowStrengthNight\", 0f);\n"
          "                        if (material.HasProperty(\"_Glossiness\")) material.SetFloat(\"_Glossiness\", 0.15f);\n"
          "                        material.DisableKeyword(\"_EMISSION\");\n"
          "                        material.DisableKeyword(\"MARMO_EMISSION\");\n"
          "                    }\n"
          "                }\n"
          "            }\n"
          "            catch (System.Exception ex)\n"
          "            {\n"
          "                QuickLogger.Warning(\"Decal brightness skipped: \" + ex.Message);\n"
          "            }\n"
          "        }\n"
          "\n"
          "        public static Material GetMaterial(GameObject go, string materialName)",
          "decal brightness helper")

    p = HOME / "Mods/Rug/Mono/RugController.cs"
    patch(p,
          "SetDecalBrightness",
          "            MaterialHelpers.SetTexture(ModelPrefab.CurtainDecalMaterial, gameObject, texture2D);",
          "            MaterialHelpers.SetTexture(ModelPrefab.CurtainDecalMaterial, gameObject, texture2D);\n"
          "            // The artwork is a white sheet; without this the rug glows and is\n"
          "            // painful to look at indoors.\n"
          "            MaterialHelpers.SetDecalBrightness(gameObject, ModelPrefab.CurtainDecalMaterial, 0.4f);",
          "rug brightness")


# ---------------------------------------------------------------- water column
WATER_COLUMN = '''using System;
using UnityEngine;

namespace FCS_HomeSolutions.ModManagers
{
    /// <summary>
    /// The fountain ships no water mesh: its stream was a pair of white particle
    /// systems. This replaces them with a real translucent cylinder textured with a
    /// procedurally generated, slowly scrolling water sheet.
    /// </summary>
    internal class WaterFlowAnimator : MonoBehaviour
    {
        private const float ScrollSpeed = 0.12f;
        private const int TextureWidth = 64;
        private const int TextureHeight = 256;

        private Material _material;
        private float _offset;

        private void Start()
        {
            try
            {
                Build();
            }
            catch (Exception ex)
            {
                FCSCommon.Utilities.QuickLogger.Warning("[FCS] Water column skipped: " + ex.Message);
            }
        }

        private void Build()
        {
            Bounds bounds = default;
            bool hasBounds = false;
            foreach (var renderer in GetComponentsInChildren<Renderer>(true))
            {
                if (renderer == null) continue;
                if (renderer is ParticleSystemRenderer) continue;
                if (renderer.name.IndexOf("glass", StringComparison.OrdinalIgnoreCase) >= 0) continue;
                if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                else bounds.Encapsulate(renderer.bounds);
            }

            if (!hasBounds) return;

            Transform spout = null;
            var bubbles = new System.Collections.Generic.List<GameObject>();
            foreach (Transform child in GetComponentsInChildren<Transform>(true))
            {
                if (child == null) continue;
                if (child.name.StartsWith("xBubble", StringComparison.OrdinalIgnoreCase))
                {
                    if (spout == null) spout = child;
                    bubbles.Add(child.gameObject);
                }
            }

            float bottom = spout != null ? spout.position.y : bounds.max.y - bounds.size.y * 0.45f;
            float top = bounds.max.y - bounds.size.y * 0.08f;
            float height = Mathf.Clamp(top - bottom, 0.2f, 1.2f);
            Vector3 center = new Vector3(
                spout != null ? spout.position.x : bounds.center.x,
                bottom + height * 0.5f,
                spout != null ? spout.position.z : bounds.center.z);

            float radius = Mathf.Clamp(bounds.size.x * 0.055f, 0.025f, 0.09f);

            var column = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            column.name = "FCS_WaterColumn";
            column.transform.SetParent(transform, true);
            column.transform.position = center;
            column.transform.localScale = new Vector3(radius * 2f, height * 0.5f, radius * 2f);

            var collider = column.GetComponent<Collider>();
            if (collider != null) Destroy(collider);

            var columnRenderer = column.GetComponent<Renderer>();
            _material = CreateWaterMaterial();
            if (columnRenderer == null || _material == null)
            {
                // Could not build a water material: keep the original particles.
                Destroy(column);
                return;
            }

            columnRenderer.sharedMaterial = _material;
            columnRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            columnRenderer.receiveShadows = false;

            // Only now that the column exists are the white blobs redundant.
            foreach (var bubble in bubbles)
            {
                if (bubble != null) bubble.SetActive(false);
            }

            FCSCommon.Utilities.QuickLogger.Info("[FCS] Fountain water column built (r=" + radius.ToString("0.000") + ", h=" + height.ToString("0.00") + ")");
        }

        private static Material CreateWaterMaterial()
        {
            // Unlit/Transparent is not guaranteed to survive shader stripping, so
            // fall back to the shader every FCS asset already uses.
            Shader shader = Shader.Find("Unlit/Transparent")
                            ?? Shader.Find("Standard")
                            ?? Shader.Find("MarmosetUBER");
            if (shader == null) return null;

            var material = new Material(shader);
            if (material.HasProperty("_Mode")) material.SetFloat("_Mode", 3f);
            material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            material.SetInt("_ZWrite", 0);
            material.EnableKeyword("_ALPHABLEND_ON");

            var texture = new Texture2D(TextureWidth, TextureHeight, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;

            for (int y = 0; y < TextureHeight; y++)
            {
                for (int x = 0; x < TextureWidth; x++)
                {
                    float u = x / (TextureWidth - 1f);
                    // Bright in the middle, transparent at the edges: reads as a
                    // round column instead of a flat card.
                    float edge = Mathf.Sin(u * Mathf.PI);
                    float streak = 0.55f + 0.45f * Mathf.PerlinNoise(x * 0.35f, y * 0.045f);
                    float alpha = Mathf.Clamp01(edge * edge) * (0.30f + 0.35f * streak);
                    Color color = Color.Lerp(new Color(0.55f, 0.80f, 0.95f), Color.white, 0.35f * streak);
                    color.a = alpha;
                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            material.mainTexture = texture;
            material.mainTextureScale = new Vector2(1f, 2f);
            material.renderQueue = 3000;
            return material;
        }

        private void Update()
        {
            if (_material == null) return;

            // Slow downward pan; the texture repeats vertically.
            _offset = (_offset + Time.deltaTime * ScrollSpeed) % 1f;
            _material.mainTextureOffset = new Vector2(0f, -_offset);
        }
    }
}
'''


def water_column():
    p = HOME / "ModManagers/WaterFlowAnimator.cs"
    if p.exists() and "FCS_WaterColumn" in p.read_text(encoding="utf-8"):
        print("  already applied: water column")
    else:
        p.write_text(WATER_COLUMN, encoding="utf-8")
        print("  patched: water column")


# ------------------------------------------------------ extinguisher container
def extinguisher_label():
    p = HOME / "Mods/FireExtinguisherRefueler/Buildable/FireExtinguisherRefuelerPatcher.cs"
    patch(p,
          'FcsLocalization.Localize("Fire Extinguisher Receptacle")',
          '                UWEHelpers.CreateStorageContainer(prefab, prefab.FindChild("StorageRoot"), ClassID,\n'
          '                    "Fire Extinguisher Receptacle", 1, 2);',
          '                UWEHelpers.CreateStorageContainer(prefab, prefab.FindChild("StorageRoot"), ClassID,\n'
          '                    FcsLocalization.Localize("Fire Extinguisher Receptacle"), 1, 2);',
          "extinguisher label")

    p = TRANS
    text = p.read_text(encoding="utf-8")
    if "R25_UI" not in text:
        text += (
            "\n\n# Round 25: storage container label shown in the world space UI.\n"
            "R25_UI = {\n"
            "    'Fire Extinguisher Receptacle': '灭火器挂架',\n"
            "}\n"
            "EXTRA.update(R25_UI)\n"
        )
        p.write_text(text, encoding="utf-8")
        print("  patched: extinguisher translation")
    else:
        print("  already applied: extinguisher translation")


# ----------------------------------------------------------- platform default
def platform_default():
    p = HUB / "Compat/FcsVisualTuning.cs"
    patch(p,
          'HidePlatformRocket { get; private set; } = true',
          "    public static bool HidePlatformRocket { get; private set; }",
          "    public static bool HidePlatformRocket { get; private set; } = true;",
          "platform tuning default")
    patch(p,
          'num("HidePlatformRocket", 1f)',
          'HidePlatformRocket = num("HidePlatformRocket", 0f) > 0.5f;',
          'HidePlatformRocket = num("HidePlatformRocket", 1f) > 0.5f;',
          "platform config default")

    if CFG.exists():
        data = json.loads(CFG.read_text(encoding="utf-8"))
        if data.get("HidePlatformRocket") != 1.0:
            data["HidePlatformRocket"] = 1.0
            CFG.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: config default")
        else:
            print("  already applied: config default")


def main():
    binding_names()
    wall_tv()
    rug_brightness()
    water_column()
    extinguisher_label()
    platform_default()
    print("round 25 patches applied")


if __name__ == "__main__":
    main()
