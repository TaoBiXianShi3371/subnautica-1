"""Round 8 fixes.

1. Buoyancy loss: the game uses MotorMode.Run (gravity only, no buoyancy) when
   Player.isUnderwater is false. Stale `waterPlaneOverride` / `precursorOutOfWater`
   / an unfinished cinematic can leave it stuck while deep underwater. Add a
   guarded self-heal + one-shot diagnostics in Player.Update postfix.

2. Overblown lights: round 7 made SpawnUWEPrefab actually instantiate the UWE
   spark/light prefabs (previously 14 NREs meant they never appeared). Clamp
   generated Light components and give emission materials explicit glow values,
   both tunable via Configurations/visual-tuning.json.

3. Localize station world-space screens: "System OK" / "System Activated" are
   assigned at runtime; "Emergency Mode" / "NO POWER SYSTEM..." are baked into
   prefab Text components. Add entries and localize both paths.
"""
import json
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"
INJECT = ROOT / "work" / "inject"
RELEASE = ROOT / "work" / "fcs_release"
GAME = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins")

HUB = SRC / "FCS_AlterraHub"
HOME = SRC / "FCS_HomeSolutions"
COMPAT = HUB / "Compat"
INJECT_COMPAT = INJECT / "FCS_AlterraHub" / "Compat"

ZH = {
    "System OK": "系统正常",
    "System Activated": "系统已激活",
    "Emergency Mode": "紧急模式",
    "NO POWER SYSTEM IN EMERGENCY MODE": "无电力系统，处于紧急模式",
    "Generator offline please replace powercells. Amount need {0}/5": "发电机离线，请更换电池。需要 {0}/5",
    "File/Directory is Corrupted": "文件/目录已损坏",
    "No Power.Please check generator": "无电力，请检查发电机",
    "Activate": "激活",
    "Access Granted": "已授权",
    "Access Denied": "访问被拒绝",
    "System Offline": "系统离线",
    "System Online": "系统在线",
    "Generator offline please replace powercells.": "发电机离线，请更换电池。",
}

VISUAL_CONFIG = {
    "_readme": "FCS 视觉调参。ClampSparkLights=1 限制电火花/装饰光源强度；DisableSparkLights=1 完全关闭这些光源（只保留粒子）；EmissionGlowStrength 控制发光材质强度。改完重进游戏生效。",
    "ClampSparkLights": 1.0,
    "DisableSparkLights": 0.0,
    "MaxLightIntensity": 1.2,
    "MaxLightRange": 8.0,
    "EmissionGlowStrength": 1.0,
    "EmissionGlowStrengthNight": 1.0,
    "EmissionLM": 1.0,
    "EnableBuoyancyGuard": 1.0,
}


def patch(path, old, new, label, count=1):
    if not path.exists():
        print("  MISSING file:", label, path)
        return False
    s = path.read_text(encoding="utf-8")
    if old not in s:
        print("  MISSING pattern:", label, "|", old[:60].replace("\n", " "))
        return False
    path.write_text(s.replace(old, new, count), encoding="utf-8")
    print("  patched", label)
    return True


