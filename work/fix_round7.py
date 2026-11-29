"""Round 7 fixes.

1. Station clipping: the station is a persisted entity in existing saves, so
   fixing CoordinatedSpawn registration cannot change its saved transform.
   The previous self-heal in Awake had two conditions (position distance and
   near-identity rotation) and silently skipped. Replace it with an
   unconditional, configurable placement override applied in Start() (after
   save deserialization), with an external JSON so the user can fine-tune Y
   offset / angles for the current game's terrain.

2. PDA close stutter: Close() calls the synchronous full GC
   MainGameController.PerformGarbageAndAssetCollection() on the same frame as
   the close transition. Remove it (it is only a memory optimisation). The
   upstream DLL has no panel retract animation either - only a FOV sequence
   and the vanilla arm animator - so no animation is added here.
"""
import json
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"
RELEASE = ROOT / "work" / "fcs_release"
GAME = Path(r"D:/game/steam/steamapps/common/Subnautica/BepInEx/plugins")

STATION = (SRC / "FCS_AlterraHub" / "Mods" / "AlterraHubFabricatorBuilding" /
           "Mono" / "AlterraFabricatorStationController.cs")
PDA = SRC / "FCS_AlterraHub" / "Mods" / "FCSPDA" / "Mono" / "FCSPDAController.cs"

OLD_HEAL = '''            // Saves created before the CoordinatedSpawn rotation fix stored the
            // station with identity rotation, which buries part of it in terrain.
            try
            {
                Vector3 authoredPos = new Vector3(82.70f, -316.9f, -1434.7f);
                if (Vector3.Distance(transform.position, authoredPos) < 3f &&
                    Quaternion.Angle(transform.rotation, Quaternion.identity) < 2f)
                {
                    transform.rotation = Quaternion.Euler(348.7f, 326.24f, 43.68f);
                    QuickLogger.Info("[FCS] Restored authored station rotation for existing save");
                }
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station rotation restore failed: " + ex.Message);
            }
'''

HELPER = '''
        /// <summary>
        /// The station is spawned once by CoordinatedSpawns and then persisted
        /// in the save. Fixing registration therefore never repairs an existing
        /// save's transform. Apply the authored placement here (after save data
        /// has been deserialized) and allow an external JSON override so the
        /// station can be lifted/rotated to fit the current game's terrain.
        /// </summary>
        private static void ApplyStationPlacement(Transform target)
        {
            try
            {
                float eulerX = 348.7f, eulerY = 326.24f, eulerZ = 43.68f;
                float yOffset = 0f;
                bool applyRotation = true, applyPosition = false;

                string configPath = System.IO.Path.Combine(Mod.GetModDirectory(), "Configurations",
                    "station-placement.json");
                if (System.IO.File.Exists(configPath))
                {
                    // JObject tolerates the human-readable _readme string key.
                    var cfg = Newtonsoft.Json.Linq.JObject.Parse(System.IO.File.ReadAllText(configPath));
                    System.Func<string, float, float> num = (key, fallback) =>
                    {
                        var token = cfg[key];
                        return token != null && float.TryParse(token.ToString(), out float v) ? v : fallback;
                    };
                    eulerX = num("EulerX", eulerX);
                    eulerY = num("EulerY", eulerY);
                    eulerZ = num("EulerZ", eulerZ);
                    yOffset = num("YOffset", yOffset);
                    applyRotation = num("ApplyRotation", 1f) > 0.5f;
                    applyPosition = num("ApplyPosition", 0f) > 0.5f;
                }

                Vector3 beforePos = target.position;
                Quaternion beforeRot = target.rotation;

                if (applyRotation)
                {
                    target.rotation = Quaternion.Euler(eulerX, eulerY, eulerZ);
                }
                if (applyPosition)
                {
                    target.position = new Vector3(82.70f, -316.9f + yOffset, -1434.7f);
                }
                else if (Mathf.Abs(yOffset) > 0.001f)
                {
                    target.position += Vector3.up * yOffset;
                }

                QuickLogger.Info(string.Format(
                    "[FCS] Station placement: pos {0} -> {1}, rot {2} -> {3} (yOffset={4}, rot={5}, pos={6})",
                    beforePos, target.position, beforeRot.eulerAngles, target.rotation.eulerAngles,
                    yOffset, applyRotation, applyPosition));
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("[FCS] Station placement failed: " + ex.Message);
            }
        }
'''

