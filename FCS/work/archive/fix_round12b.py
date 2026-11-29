"""Round 12 follow-up hardening.

- The "_glass" marker object frequently has no Renderer of its own (the mesh
  lives on a child), so the previous fix silently skipped the whole window.
- World-sign matching was too broad and could decorate generator geometry.
"""
import shutil
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS")
HUB = ROOT / "src/FCS_AlterraHub"
COMPAT = HUB / "Compat"
INJECT = ROOT / "work/inject/FCS_AlterraHub/Compat"
MH = HUB / "Helpers/MaterialHelpers.cs"


def patch(path, old, new, label):
    text = path.read_text(encoding="utf-8")
    if new.strip() in text:
        print("  already applied:", label)
        return
    if old not in text:
        print("  PATTERN MISS:", label)
        return
    path.write_text(text.replace(old, new, 1), encoding="utf-8")
    print("  patched:", label)


def glass():
    old = """                    var render = model.GetComponent<Renderer>();

                    if(render == null) continue;"""
    new = """                    // The glass mesh is often a CHILD of the "_glass" marker
                    // object. Querying only the marker's own Renderer used to
                    // skip the entire window on current game builds, leaving
                    // the opaque bundle panel visible.
                    var glassRenderers = model.GetComponentsInChildren<Renderer>(true);
                    if (glassRenderers == null || glassRenderers.Length == 0) continue;
                    var render = glassRenderers[0];
                    ReportGlassMode(FcsVisualTuning.GlassMode, glassRenderers.Length);"""
    patch(MH, old, new, "glass: include child renderers")

    old2 = """        /// <summary>
        /// Build a soft, see-through glass material."""
    new2 = """        private static bool _glassModeReported;

        private static void ReportGlassMode(int mode, int rendererCount)
        {
            if (_glassModeReported) return;
            _glassModeReported = true;
            QuickLogger.Info("[FCS] Glass mode " + mode + " applied to "
                + rendererCount + " renderer(s) on the first glass object");
        }

        /// <summary>
        /// Build a soft, see-through glass material."""
    patch(MH, old2, new2, "glass: one-shot diagnostic")

    old3 = 'QuickLogger.Warning("Aquarium glass template unavailable; keeping original bundle glass");'
    new3 = 'QuickLogger.Warning("Aquarium glass template unavailable; using configured glass fallback");'
    patch(MH, old3, new3, "glass: accurate warning text")


def signs():
    old = """        string all = (name + " " + mat + " " + tex).ToUpperInvariant();
        if (all.Contains("STAFF") || all.Contains("LOUNGE")) return SignWords[0];
        if (all.Contains("GENERATOR")) return SignWords[1];
        if (all.Contains("FABRICATOR") && all.Contains("ROOM")) return SignWords[2];
        return null;"""
    new = """        string all = (name + " " + mat + " " + tex).ToUpperInvariant();
        // Only treat an object as a caption plate when it is explicitly a
        // sign/label or carries a baked sign texture. Generator machinery and
        // room modules must never be decorated with a floating caption.
        bool isSign = all.Contains("SIGN") || all.Contains("LABEL")
                   || all.Contains("DOORPLATE") || all.Contains(".JPEG")
                   || all.Contains(".PNG");
        if (!isSign) return null;
        if (all.Contains("STAFF") || all.Contains("LOUNGE")) return SignWords[0];
        if (all.Contains("GENERATOR")) return SignWords[1];
        if (all.Contains("FABRICATOR")) return SignWords[2];
        return null;"""
    for folder in (COMPAT, INJECT):
        f = folder / "FcsWorldSigns.cs"
        if f.exists():
            patch(f, old, new, "FcsWorldSigns narrow match in " + folder.parent.name)

    # Keep round12's embedded source in sync for a clean replay.
    r12 = ROOT / "work/fix_round12.py"
    text = r12.read_text(encoding="utf-8")
    if old in text:
        r12.write_text(text.replace(old, new, 1), encoding="utf-8")
        print("  patched: fix_round12.py embedded sign source")


def main():
    glass()
    signs()
    for name in ("FcsWorldSigns.cs", "FcsLocalization.cs", "FcsVisualTuning.cs"):
        s = COMPAT / name
        if s.exists():
            shutil.copy2(s, INJECT / name)
    print("round 12b hardening applied")


if __name__ == "__main__":
    main()
