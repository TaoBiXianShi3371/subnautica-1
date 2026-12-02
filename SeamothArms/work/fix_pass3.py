"""Third fix pass: resolve the remaining nested-type qualifiers and ref->out. Idempotent."""
import re
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
S = ROOT / "src" / "SeamothArms"

def read(rel):
    return (S / rel).read_text(encoding="utf-8")

def write(rel, text):
    (S / rel).write_text(text, encoding="utf-8")

def sub(rel, pairs):
    t = read(rel)
    for old, new in pairs:
        t = t.replace(old, new)
    write(rel, t)

# --- global, unambiguous ---------------------------------------------------------
GLOBAL = [
    ("TextType", "HandReticle.TextType"),
    ("IconType", "HandReticle.IconType"),
    ("Button", "GameInput.Button"),
    ("EmissionModule", "ParticleSystem.EmissionModule"),
    ("ColorData", "SubName.ColorData"),
    ("RenderData", "SubName.RenderData"),
    ("PropertyData", "SubName.PropertyData"),
]
import glob
for f in glob.glob(str(S / "**/*.cs"), recursive=True):
    p = Path(f); t = p.read_text(encoding="utf-8"); changed = False
    for old, new in GLOBAL:
        t2 = re.sub(r"\b" + old + r"\b", new, t)
        if t2 != t:
            t = t2; changed = True
    if changed:
        p.write_text(t, encoding="utf-8")

# --- targeted ---------------------------------------------------------------------
sub("API/SeamothDrillable.cs", [
    ("Drillable.ResourceType val = drillable.resources[i]", "Drillable.ResourceType val = drillable.resources[i]"),
    ("(AnimationType)0", "(uGUI_IconNotifier.AnimationType)0"),
    ("(AnimationDone)null", "(uGUI_IconNotifier.AnimationDone)null"),
])
sub("InternalArmHandlers/InternalTorpedoArmHandler.cs", [
    ("(OnClose)null", "(PDA.OnClose)null"),
])
sub("ModdedArmsHelper/SeamothArmManager.cs", [
    ("new OnEquip(", "new Equipment.OnEquip("),
    ("new OnUnequip(", "new Equipment.OnUnequip("),
    ("new OnToggle(", "new QuickSlots.OnToggle("),
    ("(HandleFunction<bool>)", "(Event<bool>.HandleFunction)"),
])
sub("API/CraftableModdedArm.cs", [
    ("(BackgroundType)6", "(CraftData.BackgroundType)6"),
    ("EntryData val = new EntryData();", "PDAEncyclopedia.EntryData val = new PDAEncyclopedia.EntryData();"),
    ("EntryData val2 = new EntryData();", "PDAScanner.EntryData val2 = new PDAScanner.EntryData();"),
])
sub("API/SpawnableArmFragment.cs", [
    ("(Type)1", "(EntitySlot.Type)1"),
    ("(CellLevel)1", "(LargeWorldEntity.CellLevel)1"),
])
sub("ModdedArmsHelper/ArmsCacheManager.cs", [
    ("ExosuitArmPrefab[] armPrefabs", "Exosuit.ExosuitArmPrefab[] armPrefabs"),
])
sub("API/SeamothGrapplingHook.cs", [
    ("((Joint == nullfixedJoint).connectedBody)", "fixedJoint.connectedBody"),
])
sub("InternalArmHandlers/InternalDrillArmHandler.cs", [
    (", ref val3)", ", out val3)"),
])

# --- ref -> out on TryGetComponent / OnDrill ----------------------------------------
for f in glob.glob(str(S / "**/*.cs"), recursive=True):
    p = Path(f); t = p.read_text(encoding="utf-8")
    t2 = re.sub(r"TryGetComponent<([^>]+)>\(ref ([A-Za-z_]\w*)\)", r"TryGetComponent<\1>(out \2)", t)
    if t2 != t:
        p.write_text(t2, encoding="utf-8")

print("fix_pass3 done")
