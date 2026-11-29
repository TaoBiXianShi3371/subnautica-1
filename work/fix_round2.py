"""Round-2 fixes from the first in-game log: resilient Harmony application,
Home initialization, glass material null-safety and FCS PDA creation diagnostics.
"""
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
SRC = ROOT / "src"
INJECT = ROOT / "work" / "inject"

HUB_HARMONY_OLD = '''            Harmony harmony;
            try
            {
                harmony = Harmony.CreateAndPatchAll(Assembly.GetExecutingAssembly(), "com.alterrahub.fcstudios");
            }
            catch (Exception ex)
            {
                QuickLogger.Error("Some Harmony patches could not be applied", ex);
                harmony = new Harmony("com.alterrahub.fcstudios");
            }'''
HUB_HARMONY_NEW = '''            Harmony harmony = FcsPatching.PatchAllSafely(
                Assembly.GetExecutingAssembly(), "com.alterrahub.fcstudios");'''

HOME_HARMONY_OLD = '''            var harmony = new Harmony("com.homesolutions.fstudios"); 
            try { try { harmony.PatchAll(Assembly.GetExecutingAssembly()); }
            catch (Exception ex) { QuickLogger.Error("Some Harmony patches could not be applied", ex); } }
            catch (Exception ex) { QuickLogger.Error("Some Harmony patches could not be applied", ex); }
            
            PatchToolTipFactory(harmony);'''
HOME_HARMONY_NEW = '''            var harmony = FcsPatching.PatchAllSafely(
                Assembly.GetExecutingAssembly(), "com.homesolutions.fstudios");
            try { PatchToolTipFactory(harmony); }
            catch (Exception ex) { QuickLogger.Warning("TooltipFactory patch skipped", ex); }'''

PDA_OLD = '''            if (Input.GetKeyDown(QPatch.Configuration.FCSPDAKeyCode) || ForceOpenPDA && !__instance.GetPDA().isOpen)
            {
                if (!FCSPDA.IsOpen)'''
PDA_NEW = '''            if (FCSPDA == null)
            {
                if ((Input.GetKeyDown(QPatch.Configuration.FCSPDAKeyCode) || ForceOpenPDA) && !_pdaMissingLogged)
                {
                    _pdaMissingLogged = true;
                    QuickLogger.Error("FCS PDA controller is not ready; F2 ignored");
                }
            }
            else if (Input.GetKeyDown(QPatch.Configuration.FCSPDAKeyCode) || ForceOpenPDA && !__instance.GetPDA().isOpen)
            {
                if (!FCSPDA.IsOpen)'''

CREATE_OLD = '''#if SUBNAUTICA
            yield return new WaitUntil(() => FcsLegacy.Get(player, "pdaSpawn").spawnedObj != null);
#else
            yield return new WaitUntil(() => player.pda.prefabScreen != null);
#endif

            QuickLogger.Debug("Creating FCS PDA");

#if SUBNAUTICA
            defPDA = FcsLegacy.Get(player, "pdaSpawn").spawnedObj;
#else
            defPDA = player.pda.prefabScreen;
#endif

            var pda = GameObject.Instantiate(AlterraHub.FcsPDAPrefab, default, default, true);'''
CREATE_NEW = '''#if SUBNAUTICA
            dynamic spawn = FcsLegacy.Get(player, "pdaSpawn");
            GameObject spawned = (spawn is FcsLegacy.FcsMissing)
                ? null : (FcsLegacy.Get(spawn, "spawnedObj") as GameObject);
            if (spawned == null)
                QuickLogger.Warning("Player.pdaSpawn unavailable; FCS PDA screen falls back to null");
            yield return null;
#else
            yield return new WaitUntil(() => player.pda.prefabScreen != null);
#endif

            QuickLogger.Debug("Creating FCS PDA");

#if SUBNAUTICA
            defPDA = spawned;
#else
            defPDA = player.pda.prefabScreen;
#endif

            if (AlterraHub.FcsPDAPrefab == null)
            {
                QuickLogger.Error("FCS PDA prefab missing from the asset bundle; FCS PDA disabled");
                yield break;
            }
            var pda = GameObject.Instantiate(AlterraHub.FcsPDAPrefab, default, default, true);'''


def replace(path, old, new, label):
    text = path.read_text(encoding="utf-8", errors="replace")
    if old in text:
        path.write_text(text.replace(old, new), encoding="utf-8")
        print("  patched", label)
    elif new in text:
        print("  already patched", label)
    else:
        print("  NOT FOUND", label, "in", path.name)


def main():
    compat = INJECT / "FCS_AlterraHub" / "Compat" / "FcsPatching.cs"
    target = SRC / "FCS_AlterraHub" / "Compat" / "FcsPatching.cs"
    shutil.copy2(compat, target)

    replace(SRC / "FCS_AlterraHub" / "QPatch.cs", HUB_HARMONY_OLD, HUB_HARMONY_NEW, "Hub Harmony")
    replace(SRC / "FCS_HomeSolutions" / "QPatch.cs", HOME_HARMONY_OLD, HOME_HARMONY_NEW, "Home Harmony")

    player = SRC / "FCS_AlterraHub" / "Patches" / "PlayerPatch.cs"
    text = player.read_text(encoding="utf-8", errors="replace")
    if "_pdaMissingLogged" not in text:
        text = text.replace("        private static float _time;",
                            "        private static float _time;\n        private static bool _pdaMissingLogged;")
        player.write_text(text, encoding="utf-8")
        print("  patched PlayerPatch field")
    replace(player, PDA_OLD, PDA_NEW, "F2 null guard")
    replace(player, CREATE_OLD, CREATE_NEW, "CreateFcsPda fallback")

    material = SRC / "FCS_AlterraHub" / "Helpers" / "MaterialHelpers.cs"
    text = material.read_text(encoding="utf-8", errors="replace")
    old = '''                var prefab = Resources.Load<GameObject>(filepath);

                QuickLogger.Debug("In GetIngameObjects");'''
    new = '''                var prefab = Resources.Load<GameObject>(filepath);
                if (prefab == null)
                {
                    QuickLogger.Warning("Aquarium prefab not loadable; glass material skipped");
                    return;
                }

                QuickLogger.Debug("In GetIngameObjects");'''
    if old in text:
        text = text.replace(old, new)
        print("  patched MaterialHelpers prefab guard")
    text = text.replace(
        'var bubbles = prefab.FindChild("Bubbles").FindChild("xBubbles").FindChild("xLateralBubbles");',
        'var bubbles = prefab.FindChild("Bubbles")?.FindChild("xBubbles")?.FindChild("xLateralBubbles");')
    material.write_text(text, encoding="utf-8")
    print("  patched MaterialHelpers bubble chain")


if __name__ == "__main__":
    main()
