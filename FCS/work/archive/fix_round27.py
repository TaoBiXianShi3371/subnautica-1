"""Round 27: glass tuned in place, fountain soft sprite, elevator smoothing +
stop button, teleporter self-heal, TV/Patreon null guards.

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


# ---------------------------------------------------------------------- glass
def glass():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "TuneBundleGlass",
          "        public static void EnhanceGlassReflection(GameObject gameObject, string matchName,",
          "        /// <summary>\n"
          "        /// Mode 4 used to replace the bundle glass with a hand-made Standard\n"
          "        /// material, which rendered almost invisible. Tune the shipped glass\n"
          "        /// material instead: it already has the right shader and blend mode,\n"
          "        /// only the tint and the gloss are too weak.\n"
          "        /// </summary>\n"
          "        private static void TuneBundleGlass(GameObject model)\n"
          "        {\n"
          "            if (model == null) return;\n"
          "            float alpha = Mathf.Clamp(FcsVisualTuning.GlassAlpha, 0.05f, 0.9f);\n"
          "            float gloss = Mathf.Clamp01(FcsVisualTuning.GlassGloss);\n"
          "\n"
          "            foreach (var renderer in model.GetComponentsInChildren<Renderer>(true))\n"
          "            {\n"
          "                if (renderer == null) continue;\n"
          "                foreach (Material material in renderer.materials)\n"
          "                {\n"
          "                    if (material == null) continue;\n"
          "                    string name = material.name.Replace(\" (Instance)\", string.Empty);\n"
          "                    if (name.IndexOf(\"glass\", StringComparison.OrdinalIgnoreCase) < 0) continue;\n"
          "\n"
          "                    if (material.HasProperty(\"_Color\"))\n"
          "                    {\n"
          "                        Color color = material.GetColor(\"_Color\");\n"
          "                        color.a = Mathf.Max(color.a, alpha);\n"
          "                        material.SetColor(\"_Color\", color);\n"
          "                    }\n"
          "                    if (material.HasProperty(\"_Glossiness\")) material.SetFloat(\"_Glossiness\", gloss);\n"
          "                    if (material.HasProperty(\"_GlossMapScale\")) material.SetFloat(\"_GlossMapScale\", gloss);\n"
          "                    if (material.HasProperty(\"_SpecularHighlights\")) material.SetFloat(\"_SpecularHighlights\", 1f);\n"
          "                    if (material.HasProperty(\"_Metallic\")) material.SetFloat(\"_Metallic\", 0.15f);\n"
          "                    material.EnableKeyword(\"_SPECULARHIGHLIGHTS_ON\");\n"
          "                }\n"
          "            }\n"
          "        }\n"
          "\n"
          "        public static void EnhanceGlassReflection(GameObject gameObject, string matchName,",
          "glass tuning helper")

    patch(p,
          "TuneBundleGlass(model);",
          "                        // mode 1: clean low-reflection transparent material\n"
          "                        // mode 4: subtle glass (very light tint + faint gloss)",
          "                        // mode 4: thicken the glass material shipped with the bundle\n"
          "                        if (mode >= 4)\n"
          "                        {\n"
          "                            TuneBundleGlass(model);\n"
          "                            continue;\n"
          "                        }\n"
          "                        // mode 1: clean low-reflection transparent material",
          "glass mode 4 branch")

    # remove the old fallback branch body that followed
    p = HUB / "Helpers/MaterialHelpers.cs"
    text = p.read_text(encoding="utf-8")
    old = """                        Material fallback = CreateFallbackGlass(mode >= 4);
                        if (fallback == null) continue;
                        foreach (var childRender in model.GetComponentsInChildren<Renderer>(true))
                        {
                            if (childRender != null) childRender.material = fallback;
                        }
                        continue;"""
    new = """                        Material fallback = CreateFallbackGlass(false);
                        if (fallback == null) continue;
                        foreach (var childRender in model.GetComponentsInChildren<Renderer>(true))
                        {
                            if (childRender != null) childRender.material = fallback;
                        }
                        continue;"""
    if old in text:
        p.write_text(text.replace(old, new, 1), encoding="utf-8")
        print("  patched: glass fallback branch")

    p = HUB / "Compat/FcsVisualTuning.cs"
    patch(p,
          "GlassAlpha",
          "    public static bool TranslateWorldSigns { get; private set; } = true;",
          "    public static bool TranslateWorldSigns { get; private set; } = true;\n"
          "    /// <summary>Alpha applied to FCS window glass (higher = thicker).</summary>\n"
          "    public static float GlassAlpha { get; private set; } = 0.38f;\n"
          "    /// <summary>Gloss/specular strength of FCS window glass.</summary>\n"
          "    public static float GlassGloss { get; private set; } = 0.85f;",
          "glass config properties")
    patch(p,
          'num("GlassAlpha"',
          '            TranslateWorldSigns = num("TranslateWorldSigns", 1f) > 0.5f;',
          '            TranslateWorldSigns = num("TranslateWorldSigns", 1f) > 0.5f;\n'
          '            GlassAlpha = num("GlassAlpha", 0.38f);\n'
          '            GlassGloss = num("GlassGloss", 0.85f);',
          "glass config values")

    if CFG.exists():
        data = json.loads(CFG.read_text(encoding="utf-8"))
        if "GlassAlpha" not in data:
            data["GlassAlpha"] = 0.38
            data["GlassGloss"] = 0.85
            data["_readme"] = data["_readme"].replace(
                "GlassFixMode:", "GlassAlpha=玻璃厚度(0.05~0.9)，GlassGloss=玻璃反光强度(0~1)。GlassFixMode:")
            CFG.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: glass config")


# ------------------------------------------------------------------- fountain
WATER = '''using System;
using UnityEngine;

namespace FCS_HomeSolutions.ModManagers
{
    /// <summary>
    /// The fountain stream is a pair of particle systems. Their sprite sheet had
    /// hard white edges, so every particle looked like a glowing chip of glass.
    /// Replace the sprite with a soft radial droplet, tint it sea blue and slow it
    /// down.
    /// </summary>
    internal class WaterFlowAnimator : MonoBehaviour
    {
        private static readonly Color SeaBlue = new Color(0.30f, 0.66f, 0.92f, 0.55f);
        private static Texture2D _softSprite;

        private void Start()
        {
            try
            {
                int tuned = 0;
                foreach (var system in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system == null) continue;

                    var main = system.main;
                    main.startColor = new ParticleSystem.MinMaxGradient(SeaBlue);
                    main.startSizeMultiplier = Mathf.Max(0.05f, main.startSizeMultiplier * 0.5f);
                    main.startSpeedMultiplier = Mathf.Max(0.05f, main.startSpeedMultiplier * 0.3f);

                    var emission = system.emission;
                    emission.rateOverTimeMultiplier = Mathf.Max(1f, emission.rateOverTimeMultiplier * 0.9f);

                    var colorOverLifetime = system.colorOverLifetime;
                    colorOverLifetime.enabled = false;

                    var renderer = system.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null && renderer.material != null)
                    {
                        Material material = renderer.material;

                        // Soft radial blob instead of the baked sheet: no hard edge.
                        material.mainTexture = GetSoftSprite();
                        material.mainTextureScale = Vector2.one;
                        material.mainTextureOffset = Vector2.zero;

                        if (material.HasProperty("_Color")) material.SetColor("_Color", SeaBlue);
                        if (material.HasProperty("_TintColor")) material.SetColor("_TintColor", SeaBlue);
                        if (material.HasProperty("_EmissionColor")) material.SetColor("_EmissionColor", Color.black);
                        if (material.HasProperty("_GlowStrength")) material.SetFloat("_GlowStrength", 0f);
                        if (material.HasProperty("_GlowStrengthNight")) material.SetFloat("_GlowStrengthNight", 0f);
                        material.DisableKeyword("_EMISSION");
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

        private static Texture2D GetSoftSprite()
        {
            if (_softSprite != null) return _softSprite;

            const int size = 64;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            texture.filterMode = FilterMode.Bilinear;

            float half = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - half) / half;
                    float dy = (y - half) / half;
                    float distance = Mathf.Sqrt(dx * dx + dy * dy);

                    // Smooth falloff to zero at the rim: no visible square edge.
                    float alpha = Mathf.Clamp01(1f - distance);
                    alpha = alpha * alpha * (3f - 2f * alpha);

                    Color color = Color.white;
                    color.a = alpha;
                    texture.SetPixel(x, y, color);
                }
            }

            texture.Apply();
            _softSprite = texture;
            return texture;
        }
    }
}
'''


def fountain():
    p = HOME / "ModManagers/WaterFlowAnimator.cs"
    text = p.read_text(encoding="utf-8") if p.exists() else ""
    if "Soft radial blob" in text:
        print("  already applied: fountain")
        return
    p.write_text(WATER, encoding="utf-8")
    print("  patched: fountain")


# ------------------------------------------------------------------- elevator
def elevator():
    p = HOME / "Mods/Elevator/Mono/FCSElevatorController.cs"

    patch(p,
          "private void Update()\n        {\n            if (_platFormTrans == null",
          "        private void FixedUpdate()\n        {\n            if (_platFormTrans == null || _currentFloor == null || Manager == null)",
          "        private void Update()\n        {\n            // Moving in Update keeps the platform in sync with the render frame;\n"
          "            // doing it in FixedUpdate made the ride visibly step at 50 Hz.\n"
          "            if (_platFormTrans == null || _currentFloor == null || Manager == null)",
          "elevator update loop")

    patch(p,
          "if (_stopRequested || !Manager.HasEnoughPower(POWERUSAGE))",
          "            if (_currentFloor?.LevelObject != null && Manager.HasEnoughPower(POWERUSAGE))",
          "            if (_stopRequested) return;\n\n"
          "            if (_currentFloor?.LevelObject != null && Manager.HasEnoughPower(POWERUSAGE))",
          "elevator stop check")

    patch(p,
          "Vector3 next = Vector3.MoveTowards(pos, target, _speed * Time.deltaTime);",
          "Vector3 next = Vector3.MoveTowards(pos, target, _speed * Time.fixedDeltaTime);",
          "Vector3 next = Vector3.MoveTowards(pos, target, _speed * Time.deltaTime);",
          "elevator delta time")

    patch(p,
          "if (Vector3.Distance(_platFormTrans.position, target) < _speed * Time.deltaTime)",
          "if (Vector3.Distance(_platFormTrans.position, target) < _speed * Time.fixedDeltaTime)",
          "if (Vector3.Distance(_platFormTrans.position, target) < _speed * Time.deltaTime)",
          "elevator stop threshold")

    # tighter carry window: only the player standing on the deck rides along
    patch(p,
          "height < -0.4f || height > 1.2f",
          "            float height = position.y - center.y;\n            if (height < -0.6f || height > 2.4f) return;",
          "            // Only the player standing on the deck rides along. The old 2.4 m\n"
          "            // window also grabbed players on the floor below and carried them\n"
          "            // into the sky at high speed.\n"
          "            float height = position.y - center.y;\n"
          "            if (height < -0.4f || height > 1.2f) return;",
          "elevator carry window")

    patch(p,
          "if (_stopRequested)\n            {\n                _isMoving = false;",
          "        private void UpdateIsMoving()\n        {\n            var target = new Vector3(_currentFloor.LevelObject.transform.position.x,",
          "        private void UpdateIsMoving()\n        {\n            if (_stopRequested)\n            {\n                _isMoving = false;\n                return;\n            }\n\n            var target = new Vector3(_currentFloor.LevelObject.transform.position.x,",
          "elevator stop state")

    # stop support
    patch(p,
          "private bool _stopRequested",
          "        private bool _isMoving;",
          "        private bool _isMoving;\n"
          "        private bool _stopRequested;",
          "elevator stop field")

    patch(p,
          "public void StopElevator()",
          "        public void GoToFloor(string floorId)\n        {\n            if(string.IsNullOrWhiteSpace(floorId)) return;",
          "        /// <summary>Stops the platform wherever it currently is.</summary>\n"
          "        public void StopElevator()\n"
          "        {\n"
          "            _stopRequested = true;\n"
          "            _isMoving = false;\n"
          "        }\n"
          "\n"
          "        public void GoToFloor(string floorId)\n"
          "        {\n"
          "            if(string.IsNullOrWhiteSpace(floorId)) return;\n"
          "            _stopRequested = false;",
          "elevator stop api")

    # stop button on the panel
    p = HOME / "Patches/PowerIndicatorPatch.cs"
    patch(p,
          "CreateStopButton",
          "        internal void ShowMessage(string message)",
          "        private GameObject _stopButton;\n"
          "\n"
          "        private void CreateStopButton()\n"
          "        {\n"
          "            if (_stopButton != null || _currentController == null) return;\n"
          "\n"
          "            var template = GameObjectHelpers.FindGameObject(gameObject, \"AddBTN\");\n"
          "            if (template == null) return;\n"
          "            var templateRect = template.GetComponent<RectTransform>();\n"
          "            var templateImage = template.GetComponent<Image>();\n"
          "            var fontSource = GameObjectHelpers.FindGameObject(gameObject, \"AddNewFloorText\");\n"
          "            var fontText = fontSource != null ? fontSource.GetComponent<Text>() : null;\n"
          "\n"
          "            _stopButton = new GameObject(\"StopElevatorBTN\", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));\n"
          "            _stopButton.transform.SetParent(template.transform.parent, false);\n"
          "\n"
          "            var rect = _stopButton.GetComponent<RectTransform>();\n"
          "            rect.anchorMin = new Vector2(0f, 0f);\n"
          "            rect.anchorMax = new Vector2(0f, 0f);\n"
          "            rect.pivot = new Vector2(0f, 0f);\n"
          "            rect.sizeDelta = new Vector2(150f, 34f);\n"
          "            rect.anchoredPosition = new Vector2(24f, 92f);\n"
          "            if (templateRect != null)\n"
          "            {\n"
          "                rect.localScale = templateRect.localScale;\n"
          "            }\n"
          "\n"
          "            var image = _stopButton.GetComponent<Image>();\n"
          "            if (templateImage != null)\n"
          "            {\n"
          "                image.sprite = templateImage.sprite;\n"
          "                image.type = templateImage.type;\n"
          "            }\n"
          "            image.color = new Color(0.72f, 0.24f, 0.20f, 1f);\n"
          "\n"
          "            var button = _stopButton.GetComponent<Button>();\n"
          "            button.targetGraphic = image;\n"
          "            button.onClick.AddListener(() => _currentController.StopElevator());\n"
          "\n"
          "            var labelGo = new GameObject(\"Label\", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));\n"
          "            labelGo.transform.SetParent(_stopButton.transform, false);\n"
          "            var label = labelGo.GetComponent<Text>();\n"
          "            if (fontText != null)\n"
          "            {\n"
          "                label.font = fontText.font;\n"
          "                label.fontSize = fontText.fontSize;\n"
          "            }\n"
          "            label.text = FcsLocalization.Localize(\"Stop Elevator\");\n"
          "            label.alignment = TextAnchor.MiddleCenter;\n"
          "            label.color = Color.white;\n"
          "            var labelRect = labelGo.GetComponent<RectTransform>();\n"
          "            labelRect.anchorMin = Vector2.zero;\n"
          "            labelRect.anchorMax = Vector2.one;\n"
          "            labelRect.offsetMin = Vector2.zero;\n"
          "            labelRect.offsetMax = Vector2.zero;\n"
          "        }\n"
          "\n"
          "        internal void ShowMessage(string message)",
          "elevator stop button")

    patch(p,
          "CreateStopButton();",
          "            FcsLocalization.LocalizeChildText(gameObject);",
          "            FcsLocalization.LocalizeChildText(gameObject);\n            CreateStopButton();",
          "elevator stop button call")


# ---------------------------------------------------------------- teleporter
def teleporter():
    p = HOME / "Mods/QuantumTeleporter/Mono/QuantumTeleporterController.cs"
    patch(p,
          "A device loaded from a save never receives",
          "        private void Update()\n        {\n            if (!_displayRefreshed && IsInitialized && LargeWorldStreamer.main.IsWorldSettled())",
          "        private void Update()\n"
          "        {\n"
          "            // A device loaded from a save never receives OnConstructedChanged when\n"
          "            // Constructable restores its state before this component starts, so it\n"
          "            // stayed uninitialised and its portal was never switched on - which\n"
          "            // looked like the teleporter vanishing after every load.\n"
          "            if (!IsInitialized)\n"
          "            {\n"
          "                if (_buildable == null)\n"
          "                {\n"
          "                    _buildable = GetComponentInParent<Constructable>() ?? GetComponent<Constructable>();\n"
          "                }\n"
          "                if (_buildable == null || !_buildable.constructed) return;\n"
          "\n"
          "                IsConstructed = true;\n"
          "                if (Manager == null) Manager = BaseManager.FindManager(gameObject);\n"
          "                FCSAlterraHubService.PublicAPI.RegisterDevice(this,\n"
          "                    QuantumTeleporterBuildable.QuantumTeleporterTabID, Mod.ModPackID);\n"
          "                Initialize();\n"
          "\n"
          "                if (_portal != null && !_portal.activeSelf) _portal.SetActive(true);\n"
          "                if (DisplayManager != null) DisplayManager.ChangeScreenVisiblity(true);\n"
          "                return;\n"
          "            }\n"
          "\n"
          "            if (!_displayRefreshed && IsInitialized && LargeWorldStreamer.main.IsWorldSettled())",
          "teleporter self heal")


# ---------------------------------------------------------------------- misc
def misc_guards():
    p = HOME / "Mods/TV/Mono/TVController.cs"
    patch(p,
          "if (Manager == null) return;",
          "            FCSAlterraHubService.PublicAPI.RegisterDevice(this, Mod.DecorationItemTabId, Mod.ModPackID);\n            Manager.OnPowerStateChanged += OnPowerStateChanged;",
          "            FCSAlterraHubService.PublicAPI.RegisterDevice(this, Mod.DecorationItemTabId, Mod.ModPackID);\n"
          "            // Start also runs on prefab templates / freestanding devices where\n"
          "            // the manager is not resolved yet.\n"
          "            if (Manager == null) return;\n"
          "            Manager.OnPowerStateChanged += OnPowerStateChanged;",
          "tv start guard")

    p = HUB / "DataCollectors/PatreonCollector.cs"
    patch(p,
          "if (account == null) { _isRunning = false; yield break; }",
          "            if (account == null || account.included == null)",
          "            if (account == null)\n"
          "            {\n"
          "                _isRunning = false;\n"
          "                yield break;\n"
          "            }\n"
          "\n"
          "            if (account.included == null)",
          "patreon account guard")
    patch(p,
          "account.links != null",
          '            if (account.links.ContainsKey("next"))',
          '            if (account.links != null && account.links.ContainsKey("next"))',
          "patreon links guard")


def translations():
    text = TRANS.read_text(encoding="utf-8")
    if "R27_UI" in text:
        print("  already applied: translations")
        return
    text += (
        "\n\n# Round 27: elevator stop button.\n"
        "R27_UI = {\n"
        "    'Stop Elevator': '停止电梯',\n"
        "}\n"
        "EXTRA.update(R27_UI)\n"
    )
    TRANS.write_text(text, encoding="utf-8")
    print("  patched: translations")


def main():
    glass()
    fountain()
    elevator()
    teleporter()
    misc_guards()
    translations()
    print("round 27 patches applied")


if __name__ == "__main__":
    main()
