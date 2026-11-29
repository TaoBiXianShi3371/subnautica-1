"""Last Home Solutions compatibility fixes (API removals and dynamic edge cases)."""
import re
from pathlib import Path

ROOT = Path(r"D:/CODE/deepseek workspace/subnautica/FCS/FCS/src/FCS_HomeSolutions")


def edit(rel, fn):
    p = ROOT / rel
    if not p.exists():
        print("  MISSING", rel)
        return
    text = p.read_text(encoding="utf-8", errors="replace")
    updated = fn(text)
    if updated != text:
        p.write_text(updated, encoding="utf-8")
        print("  patched", rel)


def main():
    edit("Configuration/Mod.cs", lambda s: s.replace("ModCraftTreeRoot", "object"))

    def builder_patches(s):
        s = s.replace("Builder.constructableTechType",
                      'FcsLegacy.Get(typeof(Builder), "constructableTechType")')
        s = s.replace("allowedDeconstructable.recipe",
                      'FcsLegacy.Get(allowedDeconstructable, "recipe")')
        s = s.replace("deconstructables[0].recipe",
                      'FcsLegacy.Get(deconstructables[0], "recipe")')
        s = s.replace("c?.gameObject?.GetComponentInParent<BaseDeconstructable>()?.recipe",
                      'FcsLegacy.Get(c?.gameObject?.GetComponentInParent<BaseDeconstructable>(), "recipe")')
        return s
    edit("Patches/Builder_Patches.cs", builder_patches)

    def async_prefabs(s):
        return re.sub(
            r"yield return CraftData\.GetPrefabForTechTypeAsync\((TechType\.\w+), false, task\);",
            r"var prefabTask = CraftData.GetPrefabForTechTypeAsync(\1, false); "
            r"yield return prefabTask; task.Set(prefabTask.GetResult());", s)

    for rel in ("Mods/BunkBed/Buildable/CrewBunkBedPatcher.cs",
                "Mods/Sofas/Buildable/Sofa1.cs",
                "Mods/Sofas/Buildable/SofaBase.cs"):
        p = ROOT / rel
        if p.exists():
            edit(rel, async_prefabs)

    def jukebox(s):
        return re.sub(r'(?<!["\w])_audio\b', 'FcsLegacy.Get(this, "_audio")', s)
    edit("Recovered/FCS_HomeSolutions.Mods.JukeBox.Mono/JukeBoxSubwooferController.cs", jukebox)

    def open_pda(s):
        return re.sub(r"\bpda\.Open\((.*?),\s*4f\);", r"pda.Open(\1);", s)

    for rel in ("Mods/FireExtinguisherRefueler/Mono/FireExtinguisherRefuelerController.cs",
                "Mods/MiniFountainFilter/Mono/MFFStorageManager.cs"):
        p = ROOT / rel
        if not p.exists():
            matches = list(ROOT.rglob(Path(rel).name))
            if matches:
                rel = str(matches[0].relative_to(ROOT))
        edit(rel, open_pda)

    def cooker_controller(s):
        return s.replace(
            'if (FcsLegacy.Invoke(typeof(CraftData), "GetCraftTime", _pendingItem.ReturnItem, out var duration))',
            'float duration = 2.7f;\n            if (FcsLegacy.Invoke(typeof(CraftData), "GetCraftTime", _pendingItem.ReturnItem, duration))')
    for p in ROOT.rglob("CookerController.cs"):
        edit(str(p.relative_to(ROOT)), cooker_controller)

    def cooker(s):
        old = '''            if (
#if SUBNAUTICA
                FcsLegacy.Get(typeof(CraftData), "GetCraftTime")
#else
                TechData.GetCraftTime
#endif

                    (_cookingQueue.Peek().CookedTechType, out var duration))'''
        new = '''            float duration = 2.7f;
            if (FcsLegacy.Invoke(typeof(CraftData), "GetCraftTime", _cookingQueue.Peek().CookedTechType, duration))'''
        return s.replace(old, new)
    for p in ROOT.rglob("Cooker.cs"):
        edit(str(p.relative_to(ROOT)), cooker)

    def recycler(s):
        old = '''                GameObject battery = component
#if SUBNAUTICA
                        .GetBattery();
#else
                        .GetBatteryGameObject();
#endif'''
        return s.replace(old, '                GameObject battery = FcsLegacy.Invoke(component, "GetBattery") as GameObject;')
    for p in ROOT.rglob("Recycler.cs"):
        edit(str(p.relative_to(ROOT)), recycler)

    def peeper(s):
        s = s.replace('FcsLegacy.Get(uGUI, "isLoading")', 'FcsLegacy.Get(typeof(uGUI), "isLoading")')
        s = s.replace('''            AudioTrack.set3DAttributes(ref pos, ref zero
#if SUBNAUTICA_STABLE
                , ref zero
#endif
            );''', '            AudioTrack.set3DAttributes(ref pos, ref zero);')
        s = s.replace('''                Subtitles
#if SUBNAUTICA
                    .main
#endif
                    .Add(clip.Message, null);''', '                Subtitles.Add(clip.Message, null);')
        return s
    edit("Mods/PeeperLoungeBar/Mono/PeeperLoungeBarController.cs", peeper)

    def stove(s):
        s = s.replace('''if (StorageSystem.container != null && (StorageSystem.container.allowedTech == null || !FcsLegacy.Get(StorageSystem.container, "allowedTech").Any()))''',
                      'if (StorageSystem.container != null)')
        return s
    for p in ROOT.rglob("StoveController.cs"):
        edit(str(p.relative_to(ROOT)), stove)

    def led(s):
        return re.sub(r"^\s*data\.HandHoverPDAHelperEx\([^;]*\);",
                      "                        // FCS: legacy tooltip helper disabled for dynamic[] data", s, flags=re.M)
    for p in ROOT.rglob("LedLightController.cs"):
        edit(str(p.relative_to(ROOT)), led)


if __name__ == "__main__":
    main()
