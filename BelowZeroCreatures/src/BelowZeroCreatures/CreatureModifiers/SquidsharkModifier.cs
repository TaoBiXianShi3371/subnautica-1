using BelowZeroCreatures.BzCreatureAudio;
using BelowZeroCreatures.CreatureModifiers.System;
using BelowZeroCreatures.MonoBehaviours;
using ComponentPortFramework;
using UnityEngine;
using Object = UnityEngine.Object;

namespace BelowZeroCreatures.CreatureModifiers;

[RequestBzSounds(4f, 50f, new string[] { "sfx_creature_squidshark_callout_01", "sfx_creature_squidshark_callout_02", "sfx_creature_squidshark_callout_03", "sfx_creature_squidshark_callout_04", "sfx_creature_squidshark_callout_05" })]
[RequestBzSounds("squidshark_bites", 3f, 22f, new string[] { "sfx_creature_squidshark_bite_01" })]
[RequestBzSounds("squidshark_flinches", 3f, 17f, new string[] { "sfx_creature_squidshark_flinch_01", "sfx_creature_squidshark_flinch_02", "sfx_creature_squidshark_flinch_03" })]
public class SquidsharkModifier : BzCreatureModifier
{
	private const string RoarSound1 = "sfx_creature_squidshark_callout_01";

	private const string RoarSound2 = "sfx_creature_squidshark_callout_02";

	private const string RoarSound3 = "sfx_creature_squidshark_callout_03";

	private const string RoarSound4 = "sfx_creature_squidshark_callout_04";

	private const string RoarSound5 = "sfx_creature_squidshark_callout_05";

	private const string BiteEvent = "squidshark_bites";

	private const string Bite1 = "sfx_creature_squidshark_bite_01";

	private const string FlinchEvent = "squidshark_flinches";

	private const string Flinch1 = "sfx_creature_squidshark_flinch_01";

	private const string Flinch2 = "sfx_creature_squidshark_flinch_02";

	private const string Flinch3 = "sfx_creature_squidshark_flinch_03";

	public override string[] ClassIds => new string[2] { "SquidShark", "SquidShark_LilyPads" };

	protected override void ModifyPrefab(GameObject prefab)
	{
		AttackLastTarget val = prefab.AddComponent<AttackLastTarget>();
		((CreatureAction)val).evaluatePriority = 0.6f;
		val.swimVelocity = 8f;
		val.aggressionThreshold = 0.75f;
		val.minAttackDuration = 3f;
		val.maxAttackDuration = 7f;
		val.pauseInterval = 7f;
		val.rememberTargetTime = 7f;
		val.resetAggressionOnTime = true;
		val.lastTarget = prefab.GetComponent<LastTarget>();
		GameAccess.SetMinActionCheckInterval(val, 3f);
		OnTouchFixer[] componentsInChildren = prefab.GetComponentsInChildren<OnTouchFixer>();
		foreach (OnTouchFixer onTouchFixer in componentsInChildren)
		{
			if (!(((Object)((Component)onTouchFixer).gameObject).name == "mouth"))
			{
				Object.DestroyImmediate(onTouchFixer);
			}
		}
		BzCreatureVoice.StartApplyingToCreature(prefab, "call", 13f, 18f, "sfx_creature_squidshark_callout_01", "sfx_creature_squidshark_callout_02", "sfx_creature_squidshark_callout_03", "sfx_creature_squidshark_callout_04", "sfx_creature_squidshark_callout_05").WithCallAnimationMatchingSoundIndex().CompleteAndApply();
		AddMeleeAttackSound(prefab, BzCreaturesAudio.GetBzCreatureFmodAsset("squidshark_bites"), 3f);
		prefab.AddComponent<SoundOnDamage>().sound = BzCreaturesAudio.GetBzCreatureFmodAsset("squidshark_flinches");
	}
}
