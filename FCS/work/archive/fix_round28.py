"""Round 28: glass black fix, teleporter persistence, elevator pause button,
unlock every FCS blueprint, patron statue crash.

Idempotent.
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
          "material.SetFloat(\"_Metallic\", 0f)",
          '                    if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0.15f);\n'
          '                    material.EnableKeyword("_SPECULARHIGHLIGHTS_ON");',
          '                    // Metallic + gloss turned the pane black indoors (there is no\n'
          '                    // reflection probe inside a habitat); keep it dielectric and let\n'
          '                    // the tint/alpha do the work.\n'
          '                    if (material.HasProperty("_Metallic")) material.SetFloat("_Metallic", 0f);',
          "glass metallic")

    p = HUB / "Compat/FcsVisualTuning.cs"
    patch(p, "GlassAlpha { get; private set; } = 0.30f",
          "public static float GlassAlpha { get; private set; } = 0.38f;",
          "public static float GlassAlpha { get; private set; } = 0.30f;", "glass alpha prop")
    patch(p, "GlassGloss { get; private set; } = 0.30f",
          "public static float GlassGloss { get; private set; } = 0.85f;",
          "public static float GlassGloss { get; private set; } = 0.30f;", "glass gloss prop")
    patch(p, 'num("GlassAlpha", 0.30f)',
          'GlassAlpha = num("GlassAlpha", 0.38f);', 'GlassAlpha = num("GlassAlpha", 0.30f);', "glass alpha cfg")
    patch(p, 'num("GlassGloss", 0.30f)',
          'GlassGloss = num("GlassGloss", 0.85f);', 'GlassGloss = num("GlassGloss", 0.30f);', "glass gloss cfg")

    if CFG.exists():
        data = json.loads(CFG.read_text(encoding="utf-8"))
        if data.get("GlassAlpha") != 0.3 or data.get("GlassGloss") != 0.3:
            data["GlassAlpha"] = 0.3
            data["GlassGloss"] = 0.3
            CFG.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: glass config")


# ---------------------------------------------------------------- teleporter
def teleporter():
    p = HOME / "Mods/QuantumTeleporter/Buildable/QuantumTeleporterPatcher.cs"
    patch(p,
          "LargeWorldEntity.CellLevel.Global",
          "                prefab.AddComponent<TechTag>().type = TechType;\n"
          "                prefab.AddComponent<FMOD_CustomLoopingEmitter>();\n"
          "                prefab.AddComponent<QuantumTeleporterController>();",
          "                prefab.AddComponent<TechTag>().type = TechType;\n"
          "                prefab.AddComponent<FMOD_CustomLoopingEmitter>();\n"
          "                prefab.AddComponent<QuantumTeleporterController>();\n"
          "\n"
          "                // Every device that survives a reload off-base carries a\n"
          "                // LargeWorldEntity. Without it the teleporter is stored as a plain\n"
          "                // child of the platform prefab and is never restored with it.\n"
          "                var lwe = prefab.EnsureComponent<LargeWorldEntity>();\n"
          "                lwe.cellLevel = LargeWorldEntity.CellLevel.Global;",
          "teleporter lwe")

    p = HOME / "Mods/QuantumTeleporter/Mono/QuantumTeleporterController.cs"
    patch(p,
          "QuantumTeleporter restored",
          "                IsConstructed = true;\n"
          "                if (Manager == null) Manager = BaseManager.FindManager(gameObject);",
          "                IsConstructed = true;\n"
          "                if (Manager == null) Manager = BaseManager.FindManager(gameObject);\n"
          "                QuickLogger.Info($\"[FCS] QuantumTeleporter restored at {transform.position} parent={transform.parent?.name ?? \\\"none\\\"}\");",
          "teleporter restore log")


# ------------------------------------------------------------ elevator button
def elevator_button():
    p = HOME / "Patches/PowerIndicatorPatch.cs"
    old_start = "        private void CreateStopButton()\n        {\n            if (_stopButton != null || _currentController == null) return;"
    if old_start not in p.read_text(encoding="utf-8"):
        print("  PATTERN MISS: elevator button")
        return

    text = p.read_text(encoding="utf-8")
    start = text.index(old_start)
    # replace up to the end of the method: find the next '        internal void ShowMessage'
    end = text.index("        internal void ShowMessage(string message)", start)
    new_method = '''        private void CreateStopButton()
        {
            if (_stopButton != null || _currentController == null) return;

            var template = GameObjectHelpers.FindGameObject(gameObject, "AddBTN");
            if (template == null) return;
            var templateRect = template.GetComponent<RectTransform>();
            var templateImage = template.GetComponent<Image>();
            var fontSource = GameObjectHelpers.FindGameObject(gameObject, "AddNewFloorText");
            var fontText = fontSource != null ? fontSource.GetComponent<Text>() : null;
            var toggle = GameObjectHelpers.FindGameObject(gameObject, "ShowRailingsToggle");
            var toggleRect = toggle != null ? toggle.GetComponent<RectTransform>() : null;

            var parent = template.transform.parent;

            // Align the pause control with the "Enable Railings" row, on its right.
            float rowY = 96f;
            if (toggleRect != null && parent is RectTransform parentRect)
            {
                rowY = parentRect.InverseTransformPoint(toggleRect.position).y;
            }

            _stopButton = new GameObject("PauseElevatorBTN", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
            _stopButton.transform.SetParent(parent, false);

            var rect = _stopButton.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(1f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(1f, 0.5f);
            rect.sizeDelta = new Vector2(46f, 46f);
            rect.anchoredPosition = new Vector2(-120f, rowY);
            if (templateRect != null) rect.localScale = templateRect.localScale;

            var image = _stopButton.GetComponent<Image>();
            if (templateImage != null)
            {
                image.sprite = templateImage.sprite;
                image.type = templateImage.type;
            }
            image.color = Color.white;

            // The template sprite has a "+" baked in; a white square on top turns
            // it into the "pause" block the panel needs.
            var glyph = new GameObject("Glyph", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            glyph.transform.SetParent(_stopButton.transform, false);
            var glyphRect = glyph.GetComponent<RectTransform>();
            glyphRect.anchorMin = new Vector2(0.5f, 0.5f);
            glyphRect.anchorMax = new Vector2(0.5f, 0.5f);
            glyphRect.pivot = new Vector2(0.5f, 0.5f);
            glyphRect.sizeDelta = new Vector2(14f, 14f);
            glyphRect.anchoredPosition = Vector2.zero;
            var glyphImage = glyph.GetComponent<Image>();
            glyphImage.color = new Color(0.09f, 0.16f, 0.26f, 1f);

            var button = _stopButton.GetComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(() => _currentController.StopElevator());

            var labelGo = new GameObject("Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(Text));
            labelGo.transform.SetParent(parent, false);
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(1f, 0f);
            labelRect.anchorMax = new Vector2(1f, 0f);
            labelRect.pivot = new Vector2(0f, 0.5f);
            labelRect.sizeDelta = new Vector2(150f, 46f);
            labelRect.anchoredPosition = new Vector2(-96f, rowY);

            var label = labelGo.GetComponent<Text>();
            if (fontText != null)
            {
                label.font = fontText.font;
                label.fontSize = fontText.fontSize;
            }
            label.text = FcsLocalization.Localize("Pause Elevator");
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Color.white;
        }

'''
    text = text[:start] + new_method + text[end:]
    p.write_text(text, encoding="utf-8")
    print("  patched: elevator pause button")


# ------------------------------------------------------------------ blueprints
def blueprints():
    p = HUB / "Compat/FcsBlueprints.cs"
    patch(p,
          "// Everything FCS ships is unlocked on purpose",
          "        if (techType == TechType.None) return;\n        if (unlockAtStart) UnlockAtStart.Add(techType);",
          "        if (techType == TechType.None) return;\n"
          "        // Everything FCS ships is unlocked on purpose: the original mod hid three\n"
          "        // devices behind the station data box, which leaves buyers of a kit unable\n"
          "        // to build it.\n"
          "        UnlockAtStart.Add(techType);",
          "unlock all blueprints")


# ---------------------------------------------------------------------- misc
def misc():
    p = HUB / "DataCollectors/PatreonCollector.cs"
    patch(p,
          "return index >= 0 && index < users.Count",
          "        public static string GetPatreon(int index)\n        {\n            return users.ElementAt(index);\n        }",
          "        public static string GetPatreon(int index)\n"
          "        {\n"
          "            if (index < 0 || index >= users.Count) return string.Empty;\n"
          "            return users[index];\n"
          "        }",
          "patreon get safe")

    p = HUB / "Mods/PatreonStatue/Mono/PatreonStatueController.cs"
    patch(p,
          "if (_totalPatreons <= 0)",
          "                if (Timer >= DelayAmount && !_isShowing)",
          "                if (_totalPatreons <= 0)\n"
          "                {\n"
          "                    // Offline: the patron list is empty, nothing to scroll.\n"
          "                    scrollCredits = nameSlot != null;\n"
          "                    return;\n"
          "                }\n"
          "\n"
          "                if (Timer >= DelayAmount && !_isShowing)",
          "patreon statue guard")


def translations():
    text = TRANS.read_text(encoding="utf-8")
    if "R28_UI" in text:
        print("  already applied: translations")
        return
    text += (
        "\n\n# Round 28: elevator pause label.\n"
        "R28_UI = {\n"
        "    'Pause Elevator': '暂停电梯',\n"
        "}\n"
        "EXTRA.update(R28_UI)\n"
    )
    TRANS.write_text(text, encoding="utf-8")
    print("  patched: translations")


def main():
    glass()
    teleporter()
    elevator_button()
    blueprints()
    misc()
    translations()
    print("round 28 patches applied")


if __name__ == "__main__":
    main()
