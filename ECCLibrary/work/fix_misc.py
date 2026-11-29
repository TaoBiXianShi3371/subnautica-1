import pathlib

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/ECCLibrary/src/ECCLibrary")


def edit(name, reps):
    p = root / name
    s = p.read_text(encoding="utf-8")
    for a, b in reps:
        if a not in s:
            print(f"MISS [{name}]: {a[:70]}")
        s = s.replace(a, b)
    p.write_text(s, encoding="utf-8")


# --- PrivateAccess: Harmony 2.9 static helpers return a getter delegate, not a ref ---
edit("ECCLibrary/PrivateAccess.cs", [
    ("AccessTools.FieldRef<object, Dictionary<TechType, BehaviourType>> CreatureBehaviourTypeList",
     "AccessTools.FieldRef<Dictionary<TechType, BehaviourType>> CreatureBehaviourTypeList"),
    ("AccessTools.FieldRef<object, Dictionary<TechType, float>> BaseBioReactorCharge",
     "AccessTools.FieldRef<Dictionary<TechType, float>> BaseBioReactorCharge"),
    ("AccessTools.FieldRef<object, string> TechDataDefaultSoundPickup",
     "AccessTools.FieldRef<string> TechDataDefaultSoundPickup"),
    ("AccessTools.FieldRef<object, string> TechDataDefaultSoundDrop",
     "AccessTools.FieldRef<string> TechDataDefaultSoundDrop"),
    ("AccessTools.FieldRef<object, string> TechDataDefaultSoundUse",
     "AccessTools.FieldRef<string> TechDataDefaultSoundUse"),
])

# --- call sites: drop the (null) argument on static getters ---
edit("ECCLibrary/CreatureDataUtils.cs", [
    ("PrivateAccess.CreatureBehaviourTypeList(null)", "PrivateAccess.CreatureBehaviourTypeList()"),
    ("PrivateAccess.BaseBioReactorCharge(null)", "PrivateAccess.BaseBioReactorCharge()"),
])
edit("ECCLibrary/SoundEvents.cs", [
    ("PrivateAccess.TechDataDefaultSoundPickup(null)", "PrivateAccess.TechDataDefaultSoundPickup()"),
    ("PrivateAccess.TechDataDefaultSoundDrop(null)", "PrivateAccess.TechDataDefaultSoundDrop()"),
    ("PrivateAccess.TechDataDefaultSoundUse(null)", "PrivateAccess.TechDataDefaultSoundUse()"),
])

# --- SwimInSchoolFieldSetter: same three private fields as the utils ---
edit("ECCLibrary.Mono/SwimInSchoolFieldSetter.cs", [
    ("behaviour.kBreakDistance = breakDistance;", "PrivateAccess.SwimInSchoolBreakDistance(behaviour) = breakDistance;"),
    ("behaviour.percentFindLeaderRespond = percentFindLeaderRespond;", "PrivateAccess.SwimInSchoolFindLeaderRespond(behaviour) = percentFindLeaderRespond;"),
    ("behaviour.chanceLoseLeader = chanceLoseLeader;", "PrivateAccess.SwimInSchoolChanceLoseLeader(behaviour) = chanceLoseLeader;"),
])

# --- CookedCreatureHandler ---
edit("ECCLibrary/CookedCreatureHandler.cs", [
    # expose the protected base field to the compiler-generated coroutine class
    ("""	private class CookedCreatureTemplate : PrefabTemplate
	{""",
     """	private class CookedCreatureTemplate : PrefabTemplate
	{
		// The iterator class generated for GetPrefabAsync cannot reach the protected field directly.
		internal PrefabInfo Info => info;
"""),
    ("(((PrefabTemplate)_003C_003E4__this).info).ClassID, (((PrefabTemplate)_003C_003E4__this).info).TechType",
     "_003C_003E4__this.Info.ClassID, _003C_003E4__this.Info.TechType"),
    (".WithFabricatorType((Type)1)", ".WithFabricatorType(CraftTree.Type.Fabricator)"),
    ("DefaultUnlockData.NewCreatureDiscoveredSound", "KnownTechHandler.DefaultUnlockData.NewCreatureDiscoveredSound"),
])

# --- CreatureAsset ---
p = root / "ECCLibrary/CreatureAsset.cs"
s = p.read_text(encoding="utf-8")
s = s.replace("slotType = (Type)4,", "slotType = EntitySlot.Type.Creature,")
s = s.replace("result.EntityTag.slotType = (Type)4;", "result.EntityTag.slotType = EntitySlot.Type.Creature;")
p.write_text(s, encoding="utf-8")

# --- ECCPlugin: base.Logger ---
edit("ECCLibrary/ECCPlugin.cs", [
    ("logger = ((BaseUnityPlugin)this).Logger;", "logger = base.Logger;"),
])

# --- SetOnTouchCallbackDelayed: nested class ---
edit("ECCLibrary.Mono/SetOnTouchCallbackDelayed.cs", [
    ("OnTouchEvent val = new OnTouchEvent();", "OnTouch.OnTouchEvent val = new OnTouch.OnTouchEvent();"),
])

print("done")