DEFAULT_CONFIG = {
    "_readme": "AlterraHub 工作站摆放参数。ApplyRotation=1 恢复作者原始倾斜角度；YOffset 可抬高/降低建筑以适配当前地形；ApplyPosition=1 则强制使用 Position 坐标。改完重进游戏生效。",
    "ApplyRotation": 1.0,
    "ApplyPosition": 0.0,
    "EulerX": 348.7,
    "EulerY": 326.24,
    "EulerZ": 43.68,
    "YOffset": 0.0,
    "PositionX": 82.7,
    "PositionY": -316.9,
    "PositionZ": -1434.7,
}


def patch(path, old, new, label):
    s = path.read_text(encoding="utf-8")
    if old not in s:
        print("  MISSING pattern:", label)
        return False
    path.write_text(s.replace(old, new), encoding="utf-8")
    print("  patched", label)
    return True


def main():
    # 1. remove the ineffective Awake heal
    patch(STATION, OLD_HEAL, "", "station heal removed from Awake")

    # 2. insert the helper right before Start()
    s = STATION.read_text(encoding="utf-8")
    if "ApplyStationPlacement" not in s:
        marker = "        private IEnumerator Start()\n        {"
        assert marker in s, "Start() marker missing"
        s = s.replace(marker, HELPER + "\n" + marker)
        STATION.write_text(s, encoding="utf-8")
        print("  patched station placement helper")

    # 3. one-shot call in Start() plus an Update() fallback (Awake may destroy
    #    duplicates before Start runs); idempotent via a baseline position.
    s = STATION.read_text(encoding="utf-8")
    if "TryApplyStationPlacement" not in s:
        s = s.replace("        private bool _isBaseOn;\n",
            "        private bool _isBaseOn;\n"
            "        private bool _placementApplied;\n"
            "        private Vector3 _basePosition;\n"
            "        private bool _basePositionCaptured;\n", 1)
        s = s.replace("""        private void Update()
        {
            lodBias = QualitySettings.lodBias;
        }""",
            """        private void Update()
        {
            lodBias = QualitySettings.lodBias;
            TryApplyStationPlacement();
        }

        private void TryApplyStationPlacement()
        {
            if (_placementApplied) return;
            _placementApplied = true;
            ApplyStationPlacement(transform);
        }""", 1)
        s = s.replace("        private static void ApplyStationPlacement(Transform target)",
                      "        private void ApplyStationPlacement(Transform target)", 1)
        s = s.replace("""                Vector3 beforePos = target.position;
                Quaternion beforeRot = target.rotation;""",
            """                if (!_basePositionCaptured)
                {
                    _basePosition = target.position;
                    _basePositionCaptured = true;
                }
                Vector3 beforePos = target.position;
                Quaternion beforeRot = target.rotation;""", 1)
        s = s.replace("                    target.position += Vector3.up * yOffset;",
                      "                    target.position = _basePosition + Vector3.up * yOffset;", 1)
        marker = "        private IEnumerator Start()\n        {\n#if SUBNAUTICA"
        s = s.replace(marker,
            "        private IEnumerator Start()\n        {\n"
            "            TryApplyStationPlacement();\n#if SUBNAUTICA", 1)
        STATION.write_text(s, encoding="utf-8")
        print("  patched idempotent placement")

    # 4. remove synchronous full GC from PDA Close()
    s = PDA.read_text(encoding="utf-8")
    gc_old = """#if SUBNAUTICA_STABLE
            MainGameController.Instance.PerformGarbageAndAssetCollection();
#else
            MainGameController.Instance.PerformIncrementalGarbageCollection();
#endif
"""
    gc_new = """            // Synchronous full GC here stalls the PDA close transition on
            // current game builds. It is only a memory optimisation, so skip it.
"""
    patch(PDA, gc_old, gc_new, "PDA close GC removed")

    # 5. write the placement config into release staging + installed plugin
    for cfg_dir in (RELEASE / "FCS_AlterraHub" / "Configurations",
                    GAME / "FCS_AlterraHub" / "Configurations"):
        cfg_dir.mkdir(parents=True, exist_ok=True)
        path = cfg_dir / "station-placement.json"
        if not path.exists():
            path.write_text(json.dumps(DEFAULT_CONFIG, ensure_ascii=False, indent=2) + "\n",
                            encoding="utf-8")
            print("  wrote", path)

    print("round 7 patches applied")


if __name__ == "__main__":
    main()
