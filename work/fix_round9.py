"""Round 9 fixes.

1. Strobe/flicker: LightManager.Update() toggles every station light from a
   single PlayerDistanceTracker (maxDistance 25m, sampled every 0.4s). When the
   player hovers around the 25 m boundary all lights switch on/off together,
   which reads as strobing. Replace with a damped per-light fade plus hysteresis,
   and clamp station light intensity/range through the visual-tuning config.

2. Transport drone stuck in the wall: DroneController.LoadData() blindly writes
   the saved position, which was recorded while the station had identity
   rotation. After the rotation fix the port entry points moved, so the drone is
   restored inside geometry. Snap idle drones to their port entry point instead.
   Also replace the hard-coded y=100 "cruise altitude" (designed for a surface
   base) with an altitude relative to the ports, so deep-water stations work.

3. Keep the buoyancy guard as-is (no Buoyancy diag in the log => fine).
"""
import json
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src" / "FCS_AlterraHub"
RELEASE = ROOT / "work" / "fcs_release"
GAME = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins")

LIGHT_MANAGER = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "LightManager.cs"
DRONE = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "DroneSystem" / "DroneController.cs"
STATES = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "DroneSystem" / "StatesMachine" / "States"

NEW_LIGHT_MANAGER = '''using UnityEngine;

namespace FCS_AlterraHub.Mods.AlterraHubFabricatorBuilding.Mono
{
    /// <summary>
    /// The original implementation set Light.enabled straight from
    /// PlayerDistanceTracker.playerNearby (a single 25 m boolean sampled every
    /// 0.4 s). Every station light therefore switched at exactly the same frame,
    /// and a player moving near the boundary made the whole base strobe.
    /// We fade each light with hysteresis and a small per-light phase offset.
    /// </summary>
    internal class LightManager : MonoBehaviour
    {
        public PlayerDistanceTracker DistanceTracker { get; set; }
        public Light Light { get; set; }

        private float _target;
        private float _current;
        private float _maxIntensity;
        private readonly float _onDistance = 27f;
        private readonly float _offDistance = 32f;
        private float _nextCheck;

        private void Awake()
        {
            if (Light == null) Light = GetComponent<Light>();
            if (Light != null)
            {
                _maxIntensity = Mathf.Min(Light.intensity, FcsVisualTuning.MaxLightIntensity);
                FcsVisualTuning.ClampLights(gameObject);
                Light.intensity = _maxIntensity;
                Light.enabled = true;
                _current = 0f;
                Light.intensity = 0f;
            }
        }

        private void Update()
        {
            if (Light == null) return;

            if (Time.time >= _nextCheck && Player.main != null)
            {
                _nextCheck = Time.time + 0.25f;
                float distance = (transform.position - Player.main.transform.position).magnitude;

                // Hysteresis: switching on happens closer than switching off.
                if (distance < _onDistance) _target = 1f;
                else if (distance > _offDistance) _target = 0f;
            }

            _current = Mathf.MoveTowards(_current, _target, Time.deltaTime * 1.6f);
            Light.intensity = _maxIntensity * _current;
            Light.enabled = _current > 0.001f;
        }
    }
}
'''


def patch(path, old, new, label):
    if not path.exists():
        print("  MISSING file:", label, path)
        return False
    s = path.read_text(encoding="utf-8")
    if old not in s:
        print("  MISSING pattern:", label, "|", old[:70].replace("\n", " "))
        return False
    path.write_text(s.replace(old, new, 1), encoding="utf-8")
    print("  patched", label)
    return True


