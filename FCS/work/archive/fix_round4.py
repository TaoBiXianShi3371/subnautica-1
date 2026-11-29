"""Round 4: finish FCS PDA initialization so F2 actually shows the panel.

- EncyclopediaTabController: remove dynamic from the encyclopedia registration path.
- CreateFcsPda: resolve the PDA screen object via Player.GetPDA(), and always
  run the final positioning even if one initialization step fails.
- FCSPDAController: null-safe / non-dynamic open path plus diagnostics.
"""
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS/FCS/src/FCS_AlterraHub")


def patch(path, pairs, label):
    p = ROOT / path
    text = p.read_text(encoding="utf-8", errors="replace")
    changed = 0
    for old, new in pairs:
        if old in text:
            text = text.replace(old, new)
            changed += 1
        elif new in text:
            pass
        else:
            print("  NOT FOUND in", label, ":", old[:70])
    p.write_text(text, encoding="utf-8")
    print("  patched", label, f"({changed} replacements)")


def main():
    patch("Mods/FCSPDA/Mono/ScreenItems/EncyclopediaTabController.cs", [
        ('private Dictionary<string, PDAEncyclopedia.EntryData> _pdaEntrees => FcsLegacy.Get(typeof(PDAEncyclopedia), "mapping");',
         'private Dictionary<string, PDAEncyclopedia.EntryData> _pdaEntrees =>\n'
         '            FcsLegacy.GetAs<Dictionary<string, PDAEncyclopedia.EntryData>>(typeof(PDAEncyclopedia), "mapping")\n'
         '            ?? new Dictionary<string, PDAEncyclopedia.EntryData>();'),
        ('FcsLegacy.Get(typeof(PDAEncyclopedia), "entries").Add(key, entry);',
         'var entries = FcsLegacy.GetAs<System.Collections.IDictionary>(typeof(PDAEncyclopedia), "entries");\n'
         '            if (entries != null) entries.Add(key, entry);'),
        ('if (entryData == null || FcsLegacy.Get(entryData, "timeCapsule")) return null;',
         'if (entryData == null || FcsLegacy.GetAs<bool>(entryData, "timeCapsule")) return null;'),
        ('CraftNode parent = FcsLegacy.Invoke(typeof(PDAEncyclopedia), "GetParent", entryData, true);\n            if (parent[entryData.key] is not null) return null;',
         'CraftNode parent = FcsLegacy.InvokeTyped<CraftNode>(typeof(PDAEncyclopedia), "GetParent", entryData, true);\n'
         '            if (parent == null || parent[entryData.key] is not null) return null;'),
        ('FcsLegacy.Invoke(typeof(PDAEncyclopedia), "NotifyAdd", craftNode, verbose);',
         'FcsLegacy.InvokeRaw(typeof(PDAEncyclopedia), "NotifyAdd", craftNode, verbose);'),
    ], "EncyclopediaTabController")

    patch("Patches/PlayerPatch.cs", [
        ('''            if (spawned == null)
                QuickLogger.Warning("Player.pdaSpawn unavailable; FCS PDA screen falls back to null");
            yield return null;''',
         '''            for (int i = 0; i < 90 && spawned == null; i++)
            {
                var pdaComponent = player.GetPDA();
                if (pdaComponent != null) spawned = pdaComponent.gameObject;
                else yield return null;
            }
            if (spawned == null)
                QuickLogger.Warning("Player PDA object unavailable; FCS PDA cannot be positioned");'''),
        ('''            FCSPDA = controller;
            controller.PDAObj = defPDA;
            controller.SetInstance();
            controller.LoadFromSave(Mod.GetAlterraHubSaveData());
            AddUnlockedEncyclopediaEntries(FCSAlterraHubService.InternalAPI.EncyclopediaEntries);
            pda.SetActive(false);
            QuickLogger.Info("FCS PDA Created");
            MoveFcsPdaIntoPosition(FCSPDA.gameObject);''',
         '''            FCSPDA = controller;
            controller.PDAObj = defPDA;
            try
            {
                controller.SetInstance();
                controller.LoadFromSave(Mod.GetAlterraHubSaveData());
                AddUnlockedEncyclopediaEntries(FCSAlterraHubService.InternalAPI.EncyclopediaEntries);
            }
            catch (Exception ex)
            {
                QuickLogger.Warning("FCS PDA initialization partially failed: " + ex.Message);
            }
            pda.SetActive(false);
            QuickLogger.Info("FCS PDA Created");
            MoveFcsPdaIntoPosition(FCSPDA.gameObject);'''),
    ], "CreateFcsPda")

    patch("Mods/FCSPDA/Mono/FCSPDAController.cs", [
        ('if (FcsLegacy.Get(HandReticle.main, "hideCount") > 1)',
         'if (FcsLegacy.GetAs<int>(HandReticle.main, "hideCount") > 1)'),
        ('while (FcsLegacy.Get(HandReticle.main, "hideCount") > 1)',
         'while (FcsLegacy.GetAs<int>(HandReticle.main, "hideCount") > 1)'),
        ('SafeAnimator.SetBool(FcsLegacy.Get(Player.main.armsController, "animator"), "using_pda", true);',
         'SafeAnimator.SetBool(FcsLegacy.GetAs<Animator>(Player.main.armsController, "animator"), "using_pda", true);'),
        ('''            _pda.ui.soundQueue.PlayImmediately(_pda.ui.soundOpen);
            if (FcsLegacy.Get(_pda, "screen").activeSelf)
            {
                FcsLegacy.Get(_pda, "screen").SetActive(false);
            }''',
         '''            if (_pda != null && _pda.ui != null)
                _pda.ui.soundQueue.PlayImmediately(_pda.ui.soundOpen);
            var gameScreen = _pda != null ? FcsLegacy.GetAs<GameObject>(_pda, "screen") : null;
            if (gameScreen != null && gameScreen.activeSelf)
                gameScreen.SetActive(false);
            QuickLogger.Info($"FCS PDA opened: screen={_screen != null}, canvas={_canvas != null}, pda={_pda != null}, pos={transform.position}");'''),
        ('''                PdaCanvas = FcsLegacy.Get(FcsLegacy.Get(PDAObj?.GetComponent<PDA>(), "screen"), "gameObject")?.GetComponent<Canvas>();
#else
#endif
                Player main = Player.main;
                _pda = main.GetPDA();
            }

            foreach (MeshRenderer meshRenderer in _pda.gameObject.GetComponentsInChildren<MeshRenderer>())
            {
                _pdaMeshes.Add(meshRenderer);
            }''',
         '''                var pdaComponent = PDAObj != null ? PDAObj.GetComponent<PDA>() : null;
                var screenObject = pdaComponent != null ? FcsLegacy.GetAs<GameObject>(pdaComponent, "screen") : null;
                PdaCanvas = screenObject != null ? screenObject.GetComponent<Canvas>() : null;
#else
#endif
                Player main = Player.main;
                _pda = main != null ? main.GetPDA() : null;
            }

            if (_pda == null) return;
            foreach (MeshRenderer meshRenderer in _pda.gameObject.GetComponentsInChildren<MeshRenderer>())
            {
                _pdaMeshes.Add(meshRenderer);
            }'''),
    ], "FCSPDAController")


if __name__ == "__main__":
    main()
