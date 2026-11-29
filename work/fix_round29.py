"""Round 29: glass luminance heuristic, leftover water cylinder cleanup,
elevator self-heal + 8 speed steps + visible pause button under the slider.
"""
import json
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
HOME = ROOT / "src/FCS_HomeSolutions"
TRANS = ROOT / "work/fcs_translations.py"


def patch(path, marker, old, new, label):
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
    old = """                    if (material.HasProperty("_Color"))
                    {
                        Color color = material.GetColor("_Color");
                        color.a = Mathf.Max(color.a, alpha);
                        material.SetColor("_Color", color);
                    }"""
    new = """                    if (material.HasProperty("_Color"))
                    {
                        Color color = material.GetColor("_Color");

                        // A dark tinted pane (fish tanks, smoked glass) turns into a
                        // solid black slab when the alpha is raised: only bright
                        // tints get thicker, dark ones are left alone.
                        float luminance = color.r * 0.299f + color.g * 0.587f + color.b * 0.114f;
                        if (luminance > 0.45f)
                        {
                            color.a = Mathf.Max(color.a, alpha);
                        }
                        else
                        {
                            color.a = Mathf.Min(color.a, 0.12f);
                        }
                        material.SetColor("_Color", color);
                    }"""
    patch(p, "only bright", old, new, "glass luminance")


# ------------------------------------------------------------------- fountain
def fountain():
    p = HOME / "ModManagers/WaterFlowAnimator.cs"
    patch(p,
          "FCS_WaterColumn leftover",
          "        private void Start()\n        {\n            try\n            {\n                int tuned = 0;",
          "        private void Start()\n"
          "        {\n"
          "            try\n"
          "            {\n"
          "                // Round 25 created a runtime cylinder here and the game saved it\n"
          "                // into the base; on reload it has no material and shows up as a\n"
          "                // black post. Delete any leftover before tuning the particles.\n"
          "                foreach (Transform child in GetComponentsInChildren<Transform>(true))\n"
          "                {\n"
          "                    if (child != null && child.name.StartsWith(\"FCS_WaterColumn\", StringComparison.OrdinalIgnoreCase))\n"
          "                    {\n"
          "                        Destroy(child.gameObject);\n"
          "                    }\n"
          "                }\n"
          "\n"
          "                int tuned = 0;",
          "fountain leftover cylinder")