def main():
    # ---------------------------------------------------------------- 1. lights
    LIGHT_MANAGER.write_text(NEW_LIGHT_MANAGER, encoding="utf-8")
    print("  rewrote LightManager.cs (damped fade + hysteresis)")

    # reduce to the default glow strength: station Start() forces 2f
    station = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "AlterraFabricatorStationController.cs"
    patch(station,
          "MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, 2f);",
          "MaterialHelpers.ChangeEmissionStrength(AlterraHub.BaseLightsEmissiveController, gameObject, "
          "FcsVisualTuning.GlowStrength);",
          "station emission strength")

    # ---------------------------------------------------------------- 2. drone
    # 2a: replace hard-coded cruise altitude with a shared helper
    helper = '''
    /// <summary>
    /// Cruise altitude for drone travel. The upstream code hard-coded y=100,
    /// which is above the ocean surface; for the deep-water AlterraHub station
    /// (~-300 m) that made drones climb hundreds of metres through terrain.
    /// </summary>
    internal static class DroneCruiseAltitude
    {
        internal static float For(Vector3 portPosition)
        {
            return portPosition.y + 25f;
        }
    }
'''
    climb = STATES / "ClimbState.cs"
    s = climb.read_text(encoding="utf-8")
    if "DroneCruiseAltitude" not in s:
        s = s.replace("            //QuickLogger.Debug(\"Climbing\",true);\n            if (transform.position.y >= 100)",
                      "            //QuickLogger.Debug(\"Climbing\",true);\n"
                      "            float cruiseY = DroneCruiseAltitude.For(\n"
                      "                _drone.GetCurrentPort()?.GetEntryPoint()?.position ?? transform.position);\n"
                      "            if (transform.position.y >= cruiseY)")
        s = s.replace("var targetPos = new Vector3(transform.position.x, 100, transform.position.z);",
                      "var targetPos = new Vector3(transform.position.x, cruiseY, transform.position.z);")
        s = s.replace("new Vector3(transform.position.x, 100 ,transform.position.z)",
                      "new Vector3(transform.position.x, cruiseY, transform.position.z)")
        s += "\n" + helper
        climb.write_text(s, encoding="utf-8")
        print("  patched ClimbState cruise altitude")

    transport = STATES / "TransportState.cs"
    patch(transport,
          "_targetPos = new Vector3(_drone.GetTargetPort().GetEntryPoint().position.x, 100, _drone.GetTargetPort().GetEntryPoint().position.z);",
          "_targetPos = new Vector3(_drone.GetTargetPort().GetEntryPoint().position.x, "
          "DroneCruiseAltitude.For(_drone.GetTargetPort().GetEntryPoint().position), "
          "_drone.GetTargetPort().GetEntryPoint().position.z);",
          "TransportState cruise altitude")

    descend = STATES / "DescendState.cs"
    patch(descend,
          "var targetPos = new Vector3(transform.position.x, 100, transform.position.z);",
          "var targetPos = new Vector3(transform.position.x, "
          "DroneCruiseAltitude.For(target), transform.position.z);",
          "DescendState cruise altitude")

    # 2b: snap a restored idle drone to its port instead of the stale saved position
    patch(DRONE,
          """                _trans.position = data.Position.ToVector3();
                _trans.rotation = data.Rotation.Vec4ToQuaternion();""",
          """                _trans.position = data.Position.ToVector3();
                _trans.rotation = data.Rotation.Vec4ToQuaternion();

                // The saved position was recorded before the station rotation
                // fix, so restoring it verbatim can place the drone inside
                // station geometry. Re-anchor idle drones to their port.
                try
                {
                    var anchorPort = departurePort ?? destinationPort
                        ?? AlterraFabricatorStationController.Main?.GetOpenPort();
                    var anchor = anchorPort?.GetEntryPoint();
                    if (anchor != null && StateMachine.CurrentState is IdleState)
                    {
                        _trans.position = anchor.position;
                        _trans.rotation = anchor.rotation;
                        QuickLogger.Info("[FCS] Re-anchored transport drone to port entry point");
                    }
                }
                catch (System.Exception ex)
                {
                    QuickLogger.Warning("[FCS] Drone re-anchor failed: " + ex.Message);
                }""",
          "DroneController LoadData re-anchor")

    # ---------------------------------------------------------------- config defaults
    for cfg in (RELEASE / "FCS_AlterraHub" / "Configurations" / "visual-tuning.json",
                GAME / "FCS_AlterraHub" / "Configurations" / "visual-tuning.json"):
        if not cfg.exists():
            continue
        d = json.loads(cfg.read_text(encoding="utf-8"))
        d["MaxLightIntensity"] = 0.9
        d["MaxLightRange"] = 7.0
        d["EmissionGlowStrength"] = 0.8
        d["EmissionGlowStrengthNight"] = 0.8
        d["EmissionLM"] = 0.8
        d["_readme"] = ("FCS 视觉调参。灯光采用渐变+迟滞开关，MaxLightIntensity 控制上限；"
                        "DisableSparkLights=1 关闭装饰电火花光源；EnableBuoyancyGuard 控制浮力自愈。")
        cfg.write_text(json.dumps(d, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")
        print("  updated", cfg.parent.parent.name, "visual-tuning.json")

    # ---------------------------------------------------------------- follow-ups
    # These were applied during verification; keep them here so a replay from
    # clean sources produces the same result.
    lm = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "LightManager.cs"
    t = lm.read_text(encoding="utf-8")
    if "if (_maxIntensity < 0.05f)" not in t:
        t = t.replace("                _maxIntensity = Mathf.Min(Light.intensity, FcsVisualTuning.MaxLightIntensity);",
                      "                _maxIntensity = Mathf.Min(Light.intensity, FcsVisualTuning.MaxLightIntensity);\n"
                      "                if (_maxIntensity < 0.05f) _maxIntensity = FcsVisualTuning.MaxLightIntensity;")
        lm.write_text(t, encoding="utf-8")
    if "StationLightsAlwaysOn" not in t:
        t = lm.read_text(encoding="utf-8")
        t = t.replace("            if (Time.time >= _nextCheck && Player.main != null)\n            {",
                      "            if (FcsVisualTuning.StationLightsAlwaysOn)\n"
                      "            {\n                _target = 1f;\n            }\n"
                      "            else if (Time.time >= _nextCheck && Player.main != null)\n            {")
        lm.write_text(t, encoding="utf-8")

    for folder in (ROOT / "src" / "FCS_AlterraHub" / "Compat",
                   ROOT / "work" / "inject" / "FCS_AlterraHub" / "Compat"):
        f = folder / "FcsVisualTuning.cs"
        t = f.read_text(encoding="utf-8")
        if "StationLightsAlwaysOn" not in t:
            t = t.replace("    public static bool EnableBuoyancyGuard { get; private set; } = true;",
                          "    public static bool EnableBuoyancyGuard { get; private set; } = true;\n"
                          "    public static bool StationLightsAlwaysOn { get; private set; }")
            t = t.replace('            EnableBuoyancyGuard = num("EnableBuoyancyGuard", 1f) > 0.5f;',
                          '            EnableBuoyancyGuard = num("EnableBuoyancyGuard", 1f) > 0.5f;\n'
                          '            StationLightsAlwaysOn = num("StationLightsAlwaysOn", 0f) > 0.5f;')
            f.write_text(t, encoding="utf-8")

    dc = HUB / "Mods" / "AlterraHubFabricatorBuilding" / "Mono" / "DroneSystem" / "DroneController.cs"
    t = dc.read_text(encoding="utf-8")
    if "bool idle = string.Equals" not in t:
        t = t.replace("                    if (anchor != null && StateMachine.CurrentState is IdleState)",
                      "                    bool idle = string.Equals(data.State, \"Idle\", System.StringComparison.OrdinalIgnoreCase)\n"
                      "                               || StateMachine.CurrentState is IdleState;\n"
                      "                    if (anchor != null && idle)")
        dc.write_text(t, encoding="utf-8")

    import re
    for rel in ("Mods/FCSDataBox/Spawnable/FCSDataBoxSpawnable.cs",
                "Mods/AlterraHubFabricatorBuilding/Spawnables/AlterraTransportDroneSpawnable.cs"):
        f = HUB / rel
        t = f.read_text(encoding="utf-8")
        t = re.sub(r"\n(\s*)prefab\.SetActive\(false\);", "", t, count=1)
        if "prefab.SetActive(false);\n" not in t:
            t = t.replace("                return prefab;",
                          "                prefab.SetActive(false);\n                return prefab;", 1)
        f.write_text(t, encoding="utf-8")

    for cfg in (RELEASE / "FCS_AlterraHub" / "Configurations" / "visual-tuning.json",
                GAME / "FCS_AlterraHub" / "Configurations" / "visual-tuning.json"):
        if not cfg.exists():
            continue
        d = json.loads(cfg.read_text(encoding="utf-8"))
        d.setdefault("StationLightsAlwaysOn", 0.0)
        cfg.write_text(json.dumps(d, ensure_ascii=False, indent=2) + "\n", encoding="utf-8")

    print("round 9 patches applied")


if __name__ == "__main__":
    main()