def main():
    # ---------------------------------------------------------------- 1 + 2: new compat helpers
    tuning_src = '''using System;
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

    public static float GlowStrength { get { Load(); return EmissionGlowStrength; } }
    public static float GlowStrengthNight { get { Load(); return EmissionGlowStrengthNight; } }
    public static float EmissionLMScale { get { Load(); return EmissionLM; } }
    public static bool BuoyancyGuardEnabled { get { Load(); return EnableBuoyancyGuard; } }
}
'''
    for folder in (COMPAT, INJECT_COMPAT):
        folder.mkdir(parents=True, exist_ok=True)
        (folder / "FcsVisualTuning.cs").write_text(tuning_src, encoding="utf-8")
    print("  wrote FcsVisualTuning.cs")

    guard_src = '''using System;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Self-heal for a player state that can get stuck after leaving the FCS
/// station: Player.UpdateIsUnderwater() uses waterPlaneOverride /
/// precursorOutOfWater / currentSub, and when any of those is stale deep
/// underwater the game switches to MotorMode.Run (gravity only, no buoyancy),
/// so the player sinks until Space is held. We only intervene when the player
/// is clearly below the ocean surface, not in a vehicle/base/cinematic, and the
/// bad state has persisted for a couple of seconds.
/// </summary>
public static class FcsBuoyancyGuard
{
    private static float _badTime;
    private static float _lastLog;
    private static int _fixCount;
    private static readonly FieldInfo WaterPlaneField = typeof(Player).GetField(
        "waterPlaneOverride", BindingFlags.Instance | BindingFlags.NonPublic);

    public static void Tick(Player player)
    {
        if (player == null || !FcsVisualTuning.BuoyancyGuardEnabled) return;
        try
        {
            float ocean = Ocean.GetOceanLevel();
            float y = player.transform.position.y;

            bool eligible = y < ocean - 5f
                            && !player.IsPiloting()
                            && player.GetCurrentSub() == null
                            && !player.cinematicModeActive;

            bool bad = eligible && (!player.IsUnderwater() || !player.IsUnderwaterForSwimming());
            if (!bad)
            {
                _badTime = 0f;
                return;
            }

            _badTime += Time.deltaTime;
            if (_badTime < 2f) return;

            bool hadOverride = false;
            object current = WaterPlaneField != null ? WaterPlaneField.GetValue(player) : null;
            hadOverride = current != null && !current.Equals(null);

            if (Time.time - _lastLog > 20f)
            {
                _lastLog = Time.time;
                FCSCommon.Utilities.QuickLogger.Info(string.Format(
                    "[FCS] Buoyancy diag: y={0:F1} ocean={1:F1} isUnderwater={2} swim={3} "
                    + "waterPlaneOverride={4} precursorOutOfWater={5} cine={6} sub={7}",
                    y, ocean, player.IsUnderwater(), player.IsUnderwaterForSwimming(),
                    hadOverride, player.precursorOutOfWater, player.cinematicModeActive,
                    player.GetCurrentSub() != null));
            }

            if (WaterPlaneField != null) WaterPlaneField.SetValue(player, null);
            player.SetPrecursorOutOfWater(false);
            player.UpdateIsUnderwater();
            _fixCount++;
            _badTime = 0f;

            if (_fixCount == 1)
            {
                FCSCommon.Utilities.QuickLogger.Info(
                    "[FCS] Buoyancy restored: cleared stale water plane / precursor state");
            }
        }
        catch (Exception ex)
        {
            FCSCommon.Utilities.QuickLogger.Warning("[FCS] Buoyancy guard failed: " + ex.Message);
        }
    }
}
'''
    for folder in (COMPAT, INJECT_COMPAT):
        (folder / "FcsBuoyancyGuard.cs").write_text(guard_src, encoding="utf-8")
    print("  wrote FcsBuoyancyGuard.cs")

    # hook into Player.Update postfix
    player_patch = HUB / "Patches" / "PlayerPatch.cs"
    patch(player_patch,
          """        private static void Update_Postfix(Player __instance)
        {
            OnPlayerUpdate?.Invoke();""",
          """        private static void Update_Postfix(Player __instance)
        {
            FcsBuoyancyGuard.Tick(__instance);
            OnPlayerUpdate?.Invoke();""",
          "PlayerPatch buoyancy hook")

    # ---------------------------------------------------------------- 2: light clamp in SpawnHelper
    spawn_helper = HUB / "Helpers" / "SpawnHelper.cs"
    s = spawn_helper.read_text(encoding="utf-8")
    if "FcsVisualTuning.ClampLights" not in s:
        s = s.replace("                result.SetActive(true);\n                if (removeComponents)",
                      "                result.SetActive(true);\n                FcsVisualTuning.ClampLights(result);\n                if (removeComponents)")
        s = s.replace("                go.SetActive(true);\n", "                go.SetActive(true);\n                FcsVisualTuning.ClampLights(go);\n")
        spawn_helper.write_text(s, encoding="utf-8")
        print("  patched SpawnHelper light clamp")

    # emission materials: explicit glow values (old code left shader defaults)
    mat = HUB / "Helpers" / "MaterialHelpers.cs"
    patch(mat,
          """                        material.SetFloat("_EnableGlow", 1);
                        material.SetFloat("_EnableLighting", 1);
                        material.SetColor("_GlowColor", emissionColor);""",
          """                        material.SetFloat("_EnableGlow", 1);
                        material.SetFloat("_EnableLighting", 1);
                        material.SetFloat("_GlowStrength", FcsVisualTuning.GlowStrength);
                        material.SetFloat("_GlowStrengthNight", FcsVisualTuning.GlowStrengthNight);
                        material.SetFloat("_EmissionLM", FcsVisualTuning.EmissionLMScale);
                        material.SetColor("_GlowColor", emissionColor);""",
          "ApplyEmissionShader glow values")
    patch(mat,
          """                mat.SetFloat("_EnableGlow", 1);
                mat.SetFloat("_EnableLighting", 1);
                mat.SetColor("_GlowColor", emissionColor);""",
          """                mat.SetFloat("_EnableGlow", 1);
                mat.SetFloat("_EnableLighting", 1);
                mat.SetFloat("_GlowStrength", FcsVisualTuning.GlowStrength);
                mat.SetFloat("_GlowStrengthNight", FcsVisualTuning.GlowStrengthNight);
                mat.SetFloat("_EmissionLM", FcsVisualTuning.EmissionLMScale);
                mat.SetColor("_GlowColor", emissionColor);""",
          "CreateV2EmissionMaterial glow values")

    # ---------------------------------------------------------------- 3: localization
    # 3a: LocalizeChildText should also match trimmed text
    for folder in (COMPAT, INJECT_COMPAT):
        loc = folder / "FcsLocalization.cs"
        if not loc.exists():
            continue
        s = loc.read_text(encoding="utf-8")
        if "var trimmed = label.text.Trim();" not in s:
            s = s.replace(
                """                string translated = Localize(label.text);
                if (!string.Equals(translated, label.text, StringComparison.Ordinal))""",
                """                string source = label.text;
                string translated = Localize(source);
                if (string.Equals(translated, source, StringComparison.Ordinal))
                {
                    var trimmed = source.Trim();
                    if (!string.Equals(trimmed, source, StringComparison.Ordinal))
                        translated = Localize(trimmed);
                }
                if (!string.Equals(translated, source, StringComparison.Ordinal))""")
            loc.write_text(s, encoding="utf-8")
            print("  patched LocalizeChildText trimming:", folder.name)

    # 3b: add LocalizeFormat helper
    for folder in (COMPAT, INJECT_COMPAT):
        loc = folder / "FcsLocalization.cs"
        s = loc.read_text(encoding="utf-8")
        if "LocalizeFormat" not in s:
            helper = '''
    /// <summary>Localizes a format template and then applies string.Format.</summary>
    public static string LocalizeFormat(string english, params object[] args)
    {
        string template = Localize(english);
        try { return string.Format(template, args); }
        catch { return template; }
    }
'''
            idx = s.rfind("\n}")
            s = s[:idx] + "\n" + helper + s[idx:]
            loc.write_text(s, encoding="utf-8")
            print("  patched LocalizeFormat:", folder.name)

    # 3c: generator screen - runtime strings + baked texts
    gen = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "GeneratorController.cs"
    patch(gen,
          '_message.text = $"Generator offline please replace powercells. Amount need {OccupiedSlotsCount()}/5";',
          '_message.text = FcsLocalization.LocalizeFormat("Generator offline please replace powercells. Amount need {0}/5", OccupiedSlotsCount());',
          "GeneratorController offline text")
    patch(gen, '_message.text = "System Activated";',
          '_message.text = FcsLocalization.Localize("System Activated");',
          "GeneratorController activated text")
    patch(gen, '_status.text = "System OK";',
          '_status.text = FcsLocalization.Localize("System OK");',
          "GeneratorController OK text")
    patch(gen,
          """            _machineSound = FModHelpers.CreateCustomLoopingEmitter(gameObject, "water_filter_loop", "event:/sub/base/water_filter_loop");""",
          """            FcsLocalization.LocalizeChildText(generator);
            _machineSound = FModHelpers.CreateCustomLoopingEmitter(gameObject, "water_filter_loop", "event:/sub/base/water_filter_loop");""",
          "GeneratorController baked text")

    # 3d: security screen - baked texts
    sec = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "SecurityScreenController.cs"
    patch(sec,
          """            _buttons = gameObject.GetComponentsInChildren<Button>(true);""",
          """            FcsLocalization.LocalizeChildText(gameObject);
            _buttons = gameObject.GetComponentsInChildren<Button>(true);""",
          "SecurityScreen baked text")
    patch(sec, '_messageBox.Show("File/Directory is Corrupted",FCSMessageButton.OK,null);',
          '_messageBox.Show(FcsLocalization.Localize("File/Directory is Corrupted"),FCSMessageButton.OK,null);',
          "SecurityScreen message")

    # 3e: door hover text
    station = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "AlterraFabricatorStationController.cs"
    patch(station, 'transportDoor.ManualHoverText2 = "No Power.Please check generator";',
          'transportDoor.ManualHoverText2 = FcsLocalization.Localize("No Power.Please check generator");',
          "Station door hover text")

    # ---------------------------------------------------------------- dictionaries + config
    for project in ("FCS_AlterraHub", "FCS_HomeSolutions"):
        for folder in (SRC / project / "language", INJECT / project / "language"):
            folder.mkdir(parents=True, exist_ok=True)
            zh_path = folder / "Chinese (Simplified).json"
            en_path = folder / "English.json"
            zh = json.loads(zh_path.read_text(encoding="utf-8")) if zh_path.exists() else {}
            en = json.loads(en_path.read_text(encoding="utf-8")) if en_path.exists() else {}
            for key, value in ZH.items():
                if key not in zh or zh[key] == key:
                    zh[key] = value
                en[key] = key
            zh_path.write_text(json.dumps(zh, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")
            en_path.write_text(json.dumps(en, ensure_ascii=False, indent=2, sort_keys=True) + "\n", encoding="utf-8")
            print(f"  {project}/{folder.parent.name}: {len(zh)} entries")

    for cfg_dir in (RELEASE / "FCS_AlterraHub" / "Configurations",
                    GAME / "FCS_AlterraHub" / "Configurations"):
        cfg_dir.mkdir(parents=True, exist_ok=True)
        path = cfg_dir / "visual-tuning.json"
        if not path.exists():
            path.write_text(json.dumps(VISUAL_CONFIG, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
            print("  wrote", path)

    print("round 8 patches applied")


if __name__ == "__main__":
    main()