# ------------------------------------------------------------------- elevator
def elevator():
    p = HOME / "Mods/Elevator/Mono/FCSElevatorController.cs"

    patch(p,
          "A device restored from a save never receives",
          "        private void Update()\n        {\n            // Moving in Update keeps the platform in sync with the render frame;",
          "        private void Update()\n"
          "        {\n"
          "            // A device restored from a save never receives OnConstructedChanged, so\n"
          "            // it stayed uninitialised: the platform never moved and its audio loop\n"
          "            // kept playing. Same self-heal as the other FCS devices.\n"
          "            if (!IsInitialized)\n"
          "            {\n"
          "                if (_constructable == null)\n"
          "                {\n"
          "                    _constructable = GetComponentInParent<Constructable>() ?? GetComponent<Constructable>();\n"
          "                }\n"
          "                if (_constructable == null || !_constructable.constructed) return;\n"
          "\n"
          "                IsConstructed = true;\n"
          "                if (Manager == null) Manager = BaseManager.FindManager(gameObject);\n"
          "                FCSAlterraHubService.PublicAPI.RegisterDevice(this,\n"
          "                    ElevatorBuildable.ElevatorTabID, Mod.ModPackID);\n"
          "                Initialize();\n"
          "                return;\n"
          "            }\n"
          "\n"
          "            // Moving in Update keeps the platform in sync with the render frame;",
          "elevator self heal")

    patch(p,
          "private Constructable _constructable;",
          "        private bool _stopRequested;",
          "        private bool _stopRequested;\n        private Constructable _constructable;",
          "elevator constructable field")

    patch(p,
          "_audio?.Stop();",
          "        private void UpdateAudioCheck()\n        {\n            if (!IsOperational || _audio == null) return;",
          "        private void UpdateAudioCheck()\n"
          "        {\n"
          "            if (!IsInitialized)\n"
          "            {\n"
          "                if (_audio != null && _audio.isPlaying) _audio.Stop();\n"
          "                return;\n"
          "            }\n"
          "\n"
          "            if (!IsOperational || _audio == null) return;",
          "elevator audio guard")

    # 8 speed steps: snap the slider to 0.5 increments
    p = HOME / "Patches/PowerIndicatorPatch.cs"
    patch(p,
          "_slider.wholeNumbers = false;",
          '            _slider = GameObjectHelpers.FindGameObject(gameObject, "Slider").GetComponent<Slider>();\n'
          '            _slider.onValueChanged.AddListener((\n'
          '            value =>\n'
          '            {\n'
          '                _speedAmount.text = value.ToString("0.00");\n'
          '                _currentController.ChangeSpeed(value);\n'
          '            }));',
          '            _slider = GameObjectHelpers.FindGameObject(gameObject, "Slider").GetComponent<Slider>();\n'
          '            // 8 usable speeds instead of the prefab\'s 4: snap to 0.5 steps.\n'
          '            _slider.wholeNumbers = false;\n'
          '            _slider.minValue = 0.5f;\n'
          '            _slider.maxValue = 4f;\n'
          '            _slider.onValueChanged.AddListener((\n'
          '            value =>\n'
          '            {\n'
          '                value = Mathf.Round(value * 2f) / 2f;\n'
          '                _speedAmount.text = value.ToString("0.00");\n'
          '                _currentController.ChangeSpeed(value);\n'
          '            }));',
          "elevator 8 speed steps")

    # pause button: a plain labelled button under the speed slider
    p = HOME / "Patches/PowerIndicatorPatch.cs"
    text = p.read_text(encoding="utf-8")
    start = text.index("        private void CreateStopButton()")
    end = text.index("        internal void ShowMessage(string message)", start)
    method = '''        private void CreateStopButton()
        {
            if (_stopButton != null || _currentController == null) return;

            var slider = GameObjectHelpers.FindGameObject(gameObject, "Slider");
            if (slider == null) return;

            var parent = slider.transform.parent;
            var template = GameObjectHelpers.FindGameObject(gameObject, "AddBTN");
            var templateImage = template != null ? template.GetComponent<Image>() : null;
            var fontSource = GameObjectHelpers.FindGameObject(gameObject, "AddNewFloorText");
            var fontText = fontSource != null ? fontSource.GetComponent<Text>() : null;

            // Directly below the speed slider.
            float y = 30f;
            if (parent is RectTransform parentRect)
            {
                y = parentRect.InverseTransformPoint(slider.transform.position).y - 46f;
            }

            _stopButton = new GameObject("PauseElevatorBTN", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            _stopButton.transform.SetParent(parent, false);

            var rect = _stopButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0f);
            rect.anchorMax = new Vector2(0.5f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(220f, 40f);
            rect.anchoredPosition = new Vector2(0f, y);

            var image = _stopButton.GetComponent<Image>();
            if (templateImage != null)
            {
                image.sprite = templateImage.sprite;
                image.type = templateImage.type;
                image.color = templateImage.color;
            }
            else
            {
                image.color = new Color(0.16f, 0.42f, 0.68f, 1f);
            }
            image.raycastTarget = true;

            var button = _stopButton.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => _currentController.StopElevator());

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelGo.transform.SetParent(_stopButton.transform, false);
            var label = labelGo.GetComponent<Text>();
            if (fontText != null)
            {
                label.font = fontText.font;
                label.fontSize = fontText.fontSize;
            }
            label.text = FcsLocalization.Localize("Pause Elevator");
            label.alignment = TextAnchor.MiddleCenter;
            label.color = new Color(0.09f, 0.16f, 0.26f, 1f);

            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;
        }

'''
    p.write_text(text[:start] + method + text[end:], encoding="utf-8")
    print("  patched: pause button under slider")


def main():
    glass()
    fountain()
    elevator()
    print("round 29 patches applied")


if __name__ == "__main__":
    main()
