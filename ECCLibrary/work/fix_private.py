import pathlib, re

root = pathlib.Path(r"D:/CODE/deepseek workspace/subnautica/subnautica-1/ECCLibrary/src/ECCLibrary")


def edit(name, reps):
    p = root / name
    s = p.read_text(encoding="utf-8")
    for a, b in reps:
        if a not in s:
            print(f"MISS [{name}]: {a[:70]}")
        s = s.replace(a, b, 1)
    p.write_text(s, encoding="utf-8")


edit("ECCLibrary/CreatureAsset.cs", [
    ("result.Creature.traitsAnimator = result.Animator;",
     "PrivateAccess.CreatureTraitsAnimator(result.Creature) = result.Animator;"),
    ("result.CreatureDeath.respawnerPrefab = ObjectReferences.respawnerPrefab;",
     "PrivateAccess.CreatureDeathRespawnerPrefab(result.CreatureDeath) = ObjectReferences.respawnerPrefab;"),
])

edit("ECCLibrary/ObjectReferences.cs", [
    ("respawnerPrefab = _003Cpeeper_003E5__3.GetComponent<CreatureDeath>().respawnerPrefab;",
     "respawnerPrefab = PrivateAccess.CreatureDeathRespawnerPrefab(_003Cpeeper_003E5__3.GetComponent<CreatureDeath>());"),
])

edit("ECCLibrary/CreatureDataUtils.cs", [
    ("CreatureData.behaviourTypeList.Add(techType, behaviourType);",
     "PrivateAccess.CreatureBehaviourTypeList(null).Add(techType, behaviourType);"),
    ("Dictionary<TechType, float> charge2 = BaseBioReactor.charge;",
     "Dictionary<TechType, float> charge2 = PrivateAccess.BaseBioReactorCharge(null);"),
])

edit("ECCLibrary/SoundEvents.cs", [
    ("TechData.defaultSoundPickup", "PrivateAccess.TechDataDefaultSoundPickup(null)"),
    ("TechData.defaultSoundDrop", "PrivateAccess.TechDataDefaultSoundDrop(null)"),
    ("TechData.defaultSoundUse", "PrivateAccess.TechDataDefaultSoundUse(null)"),
])

# CreaturePrefabUtils: replace by exact line content so the public ones stay untouched
p = root / "ECCLibrary/CreaturePrefabUtils.cs"
s = p.read_text(encoding="utf-8")
lines = s.split("\n")
out = []
for line in lines:
    st = line.strip()
    indent = line[: len(line) - len(line.lstrip())]
    new = st
    # AggressiveWhenSeeTarget.creature (line 134) vs Scareable (line 370, public) - tell by neighbours is hard;
    # both use 'val.creature = creatureComponent;' so handle by occurrence order below.
    if st == "val.creature = creatureComponent;":
        new = "__CREATURE__"
    elif st == "val.fleeAction = (CreatureAction)(object)fleeWhenScared;":
        new = "PrivateAccess.ScareableFleeAction(val) = fleeWhenScared;"
    elif st == "val.exhausted = new CreatureTrait(0f, 0.05f);":
        new = "PrivateAccess.FleeWhenScaredExhausted(val) = new CreatureTrait(0f, 0.05f);"
    elif st == "val.updateAggressionInterval = data.updateAggressionInterval;":
        new = "PrivateAccess.AggressiveToPilotingUpdateInterval(val) = data.updateAggressionInterval;"
    elif st == "val.data = dataScriptableObject;":
        new = "PrivateAccess.WaterParkCreatureData(val) = dataScriptableObject;"
    elif st == "val.kBreakDistance = data.breakDistance;":
        new = "PrivateAccess.SwimInSchoolBreakDistance(val) = data.breakDistance;"
    elif st == "val.percentFindLeaderRespond = data.percentFindLeaderRespond;":
        new = "PrivateAccess.SwimInSchoolFindLeaderRespond(val) = data.percentFindLeaderRespond;"
    elif st == "val.chanceLoseLeader = data.chanceLoseLeader;":
        new = "PrivateAccess.SwimInSchoolChanceLoseLeader(val) = data.chanceLoseLeader;"
    elif st == "((CreatureAction)val).minActionCheckInterval = 3f;":
        new = "PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 3f;"
    elif st == "((CreatureAction)val).minActionCheckInterval = 2f;":
        new = "PrivateAccess.CreatureActionMinCheckInterval((CreatureAction)val) = 2f;"
    out.append(indent + new if new != st else line)

# Now the FleeWhenScared block (lines ~403-408): the four swim/tired fields followed by exhaustedVelocity
text = "\n".join(out)
block_old = """		val.swimInterval = data.swimInterval;
		val.avoidanceIterations = data.avoidanceIterations;
		val.swimTiredness = data.tiredVelocity;
		val.tiredVelocity = data.tiredVelocity;
		val.swimExhaustion = data.swimExhaustion;
		val.exhaustedVelocity = data.exhaustedVelocity;"""
block_new = """		PrivateAccess.FleeWhenScaredSwimInterval(val) = data.swimInterval;
		PrivateAccess.FleeWhenScaredAvoidanceIterations(val) = data.avoidanceIterations;
		PrivateAccess.FleeWhenScaredSwimTiredness(val) = data.swimTiredness;
		PrivateAccess.FleeWhenScaredTiredVelocity(val) = data.tiredVelocity;
		PrivateAccess.FleeWhenScaredSwimExhaustion(val) = data.swimExhaustion;
		PrivateAccess.FleeWhenScaredExhaustedVelocity(val) = data.exhaustedVelocity;"""
if block_old not in text:
    # the decompiler wrote swimTiredness = data.tiredVelocity (upstream bug kept as is); try the real text
    block_old = block_old.replace("val.swimTiredness = data.tiredVelocity;", "val.swimTiredness = data.swimTiredness;")
    block_new = block_new.replace("FleeWhenScaredSwimTiredness(val) = data.swimTiredness;", "FleeWhenScaredSwimTiredness(val) = data.swimTiredness;")
if block_old not in text:
    print("MISS [FleeWhenScared block]")
text = text.replace(block_old, block_new, 1)

# CreatureFlinch.animator: 'val.animator = animator;' appears twice (MeleeAttack is public, CreatureFlinch private).
# The CreatureFlinch one is the second occurrence.
first = text.find("val.animator = animator;")
second = text.find("val.animator = animator;", first + 1)
if second < 0:
    print("MISS [CreatureFlinch animator]")
else:
    text = text[:second] + "PrivateAccess.CreatureFlinchAnimator(val) = animator;" + text[second + len("val.animator = animator;"):]

# __CREATURE__ placeholders: first = AggressiveWhenSeeTarget (private), second = Scareable (public)
text = text.replace("__CREATURE__", "PrivateAccess.AggressiveWhenSeeTargetCreature(val) = creatureComponent;", 1)
text = text.replace("__CREATURE__", "val.creature = creatureComponent;", 1)

p.write_text(text, encoding="utf-8")
print("done")
