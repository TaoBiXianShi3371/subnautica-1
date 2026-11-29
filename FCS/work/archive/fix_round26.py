"""Round 26: fountain particles restored (no blue halo), elevator UI translation,
elevator motion + player carry, rocket pad off again, thicker glass, stairs guard.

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


# ------------------------------------------------------------------- fountain
WATER_PARTICLES = '''using System;
using UnityEngine;

namespace FCS_HomeSolutions.ModManagers
{
    /// <summary>
    /// The fountain has no water mesh: its stream is the xBubbles / xBubbleColumn
    /// particle systems. They shipped as large pure-white sprites with a
    /// black-to-white lifetime gradient, which read as a stack of lights. Shrink
    /// them, slow them down and drop the gradient so they read as falling water.
    /// The tint stays neutral: the previous pale-blue pass produced a visible blue
    /// halo around every sprite.
    /// </summary>
    internal class WaterFlowAnimator : MonoBehaviour
    {
        private static readonly Color WaterTint = new Color(0.96f, 0.98f, 1f, 0.55f);

        private void Start()
        {
            try
            {
                int tuned = 0;
                foreach (var system in GetComponentsInChildren<ParticleSystem>(true))
                {
                    if (system == null) continue;

                    var main = system.main;
                    main.startColor = new ParticleSystem.MinMaxGradient(WaterTint);
                    main.startSizeMultiplier = Mathf.Max(0.05f, main.startSizeMultiplier * 0.42f);
                    main.startSpeedMultiplier = Mathf.Max(0.05f, main.startSpeedMultiplier * 0.45f);

                    var emission = system.emission;
                    emission.rateOverTimeMultiplier = Mathf.Max(1f, emission.rateOverTimeMultiplier * 0.8f);

                    // The baked gradient starts near-black and fades to clear,
                    // which is what produced the hard white blobs with a blue rim.
                    var colorOverLifetime = system.colorOverLifetime;
                    colorOverLifetime.enabled = false;

                    var renderer = system.GetComponent<ParticleSystemRenderer>();
                    if (renderer != null && renderer.material != null)
                    {
                        Material material = renderer.material;
                        if (material.HasProperty("_Color")) material.SetColor("_Color", WaterTint);
                        if (material.HasProperty("_TintColor")) material.SetColor("_TintColor", WaterTint);
                        // Kill any emission so the sprites are lit, not glowing.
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
    }
}
'''


def fountain_particles():
    p = HOME / "ModManagers/WaterFlowAnimator.cs"
    text = p.read_text(encoding="utf-8") if p.exists() else ""
    if "The tint stays neutral" in text:
        print("  already applied: fountain particles")
        return
    p.write_text(WATER_PARTICLES, encoding="utf-8")
    print("  patched: fountain particles")


# ------------------------------------------------------------------ elevator
def elevator_motion():
    p = HOME / "Mods/Elevator/Mono/FCSElevatorController.cs"

    patch(p,
          "if (_screensGroup != null) _screensGroup.gameObject.SetActive(false);",
          "            if (Manager == null) _screensGroup.gameObject.SetActive(false);",
          "            // _screensGroup is only resolved in Initialize, which runs after\n"
          "            // Start; dereferencing it here threw a NullReferenceException.\n"
          "            if (Manager == null && _screensGroup != null) _screensGroup.gameObject.SetActive(false);",
          "elevator start guard")

    old_move = """                var pos = _platFormTrans.position;
                var target = new Vector3(_currentFloor.LevelObject.transform.position.x,
                    _currentFloor.LevelObject.transform.position.y - 0.25f,
                    _currentFloor.LevelObject.transform.position.z);
                _platFormTrans.position = Vector3.MoveTowards(pos, Vector3.Lerp(pos, target, LerpTime), _speed * Time.deltaTime);

                if (IsMoving())
                {
                    Physics.SyncTransforms();
                }"""
    new_move = """                var pos = _platFormTrans.position;
                var target = new Vector3(_currentFloor.LevelObject.transform.position.x,
                    _currentFloor.LevelObject.transform.position.y - 0.25f,
                    _currentFloor.LevelObject.transform.position.z);

                // FixedUpdate must use fixedDeltaTime: mixing in Time.deltaTime made
                // the platform speed depend on the frame rate, which is why the ride
                // stuttered. MoveTowards straight to the target also removes the
                // extra Lerp that made the speed ramp up and down.
                Vector3 next = Vector3.MoveTowards(pos, target, _speed * Time.fixedDeltaTime);
                _platFormTrans.position = next;

                // Carry the player: the platform is moved by its transform, so
                // physics never pushes the player along and at higher floors they
                // were left behind and dropped through the deck.
                CarryPlayer(next - pos);

                if (IsMoving())
                {
                    Physics.SyncTransforms();
                }"""
    patch(p, "CarryPlayer(next - pos);", old_move, new_move, "elevator motion")

    patch(p,
          "private void CarryPlayer(Vector3 delta)",
          "        private bool MoveTowards(Transform t, Vector3 target, float speed)",
          "        private void CarryPlayer(Vector3 delta)\n"
          "        {\n"
          "            if (_platFormTrans == null || delta.sqrMagnitude < 1e-9f) return;\n"
          "\n"
          "            var player = Player.main;\n"
          "            if (player == null) return;\n"
          "\n"
          "            Vector3 center = _platFormTrans.position;\n"
          "            float halfX = 1.1f;\n"
          "            float halfZ = 1.1f;\n"
          "            var collider = _platFormTrans.GetComponentInChildren<Collider>();\n"
          "            if (collider != null)\n"
          "            {\n"
          "                Bounds bounds = collider.bounds;\n"
          "                center = bounds.center;\n"
          "                halfX = Mathf.Max(0.6f, bounds.extents.x);\n"
          "                halfZ = Mathf.Max(0.6f, bounds.extents.z);\n"
          "            }\n"
          "\n"
          "            Vector3 position = player.transform.position;\n"
          "            if (Mathf.Abs(position.x - center.x) > halfX + 0.35f) return;\n"
          "            if (Mathf.Abs(position.z - center.z) > halfZ + 0.35f) return;\n"
          "\n"
          "            float height = position.y - center.y;\n"
          "            if (height < -0.6f || height > 2.4f) return;\n"
          "\n"
          "            player.transform.position = position + delta;\n"
          "        }\n"
          "\n"
          "        private bool MoveTowards(Transform t, Vector3 target, float speed)",
          "elevator carry player")

    p = HOME / "Mods/Elevator/Mono/FCSElevatorController.cs"
    text = p.read_text(encoding="utf-8")
    if "_speed * Time.deltaTime)" in text:
        text = text.replace("if (Vector3.Distance(_platFormTrans.position, target) < _speed * Time.deltaTime)",
                            "if (Vector3.Distance(_platFormTrans.position, target) < _speed * Time.fixedDeltaTime)")
        p.write_text(text, encoding="utf-8")
        print("  patched: elevator stop threshold")


def elevator_localization():
    # floor names are stored in English and printed raw by the uGUI
    p = HOME / "Mods/Elevator/Mono/ScreenController.cs"
    patch(p,
          "FcsLocalization.LocalizeFloorName",
          "            _floorName.text = _controller.GetCurrentFloorData().FloorName.TruncateWEllipsis(15);",
          "            _floorName.text = FcsLocalization.LocalizeFloorName(_controller.GetCurrentFloorData().FloorName).TruncateWEllipsis(15);",
          "elevator screen floor name")

    if "FcsLocalization.LocalizeChildText(gameObject);" not in p.read_text(encoding="utf-8"):
        text = p.read_text(encoding="utf-8")
        anchor = '            _floorName = GameObjectHelpers.FindGameObject(gameObject, "FloorName").GetComponent<Text>();'
        text = text.replace(anchor, anchor + "\n\n            FcsLocalization.LocalizeChildText(gameObject);", 1)
        p.write_text(text, encoding="utf-8")
        print("  patched: elevator screen static text")

    p = HOME / "Patches/PowerIndicatorPatch.cs"
    patch(p,
          "FcsLocalization.LocalizeFloorName(name)",
          "            _nameField.SetTextWithoutNotify(name);",
          "            _nameField.SetTextWithoutNotify(FcsLocalization.LocalizeFloorName(name));",
          "elevator floor name field")
    patch(p,
          "FcsLocalization.LocalizeChildText(floorItemPrefab)",
          "                uGUI.Initialize(_currentController, currentElement.Value.FloorIndex, currentElement.Value.Meters, currentElement.Value.FloorName, currentElement.Key);",
          "                FcsLocalization.LocalizeChildText(floorItemPrefab);\n"
          "                uGUI.Initialize(_currentController, currentElement.Value.FloorIndex, currentElement.Value.Meters, currentElement.Value.FloorName, currentElement.Key);",
          "elevator floor row text")
    patch(p,
          "FcsLocalization.LocalizeChildText(gameObject);\n            _speedAmount",
          '            _speedAmount.text = controller.GetSpeedValue().ToString("0.00");',
          '            _speedAmount.text = controller.GetSpeedValue().ToString("0.00");\n'
          '            FcsLocalization.LocalizeChildText(gameObject);',
          "elevator hud text")


def floor_name_lookup():
    p = HUB / "Compat/FcsLocalization.cs"
    patch(p,
          "LocalizeFloorName",
          "    private static string ReplaceIgnoreCase(string source, string find, string replacement)",
          "    /// <summary>\n"
          "    /// Elevator floor names are stored as English text (\"Home\", \"Custom Floor\")\n"
          "    /// and printed straight into an InputField, so they need their own lookup.\n"
          "    /// </summary>\n"
          "    public static string LocalizeFloorName(string name)\n"
          "    {\n"
          "        if (string.IsNullOrEmpty(name)) return name;\n"
          "\n"
          "        if (string.Equals(name, \"Home\", StringComparison.OrdinalIgnoreCase))\n"
          "        {\n"
          "            return Translate(DefaultLanguage, \"Elevator Home\");\n"
          "        }\n"
          "\n"
          "        return Translate(DefaultLanguage, name);\n"
          "    }\n"
          "\n"
          "    private static string ReplaceIgnoreCase(string source, string find, string replacement)",
          "floor name lookup")


# ------------------------------------------------------------------ rocket pad
def platform_default_off():
    p = HUB / "Compat/FcsVisualTuning.cs"
    patch(p,
          "public static bool HidePlatformRocket { get; private set; }\n",
          "    public static bool HidePlatformRocket { get; private set; } = true;",
          "    public static bool HidePlatformRocket { get; private set; }",
          "platform default property")
    patch(p,
          'num("HidePlatformRocket", 0f)',
          'HidePlatformRocket = num("HidePlatformRocket", 1f) > 0.5f;',
          'HidePlatformRocket = num("HidePlatformRocket", 0f) > 0.5f;',
          "platform default config")

    if CFG.exists():
        data = json.loads(CFG.read_text(encoding="utf-8"))
        if data.get("HidePlatformRocket") != 0.0:
            data["HidePlatformRocket"] = 0.0
            data["_readme"] = data["_readme"].replace(
                "（只隐藏 Base/RocketConstructorPlatform，默认 1 开启；改 0 可保留）",
                "（实验性，默认 0 关闭：只隐藏 Base/RocketConstructorPlatform 的碰撞与交互，贴图仍由平台甲板烘焙提供，视觉上无法真正移除）")
            CFG.write_text(json.dumps(data, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  patched: platform config")


# ---------------------------------------------------------------------- glass
def glass_thicker():
    p = HUB / "Helpers/MaterialHelpers.cs"
    patch(p,
          "0.58f, 0.76f, 0.84f, 0.55f",
          "                    ? new Color(0.58f, 0.76f, 0.84f, 0.40f)",
          "                    ? new Color(0.58f, 0.76f, 0.84f, 0.55f)",
          "glass alpha")
    patch(p,
          "subtle ? 0.78f : 0f",
          'if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", subtle ? 0.55f : 0f);',
          'if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", subtle ? 0.78f : 0f);',
          "glass gloss")
    patch(p,
          "subtle ? 1.3f : 0f",
          'if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", subtle ? 0.9f : 0f);\n'
          '                if (mat.HasProperty("_Fresnel")) mat.SetFloat("_Fresnel", subtle ? 0.6f : 0f);',
          'if (mat.HasProperty("_SpecInt")) mat.SetFloat("_SpecInt", subtle ? 1.3f : 0f);\n'
          '                if (mat.HasProperty("_Fresnel")) mat.SetFloat("_Fresnel", subtle ? 0.8f : 0f);',
          "glass specular")
    patch(p,
          "subtle ? 7f : 0f",
          'if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", subtle ? 5f : 0f);',
          'if (mat.HasProperty("_Shininess")) mat.SetFloat("_Shininess", subtle ? 7f : 0f);',
          "glass shininess")


# --------------------------------------------------------------------- stairs
def stairs_guard():
    p = HOME / "Mods/Stairs/Mono/StairsController.cs"
    text = p.read_text(encoding="utf-8")
    old = """                BuildStairs(num, baseComp?.isGhost ?? false, disableColliders);
                constructableBounds.bounds.extents = new Vector3(1.4f, 0.01f, (num2 - 0.5f) / 2f);
                constructableBounds.bounds.position = a + new Vector3(0f, 0.01f, (num2 - 0.5f) / 2f);
                return;"""
    new = """                BuildStairs(num, baseComp?.isGhost ?? false, disableColliders);
                // Start can run before Initialize (which assigns constructableBounds).
                if (constructableBounds != null)
                {
                    constructableBounds.bounds.extents = new Vector3(1.4f, 0.01f, (num2 - 0.5f) / 2f);
                    constructableBounds.bounds.position = a + new Vector3(0f, 0.01f, (num2 - 0.5f) / 2f);
                }
                return;"""
    patch(p, "if (constructableBounds != null)", old, new, "stairs bounds guard")

    old2 = """            constructableBounds.bounds.extents = Vector3.zero;
            constructableBounds.bounds.position = Vector3.zero;"""
    new2 = """            if (constructableBounds != null)
            {
                constructableBounds.bounds.extents = Vector3.zero;
                constructableBounds.bounds.position = Vector3.zero;
            }"""
    patch(p, "stairs zero bounds", old2, new2, "stairs zero guard")


# ---------------------------------------------------------------- translations
ELEVATOR_STRINGS = {
    "Add new floor (Maximum floors: 20)": "添加新楼层（楼层上限：20）",
    "Elevator Speed": "电梯速度",
    "Enable Railings": "启用护栏",
    "Go to floor": "前往该层",
    "meters": "米",
    "Custom Floor": "自定义楼层",
    "Elevator Home": "底层",
}


def translations():
    text = TRANS.read_text(encoding="utf-8")
    if "R26_ELEVATOR" in text:
        print("  already applied: translations")
        return

    block = ["", "", "# Round 26: elevator UI and floor names.", "R26_ELEVATOR = {"]
    for key, value in ELEVATOR_STRINGS.items():
        block.append("    %r: %r," % (key, value))
    block.append("}")
    block.append("EXTRA.update(R26_ELEVATOR)")
    block.append("")
    TRANS.write_text(text + "\n".join(block), encoding="utf-8")
    print("  patched: translations")


def main():
    fountain_particles()
    elevator_motion()
    elevator_localization()
    floor_name_lookup()
    platform_default_off()
    glass_thicker()
    stairs_guard()
    translations()
    print("round 26 patches applied")


if __name__ == "__main__":
    main()
