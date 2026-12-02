"""Second fix pass for the merged SeamothArms mod: aliases, ILSpy cast mangling, removed-Utils shims,
publicized fields and the [SetsRequiredMembers] chain. Idempotent.
"""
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

# --- 1. Object / Random aliases -------------------------------------------------------
import glob
for f in glob.glob(str(S / "**/*.cs"), recursive=True):
    p = Path(f); t = p.read_text(encoding="utf-8")
    if "using UnityEngine;" in t and "using Object = UnityEngine.Object;" not in t:
        t = t.replace("using UnityEngine;", "using UnityEngine;\nusing Object = UnityEngine.Object;", 1)
        p.write_text(t, encoding="utf-8")

sub("API/SeamothDrillable.cs", [("using Object = UnityEngine.Object;",
                                 "using Object = UnityEngine.Object;\nusing Random = UnityEngine.Random;")])

# --- 2. Removed Utils methods -> ApiShims / equivalents ---------------------------------
sub("API/CraftableModdedArm.cs", [("Utils.InstantiateDeactivated", "ApiShims.InstantiateDeactivated")])
sub("ModdedArmsHelper/ArmsCacheManager.cs", [
    ("Utils.InstantiateDeactivated", "ApiShims.InstantiateDeactivated"),
    ("Utils.LerpVector", "Vector3.Lerp"),
])
sub("API/SeamothDrillable.cs", [
    ("Utils.RaycastIntoSharedBuffer", "ApiShims.RaycastIntoSharedBuffer"),
    ("Utils.sharedHitBuffer", "ApiShims.sharedHitBuffer"),
    ("Utils.GetEncapsulatedAABB", "ApiShims.GetEncapsulatedAABB"),
])
sub("API/SeamothGrapplingHook.cs", [
    ("Utils.GetEntityRoot", "ApiShims.GetEntityRoot"),
    ("Utils.SetIsKinematicAndUpdateInterpolation", "ApiShims.SetIsKinematicAndUpdateInterpolation"),
    ("Utils.LerpVector", "Vector3.Lerp"),
])
for h in ["InternalClawArmHandler", "InternalDrillArmHandler", "InternalGrapplingArmHandler"]:
    sub(f"InternalArmHandlers/{h}.cs", [("Utils.TraceFPSTargetPosition", "ApiShims.TraceFPSTargetPosition")])
sub("InternalArmHandlers/InternalDrillArmHandler.cs", [("Utils.GetEncapsulatedAABB", "ApiShims.GetEncapsulatedAABB")])
sub("ModdedArmsHelper/SeamothArmManager.cs", [("Utils.GetEntityRoot", "ApiShims.GetEntityRoot")])

# --- 3. ILSpy cast mangling -------------------------------------------------------------
sub("API/SeamothGrapplingHook.cs", [
    ("((Joint != nullfixedJoint).connectedBody)", "fixedJoint.connectedBody"),
])
sub("InternalArmHandlers/InternalGrapplingArmHandler.cs", [
    ("((SeamothGrapplingArmHandler != nullthis)", "((SeamothGrapplingArmHandler)this)"),
])
sub("API/CraftableModdedArm.cs", [
    ("CraftTreeHandler.AddCraftingNode((Type)6", "CraftTreeHandler.AddCraftingNode((CraftTree.Type)6"),
])
sub("ModdedArmsHelper/ArmsCacheManager.cs", [
    ("request.TryGetPrefab(ref val)", "request.TryGetPrefab(out val)"),
    ("switch (techType - 2116)", "switch ((int)techType - 2116)"),
    ("foreach (ExosuitArmPrefab val in armPrefabs)", "foreach (Exosuit.ExosuitArmPrefab val in armPrefabs)"),
    ("((Component)this).transform.GetPath()", "((Component)this).name"),
])
sub("API/SeamothDrillable.cs", [
    ("Drillable.OnDrilled obj = this.onDrilled;", "Drillable.OnDrilled obj = this.m_onDrilled;"),
])
sub("ModdedArmsHelper/SeamothArmManager.cs", [
    ("Targeting.GetTarget(((Component)seamoth).gameObject, 4.8f, ref val, ref num)",
     "Targeting.GetTarget(((Component)seamoth).gameObject, 4.8f, out val, out num)"),
    ("SystemExtensions.GetComponentProfiled<BreakableResource>(entityRoot != null)", "entityRoot.GetComponent<BreakableResource>()"),
    ("SystemExtensions.GetComponentProfiled<Drillable>(entityRoot != null)", "entityRoot.GetComponent<Drillable>()"),
])

# --- 4. Publicized Vehicle.quickSlot* (protected float[]) via FieldRefAccess -------------
sub("ModdedArmsHelper/SeamothArmManager.cs", [
    ("((Vehicle)seamoth).quickSlotTimeUsed[", 'AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotTimeUsed")((Vehicle)seamoth)['),
    ("((Vehicle)seamoth).quickSlotCooldown[", 'AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCooldown")((Vehicle)seamoth)['),
    ("((Vehicle)seamoth).quickSlotCharge[", 'AccessTools.FieldRefAccess<Vehicle, float[]>("quickSlotCharge")((Vehicle)seamoth)['),
])
t = read("ModdedArmsHelper/SeamothArmManager.cs")
if "using HarmonyLib;" not in t:
    t = t.replace("using Common;\n", "using Common;\nusing HarmonyLib;\n", 1)
    write("ModdedArmsHelper/SeamothArmManager.cs", t)

# --- 5. [SetsRequiredMembers] chain -----------------------------------------------------
def add_setsrequired(rel, ctor_line, need_using=True):
    t = read(rel)
    assert ctor_line in t, (rel, ctor_line)
    t = t.replace(ctor_line, "[SetsRequiredMembers]\n" + ctor_line, 1)
    if need_using and "using System.Diagnostics.CodeAnalysis;" not in t:
        t = t.replace("using System;\n", "using System;\nusing System.Diagnostics.CodeAnalysis;\n", 1) \
            if "using System;" in t else "using System.Diagnostics.CodeAnalysis;\n" + t
    write(rel, t)

add_setsrequired("API/CraftableModdedArm.cs",
    "\tprotected CraftableModdedArm(string techTypeName, string friendlyName, string description, ArmType armType, ArmTemplate armTemplate, TechType requiredForUnlock, SpawnableArmFragment fragment)")
add_setsrequired("API/SpawnableArmFragment.cs",
    "\tprotected SpawnableArmFragment(string techTypeName, string friendlyName, ArmTemplate fragmentTemplate, string prefabFilePath, float scanTime = 3f, int totalFragments = 3)")
for name in ["Claw", "Drill", "Grappling", "Propulsion", "Torpedo"]:
    add_setsrequired(f"ArmPrefabs/Seamoth{name}ArmPrefab.cs",
        f"\tinternal Seamoth{name}ArmPrefab(SpawnableArmFragment fragment)")
    add_setsrequired(f"ArmPrefabs/Seamoth{name}ArmFragmentPrefab.cs",
        f"\tinternal Seamoth{name}ArmFragmentPrefab()")

print("fix_pass2 done")
